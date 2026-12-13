type EllipsisMiddleResult = { prefix: string; showEllipsis: boolean };

type EllipsisMiddleState = { source: string; applied: string };

type ExpandableEllipsisState = {
  content: HTMLElement;
  original: HTMLElement;
  originalHtml: string;
  label: string;
  appliedText: string;
  ownsAriaLabel: boolean;
};

export class typographyHelper {
  private static states = new WeakMap<HTMLElement, EllipsisMiddleState>();
  private static expandableEllipsis = new WeakMap<HTMLElement, ExpandableEllipsisState>();

  static updateExpandableEllipsisLabel(root: HTMLElement, rows: number): void {
    let state = this.expandableEllipsis.get(root);
    const content = root.querySelector<HTMLElement>(':scope > span[aria-hidden="true"]');
    if (!state && content) {
      const original = content.cloneNode(true) as HTMLElement;
      const label = (original.textContent ?? '').trim();
      state = { content, original, originalHtml: original.innerHTML, label, appliedText: label, ownsAriaLabel: false };
      this.expandableEllipsis.set(root, state);
    }

    if (!state) return;

    if (!content) {
      if (!root.hasAttribute('aria-label') && state.label) {
        root.setAttribute('aria-label', state.label);
        state.ownsAriaLabel = true;
      }
      return;
    }

    // Blazor may rerender this fragment with the full source again. Keep the
    // source clone stable, then measure and apply the same cut to every update.
    if (content !== state.content) {
      state.content = content;
    }
    if (!content.isConnected) return;
    const incomingText = content.textContent ?? '';
    if (incomingText !== state.label && incomingText !== state.appliedText) {
      state.original = content.cloneNode(true) as HTMLElement;
      state.originalHtml = state.original.innerHTML;
      state.label = incomingText.trim();
    }

    if (state.ownsAriaLabel && root.getAttribute('aria-label') !== null) {
      root.setAttribute('aria-label', state.label);
    } else if (!root.hasAttribute('aria-label') && state.label) {
      root.setAttribute('aria-label', state.label);
      state.ownsAriaLabel = true;
    }

    const sourceText = state.original.textContent ?? '';
    const textLength = sourceText.length;
    if (!textLength) return;

    const rootStyle = getComputedStyle(root);
    const actions = root.querySelector<HTMLElement>(':scope > .ant-typography-actions');
    // Re-measure the full group, even if the previous text fitted without expansion.
    const expand = actions?.querySelector<HTMLElement>('.ant-typography-expand');
    if (actions) actions.hidden = false;
    if (expand) expand.hidden = false;
    const contentWidth = Math.max(0,
      root.clientWidth
        - parseFloat(rootStyle.paddingLeft || '0')
        - parseFloat(rootStyle.paddingRight || '0'));
    if (!contentWidth) return;

    const measure = document.createElement('span');
    const measuredStyles: Record<string, string> = {
      position: 'fixed',
      top: '-10000px',
      left: '0',
      visibility: 'hidden',
      pointerEvents: 'none',
      display: '-webkit-box',
      overflow: 'hidden',
      WebkitBoxOrient: 'vertical',
      WebkitLineClamp: String(Math.max(1, rows)),
      boxSizing: 'border-box',
      width: `${contentWidth}px`,
      margin: '0',
      padding: '0',
      whiteSpace: rootStyle.whiteSpace === 'nowrap' ? 'normal' : rootStyle.whiteSpace,
      fontFamily: rootStyle.fontFamily,
      fontSize: rootStyle.fontSize,
      fontWeight: rootStyle.fontWeight,
      fontStyle: rootStyle.fontStyle,
      fontStretch: rootStyle.fontStretch,
      fontVariant: rootStyle.fontVariant,
      fontKerning: rootStyle.fontKerning,
      fontFeatureSettings: rootStyle.fontFeatureSettings,
      fontVariationSettings: rootStyle.getPropertyValue('font-variation-settings'),
      fontOpticalSizing: rootStyle.getPropertyValue('font-optical-sizing'),
      lineHeight: rootStyle.lineHeight,
      letterSpacing: rootStyle.letterSpacing,
      wordSpacing: rootStyle.wordSpacing,
      wordBreak: rootStyle.wordBreak,
      overflowWrap: rootStyle.overflowWrap,
      textTransform: rootStyle.textTransform,
    };
    Object.assign(measure.style, measuredStyles);
    measure.className = root.className;
    document.body.appendChild(measure);

    const cutFragment = (length: number): DocumentFragment => {
      const clone = state!.original.cloneNode(true) as HTMLElement;
      const walker = document.createTreeWalker(clone, NodeFilter.SHOW_TEXT);
      let remaining = length;
      let node = walker.nextNode();
      let endNode: Node = clone;
      let endOffset = 0;
      while (node) {
        const nodeLength = node.textContent?.length ?? 0;
        if (remaining <= nodeLength) {
          endNode = node;
          endOffset = remaining;
          break;
        }
        remaining -= nodeLength;
        endNode = node;
        endOffset = nodeLength;
        node = walker.nextNode();
      }

      const range = document.createRange();
      range.setStart(clone, 0);
      if (endNode === clone) {
        range.setEnd(clone, clone.childNodes.length);
      } else {
        range.setEnd(endNode, endOffset);
      }
      return range.cloneContents();
    };

    const overflows = (length: number): boolean => {
      measure.innerHTML = '';
      measure.appendChild(cutFragment(length));
      measure.appendChild(document.createTextNode('...'));
      if (actions) {
        measure.appendChild(actions.cloneNode(true));
      }
      return measure.scrollHeight > measure.clientHeight;
    };

    try {
      if (!overflows(textLength)) {
        content.innerHTML = state.originalHtml;
        state.appliedText = content.textContent ?? '';
        const ellipsis = root.querySelector<HTMLElement>(':scope > span[aria-hidden="true"] + span[aria-hidden="true"]');
        if (ellipsis) ellipsis.hidden = true;
        if (expand) expand.hidden = true;
        if (actions) actions.hidden = actions.children.length === 1;
        return;
      }

      let low = 0;
      let high = textLength;
      while (low < high) {
        const middle = Math.ceil((low + high) / 2);
        if (overflows(middle)) high = middle - 1;
        else low = middle;
      }

      content.innerHTML = '';
      content.appendChild(cutFragment(low));
      state.appliedText = content.textContent ?? '';
      const ellipsis = root.querySelector<HTMLElement>(':scope > span[aria-hidden="true"] + span[aria-hidden="true"]');
      if (ellipsis) ellipsis.hidden = false;
    } finally {
      measure.remove();
    }
  }

