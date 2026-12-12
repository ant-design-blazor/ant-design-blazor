#!/usr/bin/env node
// Compare the live gallery with the icon package and categories in the pinned React checkout.
import { strict as assert } from 'node:assert';
import { readFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { resolve } from 'node:path';
import { parseAntDesignIconCategories } from './icon-categories.mjs';

const [origin, endpoint, lang = 'en-US'] = process.argv.slice(2);
const source = process.env.ANTD_PATH;
if (!source || !origin || !endpoint) throw new Error('Set ANTD_PATH and pass docs origin, Chrome debugging URL and optional locale');

const require = createRequire(resolve(source, 'package.json'));
const icons = require('@ant-design/icons/lib/icons');
const { createElement } = require('react');
const { renderToStaticMarkup } = require('react-dom/server');
const folder = resolve(source, '.dumi/theme/builtins/IconSearch');
const categories = parseAntDesignIconCategories(readFileSync(resolve(folder, 'fields.ts'), 'utf8'), 'fields.ts', Object.keys(icons));
const template = readFileSync(resolve(folder, 'IconSearch.tsx'), 'utf8');
const newIcons = template.match(/const NEW_ICON_NAMES[^=]*= \[([\s\S]*?)\];/)?.[1].match(/\w+Filled/g);
assert.ok(newIcons?.length, 'Check the React logo group order');
const themes = ['Outlined', 'Filled', 'TwoTone'];
const expected = categories.split('\n').filter(row => row && !row.startsWith('#')).flatMap(row => {
  const base = row.split('\t')[1];
  if (['CopyrightCircle', 'DollarCircle'].includes(base)) return [];
  return themes.map(theme => base + theme).filter(key => icons[key]);
});
const first = expected.findIndex(name => newIcons.includes(name));
assert.ok(first >= 0);
const names = expected.filter(name => !newIcons.includes(name));
names.splice(first, 0, ...newIcons);
const markup = names.map(name => renderToStaticMarkup(createElement(icons[name],
  name.endsWith('TwoTone') ? { twoToneColor: '#1677ff' } : {})));

const browser = await require('puppeteer').connect({ browserURL: endpoint, defaultViewport: null });
const page = await browser.newPage();
const errors = [];
page.on('pageerror', error => errors.push(error.message));
try {
  await page.goto(new URL('/' + lang + '/components/icon#list-of-icons', origin).href, { waitUntil: 'domcontentloaded' });
  await page.waitForFunction(() => document.querySelector('.ant-input-search input')
    ?.getAttributeNames().some(attr => attr.startsWith('_bl_')), { timeout: 60000 });
  const result = await page.evaluate(async (reference, names, themes) => {
    const list = () => [...document.querySelectorAll('.adb-docs-icon-gallery-icon-name')];
    const normalize = el => [el.tagName, ...el.getAttributeNames().filter(key => !key.startsWith('_bl_'))
      .sort().map(key => [key, el.getAttribute(key)]), ...[...el.children].map(normalize)];
    const template = document.createElement('template');
    const check = () => {
      const items = list();
      if (items.length !== names.length) throw new Error('Unexpected gallery size ' + items.length);
      return items.flatMap((item, i) => {
        template.innerHTML = reference[i];
        const actual = item.parentElement.querySelector('.anticon');
        const matches = actual && JSON.stringify(normalize(actual)) === JSON.stringify(normalize(template.content.firstElementChild));
        return matches && item.textContent.trim() === names[i] ? [] : [names[i]];
      });
    };
    const timings = {};
    const step = async (key, click, expected) => {
      const start = performance.now();
      click();
      do {
        await new Promise(resolve => requestAnimationFrame(resolve));
        const items = list();
        if (items.length === expected.length && items.every((n, i) => n.textContent.trim() === expected[i])) {
          timings[key] = Math.round(performance.now() - start);
          return;
        }
      } while (performance.now() - start < 10000);
      throw new Error('Check filter and order for ' + key);
    };
    const before = check();
    const tabs = document.querySelectorAll('.ant-segmented-item');
    for (const index of [2, 3, 1, 0]) {
      const theme = themes[index - 1];
      await step(theme ?? 'All', () => tabs[index].click(), theme ? names.filter(n => n.endsWith(theme)) : names);
    }
    const input = document.querySelector('.ant-input-search input');
    const query = '<CheckCircleTwoTone />';
    await step('search', () => {
      input.value = query;
      input.dispatchEvent(new Event('input', { bubbles: true }));
    }, names.filter(n => n.startsWith('CheckCircle')));
    if (input.value !== query) throw new Error('The gallery changed the input text');
    await step('clear', () => document.querySelector('.ant-input-search .ant-input-clear-icon .anticon').click(), names);
    return { count: names.length, before, after: check(), timings };
  }, markup, names, themes);
  console.log(JSON.stringify({ lang, ...result, errors }));
  assert.deepEqual(errors, []);
  assert.deepEqual(result.before, []);
  assert.deepEqual(result.after, []);
} finally {
  await page.close();
  browser.disconnect();
}
