import { domInfoHelper } from './exports';
import { state } from '../stateProvider';

export class eventHelper {
  static triggerEvent(element: HTMLInputElement, eventType: string, eventName: string) {
    //TODO: replace with event constructors https://developer.mozilla.org/en-US/docs/Web/API/CustomEvent
    //Not used 
    const evt = document.createEvent(eventType);
    evt.initEvent(eventName);
    return element.dispatchEvent(evt);
  }

  static addDomEventListener(element, eventName: string, preventDefault: boolean, invoker: any, stopPropagation: boolean = false, ignoreSelector?: string) {
    const callback = args => {
      // Nested controls can own their click without toggling an unbound
      // trigger. Leave propagation intact for Blazor's delegated handler.
      if (ignoreSelector) {
        for (const target of args.composedPath?.() ?? []) {
          if (target === dom) break;
          if (target instanceof Element && target.matches(ignoreSelector)) return;
        }
      }
      const obj: any = {};
      for (const k in args) {
        if (k !== 'originalTarget') { //firefox occasionally raises Permission Denied when this property is being stringified
          obj[k] = args[k];
        }
      }

      // MouseEvent and PointerEvent coordinates are prototype getters, so a
      // for-in copy omits them. Shared document listeners (such as overlay
      // outside-click handling) need the actual pointer position to determine
      // whether the interaction happened inside the trigger or popup.
      if (typeof args.clientX === 'number' && typeof args.clientY === 'number') {
        obj.clientX = args.clientX;
        obj.clientY = args.clientY;
      }
      obj.__antImmediateOpenTriggerClick = (args.composedPath?.() ?? []).some(target =>
        target instanceof Element && target.hasAttribute('data-ant-immediate-open-click'));
      obj.__antSelectDropdownClick = (args.composedPath?.() ?? []).some(target =>
        target instanceof Element && target.closest('.ant-select-dropdown') !== null);
      const cache = new Set();
      const json = JSON.stringify(obj, (k, v) => {
        if (typeof v === 'object' && v !== null) {
          if (cache.has(v)) {
            return;
          }
          cache.add(v);
        }
        if (v instanceof Node) return 'Node';
        if (v instanceof Window) return 'Window';
        return v;
      }, ' ');

      setTimeout(function () { invoker.invokeMethodAsync('Invoke', json) }, 0);
      if (preventDefault === true) {
        args.preventDefault();
      }
      if (stopPropagation) {
        args.stopPropagation();
      }
    };

    const dom = domInfoHelper.get(element);
    const key = `${eventName}-${invoker._id}`;

    if (eventName === 'resize') {
      dom[`e_${key}`] = this.debounce(() => callback({ innerWidth: window.innerWidth, innerHeight: window.innerHeight }), 200, false);
    } else {
      dom[`e_${key}`] = callback;
    }

    dom[`i_${key}`] = invoker;
    if (dom && dom.addEventListener) {
      (dom as HTMLElement).addEventListener(eventName, dom[`e_${key}`]);
    }
  }

  static addDomEventListenerToFirstChild(element, eventName, preventDefault, invoker) {
    const dom = domInfoHelper.get(element);

    if (dom && dom.firstElementChild) {
      this.addDomEventListener(dom.firstElementChild, eventName, preventDefault, invoker);
    }
  }

  static removeDomEventListener(element, eventName: string, invoker) {
    const dom = domInfoHelper.get(element);
    const key = `${eventName}-${invoker._id}`;

    if (dom) {
      dom.removeEventListener(eventName, dom[`e_${key}`]);
      //dom[`i_${key}`].dispose();
    }
  }

  static addPreventKeys(inputElement, keys: string[], onlyWhenOverlayVisible = false) {
    if (inputElement) {
      const dom = domInfoHelper.get(inputElement);
      keys = keys.map(function (x) { return x.toUpperCase(); })
      const element = dom as HTMLElement & { __antPreventKeysListener?: (event: KeyboardEvent) => void };
      if (element.__antPreventKeysListener) element.removeEventListener("keydown", element.__antPreventKeysListener, false);
      const listener = (e: KeyboardEvent) => {
        if (!onlyWhenOverlayVisible || element.getAttribute("data-ant-overlay-visible") === "true") this.preventKeys(e, keys);
      };
      element.__antPreventKeysListener = listener;
      state.eventCallbackRegistry[inputElement.id + "keydown"] = listener;
      element.addEventListener("keydown", listener, false);
    }
  }

  static preventKeyOnCondition(e: KeyboardEvent, key: string, check: () => boolean) {
    if (e.key.toUpperCase() === key.toUpperCase() && check()) {
      e.preventDefault();
      return false;
    }
  }

  static removePreventKeys(inputElement) {
    if (inputElement) {
      const dom = domInfoHelper.get(inputElement);
      if (dom) {
        const element = dom as HTMLElement & { __antPreventKeysListener?: (event: KeyboardEvent) => void };
        const listener = element.__antPreventKeysListener ?? state.eventCallbackRegistry[inputElement.id + "keydown"];
        element.removeEventListener("keydown", listener, false);
        delete element.__antPreventKeysListener;
        state.eventCallbackRegistry[inputElement.id + "keydown"] = null;
      }
    }
  }

  private static debounce(func, wait, immediate) {
    let timeout;
    return (...args) => {
      // eslint-disable-next-line @typescript-eslint/no-this-alias
      const context = this;
      const later = () => {
        timeout = null;
        if (!immediate) func.apply(this, args);
      };
      const callNow = immediate && !timeout;
      clearTimeout(timeout);
      timeout = setTimeout(later, wait);
      if (callNow) func.apply(context, args);
    };
  }

  private static preventKeys(e: KeyboardEvent, keys: string[]) {
    if (keys.indexOf(e.key.toUpperCase()) !== -1) {
      e.preventDefault();
      return false;
    }
  }
}
