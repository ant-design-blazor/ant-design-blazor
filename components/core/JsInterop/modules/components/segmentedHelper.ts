export class segmentedHelper {
  static async moveThumb(thumb: HTMLElement, from: HTMLElement, to: HTMLElement): Promise<void> {
    const group = thumb?.parentElement;
    if (!group || !from?.offsetParent || !to?.offsetParent ||
        from.parentElement !== group || to.parentElement !== group ||
        window.matchMedia('(prefers-reduced-motion: reduce)').matches) return;

    const rtl = getComputedStyle(group).direction === 'rtl';
    const position = (item: HTMLElement) => {
      const x = rtl ? item.offsetLeft + item.clientWidth - group.clientWidth : item.offsetLeft;
      thumb.style.transform = `translateX(${x}px)`;
      thumb.style.width = `${item.clientWidth}px`;
    };

    // Commit the actual start box once. On rapid clicks CSS transitions retarget
    // from their current interpolated position without snapping back.
    if (!thumb.classList.contains('ant-segmented-thumb-motion-appear-active')) {
      position(from);
      thumb.style.visibility = 'visible';
      void thumb.offsetWidth;
      thumb.classList.add('ant-segmented-thumb-motion', 'ant-segmented-thumb-motion-appear',
        'ant-segmented-thumb-motion-appear-active');
    }
    position(to);

    // Respect the theme's motion duration (including zero). Retargeting cancels
    // the old transitions, while the component keeps the latest thumb alive.
    await Promise.all(thumb.getAnimations().map(animation => animation.finished.catch(() => {})));
  }
}
