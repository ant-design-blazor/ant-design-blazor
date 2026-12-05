import { expect } from 'chai';
import '../../domInit';
import { splitterHelper } from '../../../../../components/core/JsInterop/modules/components/splitterHelper';

describe('Splitter responsive pane sizing', () => {
  it('keeps percentage pane proportions when the container is resized', async () => {
    const originalResizeObserver = (globalThis as any).ResizeObserver;
    const originalRequestAnimationFrame = (globalThis as any).requestAnimationFrame;
    const originalCancelAnimationFrame = (globalThis as any).cancelAnimationFrame;
    const originalWindowRequestAnimationFrame = (window as any).requestAnimationFrame;
    const originalWindowCancelAnimationFrame = (window as any).cancelAnimationFrame;
    let containerWidth = 264;
    let onResize: (() => void) | undefined;
    let pendingFrame: FrameRequestCallback | undefined;
    let handler: { dispose: () => void } | undefined;

    class TestResizeObserver {
      constructor(callback: () => void) { onResize = callback; }
      observe() { }
      disconnect() { }
    }

    (globalThis as any).ResizeObserver = TestResizeObserver;
    (globalThis as any).requestAnimationFrame = (callback: FrameRequestCallback) => { pendingFrame = callback; return 1; };
    (globalThis as any).cancelAnimationFrame = () => { };
    (window as any).requestAnimationFrame = (callback: FrameRequestCallback) => { callback(0); return 1; };
    (window as any).cancelAnimationFrame = () => { };

    const container = document.createElement('div');
    container.className = 'ant-splitter ant-splitter-horizontal';
    container.getBoundingClientRect = () => ({ width: containerWidth, height: 100 } as DOMRect);
    const pane = () => {
      const element = document.createElement('div');
      element.className = 'ant-splitter-panel';
      element.getBoundingClientRect = () => ({ width: Number.parseFloat(element.style.flexBasis) || 0, height: 100 } as DOMRect);
      return element;
    };
    const first = pane();
    const second = pane();
    container.append(first, second);

    const component = { invokeMethodAsync: async () => undefined };
    try {
      handler = await splitterHelper.attach(component, container, false, [
        { defaultSize: '50%', min: '30%' },
        { defaultSize: '50%', min: '30%' },
      ]);
      expect(first.style.flexBasis).to.equal('132px');
      expect(second.style.flexBasis).to.equal('132px');

      containerWidth = 566.4;
      onResize?.();
      pendingFrame?.(0);
      pendingFrame = undefined;
      expect(Number.parseFloat(first.style.flexBasis)).to.be.closeTo(283.2, 0.01);
      expect(Number.parseFloat(second.style.flexBasis)).to.be.closeTo(283.2, 0.01);

      containerWidth = 400;
      onResize?.();
      pendingFrame?.(0);
      pendingFrame = undefined;
      expect(Number.parseFloat(first.style.flexBasis)).to.be.closeTo(200, 0.01);
      expect(Number.parseFloat(second.style.flexBasis)).to.be.closeTo(200, 0.01);
    } finally {
      handler?.dispose();
      (globalThis as any).ResizeObserver = originalResizeObserver;
      (globalThis as any).requestAnimationFrame = originalRequestAnimationFrame;
      (globalThis as any).cancelAnimationFrame = originalCancelAnimationFrame;
      (window as any).requestAnimationFrame = originalWindowRequestAnimationFrame;
      (window as any).cancelAnimationFrame = originalWindowCancelAnimationFrame;
    }
  });
});
