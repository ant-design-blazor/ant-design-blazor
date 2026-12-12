#!/usr/bin/env node
// One interactive pin per preview. Unmatched selectors are follow-up work,
// including conditional slots and popups outside the sample's subtree.
import { readFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { resolve } from 'node:path';

const [origin, endpoint, lang = 'en-US', ...requested] = process.argv.slice(2);
if (!process.env.ANTD_PATH || !origin || !endpoint) {
  throw new Error('Set ANTD_PATH and pass docs origin, Chrome debugging URL, optional locale and component keys');
}
const require = createRequire(resolve(process.env.ANTD_PATH, 'package.json'));
const { components } = JSON.parse(readFileSync(new URL('../../../docs/antd-v6/semantic-dom-catalog.json', import.meta.url)));
const keys = components.filter(c => c.nodes.length && c.name !== 'card-meta').map(c => c.name);
for (const name of requested) if (!keys.includes(name)) throw new Error('Unknown component ' + name);

async function inspectPreview() {
  const results = [];
  const visible = element => element.getBoundingClientRect().width > 0 && element.getBoundingClientRect().height > 0;
  const wait = ms => new Promise(resolve => setTimeout(resolve, ms));
  for (const root of document.querySelectorAll('[data-semantic-component]')) {
    const key = root.dataset.semanticComponent;
    const nodes = [...root.querySelectorAll('li[data-semantic-node]')];
    const content = root.querySelector('.adb-semantic-preview-content');
    if (['modal', 'drawer', 'tour'].includes(key)) {
      content.querySelector('button').click();
      await wait(600);
    }
    const scope = ['modal', 'drawer', 'tour'].includes(key) ? document : content;
    const lookup = node => [...scope.querySelectorAll(node.dataset.selector)].find(visible);
    const matched = nodes.filter(lookup);
    const item = matched.find(node => node.dataset.semanticNode === 'root') ?? matched[0];
    if (!item) throw new Error(key + ' has no visible target');
    const target = lookup(item);
    const pin = item.querySelector('button[aria-pressed]');
    const sample = item.dataset.semanticNode;
    const paint = () => [getComputedStyle(target).outline, getComputedStyle(target).boxShadow].join(' ');
    const before = paint();
    pin.click();
    const active = () => root.dataset.activeSemantic === key + '-' + sample && pin.getAttribute('aria-pressed') === 'true';
    for (let i = 0; i < 40 && !active(); ++i) await wait(50);
    await wait(150);
    const changed = before !== paint();
    const pinned = active();
    pin.click();
    for (let i = 0; i < 40 && active(); ++i) await wait(50);
    results.push({ key, sample, pinned, changed, released: pin.getAttribute('aria-pressed') === 'false',
      n: nodes.length, matched: matched.length, miss: nodes.filter(n => !matched.includes(n)).map(n => n.dataset.semanticNode) });
  }
  if (!results.length) throw new Error('Missing preview');
  return results;
}

const browser = await require('puppeteer').connect({ browserURL: endpoint, defaultViewport: null });
try {
  for (const name of requested.length ? requested : keys) {
    const page = await browser.newPage();
    const errors = [];
    page.on('pageerror', error => errors.push(error.message));
    page.on('console', msg => {
      if (msg.type() === 'error' && /exception|critical|crit:/i.test(msg.text())) errors.push(msg.text().slice(0, 500));
    });
    let data = [];
    try {
      const url = new URL('/' + lang + '/components/' + name.replaceAll('-', '') + '#semantic-dom', origin);
      const response = await page.goto(url.href, { waitUntil: 'domcontentloaded', timeout: 60000 });
      if (!response.ok()) throw new Error('HTTP ' + response.status());
      // ElementReference attributes appear only once WebAssembly takes over.
      await page.waitForFunction(() => document.querySelector('[data-semantic-node] button[aria-pressed]')
        ?.getAttributeNames().some(attr => attr.startsWith('_bl_')), { timeout: 60000 });
      await new Promise(resolve => setTimeout(resolve, 650));
      data = await page.evaluate(inspectPreview);
      if (!data.some(item => item.key === name)) errors.push('Wrong component');
    } catch (error) {
      errors.push(error.message);
    } finally {
      await page.close();
    }
    console.log(JSON.stringify({ name, lang, data, errors }));
    if (errors.length || data.some(d => !d.pinned || !d.changed || !d.released)) process.exitCode = 1;
  }
} finally {
  browser.disconnect();
}
