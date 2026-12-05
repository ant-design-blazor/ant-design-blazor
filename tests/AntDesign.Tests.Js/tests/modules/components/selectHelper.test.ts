import { expect } from 'chai';
import '../../domInit';
import { selectHelper } from '../../../../../components/core/JsInterop/modules/components/selectHelper';

describe('selectHelper.updateVirtualListItemHeight', () => {
  it('updates virtual dimensions and recalculates scrolling with the new row height', () => {
    const originalRequestAnimationFrame = (window as any).requestAnimationFrame;
    const originalCancelAnimationFrame = (window as any).cancelAnimationFrame;
    const originalMutationObserver = (global as any).MutationObserver;
    const originalWheelEvent = (global as any).WheelEvent;
    (window as any).requestAnimationFrame = (callback: FrameRequestCallback) => {
      callback(0);
      return 1;
    };
    (window as any).cancelAnimationFrame = () => {};
    (global as any).MutationObserver = (window as any).MutationObserver;
    (global as any).WheelEvent = (window as any).WheelEvent;

    const holder = document.createElement('div');
    holder.className = 'ant-select-dropdown-list-holder';
    Object.defineProperties(holder, {
      clientHeight: { configurable: true, value: 100 },
      scrollHeight: { configurable: true, value: 3200 },
    });
    const spacer = document.createElement('div');
    const inner = document.createElement('div');
    inner.className = 'ant-select-dropdown-list-holder-inner';
    spacer.appendChild(inner);
    holder.appendChild(spacer);
    document.body.appendChild(holder);

    try {
      selectHelper.attachVirtualList(holder, { invokeMethodAsync: () => Promise.resolve() }, 32, 10, 100);
      selectHelper.updateVirtualListItemHeight(holder, 20, 100, 6);

      expect(spacer.style.height).to.equal('2000px');
      expect(inner.style.transform).to.equal('translateY(120px)');

      const wheel = new window.Event('wheel', { cancelable: true });
      Object.defineProperties(wheel, {
        deltaY: { value: 1 },
        deltaMode: { value: 1 },
        shiftKey: { value: false },
      });
      holder.dispatchEvent(wheel);
      expect(holder.scrollTop).to.equal(20);
    } finally {
      selectHelper.detachVirtualList(holder);
      holder.remove();
      (window as any).requestAnimationFrame = originalRequestAnimationFrame;
      (window as any).cancelAnimationFrame = originalCancelAnimationFrame;
      (global as any).MutationObserver = originalMutationObserver;
      (global as any).WheelEvent = originalWheelEvent;
    }
  });
});
