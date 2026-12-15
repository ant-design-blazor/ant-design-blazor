export class notificationHelper {
  /** Reproduces rc-notification's stack offsets after each rendered notice list. */
  static updateStackPosition(selector: string, enabled: boolean, threshold: number, offset: number, expanded: boolean): void {
    const list = document.querySelector<HTMLElement>(selector);
    const content = list?.querySelector<HTMLElement>(`.${list.classList[0]}-list-content`)
      ?? list?.querySelector<HTMLElement>('[class*="-list-content"]');
    if (!list || !content) return;

    const notices = Array.from(content.querySelectorAll<HTMLElement>('[data-notification-index]'));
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
    const sizes = ordered.map(item => ({
      ...item,
      height: item.notice.getBoundingClientRect().height,
      width: item.notice.getBoundingClientRect().width,
    }));
    let offsetY = 0;
    let totalHeight = 0;
    sizes.forEach((item, index) => {
      const y = !expanded && index > 0 ? offsetY + offset - item.height : offsetY;
      item.notice.style.setProperty('--notification-y', `${y}px`);
      if (expanded || index < threshold) totalHeight = Math.max(totalHeight, y + item.height);
      offsetY = expanded ? y + item.height + gap : y + item.height;
    });

    content.style.height = `${totalHeight}px`;
    content.style.setProperty('--top-notificiation-height', `${sizes[0]?.height ?? 0}px`);
    content.style.setProperty('--top-notificiation-width', `${sizes[0]?.width ?? 0}px`);
  }
}
