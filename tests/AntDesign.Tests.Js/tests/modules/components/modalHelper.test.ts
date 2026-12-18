import { expect } from 'chai';
import '../../domInit';
import { modalHelper } from '../../../../../components/core/JsInterop/modules/components/modalHelper';

describe('modalHelper.getRecentClickPosition', () => {
  it('returns the page coordinates of a recent document click', () => {
    const click = new window.MouseEvent('click', { bubbles: true });
    Object.defineProperties(click, {
      pageX: { value: 120 },
      pageY: { value: 240 },
    });

    document.documentElement.dispatchEvent(click);

    expect(modalHelper.getRecentClickPosition()).to.deep.equal({ x: 120, y: 240 });
  });

  it('ignores stale click positions after the open interaction window', () => {
    const realNow = Date.now;
    let now = 1000;
    Date.now = () => now;
    try {
      const click = new window.MouseEvent('click', { bubbles: true });
      Object.defineProperties(click, {
        pageX: { value: 30 },
        pageY: { value: 50 },
      });
      document.documentElement.dispatchEvent(click);

      now += 1001;
      expect(modalHelper.getRecentClickPosition()).to.equal(null);
    } finally {
      Date.now = realNow;
    }
  });
});