  static findEllipsisMiddlePrefix(
    prefix: string,
    suffix: string,
    fits: (candidate: string) => boolean,
  ): EllipsisMiddleResult {
    if (fits(prefix + suffix)) return { prefix, showEllipsis: false };

    let low = 0;
    let high = prefix.length;
    while (low < high) {
      const middle = Math.ceil((low + high) / 2);
      if (fits(prefix.slice(0, middle) + '...' + suffix)) low = middle;
      else high = middle - 1;
    }

    return { prefix: prefix.slice(0, low), showEllipsis: true };
  }

  static updateEllipsisMiddle(root: HTMLElement, suffix: string): void {
    const children = root.querySelectorAll<HTMLElement>(':scope > span[aria-hidden="true"]');
    const prefixNode = children[0];
    const ellipsisNode = children[1];
    if (!prefixNode || !ellipsisNode) return;

    const currentText = prefixNode.textContent ?? '';
    let state = this.states.get(root);
    if (!state || (currentText !== state.applied && currentText !== state.source)) {
      state = { source: currentText, applied: currentText };
      this.states.set(root, state);
    }

    const computed = getComputedStyle(root);
    const parent = root.parentElement;
    const parentComputed = parent ? getComputedStyle(parent) : null;
    const parentWidth = parent
      ? parent.clientWidth
        - parseFloat(parentComputed?.paddingLeft || '0')
        - parseFloat(parentComputed?.paddingRight || '0')
      : root.clientWidth;
    let availableWidth = parentWidth > 0 ? parentWidth : root.clientWidth;
    const maxWidth = root.style.maxWidth || computed.maxWidth;
    const maxWidthValue = Number.parseFloat(maxWidth);
    if (Number.isFinite(maxWidthValue)) {
      availableWidth = Math.min(
        availableWidth,
        maxWidth.trim().endsWith('%') ? parentWidth * maxWidthValue / 100 : maxWidthValue,
      );
    }
    const explicitWidth = Number.parseFloat(root.style.width);
    if (Number.isFinite(explicitWidth)) {
      availableWidth = Math.min(availableWidth, explicitWidth);
    }
    const contentWidth = Math.max(0, availableWidth
      - parseFloat(computed.paddingLeft || '0')
      - parseFloat(computed.paddingRight || '0'));
    const measure = document.createElement('span');
    Object.assign(measure.style, {
      position: 'fixed',
      top: '-10000px',
      left: '0',
      visibility: 'hidden',
      pointerEvents: 'none',
      display: 'block',
      overflow: 'visible',
      boxSizing: 'border-box',
      width: `${contentWidth}px`,
      margin: '0',
      padding: '0',
      whiteSpace: computed.whiteSpace === 'nowrap' ? 'normal' : computed.whiteSpace,
      // Chromium can return an empty computed `font` shorthand when inherited
      // font properties include font-variant-numeric/font-feature-settings.
      // Copy the longhands so the hidden measurement uses the same face and
      // metrics as the rendered Typography text.
      fontFamily: computed.getPropertyValue('font-family'),
      fontSize: computed.getPropertyValue('font-size'),
      fontWeight: computed.getPropertyValue('font-weight'),
      fontStyle: computed.getPropertyValue('font-style'),
      fontStretch: computed.getPropertyValue('font-stretch'),
      fontVariant: computed.getPropertyValue('font-variant'),
      fontKerning: computed.getPropertyValue('font-kerning'),
      fontFeatureSettings: computed.getPropertyValue('font-feature-settings'),
      fontVariationSettings: computed.getPropertyValue('font-variation-settings'),
      fontOpticalSizing: computed.getPropertyValue('font-optical-sizing'),
      fontSynthesis: computed.getPropertyValue('font-synthesis'),
      lineHeight: computed.lineHeight,
      letterSpacing: computed.letterSpacing,
      wordSpacing: computed.wordSpacing,
      wordBreak: computed.wordBreak,
      overflowWrap: computed.overflowWrap,
      textTransform: computed.textTransform,
      textIndent: computed.textIndent,
    });
    document.body.appendChild(measure);

    try {
      measure.textContent = 'M';
      const computedLineHeight = parseFloat(computed.lineHeight);
      const maxHeight = (Number.isFinite(computedLineHeight)
        ? computedLineHeight
        : measure.getBoundingClientRect().height) + 1;
      const fits = (candidate: string) => {
        measure.textContent = candidate;
        return measure.getBoundingClientRect().height <= maxHeight;
      };
      const result = this.findEllipsisMiddlePrefix(state.source, suffix, fits);
      prefixNode.textContent = result.prefix;
      ellipsisNode.textContent = result.showEllipsis ? '...' : '';
      state.applied = result.prefix;
    } finally {
      measure.remove();
    }
  }
}
