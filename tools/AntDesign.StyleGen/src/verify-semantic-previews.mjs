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

async function inspectSelect() {
  const root = document.querySelector('[data-semantic-component="select"]');
  const content = root.querySelector('.adb-semantic-preview-content');
  const waitFor = async (predicate, message) => {
    for (let i = 0; i < 60; ++i) {
      if (predicate()) return;
      await new Promise(resolve => setTimeout(resolve, 50));
    }
    throw new Error(message);
  };
  const checked = [];
  const tabs = content.querySelectorAll('.ant-segmented-item');
  for (const mode of ['single', 'multiple']) {
    if (mode === 'multiple') tabs[1].click();
    await waitFor(() => content.querySelector('.ant-select-' + mode), 'Select mode ' + mode);
    const items = [...root.querySelectorAll('li[data-semantic-node]')];
    if (items.length !== (mode === 'single' ? 10 : 13)) throw new Error('Missing ' + mode + ' slots');
    const value = () => content.querySelector('.ant-select-content').innerText.trim();
    await waitFor(() => value().includes('aojunhao123'), 'Missing initial selection');
    // Change the actual selection so resetting to the default cannot pass this check.
    const options = () => [...content.querySelectorAll('.ant-select-item-option')];
    await waitFor(() => options().some(el => el.innerText.trim() === 'thinkasany'), 'Missing popup');
    options().find(el => el.innerText.trim() === 'thinkasany').click();
    await waitFor(() => value().includes('thinkasany'), 'Selection did not change for ' + mode);
    const selected = () => options().filter(el => el.classList.contains('ant-select-item-option-selected'))
      .map(el => el.innerText.trim()).join(',');
    await waitFor(() => selected().includes('thinkasany'), 'Options did not reflect selection');
    const previous = selected();
    if (mode === 'multiple') {
      await waitFor(() => content.querySelectorAll('.ant-select-content-item:not([aria-hidden]) .ant-select-selection-item-remove').length === 1,
        'Expected a visible removable tag alongside the overflow indicator');
    }
    for (const item of items) {
      const name = item.dataset.semanticNode;
      const pin = item.querySelector('button[aria-pressed]');
      const target = () => [...content.querySelectorAll(item.dataset.selector)].find(el =>
        el.checkVisibility({ opacityProperty: true, visibilityProperty: true }) && el.getBoundingClientRect().width > 0);
      const painted = el => el && getComputedStyle(el).outlineWidth === '2px';
      pin.click();
      await waitFor(() => pin.getAttribute('aria-pressed') === 'true' && painted(target()), mode + ' highlight ' + name);
      if (!target().classList.contains('semantic-mark-' + name.replaceAll('.', '-'))) {
        throw new Error('Missing ClassNames mapping on ' + name);
      }
      if (name.startsWith('popup.') && [...document.querySelectorAll(item.dataset.selector)]
        .some(el => !root.contains(el) && painted(el))) throw new Error('Highlight outside preview ' + name);
      if (name === 'placeholder' && !value().includes('Please select')) throw new Error('Missing placeholder');
      pin.click();
      await waitFor(() => pin.getAttribute('aria-pressed') === 'false' && selected() === previous && value().includes('thinkasany') && !painted(target()),
        mode + ' failed to restore after ' + name);
      checked.push(mode + '.' + name);
    }
  }
  return checked;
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
    let checkedSlots;
    try {
      const url = new URL('/' + lang + '/components/' + name.replaceAll('-', '') + '#semantic-dom', origin);
      const response = await page.goto(url.href, { waitUntil: 'domcontentloaded', timeout: 60000 });
      if (!response.ok()) throw new Error('HTTP ' + response.status());
      // ElementReference attributes appear only once WebAssembly takes over.
      await page.waitForFunction(() => document.querySelector('[data-semantic-node] button[aria-pressed]')
        ?.getAttributeNames().some(attr => attr.startsWith('_bl_')), { timeout: 60000 });
      await new Promise(resolve => setTimeout(resolve, 650));
      data = await page.evaluate(inspectPreview);
      if (name === 'select') checkedSlots = await page.evaluate(inspectSelect);
      if (!data.some(item => item.key === name)) errors.push('Wrong component');
    } catch (error) {
      errors.push(error.message);
    } finally {
      await page.close();
    }
    console.log(JSON.stringify({ name, lang, data, checkedSlots, errors }));
    if (errors.length || data.some(d => !d.pinned || !d.changed || !d.released)) process.exitCode = 1;
  }
} finally {
  browser.disconnect();
}
