interface CarouselDragOptions {
  element: HTMLElement;
  dotNetHelper: { invokeMethodAsync: (method: string, direction: string) => Promise<unknown> };
  vertical?: boolean;
  infinite?: boolean;
  draggable?: boolean;
  swipe?: boolean;
  touchThreshold?: number;
}

export class carouselDragHelper {
  static updateAdaptiveHeight(element: HTMLElement) {
    const activeSlide = element.querySelector<HTMLElement>('.slick-slide.slick-active:not(.slick-cloned)');
    if (!activeSlide) return;
    const height = activeSlide.getBoundingClientRect().height;
    if (height > 0) element.style.height = `${height}px`;
  }

  static initialize(options: CarouselDragOptions) {
    const { element, dotNetHelper, vertical = false, infinite = true, draggable = false, swipe = true, touchThreshold = 5 } = options;
    const track = element.querySelector<HTMLElement>('.slick-track');
    if (!track) return;

    let startX = 0;
    let startY = 0;
    let startTransform = '';
    let startTransition = '';
    let baseX = 0;
    let baseY = 0;
    let activePointerId: number | null = null;
    let dragging = false;
    let suppressClick = false;

    const getTranslate = () => {
      const transform = getComputedStyle(track).transform;
      const translate3d = transform.match(/translate3d\(([^,]+),\s*([^,]+),/);
      if (translate3d) return { x: Number.parseFloat(translate3d[1]) || 0, y: Number.parseFloat(translate3d[2]) || 0 };
      const values = transform.match(/matrix(?:3d)?\(([^)]+)\)/)?.[1]?.split(',').map(Number);
      if (!values) return { x: 0, y: 0 };
      return transform.startsWith('matrix3d')
        ? { x: values[12] || 0, y: values[13] || 0 }
        : { x: values[4] || 0, y: values[5] || 0 };
    };

    const onPointerDown = (event: PointerEvent) => {
      if (!event.isPrimary || event.button !== 0) return;
      if (event.pointerType === 'mouse' ? !draggable : !swipe) return;
      if ((event.target as Element | null)?.closest('button, input, textarea, select, a, [contenteditable="true"]')) return;

      activePointerId = event.pointerId;
      startX = event.clientX;
      startY = event.clientY;
      startTransform = track.style.transform;
      startTransition = track.style.transition;
      const values = getTranslate();
      baseX = values.x;
      baseY = values.y;
      dragging = false;
    };

    const onPointerMove = (event: PointerEvent) => {
      if (activePointerId === null || event.pointerId !== activePointerId) return;
      const deltaX = event.clientX - startX;
      const deltaY = event.clientY - startY;
      const primaryDelta = vertical ? deltaY : deltaX;
      const crossDelta = vertical ? deltaX : deltaY;

      if (!dragging) {
        if (Math.abs(crossDelta) > Math.abs(primaryDelta) * 0.8 && Math.abs(crossDelta) > 10) {
          activePointerId = null;
          return;
        }
        if (Math.abs(primaryDelta) <= 10) return;
        dragging = true;
        element.classList.add('dragging');
      }

      event.preventDefault();
      const dragDelta = primaryDelta;
      const activeSlide = element.querySelector<HTMLElement>('.slick-slide:not(.slick-cloned).slick-active');
      const slideCount = element.querySelectorAll('.slick-slide:not(.slick-cloned)').length;
      const activeIndex = Number.parseInt(activeSlide?.dataset.index || '0', 10);
      const visibleCount = element.querySelectorAll('.slick-slide:not(.slick-cloned).slick-active').length || 1;
      const atFiniteEdge = !infinite && (dragDelta > 0 ? activeIndex <= 0 : activeIndex + visibleCount >= slideCount);
      const adjustedDelta = atFiniteEdge ? dragDelta * 0.35 : dragDelta;
      track.style.transition = 'none';
      track.style.transform = `translate3d(${baseX + (vertical ? 0 : adjustedDelta)}px, ${baseY + (vertical ? adjustedDelta : 0)}px, 0px)`;
    };

    const onPointerUp = (event: PointerEvent) => {
      if (activePointerId === null || event.pointerId !== activePointerId) return;
      activePointerId = null;
      element.classList.remove('dragging');
      if (!dragging) return;

      const deltaX = event.clientX - startX;
      const deltaY = event.clientY - startY;
      const delta = vertical ? deltaY : deltaX;
      const extent = vertical ? element.clientHeight : element.clientWidth;
      const threshold = extent > 0 ? extent / touchThreshold : 50;

      if (Math.abs(delta) > threshold) {
        suppressClick = true;
        window.setTimeout(() => { suppressClick = false; }, 0);
        const direction = vertical
          ? delta > 0 ? 'down' : 'up'
          : delta > 0 ? 'right' : 'left';
        const previewTransform = track.style.transform;
        void dotNetHelper.invokeMethodAsync('HandleSwipe', direction)
          .then(() => requestAnimationFrame(() => {
            if (track.style.transform === previewTransform) {
              track.style.transform = startTransform;
              track.style.transition = startTransition;
            }
          }))
          .catch(() => {
            track.style.transform = startTransform;
            track.style.transition = startTransition;
          });
      } else {
        track.style.transform = startTransform;
        track.style.transition = startTransition;
      }
      dragging = false;
    };

    const onPointerCancel = (event: PointerEvent) => {
      if (activePointerId === null || event.pointerId !== activePointerId) return;
      activePointerId = null;
      element.classList.remove('dragging');
      if (dragging) {
        track.style.transform = startTransform;
        track.style.transition = startTransition;
      }
      dragging = false;
    };

    const onClick = (event: MouseEvent) => {
      if (!suppressClick) return;
      event.preventDefault();
      event.stopPropagation();
      suppressClick = false;
    };

    const onDragStart = (event: DragEvent) => event.preventDefault();

    carouselDragHelper.dispose(element);
    element.addEventListener('pointerdown', onPointerDown);
    window.addEventListener('pointermove', onPointerMove, { passive: false });
    window.addEventListener('pointerup', onPointerUp);
    window.addEventListener('pointercancel', onPointerCancel);
    element.addEventListener('click', onClick, true);
    element.addEventListener('dragstart', onDragStart);

    (element as HTMLElement & { disposeCarouselDrag?: () => void }).disposeCarouselDrag = () => {
      element.removeEventListener('pointerdown', onPointerDown);
      window.removeEventListener('pointermove', onPointerMove);
      window.removeEventListener('pointerup', onPointerUp);
      window.removeEventListener('pointercancel', onPointerCancel);
      element.removeEventListener('click', onClick, true);
      element.removeEventListener('dragstart', onDragStart);
      element.classList.remove('dragging');
    };
  }

  static dispose(element: HTMLElement) {
    (element as HTMLElement & { disposeCarouselDrag?: () => void }).disposeCarouselDrag?.();
  }
}
