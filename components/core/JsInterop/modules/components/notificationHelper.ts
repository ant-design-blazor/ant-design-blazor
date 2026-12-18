export class notificationHelper {
  static startEnterAnimation(selector: string): void {
    const elements = Array.from(document.querySelectorAll<HTMLElement>(selector));
    if (!elements.length) return;
    requestAnimationFrame(() => requestAnimationFrame(() => {
      elements.forEach(element => {
        element.classList.remove('ant-notification-fade-enter-prepare');
        element.classList.add('ant-notification-fade-enter-active');
      });
    }));
  }

  /** Reproduces rc-notification's stack offsets after each rendered notice list. */
  static updateStackPosition(selector: string, enabled: boolean, threshold: number, offset: number, expanded: boolean): void {
    const list = document.querySelector<HTMLElement>(selector);
    const content = list?.querySelector<HTMLElement>(`.${list.classList[0]}-list-content`)
      ?? list?.querySelector<HTMLElement>('[class*="-list-content"]');
    if (!list || !content) return;

    const notices = Array.from(content.querySelectorAll<HTMLElement>('[data-notification-index]'));
    content.dataset.stackSelector = selector;
    content.dataset.stackEnabled = String(enabled);
    content.dataset.stackThreshold = String(threshold);
    content.dataset.stackOffset = String(offset);
    content.dataset.stackExpanded = String(expanded);
    if (content.dataset.stackTransitionListener !== 'true') {
      let activeTransforms = 0;
      let animationFrame = 0;
      const recalculate = () => {
        notificationHelper.updateStackPosition(
          content.dataset.stackSelector ?? selector,
          content.dataset.stackEnabled === 'true',
          Number.parseInt(content.dataset.stackThreshold ?? '3', 10),
          Number.parseFloat(content.dataset.stackOffset ?? '8'),
          content.dataset.stackExpanded === 'true',
        );
      };
      const syncAnimatedStack = () => {
        if (animationFrame || activeTransforms === 0) return;
        const sync = () => {
          animationFrame = 0;
          if (!content.isConnected) {
            activeTransforms = 0;
            return;
          }
          recalculate();
          if (activeTransforms > 0) animationFrame = requestAnimationFrame(sync);
        };
        animationFrame = requestAnimationFrame(sync);
      };
      content.addEventListener('transitionrun', event => {
        const transition = event as TransitionEvent;
        if (transition.propertyName !== 'transform' || !(event.target instanceof HTMLElement)
          || !event.target.hasAttribute('data-notification-index')) return;
        activeTransforms++;
        syncAnimatedStack();
      });
      content.addEventListener('transitionend', event => {
        const transition = event as TransitionEvent;
        if (transition.propertyName !== 'transform' || !(event.target instanceof HTMLElement)
          || !event.target.hasAttribute('data-notification-index')) return;
        activeTransforms = Math.max(0, activeTransforms - 1);
        recalculate();
      });
      content.addEventListener('transitioncancel', event => {
        const transition = event as TransitionEvent;
        if (transition.propertyName === 'transform' && event.target instanceof HTMLElement
          && event.target.hasAttribute('data-notification-index')) {
          activeTransforms = Math.max(0, activeTransforms - 1);
          recalculate();
        }
      });
      content.dataset.stackTransitionListener = 'true';
    }
    if (!enabled || !list.classList.contains(`${list.classList[0]}-stack`)) {
      content.style.removeProperty('height');
      content.style.removeProperty('--top-notificiation-height');
      content.style.removeProperty('--top-notificiation-width');
      notices.forEach(notice => notice.style.removeProperty('--notification-y'));
      return;
    }

    const computed = window.getComputedStyle(content);
    const gap = Number.parseFloat(computed.rowGap || computed.gap) || 0;
    const ordered = notices
      .map(notice => ({ notice, index: Number.parseInt(notice.dataset.notificationIndex ?? '0', 10) || 0 }))
      .sort((left, right) => left.index - right.index);
    const sizes = ordered.map(item => {
      const layoutHeight = item.notice.offsetHeight;
      const visualHeight = item.notice.getBoundingClientRect().height;
      return {
        ...item,
        // The scale transform animates when the stack expands/collapses. Keep
        // adjacent offsets based on the current visual size on every frame so
        // the gaps stay constant throughout that transition.
        height: visualHeight > 0 ? visualHeight : layoutHeight,
        layoutHeight,
        width: item.notice.offsetWidth,
      };
    });
    let offsetY = 0;
    let totalHeight = 0;
    sizes.forEach((item, index) => {
      const y = !expanded && index > 0 ? offsetY + offset - item.height : offsetY;
      item.notice.style.setProperty('--notification-y', `${y}px`);
      if (expanded || index < threshold) totalHeight = Math.max(totalHeight, y + item.height);
      offsetY = expanded ? y + item.height + gap : y + item.height;
    });

    content.style.height = `${totalHeight}px`;
    content.style.setProperty('--top-notificiation-height', `${sizes[0]?.layoutHeight ?? 0}px`);
    content.style.setProperty('--top-notificiation-width', `${sizes[0]?.width ?? 0}px`);
  }
}
