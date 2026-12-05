import { expect } from 'chai';
import '../../domInit';
import { carouselDragHelper } from '../../../../../components/core/JsInterop/modules/dom/carouselDragHelper';

function pointer(type: string, x: number, y: number, target?: EventTarget, pointerType = 'mouse') {
  const event = new window.MouseEvent(type, { bubbles: true, cancelable: true, button: 0, clientX: x, clientY: y });
  Object.defineProperties(event, {
    pointerId: { value: 1 },
    pointerType: { value: pointerType },
    isPrimary: { value: true },
  });
  (target || window).dispatchEvent(event);
  return event;
}

describe('Carousel mouse dragging', () => {
  it('sets the list height from the active slide when adaptive height is enabled', () => {
    const list = document.createElement('div');
    const activeSlide = document.createElement('div');
    activeSlide.className = 'slick-slide slick-active';
    activeSlide.getBoundingClientRect = () => ({ width: 400, height: 180 } as DOMRect);
    list.append(activeSlide);

    carouselDragHelper.updateAdaptiveHeight(list);

    expect(list.style.height).to.equal('180px');
  });

  it('previews the pointer offset and advances after React Slick threshold', async () => {
    const list = document.createElement('div');
    list.className = 'slick-list draggable';
    Object.defineProperty(list, 'clientWidth', { value: 500 });
    const track = document.createElement('div');
    track.className = 'slick-track';
    track.style.transform = 'translate3d(-100px, 0px, 0px)';
    track.style.transition = 'transform 500ms linear';
    list.append(track);
    document.body.append(list);
    const directions: string[] = [];
    const helper = { invokeMethodAsync: async (_method: string, direction: string) => directions.push(direction) };

    carouselDragHelper.initialize({ element: list, dotNetHelper: helper, draggable: true });
    pointer('pointerdown', 300, 30, list);
    pointer('pointermove', 420, 30);
    expect(track.style.transform).to.equal('translate3d(20px, 0px, 0px)');
    pointer('pointerup', 420, 30);
    await Promise.resolve();
    expect(directions).to.deep.equal(['right']);
    expect(list.classList.contains('dragging')).to.equal(false);
    carouselDragHelper.dispose(list);
    list.remove();
  });

  it('restores the original track position when the drag is below threshold', () => {
    const list = document.createElement('div');
    Object.defineProperty(list, 'clientWidth', { value: 500 });
    const track = document.createElement('div');
    track.className = 'slick-track';
    track.style.transform = 'translate3d(-100px, 0px, 0px)';
    track.style.transition = 'transform 500ms linear';
    list.append(track);
    document.body.append(list);

    carouselDragHelper.initialize({ element: list, dotNetHelper: { invokeMethodAsync: async () => undefined } });
    pointer('pointerdown', 300, 30, list);
    pointer('pointermove', 340, 30);
    pointer('pointerup', 340, 30);
    expect(track.style.transform).to.equal('translate3d(-100px, 0px, 0px)');
    expect(track.style.transition).to.equal('transform 500ms linear');
    carouselDragHelper.dispose(list);
    list.remove();
  });

  it('applies React Slick edge friction at a finite boundary', () => {
    const list = document.createElement('div');
    Object.defineProperty(list, 'clientWidth', { value: 500 });
    const track = document.createElement('div');
    track.className = 'slick-track';
    track.style.transform = 'translate3d(-100px, 0px, 0px)';
    const firstSlide = document.createElement('div');
    firstSlide.className = 'slick-slide slick-active';
    firstSlide.dataset.index = '0';
    const secondSlide = document.createElement('div');
    secondSlide.className = 'slick-slide';
    secondSlide.dataset.index = '1';
    track.append(firstSlide, secondSlide);
    list.append(track);
    document.body.append(list);

    carouselDragHelper.initialize({ element: list, dotNetHelper: { invokeMethodAsync: async () => undefined }, infinite: false, draggable: true });
    pointer('pointerdown', 300, 30, list);
    pointer('pointermove', 420, 30);
    expect(track.style.transform).to.equal('translate3d(-58px, 0px, 0px)');
    pointer('pointerup', 420, 30);
    carouselDragHelper.dispose(list);
    list.remove();
  });

  it('allows touch swiping by default and ignores it when Swipe is disabled', async () => {
    const createList = () => {
      const list = document.createElement('div');
      Object.defineProperty(list, 'clientWidth', { value: 500 });
      const track = document.createElement('div');
      track.className = 'slick-track';
      track.style.transform = 'translate3d(-100px, 0px, 0px)';
      list.append(track);
      document.body.append(list);
      return { list, track };
    };
    const directions: string[] = [];
    const dotNet = { invokeMethodAsync: async (_method: string, direction: string) => directions.push(direction) };
    const enabled = createList();
    carouselDragHelper.initialize({ element: enabled.list, dotNetHelper: dotNet });
    pointer('pointerdown', 300, 30, enabled.list, 'touch');
    pointer('pointermove', 100, 30, undefined, 'touch');
    pointer('pointerup', 100, 30, undefined, 'touch');
    await Promise.resolve();
    expect(directions).to.deep.equal(['left']);
    carouselDragHelper.dispose(enabled.list);
    enabled.list.remove();

    const disabled = createList();
    carouselDragHelper.initialize({ element: disabled.list, dotNetHelper: dotNet, swipe: false });
    pointer('pointerdown', 300, 30, disabled.list, 'touch');
    pointer('pointermove', 100, 30, undefined, 'touch');
    pointer('pointerup', 100, 30, undefined, 'touch');
    expect(directions).to.deep.equal(['left']);
    expect(disabled.track.style.transform).to.equal('translate3d(-100px, 0px, 0px)');
    carouselDragHelper.dispose(disabled.list);
    disabled.list.remove();
  });

  it('restores the preview on pointer cancellation without changing slides', () => {
    const list = document.createElement('div');
    Object.defineProperty(list, 'clientWidth', { value: 500 });
    const track = document.createElement('div');
    track.className = 'slick-track';
    track.style.transform = 'translate3d(-100px, 0px, 0px)';
    list.append(track);
    document.body.append(list);
    const directions: string[] = [];
    carouselDragHelper.initialize({ element: list, dotNetHelper: { invokeMethodAsync: async (_method, direction) => directions.push(direction) } });
    pointer('pointerdown', 300, 30, list);
    pointer('pointermove', 100, 30);
    pointer('pointercancel', 100, 30);
    expect(track.style.transform).to.equal('translate3d(-100px, 0px, 0px)');
    expect(directions).to.deep.equal([]);
    carouselDragHelper.dispose(list);
    list.remove();
  });
});
