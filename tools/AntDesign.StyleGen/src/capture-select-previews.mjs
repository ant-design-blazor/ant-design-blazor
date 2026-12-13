#!/usr/bin/env node
// Compare the open controls from antd's real _semantic demos, independently
// of dumi's page shell. The interactive state sweep lives in verify-semantic-previews.
import { createRequire } from 'node:module';
import { mkdirSync, readFileSync, writeFileSync } from 'node:fs';
import { resolve } from 'node:path';

const [origin, output] = process.argv.slice(2);
const source = process.env.ANTD_PATH;
if (!source || !origin || !output) throw new Error('Set ANTD_PATH and pass docs origin and output directory');
const require = createRequire(resolve(source, 'package.json'));
const esbuild = createRequire(require.resolve('tsx'))('esbuild');
const { PNG } = require('pngjs');
// Reproduce .dumi/theme/plugins/build-assets.ts. A bare HTML page leaves the
// browser's button padding, text color and font on the Mentions clear control.
const { build } = await require('tailwindcss').compile(`
  @layer theme, base, global, antd, components, utilities;
  @layer theme { ${readFileSync(require.resolve('tailwindcss/theme.css'), 'utf8')} }
  @layer base { ${readFileSync(require.resolve('tailwindcss/preflight.css'), 'utf8')} }
`);
const docsBase = build([]);
const keys = ['auto-complete', 'cascader', 'tree-select', 'select', 'date-picker', 'time-picker'];
const additional = {
  checkbox: { control: 'ant-checkbox-wrapper', target: 'ant-checkbox-label', width: 122, height: 38,
    slots: ['ant-checkbox-wrapper', 'ant-checkbox', 'ant-checkbox-input', 'ant-checkbox-label'] },
  'checkbox-group': { component: 'checkbox', demo: '_semantic_group', control: 'ant-checkbox-group',
    target: 'ant-checkbox-label', width: 182, height: 38,
    slots: ['ant-checkbox-group', 'ant-checkbox-wrapper', 'ant-checkbox', 'ant-checkbox-input', 'ant-checkbox-label'] },
  radio: { control: 'ant-radio-wrapper', target: 'ant-radio-label', width: 106, height: 38,
    slots: ['ant-radio-wrapper', 'ant-radio', 'ant-radio-input', 'ant-radio-label'] },
  'radio-group': { component: 'radio', demo: '_semantic_group', control: 'ant-radio-group',
    target: 'ant-radio-label', width: 182, height: 38,
    slots: ['ant-radio-group', 'ant-radio-wrapper', 'ant-radio', 'ant-radio-input', 'ant-radio-label'] },
  'input-number': { control: 'ant-input-number', target: 'ant-input-number-clear-icon', width: 216, height: 96,
    slots: ['ant-input-number', 'ant-input-number-input', 'ant-input-number-prefix', 'ant-input-number-suffix',
      'ant-input-number-clear-icon', 'ant-input-number-actions', 'ant-input-number-action', 'ant-input-number-mode-spinner'] },
  skeleton: { control: 'ant-skeleton', target: 'ant-skeleton-title', fitContainer: true,
    slots: ['ant-skeleton', 'ant-skeleton-header', 'ant-skeleton-avatar', 'ant-skeleton-section', 'ant-skeleton-title', 'ant-skeleton-paragraph'] },
  'skeleton-element': { component: 'skeleton', demo: '_semantic_element', control: 'ant-segmented', target: 'ant-skeleton-element',
    width: 390, height: 152, slots: ['ant-segmented', 'ant-divider', 'ant-skeleton-element', 'ant-skeleton-avatar'] },
  splitter: { control: 'ant-splitter', target: 'ant-splitter-panel', fitContainer: true,
    slots: ['ant-splitter', 'ant-splitter-panel', 'ant-splitter-bar', 'ant-splitter-bar-dragger', 'ant-typography'] },
  typography: { control: 'ant-flex', target: 'ant-typography', fitContainer: true,
    slots: ['ant-flex', 'ant-switch', 'ant-typography', 'ant-typography-actions', 'ant-typography-expand', 'ant-typography-edit', 'ant-typography-copy'] },
  drawer: { control: 'ant-drawer', target: 'ant-drawer-section', previewFrame: true,
    slots: ['ant-drawer-mask', 'ant-drawer-section', 'ant-drawer-header', 'ant-drawer-title', 'ant-drawer-extra',
      'ant-drawer-body', 'ant-drawer-footer', 'ant-drawer-resizable-dragger', 'ant-drawer-close'] },
  modal: { control: 'ant-modal-root', target: 'ant-modal-container', previewFrame: true,
    slots: ['ant-modal-mask', 'ant-modal-wrap', 'ant-modal-container', 'ant-modal-header', 'ant-modal-title',
      'ant-modal-body', 'ant-modal-footer', 'ant-modal-close'] },
  spin: { control: 'ant-spin', target: 'ant-spin-section', previewFrame: true,
    slots: ['ant-spin', 'ant-spin-section', 'ant-spin-dot-holder', 'ant-spin-container', 'ant-spin-description', 'ant-spin-fullscreen'] },
  tag: { control: 'ant-tag', target: 'ant-tag-close-icon', width: 150, height: 42,
    slots: ['ant-tag', 'ant-tag-icon', 'ant-tag-content', 'ant-tag-close-icon'] },
  'tag-group': { component: 'tag', demo: '_semantic_group', control: 'ant-tag-checkable-group',
    target: 'ant-tag-checkable-group-item', width: 292, height: 48,
    slots: ['ant-tag-checkable-group', 'ant-tag-checkable-group-item', 'ant-tag-checkable-checked'] },
  menu: { control: 'ant-menu-root', target: 'ant-menu-item', width: 496, height: 230, hostWidth: 480,
    slots: ['ant-menu-root', 'ant-menu-item', 'ant-menu-item-icon', 'ant-menu-submenu-title', 'ant-menu-submenu-popup', 'ant-menu-sub'] },
  tabs: { control: 'ant-tabs', target: 'ant-tabs-tab', fitContainer: true,
    slots: ['ant-tabs', 'ant-tabs-nav', 'ant-tabs-tab', 'ant-tabs-tab-remove', 'ant-tabs-tab-active', 'ant-tabs-nav-more',
      'ant-tabs-ink-bar', 'ant-tabs-body-holder', 'ant-tabs-body', 'ant-tabs-content-active', 'ant-tabs-dropdown', 'ant-tabs-dropdown-menu-item'] },
  slider: { control: 'ant-slider', target: 'ant-slider-track-1', fitContainer: true,
    slots: ['ant-slider', 'ant-slider-rail', 'ant-slider-tracks', 'ant-slider-track-1', 'ant-slider-track-2', 'ant-slider-handle'] },
  transfer: { control: 'ant-transfer', target: 'ant-transfer-section', hostWidth: 440, width: 472, height: 266,
    slots: ['ant-transfer', 'ant-transfer-section', 'ant-transfer-list-header', 'ant-transfer-list-header-selected', 'ant-transfer-list-body',
      'ant-transfer-list-content-item', 'ant-transfer-list-footer', 'ant-transfer-actions'] },
  tour: { control: 'ant-tour', target: 'ant-tour-section', fitContainer: true,
    slots: ['ant-tour', 'ant-tour-section', 'ant-tour-cover', 'ant-tour-header', 'ant-tour-title',
      'ant-tour-description', 'ant-tour-footer', 'ant-tour-indicators', 'ant-tour-actions'] },
  'float-button': { control: 'ant-float-btn', target: 'ant-float-btn-content', width: 56, height: 72,
    slots: ['ant-float-btn', 'ant-float-btn-icon', 'ant-float-btn-content'] },
  'float-button-group': { component: 'float-button', demo: '_semantic_group', hostWidth: 40,
    control: 'ant-float-btn-group-list', target: 'ant-float-btn-group-trigger', width: 56, height: 232,
    slots: ['ant-float-btn-group', 'ant-float-btn-group-list', 'ant-float-btn', 'ant-float-btn-icon',
      'ant-float-btn-content', 'ant-float-btn-group-trigger'] },
  carousel: { demo: 'arrows', control: 'ant-carousel', target: 'slick-list', fitContainer: true,
    slots: ['ant-carousel', 'slick-list', 'slick-track', 'slick-slide', 'slick-prev', 'slick-next', 'slick-dots'] },
  image: { control: 'ant-image-preview', target: 'ant-image-preview-body', fitContainer: true,
    slots: ['ant-image-preview', 'ant-image-preview-mask', 'ant-image-preview-body', 'ant-image-preview-img',
      'ant-image-preview-footer', 'ant-image-preview-progress', 'ant-image-preview-close',
      'ant-image-preview-switch-next', 'ant-image-preview-actions', 'ant-image-preview-actions-action'] },
  input: { control: 'ant-input-affix-wrapper', target: 'ant-input', hostWidth: 360, width: 376, height: 48,
    slots: ['ant-input-affix-wrapper', 'ant-input-prefix', 'ant-input', 'ant-input-suffix', 'ant-input-clear-icon', 'ant-input-show-count-suffix'] },
  mentions: { control: 'ant-mentions', target: 'ant-mentions-dropdown', width: 270, height: 224,
    slots: ['ant-mentions', 'ant-mentions-suffix', 'ant-mentions-clear-icon', 'ant-mentions-dropdown', 'ant-mentions-dropdown-menu-item'] },
  'color-picker': { control: 'ant-color-picker-trigger', target: 'ant-popover', width: 312, height: 352,
    slots: ['ant-color-picker-trigger', 'ant-color-picker-trigger-text', 'ant-color-picker-color-block', 'ant-popover',
      'ant-popover-arrow', 'ant-popover-container', 'ant-color-picker-inner-content', 'ant-color-picker-select', 'ant-color-picker-input-container'] }
};
keys.push(...Object.keys(additional));
const requested = process.argv.slice(4);
for (const key of requested) if (!keys.includes(key)) throw new Error('Unknown component ' + key);
const bundle = await esbuild.build({
  absWorkingDir: resolve(source), write: false, bundle: true, jsx: 'automatic',
  define: { 'process.env.NODE_ENV': '"production"' },
  stdin: {
    resolveDir: resolve(source), loader: 'tsx',
    contents: `import { createRoot } from 'react-dom/client';
      ${keys.map((key, i) => `import Demo${i} from './components/${additional[key]?.component ?? key}/demo/${additional[key]?.demo ?? (key === 'input' ? '_semantic_input' : '_semantic')}.tsx';`).join('\n')}
      const Demo = [${keys.map((_, i) => 'Demo' + i).join(',')}][window.demoIndex];
      createRoot(document.querySelector('main')).render(window.menuFrame ? <div><Demo/></div> : <Demo/>);`
  },
  plugins: [{
    name: 'docs-host',
    setup(build) {
      build.onResolve({ filter: /^antd$/ }, () => ({ path: resolve(source, 'components/index.ts') }));
      build.onResolve({ filter: /\/(?:SemanticPreview|useLocale)$/ }, args => {
        if (args.importer.endsWith('SelectSemanticTemplate.tsx') || args.importer.endsWith('date-picker/demo/_semantic.tsx')
          || /\/(input|mentions|color-picker|image|float-button|tag|tour|transfer|menu|tabs|slider|modal|drawer|spin|input-number|skeleton|splitter|typography|radio|checkbox)\/demo\/_semantic(_input|_group|_element)?\.tsx$/.test(args.importer)) {
          return { path: args.path, namespace: 'host' };
        }
      });
      // Only replace dumi's outer documentation and locale providers. Both
      // templates, their options and the underlying controls come from source.
      build.onLoad({ filter: /.*/, namespace: 'host' }, args => ({
        resolveDir: resolve(source),
        contents: args.path.endsWith('useLocale') ? 'export default data => [data.en];'
          : `import { cloneElement, createContext } from 'react';
             export const SemanticActiveContext = createContext(null);
             // rc-slider renders its aggregate tracks node only when the semantic slot is used.
             export default ({ componentName, children }) => componentName === 'Slider'
               ? cloneElement(children, { classNames: { tracks: 'semantic-mark-tracks' } }) : children;`
      }));
    }
  }]
});
await esbuild.stop();
mkdirSync(output, { recursive: true });
const browser = await require('puppeteer').launch({ channel: 'chrome', pipe: true,
  defaultViewport: { width: 1440, height: 930, deviceScaleFactor: 1 } });
