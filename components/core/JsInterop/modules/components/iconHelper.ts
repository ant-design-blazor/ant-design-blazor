export class iconHelper {
  private static resources = new Map<string, Promise<void>>();

  static async createIconFromfontCN(scriptUrl: string | string[]): Promise<void> {
    // React reverses the caller's array before appending scripts. Copy it first
    // so Blazor callers keep their configured resource order unchanged.
    const urls = (Array.isArray(scriptUrl) ? scriptUrl.slice() : [scriptUrl])
      .filter(url => typeof url === 'string' && url.length > 0).reverse();
    if (!urls.length) return;

    // Each iconfont instance loads its own resource sequence. Different demos
    // may load in parallel, as React does; each script inserts its SVG sprite.
    for (const url of urls) {
      await this.loadResource(url);
    }
  }

  private static loadResource(url: string): Promise<void> {
    const cached = this.resources.get(url);
    if (cached) return cached;
    if (Array.from(document.querySelectorAll('script[data-namespace]'))
      .some(script => script.getAttribute('data-namespace') === url)) return Promise.resolve();

    const loaded = new Promise<void>(resolve => {
      const script = document.createElement('script');
      script.setAttribute('src', url);
      script.setAttribute('data-namespace', url);
      // React continues to the next URL on both successful and failed loads.
      script.addEventListener('load', () => resolve(), { once: true });
      script.addEventListener('error', () => resolve(), { once: true });
      document.body.appendChild(script);
    });
    this.resources.set(url, loaded);
    return loaded;
  }
}
