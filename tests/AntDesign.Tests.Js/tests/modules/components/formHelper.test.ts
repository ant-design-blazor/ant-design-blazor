import { expect } from 'chai';
import { JSDOM } from 'jsdom';
import { formHelper } from '../../../../../components/core/JsInterop/modules/components/formHelper';

const testDom = new JSDOM('<!doctype html><html><body></body></html>');
(global as any).window = testDom.window;
(global as any).document = testDom.window.document;
(global as any).HTMLElement = testDom.window.HTMLElement;
(global as any).getComputedStyle = testDom.window.getComputedStyle;

describe('formHelper.animateHelp', () => {
  let originalAnimate: typeof HTMLElement.prototype.animate;
  let originalMatchMedia: typeof window.matchMedia;
  let keyframes: Keyframe[][];
  let elementPrototype: typeof HTMLElement.prototype;

  beforeEach(() => {
    elementPrototype = (global as any).HTMLElement.prototype;
    originalAnimate = elementPrototype.animate;
    originalMatchMedia = (global as any).window.matchMedia;
    keyframes = [];
    Object.defineProperty((global as any).window, 'matchMedia', {
      configurable: true,
      value: () => ({ matches: false }),
    });
    elementPrototype.animate = function (frames: Keyframe[] | PropertyIndexedKeyframes) {
      keyframes.push(frames as Keyframe[]);
      return {
        finished: Promise.resolve(),
        cancel: () => undefined,
      } as unknown as Animation;
    };
  });

  afterEach(() => {
    elementPrototype.animate = originalAnimate;
    Object.defineProperty((global as any).window, 'matchMedia', { configurable: true, value: originalMatchMedia });
  });

  it('fades the help holder while independently collapsing and moving its message', async () => {
    const root = document.createElement('div');
    const item = document.createElement('div');
    item.className = 'ant-form-show-help-item';
    root.append(item);
    document.body.append(root);
    item.getBoundingClientRect = () => ({ height: 24 } as DOMRect);

    await formHelper.animateHelp(root, true);

    expect(keyframes).to.have.length(2);
    expect(keyframes[0][0]).to.have.property('opacity', 0);
    expect(keyframes[0][0]).not.to.have.property('height');
    expect(keyframes[1][0]).to.include({ height: '0px', opacity: 0, transform: 'translateY(-5px)' });
    expect(keyframes[1][1]).to.include({ height: '24px', opacity: 1, transform: 'translateY(0)' });
    expect(root.style.height).to.equal('');
    expect(item.style.height).to.equal('');
    root.remove();
  });

  it('does not resize or fade the holder when only the message text changes', async () => {
    const root = document.createElement('div');
    const item = document.createElement('div');
    item.className = 'ant-form-show-help-item';
    root.append(item);
    document.body.append(root);
    item.getBoundingClientRect = () => ({ height: 20 } as DOMRect);

    await formHelper.animateHelp(root, false, true);

    expect(keyframes).to.have.length(1);
    expect(keyframes[0][0]).to.include({ height: '0px', opacity: 0 });
    expect(root.style.height).to.equal('');
    root.remove();
  });
});
