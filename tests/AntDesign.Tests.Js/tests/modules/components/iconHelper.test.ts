import { expect } from 'chai';
import '../../domInit';
import { iconHelper } from '../../../../../components/core/JsInterop/modules/components/iconHelper';

describe('iconHelper.createIconFromfontCN', () => {
  const resetResources = () => {
    (iconHelper as any).resources = new Map<string, Promise<void>>();
    document.querySelectorAll('script[data-namespace]').forEach(script => script.remove());
  };

  const waitForNextResource = () => new Promise(resolve => setTimeout(resolve, 0));

  beforeEach(resetResources);
  afterEach(resetResources);

  it('loads an ordered URL array in reverse, sequentially, without mutating it', async () => {
    const urls = ['https://icons.test/first.js', 'https://icons.test/second.js'];
    iconHelper.createIconFromfontCN(urls);
    await waitForNextResource();

    const firstScript = document.querySelector<HTMLScriptElement>('script[data-namespace]');
    expect(firstScript?.getAttribute('data-namespace')).to.equal(urls[1]);
    expect(urls).to.deep.equal(['https://icons.test/first.js', 'https://icons.test/second.js']);

    firstScript?.dispatchEvent(new window.Event('load'));
    await waitForNextResource();
    const scripts = [...document.querySelectorAll<HTMLScriptElement>('script[data-namespace]')];
    expect(scripts.map(script => script.getAttribute('data-namespace')))
      .to.deep.equal([urls[1], urls[0]]);
  });

  it('loads separate iconfont instances concurrently', async () => {
    iconHelper.createIconFromfontCN('https://icons.test/first-demo.js');
    iconHelper.createIconFromfontCN('https://icons.test/second-demo.js');
    await waitForNextResource();

    expect([...document.querySelectorAll<HTMLScriptElement>('script[data-namespace]')]
      .map(script => script.getAttribute('data-namespace')))
      .to.deep.equal(['https://icons.test/first-demo.js', 'https://icons.test/second-demo.js']);
  });
});