const summary = {};
try {
  for (const [index, key] of keys.entries()) {
    const picker = key === 'date-picker' || key === 'time-picker';
    if (requested.length && !requested.includes(key)) continue;
    const config = additional[key];
    const control = config?.control ?? (picker ? 'ant-picker' : 'ant-select');
    const target = config?.target ?? control + '-dropdown';
    const images = [];
    const stats = {};
    let originFraction, frame;
    for (const side of ['blazor', 'react']) {
      const page = await browser.newPage();
      const scope = side === 'react' ? 'main' : '.adb-semantic-preview-content:has(.' + control + ')';
      const font = { content: scope + ' * { font-family: Arial, sans-serif !important; }' };
      if (side === 'react') {
        await page.setContent('<!doctype html><body style="background:white"><main style="margin:120px"></main></body>');
        await page.addStyleTag({ content: docsBase });
        await page.addStyleTag(font);
        // Use the same fractional pixel origin for text rasterization. Only
        // position the outer host, never change the control or its popup.
        await page.evaluate((id, [x, y], width) => {
          window.demoIndex = id;
          Object.assign(document.querySelector('main').style, {
            position: 'relative', left: x + 'px', top: y + 'px', width: width ? width + 'px' : ''
          });
        }, index, originFraction, frame?.width ?? config?.hostWidth);
        if (config?.previewFrame) {
          await page.$eval('main', (el, size) => Object.assign(el.style, {
            overflow: 'hidden', height: size.height + 'px'
          }), frame);
        }
        if (key === 'tabs') {
          // Mirror .dumi/theme/common/SemanticPreview's colWrap. Its clipping
          // edge participates in rc-trigger's horizontal overflow decision.
          await page.$eval('main', el => Object.assign(el.style, {
            boxSizing: 'content-box', overflow: 'hidden', padding: '16px'
          }));
        }
        if (key === 'menu') await page.evaluate(() => { window.menuFrame = true; });
        await page.addScriptTag({ content: bundle.outputFiles[0].text });
      } else {
        const url = new URL('/en-US/components/' + (config?.component ?? key).replaceAll('-', '') + '?theme=light#semantic-dom', origin);
        const navigate = () => page.goto(url.href, { waitUntil: 'domcontentloaded' });
        const response = await navigate().catch(async error => {
          // Chromium can suspend network I/O while the host sleeps between samples.
          if (!error.message.includes('net::ERR_NETWORK_IO_SUSPENDED')) throw error;
          console.warn('Network suspended, retrying navigation to ' + url.href);
          await new Promise(resolve => setTimeout(resolve, 1000));
          return navigate();
        });
        if (!response?.ok()) throw new Error('HTTP ' + response?.status() + ' for ' + url.href);
        await page.addStyleTag(font);
        await page.waitForFunction(() => document.querySelector('[data-semantic-node] button[aria-pressed]')
          ?.getAttributeNames().some(name => name.startsWith('_bl_')));
      }
      await page.waitForFunction(selector => document.querySelector(selector)
        ?.checkVisibility({ opacityProperty: true, visibilityProperty: true }), {}, scope + ' .' + target);
      if (key === 'image') {
        await page.$eval(scope + ' .ant-image-preview-img', img => img.decode());
        await page.$eval(scope + ' .ant-image-img', img => img.decode());
      }
      await page.evaluate(async () => { await document.fonts.ready; });
      await new Promise(resolve => setTimeout(resolve, 900));
      if (['tag', 'tag-group', 'transfer', 'tour', 'tabs', 'slider', 'menu', 'input-number', 'skeleton', 'skeleton-element', 'splitter', 'typography', 'checkbox', 'checkbox-group', 'radio', 'radio-group'].includes(key) && side === 'react') {
        await page.$eval('main', (host, selector, [x, y]) => {
          const box = host.querySelector('.' + selector).getBoundingClientRect();
          host.style.left = parseFloat(host.style.left) + x - (box.x - Math.round(box.x)) + 'px';
          host.style.top = parseFloat(host.style.top) + y - (box.y - Math.round(box.y)) + 'px';
        }, control, originFraction);
      }
      if (key === 'float-button-group' && side === 'react') {
        // The open menu is positioned above the trigger. Move only the outer host.
        await page.$eval('main', (host, [x, y]) => {
          const box = host.querySelector('.ant-float-btn-group-list').getBoundingClientRect();
          host.style.left = parseFloat(host.style.left) + x - (box.x - Math.round(box.x)) + 'px';
          host.style.top = parseFloat(host.style.top) + y - (box.y - Math.round(box.y)) + 200 + 'px';
        }, originFraction);
      }
      if (key === 'spin') {
        await page.$eval(scope, el => {
          for (const animation of el.getAnimations({ subtree: true })) {
            if (animation.effect.target.closest('.ant-spin')) {
              animation.pause();
              animation.currentTime = 0;
            }
          }
        });
      }
      if (config?.previewFrame) {
        // In-place overlays and the three Spin samples share the preview's containing block.
        // Compare the idle appearance, without React's mount-time keyboard focus ring.
        // The interactive sweep tests focus movement separately on real dialogs.
        await page.evaluate(() => document.activeElement?.blur());
        if (side === 'blazor') {
          frame = await page.$eval(scope, el => {
            const box = el.getBoundingClientRect();
            const css = getComputedStyle(el);
            return {
              width: box.width - parseFloat(css.borderLeftWidth) - parseFloat(css.borderRightWidth),
              height: box.height - parseFloat(css.borderTopWidth) - parseFloat(css.borderBottomWidth)
            };
          });
        }
      } else if (config?.fitContainer) {
        // Match the gallery holder on both sides. The thumbnail and progress
        // examples above it have different heights and are outside this crop.
        const holder = await page.$(scope + ' .' + control);
        if (side === 'blazor') {
          frame = await holder.evaluate(el => {
            const { width, height } = el.getBoundingClientRect();
            return { width, height };
          });
        } else if (key === 'image') {
          await holder.evaluate((el, size, [x, y]) => {
            const parent = el.offsetParent;
            parent.style.flex = 'none';
            parent.style.height = size.height + 'px';
            const box = el.getBoundingClientRect();
            parent.style.left = x - (box.x - Math.round(box.x)) + 'px';
            parent.style.top = y - (box.y - Math.round(box.y)) + 'px';
          }, frame, originFraction);
        }
      }
      const { rect, nodes, dom } = await page.evaluate((selector, control, extraSlots, previewFrame) => {
        const host = document.querySelector(selector);
        const input = (previewFrame ? host : host.querySelector('.' + control)).getBoundingClientRect();
        const slots = extraSlots ?? (control === 'ant-picker'
          ? ['ant-picker', 'ant-picker-input', 'ant-picker-dropdown', 'ant-picker-panel-container', 'ant-picker-header',
            'ant-picker-body', 'ant-picker-content', 'ant-picker-cell', 'ant-picker-time-panel-cell', 'ant-picker-footer']
          : ['ant-select', 'ant-select-content', 'ant-select-input', 'ant-select-clear',
          'ant-select-dropdown', 'ant-select-item', 'ant-cascader-menu', 'ant-select-tree-title']);
        const nodes = {};
        for (const slot of slots) {
          const el = host.querySelector('.' + slot);
          if (!el) continue;
          const box = el.getBoundingClientRect();
          const css = getComputedStyle(el);
          nodes[slot] = { rect: [box.left - input.left, box.top - input.top, box.width, box.height].map(Math.round),
            font: [css.fontFamily, css.fontSize, css.fontWeight, css.lineHeight, css.letterSpacing],
            fontVariant: css.fontVariant, fontFeatures: css.fontFeatureSettings, smoothing: css.webkitFontSmoothing,
            opacity: css.opacity, background: css.backgroundColor, color: css.color };
        }
        return { rect: {x: input.x + scrollX, y: input.y + scrollY}, nodes, dom: host.innerHTML };
      }, scope, control, config?.slots, config?.previewFrame);
      if (!nodes[target]?.rect[2]) throw new Error(key + ' has no measurable target');
      const fraction = [rect.x, rect.y].map(value => value - Math.round(value));
      if (side === 'blazor') originFraction = fraction;
      else if (fraction.some((value, i) => value !== originFraction[i])) {
        throw new Error(key + ' control origins do not align: ' + fraction + ' vs ' + originFraction);
      }
      nodes.originFraction = fraction;
      const file = resolve(output, key + '-' + side);
      writeFileSync(file + '.html', dom);
      stats[side] = nodes;
      const png = await page.screenshot({ path: file + '.png', captureBeyondViewport: false,
        clip: frame ? { x: Math.round(rect.x), y: Math.round(rect.y), width: Math.round(frame.width), height: Math.round(frame.height) }
          : { x: Math.round(rect.x) - 8, y: Math.round(rect.y) - 8, width: config?.width ?? 324, height: config?.height ?? (picker ? 420 : 236) } });
      images.push(PNG.sync.read(Buffer.from(png)));
      await page.close();
    }
    const [a, b] = images;
    if (a.width !== b.width || a.height !== b.height) throw new Error('Inconsistent capture size');
    let different = 0;
    for (let i = 0; i < a.data.length; i += 4) {
      if ([0, 1, 2].some(c => Math.abs(a.data[i + c] - b.data[i + c]) > 16)) different++;
    }
    summary[key] = { ...stats, different, pixels: a.width * a.height };
    console.log(key, stats.react[target].rect, stats.blazor[target].rect, different);
  }
  writeFileSync(resolve(output, 'comparison.json'), JSON.stringify(summary, null, 2));
} finally {
  await browser.close();
}
