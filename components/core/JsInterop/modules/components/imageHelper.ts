export class imageHelper {
  private static previousFocus = new WeakMap<HTMLElement, HTMLElement | null>();

  static mountPreview(element: HTMLElement, target: string | HTMLElement | false, trigger?: HTMLElement): void {
    if (!element || target === false) return;
    const container = typeof target === 'string'
      ? document.querySelector<HTMLElement>(target)
      : target;
    const destination = container instanceof HTMLElement ? container : document.body;
    if (trigger) {
      const triggerStyle = window.getComputedStyle(trigger);
      const bodyStyle = window.getComputedStyle(document.body);
      for (let index = 0; index < triggerStyle.length; index++) {
        const property = triggerStyle.item(index);
        if (!property.startsWith('--ant-')) continue;
        const value = triggerStyle.getPropertyValue(property).trim();
        if (value && value !== bodyStyle.getPropertyValue(property).trim()) {
          element.style.setProperty(property, value);
        }
      }
    }
    if (element.parentElement !== destination) destination.appendChild(element);
  }

  static setupFocusTrap(element: HTMLElement, enabled = true): void {
    if (!element || this.previousFocus.has(element)) return;
    const previous = document.activeElement instanceof HTMLElement ? document.activeElement : null;
    this.previousFocus.set(element, previous);
    const focusable = () => Array.from(element.querySelectorAll<HTMLElement>(
      'a[href], button:not([disabled]), input:not([disabled]), select:not([disabled]), textarea:not([disabled]), [tabindex]:not([tabindex="-1"])'
    )).filter(item => item.getAttribute('aria-hidden') !== 'true' && item.offsetParent !== null);
    if (!enabled) return;

    focusable()[0]?.focus();
    element.addEventListener('keydown', event => {
      if (event.key !== 'Tab') return;
      const items = focusable();
      if (items.length === 0) {
        event.preventDefault();
        element.focus();
        return;
      }
      const first = items[0];
      const last = items[items.length - 1];
      if (event.shiftKey && (document.activeElement === first || !element.contains(document.activeElement))) {
        event.preventDefault();
        last.focus();
      } else if (!event.shiftKey && (document.activeElement === last || !element.contains(document.activeElement))) {
        event.preventDefault();
        first.focus();
      }
    });
  }

  static restoreFocus(element: HTMLElement): void {
    if (!element || !this.previousFocus.has(element)) return;
    const previous = this.previousFocus.get(element);
    this.previousFocus.delete(element);
    if (previous?.isConnected) previous.focus();
  }

  static imgDragAndDrop(element: HTMLElement | HTMLImageElement, movable = true): void {
    if (!movable) {
      return;
    }
    const image = element instanceof HTMLImageElement ? element : element?.querySelector('img');
    if (!image) {
      return;
    }

    let mouseX: number, mouseY: number, imgX: number, imgY: number;
    let isDragging = false;

    function handleMouseDown(event: MouseEvent) {
      mouseX = event.clientX;
      mouseY = event.clientY;
      imgX = image.offsetLeft;
      imgY = image.offsetTop;
      isDragging = true;

      image.style.cursor = 'grabbing';

      document.addEventListener('mousemove', handleMouseMove);
      document.addEventListener('mouseup', handleMouseUp);
    }

    function handleMouseMove(event: MouseEvent) {
      if (isDragging) {
        const deltaX = event.clientX - mouseX;
        const deltaY = event.clientY - mouseY;

        image.style.left = imgX + deltaX + 'px';
        image.style.top = imgY + deltaY + 'px';
      }
    }

    function handleMouseUp() {
      if (isDragging) {
        isDragging = false;
        image.style.cursor = 'grab';

        document.removeEventListener('mousemove', handleMouseMove);
        document.removeEventListener('mouseup', handleMouseUp);
      }
    }

    image.addEventListener('mousedown', handleMouseDown);

    image.addEventListener('dragstart', (event: DragEvent) => {
      event.preventDefault();
    });

        // Handle mouse leaving window
    window.addEventListener('mouseout', (event: MouseEvent) => {
      if (event.target === document.body || event.target === document.documentElement) {
        handleMouseUp();
      }
    });
  }
}
