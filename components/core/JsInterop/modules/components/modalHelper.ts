import { domInfoHelper } from '../dom/exports'
import { manipulationHelper } from '../dom/manipulationHelper'

let lastClickPosition: { x: number; y: number; time: number } | undefined;
const clickPositionLifetimeMs = 1000;

// Match React Modal's click-origin zoom: remember the most recent document
// click briefly so a modal opened by that click can animate from the target.
if (typeof document !== 'undefined') {
  document.documentElement.addEventListener('click', (event: MouseEvent) => {
    lastClickPosition = { x: event.pageX, y: event.pageY, time: Date.now() };
  }, true);
}

export class modalHelper {
  static getRecentClickPosition() {
    // Interactive Server round-trips can exceed React's 100ms client-only
    // window, so keep the coordinate long enough for the open render to read.
    if (!lastClickPosition || Date.now() - lastClickPosition.time > clickPositionLifetimeMs) {
      return null;
    }
    return { x: lastClickPosition.x, y: lastClickPosition.y };
  }

  static focusDialog(selector: string, count: number = 0) {
    const ele = <HTMLElement>document.querySelector(selector);
    if (ele) {
      if (ele.hasAttribute("disabled")) {
        const htmlElement = <HTMLElement>document.activeElement;
        htmlElement?.blur();
      } else {
        setTimeout(() => {
          ele.focus();
          const curId = "#" + domInfoHelper.getActiveElement();
          if (curId !== selector) {
            if (count < 10) {
              this.focusDialog(selector, count + 1);
            }
          }
        }, 10);
      }
    }
  }

  static destroyAllDialog() {
    document.querySelectorAll(".ant-modal-root").forEach((e) => {
      const container = e.parentNode;
      if (container instanceof HTMLElement) {
        container.remove();
      }
    });
    manipulationHelper.enableBodyScroll(true);
  }
}
