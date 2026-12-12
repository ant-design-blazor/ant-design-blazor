#!/usr/bin/env node
// Compare React's resolved global values with the live Blazor preview scope.
// Reading an Input or Button would also capture that component's local overrides.
import { createRequire } from 'node:module';
import { resolve, join } from 'node:path';
import { pathToFileURL } from 'node:url';
import { loadReactPreview } from './react-preview-runtime.mjs';

function variable(name) {
  return '--ant-' + name.replace(/([a-z0-9])([A-Z])/g, '$1-$2')
    .replace(/([A-Z])([A-Z][a-z])/g, '$1-$2').toLowerCase();
}

function normalize(value) {
  return String(value).trim().replace(/\s+/g, ' ').replace(/\s*,\s*/g, ',')
    .replace(/#[a-f0-9]{3,8}\b/gi, hex => hex.length === 4
      ? '#' + [...hex.slice(1)].map(c => c.repeat(2)).join('').toLowerCase()
      : hex.toLowerCase())
    .replace(/(^|[,( ])0\./g, '$1.');
}

export function compareTokens(expected, actual, unitless) {
  const differences = [];
  for (const [name, value] of Object.entries(expected)) {
    const css = actual[variable(name)];
    const length = typeof value === 'number' && !unitless[name];
    const matches = length ? css === value + 'px' || (value === 0 && css === '0')
      : normalize(css) === normalize(value);
    if (css == null || !matches) differences.push({ name, expected: value, actual: css ?? null });
  }
  return differences;
}

async function checkPreview(root, homepage, endpoint) {
  const require = createRequire(join(root, 'package.json'));
  const { themes, algorithms, antd } = loadReactPreview(root);
  const unregister = require('tsx/cjs/api').register();
  let unitless;
  try {
    ({ unitless } = require('./components/theme/useToken.ts'));
  } finally {
    unregister();
  }
  const browser = await require('puppeteer').connect({ browserURL: endpoint, defaultViewport: null });
  const results = [];
  try {
    const page = await browser.newPage();
    await page.goto(homepage, { waitUntil: 'domcontentloaded' });
    await page.waitForSelector('.home-theme-components .ant-input');
    await page.evaluate(() => document.querySelector('.home-theme-controls').scrollIntoView({block:'center'}));
    // Prerendered HTML appears before the WebAssembly event handlers are ready.
    const keys = await page.$$eval('.home-theme-preview [data-theme-key]', nodes => nodes.map(n => n.dataset.themeKey));
    if (JSON.stringify(keys) !== JSON.stringify(themes.map(t => t.key))) throw new Error('Theme list or order mismatch');
    const initial = await page.$eval('.home-theme-preview [aria-selected=true][data-theme-key]', n => n.dataset.themeKey);
    for (const {key, algorithm, token} of [...themes.filter(t => t.key !== initial), ...themes.filter(t => t.key === initial)]) {
      const expected = antd.theme.getDesignToken({algorithm: [algorithm].flat().map(n => algorithms[n]), token});
      await page.waitForFunction(k => {
        const button = document.querySelector('.home-theme-preview [data-theme-key="' + k + '"]');
        if (button?.getAttribute('aria-selected') !== 'true') button?.click();
        return document.querySelector('.home-theme-preview .ant-theme[data-theme="' + k + '"] .home-theme-components .ant-input');
      }, {polling: 500, timeout: 20000}, key);
      const actual = await page.$eval('.home-theme-components .ant-input', input => {
        const style = getComputedStyle(input.closest('.ant-theme'));
        return Object.fromEntries([...style].filter(k => k.startsWith('--ant-')).map(k => [k,style.getPropertyValue(k).trim()]));
      });
      results.push({key, checked: Object.keys(expected).length, differences: compareTokens(expected, actual, unitless)});
    }
  } finally {
    browser.disconnect(); // Leave the page open for manual inspection.
  }
  return results;
}

if (process.argv[1] && import.meta.url === pathToFileURL(resolve(process.argv[1])).href) {
  const [homepage, endpoint] = process.argv.slice(2);
  if (!process.env.ANTD_PATH || !homepage || !endpoint) throw new Error('Set ANTD_PATH and pass the docs homepage and Chrome debugging URL');
  const results = await checkPreview(resolve(process.env.ANTD_PATH), homepage, endpoint);
  console.log(JSON.stringify(results, null, 2));
  if (results.some(r => r.differences.length)) process.exitCode = 1;
}
