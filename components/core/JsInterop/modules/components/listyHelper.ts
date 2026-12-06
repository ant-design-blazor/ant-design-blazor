export class listyHelper {
  static getScrollMetrics(container: HTMLElement) {
    return {
      scrollTop: container?.scrollTop || 0,
      scrollLeft: container?.scrollLeft || 0,
      clientHeight: container?.clientHeight || 0,
      scrollHeight: container?.scrollHeight || 0,
      clientWidth: container?.clientWidth || 0,
      scrollWidth: container?.scrollWidth || 0,
    };
  }

  static scrollTo(container: HTMLElement, config: any = {}) {
    if (!container || !config) return;

    let top = Number.isFinite(config.top) ? config.top : container.scrollTop;
    let left = Number.isFinite(config.left) ? config.left : container.scrollLeft;

    if (config.key !== undefined && config.key !== null) {
      const key = String(config.key);
      const item = Array.prototype.slice.call(container.querySelectorAll('[data-listy-key]'))
        .find(element => element.getAttribute('data-listy-key') === key);
      if (item) top = this.targetTop(container, item as HTMLElement, config);
    } else if (config.groupKey !== undefined && config.groupKey !== null) {
      const key = String(config.groupKey);
      const group = Array.prototype.slice.call(container.querySelectorAll('[data-listy-group-key]'))
        .find(element => element.getAttribute('data-listy-group-key') === key);
      if (group) top = this.targetTop(container, group as HTMLElement, config);
    }

    container.scrollTo({ top, left, behavior: 'smooth' });
  }

  private static targetTop(container: HTMLElement, element: HTMLElement, config: any) {
    const containerRect = container.getBoundingClientRect();
    const elementRect = element.getBoundingClientRect();
    const currentTop = container.scrollTop;
    const itemTop = elementRect.top - containerRect.top + currentTop;
    const itemBottom = itemTop + elementRect.height;
    const align = config.align || 'auto';
    let top = itemTop;

    if (align === 'bottom' || (align === 'auto' && itemBottom > currentTop + container.clientHeight)) {
      top = itemBottom - container.clientHeight;
    } else if (align === 'auto' && itemTop >= currentTop && itemBottom <= currentTop + container.clientHeight) {
      top = currentTop;
    }

    return Math.max(0, top + (Number(config.offset) || 0));
  }
}
