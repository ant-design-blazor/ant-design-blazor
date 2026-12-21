#!/usr/bin/env node
// One interactive pin per preview. Unmatched selectors are follow-up work,
// including conditional slots and popups outside the sample's subtree.
import { readFileSync } from 'node:fs';
import { createRequire } from 'node:module';
import { resolve } from 'node:path';

const [origin, endpoint, lang = 'en-US', ...requested] = process.argv.slice(2);
if (!process.env.ANTD_PATH || !origin || !endpoint) {
  throw new Error('Set ANTD_PATH and pass docs origin, Chrome debugging URL or --headless, optional locale and component keys');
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
    const lookup = node => [...content.querySelectorAll(node.dataset.selector)].find(visible);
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

async function inspectControl(component, instance = 0) {
  const root = document.querySelectorAll(`[data-semantic-component="${component}"]`)[instance];
  const auto = component === 'auto-complete';
  const tree = component === 'tree-select';
  const cascader = component === 'cascader';
  const content = root.querySelector('.adb-semantic-preview-content');
  const waitFor = async (predicate, message) => {
    for (let i = 0; i < 60; ++i) {
      if (predicate()) return;
      await new Promise(resolve => setTimeout(resolve, 50));
    }
    throw new Error(message);
  };
  const checked = [];
  const checkSlots = async (items, mode, restored) => {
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
      if (target().style.getPropertyValue('--semantic-mark-' + name.replaceAll('.', '-')).trim() !== '1') {
        throw new Error('Missing Styles mapping on ' + name);
      }
      if ((name === 'popup' || name.startsWith('popup.')) && [...document.querySelectorAll(item.dataset.selector)]
        .some(el => !root.contains(el) && painted(el))) throw new Error('Highlight outside preview ' + name);
      if (name === 'placeholder' && !content.querySelector('.ant-select-content').innerText.includes('Please select')) throw new Error('Missing placeholder');
      pin.click();
      await waitFor(() => pin.getAttribute('aria-pressed') === 'false' && restored() && !painted(target()),
        mode + ' failed to restore after ' + name);
      checked.push(mode + '.' + name);
    }
  };

  if (['form', 'menu', 'tabs', 'slider', 'drawer', 'modal', 'spin', 'input-number', 'skeleton', 'splitter', 'typography', 'checkbox', 'radio'].includes(component)) {
    const get = selector => content.querySelector(selector);
    const items = () => [...root.querySelectorAll('li[data-semantic-node]')];
    const verify = async (mode, count) => {
      await waitFor(() => items().length === count, mode + ' slot count');
      for (const item of items()) {
        const suffix = item.dataset.semanticNode.replaceAll('.', '-');
        const targets = [...content.querySelectorAll(item.dataset.selector)];
        if (!targets.length || targets.some(el => !el.classList.contains('semantic-mark-' + suffix)
          || el.style.getPropertyValue('--semantic-mark-' + suffix).trim() !== '1')) {
          throw new Error(mode + ' wrong semantic targets for ' + suffix);
        }
        if (component === 'menu' && ['item', 'itemIcon', 'itemContent', 'itemTitle', 'list'].includes(suffix)
          && targets.some(t => t.closest('.ant-menu-sub'))) throw new Error('Root rule includes submenu ' + suffix);
      }
      await checkSlots(items(), mode, () => true);
    };
    if (component === 'form') {
      await verify(component, 6);
      return checked;
    }
    if (component === 'checkbox' || component === 'radio') {
      const group = !!instance;
      const mode = group ? component + '-group' : component;
      const inputs = [...content.querySelectorAll('input[type=' + component + ']')];
      const selected = () => inputs.map(input => Number(input.checked)).join('');
      const checkedItems = () => content.querySelectorAll('.ant-' + component + '-wrapper-checked').length;
      if (selected() !== (group ? '10' : '0')) throw new Error(mode + ' wrong initial selection');
      const expected = group && component === 'radio' ? '01' : group ? '11' : '1';
      inputs.at(-1).click();
      const updated = () => selected() === expected && checkedItems() === (expected === '11' ? 2 : 1);
      await waitFor(updated, mode + ' selection');
      await verify(mode, group ? 4 : 3);
      if (!updated()) throw new Error(mode + ' lost selection while highlighting');
      if (group) {
        for (const item of items()) {
          const n = item.dataset.semanticNode === 'root' ? 1 : 2;
          if (content.querySelectorAll(item.dataset.selector).length !== n) throw new Error(mode + ' target count');
        }
        inputs[0].click();
        await waitFor(() => selected() === (component === 'radio' ? '10' : '01') && checkedItems() === 1,
          mode + ' second selection');
      }
      return checked;
    }
    if (component === 'input-number') {
      await verify(component, 7);
      const fields = content.querySelectorAll('input');
      if (fields.length !== 2 || fields[0].value !== '100' || fields[1].value !== '100') throw new Error('Missing numeric defaults');
      fields[0].focus();
      fields[0].dispatchEvent(new KeyboardEvent('keydown', { key: 'ArrowUp', bubbles: true }));
      await waitFor(() => fields[0].value === '101', 'Numeric keyboard step');
      get('.ant-input-number-clear-icon').click();
      await waitFor(() => !fields[0].value && get('.ant-input-number-clear-icon').disabled, 'Clear number');
      const spinner = fields[1].closest('.ant-input-number');
      const decrease = spinner.querySelector('.ant-input-number-action-down');
      if (decrease !== spinner.firstElementChild) throw new Error('Spinner order');
      for (const event of ['mousedown', 'mouseup']) decrease.dispatchEvent(new MouseEvent(event, { bubbles: true }));
      await waitFor(() => fields[1].value === '99', 'Spinner decrease');
      return checked;
    }
    if (component === 'skeleton') {
      if (!instance) {
        await verify(component, 6);
        if (content.querySelectorAll('.ant-skeleton-paragraph > li').length !== 4) throw new Error('Wrong number of rows');
      } else {
        const choices = content.querySelectorAll('.ant-segmented-item');
        for (const [i, type] of ['avatar', 'button', 'input', 'image', 'node'].entries()) {
          if (i) choices[i].click();
          await waitFor(() => get('.ant-skeleton-element > .ant-skeleton-' + type), 'Missing ' + type);
          await verify(type, 2);
        }
        if (choices.length !== 5) throw new Error('Missing skeleton choices');
      }
      return checked;
    }
    if (component === 'splitter') {
      await verify(component, 3);
      return checked;
    }
    if (component === 'typography') {
      if (content.querySelectorAll('.ant-typography-actions').length !== 1 ||
          content.querySelectorAll('.ant-typography-actions > button.semantic-mark-action').length !== 3) {
        throw new Error('Expected one group with expand, edit and copy');
      }
      await checkSlots(items().filter(el => el.dataset.semanticNode !== 'textarea'), 'read', () => true);
      get('.ant-switch').click();
      await waitFor(() => get('textarea')?.value.startsWith('Ant Design is'), 'Controlled editor did not retain text');
      await checkSlots(items().filter(el => ['root', 'textarea'].includes(el.dataset.semanticNode)), 'edit', () => true);
      get('textarea').dispatchEvent(new KeyboardEvent('keyup', { key: 'Escape', bubbles: true }));
      await waitFor(() => !get('textarea') && get('.ant-typography-edit'), 'Editor cancel');
      return checked;
    }
    if (['drawer', 'modal', 'spin'].includes(component)) {
      const counts = { drawer: 10, modal: 9, spin: 5 };
      await verify(component, counts[component]);
      if (component === 'spin') {
        const loaders = content.querySelectorAll('.ant-spin');
        if (loaders.length !== 3 || !loaders[0].matches('.ant-spin-section')
          || !loaders[1].querySelector('.ant-spin-container') || !loaders[2].matches('.ant-spin-fullscreen')
          || !loaders[2].querySelector(':scope > .ant-spin-section')
          || !loaders[2].classList.contains('semantic-mark-mask') || !loaders[2].style.getPropertyValue('--semantic-mark-mask'))
          throw new Error('Expected standalone, embedded and fullscreen indicators');
      } else {
        const dialog = get('[role=dialog]');
        const title = get('.ant-' + component + '-title');
        if (!dialog || !title.id || title.id !== dialog.getAttribute('aria-labelledby')) throw new Error('Missing dialog label');
        if (component === 'modal') {
          const [cancel, ok] = content.querySelectorAll('.ant-modal-footer > button');
          const a = cancel.getBoundingClientRect();
          const b = ok.getBoundingClientRect();
          const gap = Math.max(a.left, b.left) - Math.min(a.right, b.right);
          const margin = parseFloat(getComputedStyle(ok).marginInlineStart);
          const inlineWhitespace = parseFloat(getComputedStyle(ok).fontSize) * 0.3;
          if (gap < margin - 0.1 || gap > margin + inlineWhitespace)
            throw new Error('Unexpected whitespace between modal footer buttons: ' + gap);
        }
        const mask = get('.ant-' + component + '-mask').getBoundingClientRect();
        const bounds = content.getBoundingClientRect();
        if (Math.abs(mask.top - bounds.top) > 1 || Math.abs(mask.height - bounds.height) > 1 || Math.abs(mask.width - bounds.width) > 2)
          throw new Error(component + ' mask not constrained to semantic preview');
      }
    } else if (component === 'menu') {
      for (const [index, mode] of ['horizontal', 'vertical', 'inline'].entries()) {
        if (index) get('.ant-segmented').querySelectorAll('input')[index].click();
        const popup = '.ant-menu-submenu-popup';
        await waitFor(() => get('.ant-menu-root.ant-menu-' + mode) && get('.ant-menu-sub .ant-menu-item')?.offsetWidth
          && (mode === 'inline' ? !get(popup) : get(popup)?.offsetWidth), mode + ' submenu');
        await verify(mode, [10, 12, 11][index]);
        get('.ant-menu-sub .ant-menu-item').click();
        await waitFor(() => get('.ant-menu-sub .ant-menu-item-selected')?.textContent.includes('Option 1'), mode + ' selection');
        get('.ant-menu-root > .ant-menu-item').click();
        await waitFor(() => get('.ant-menu-root > .ant-menu-item-selected'), mode + ' root selection');
      }
    } else if (component === 'tabs') {
      const popup = '.ant-tabs-dropdown';
      const option = n => get(popup + ' [role=option][id$="-popup-' + n + '"]');
      await waitFor(() => option(29)?.offsetWidth, 'Overflow menu opening');
      if (option(28)?.getAttribute('aria-disabled') !== 'true') throw new Error('Missing disabled tab');
      const panel = get('.ant-tabs-body-holder > .ant-tabs-body > .ant-tabs-content-active[role=tabpanel]');
      if (!panel || !panel.parentElement.classList.contains('semantic-mark-body')) throw new Error('Tabs body/content hierarchy');
      if (!get('[id="' + option(29).getAttribute('aria-controls') + '"][role=tabpanel]')) throw new Error('Overflow aria-controls');
      const tab = get('.ant-tabs-tab-active');
      const matches = () => Math.abs(get('.ant-tabs-ink-bar').getBoundingClientRect().width - tab.getBoundingClientRect().width) <= 1;
      await waitFor(matches, 'Indicator missing card borders');
      // Change a tab's intrinsic width without a window resize, as happens on font or token changes.
      const width = tab.offsetWidth;
      tab.style.minWidth = (width + 40) + 'px';
      await waitFor(() => tab.offsetWidth >= width + 40 && matches(), 'Indicator did not grow with tab');
      tab.style.removeProperty('min-width');
      await waitFor(() => tab.offsetWidth < width + 40 && matches(), 'Indicator did not shrink with tab');
      const tabs = get('.ant-tabs');
      const hidden = () => get(popup).querySelectorAll('[role=option]').length;
      const before = hidden();
      const previousWidth = tabs.style.width;
      tabs.style.width = '55%';
      await waitFor(() => hidden() > before, 'Overflow menu did not grow on resize');
      tabs.style.width = previousWidth;
      await waitFor(() => hidden() === before, 'Overflow menu did not reset on resize');
      await verify(component, 8);
      option(28).click();
      if (get('.ant-tabs-content-active').textContent.trim() !== 'Content of tab 1') throw new Error('Disabled tab activated');
      option(29).click();
      await waitFor(() => get('.ant-tabs-content-active').textContent.trim() === 'Content of tab 29', 'Overflow selection');
      await waitFor(() => option(1)?.offsetWidth, 'Overflow list did not follow the active tab');
      option(1).click();
      await waitFor(() => get('.ant-tabs-content-active').textContent.trim() === 'Content of tab 1', 'Return to tab 1');
      const remove = '.ant-tabs-dropdown-menu-item-remove';
      await waitFor(() => option(29)?.querySelector(remove), 'Overflow close action');
      if (option(28)?.querySelector(remove)) throw new Error('Disabled tab has a close action');
      option(29).querySelector(remove).click();
      await waitFor(() => !option(29) && get('.ant-tabs-nav-list').querySelectorAll('.ant-tabs-tab').length === 29,
        'Overflow close did not remove the pane');
      if (!get('.ant-tabs-content-active').textContent.includes('Content of tab 1')) throw new Error('Close selected the pane');
    } else {
      await verify(component, 5);
      const rail = get('.ant-slider-rail').getBoundingClientRect();
      for (const [cls, left, width] of [['tracks', 0.2, 0.3], ['track-1', 0.2, 0.1], ['track-2', 0.3, 0.2]]) {
        const bar = get('.ant-slider-' + cls).getBoundingClientRect();
        if (!bar.height || Math.abs(bar.left - rail.left - rail.width * left) > 1 || Math.abs(bar.width - rail.width * width) > 1)
          throw new Error('Incorrect slider range for ' + cls);
      }
    }
    return checked;
  }
  if (['tag', 'tour', 'transfer'].includes(component)) {
    const items = root.querySelectorAll('li[data-semantic-node]');
    const mode = instance ? 'group' : component;
    const expected = { tag: 4, group: 2, tour: 12, transfer: 29 };
    if (items.length !== expected[mode]) throw new Error(mode + ' slot count');
    for (const item of items) {
      const name = item.dataset.semanticNode;
      const targets = [...content.querySelectorAll(item.dataset.selector)];
      const suffix = name.replaceAll('.', '-');
      if (!targets.length || targets.some(el => !el.classList.contains('semantic-mark-' + suffix) ||
          el.style.getPropertyValue('--semantic-mark-' + suffix).trim() !== '1')) {
        throw new Error(mode + ' wrong semantic targets for ' + name);
      }
      if (mode === 'group' && targets.length !== (name === 'item' ? 4 : 1)) throw new Error('Tag group scope ' + name);
    }
    await checkSlots(items, mode, () => true);
    const get = selector => content.querySelector(selector);
    if (mode === 'tag') {
      get('.ant-tag-close-icon').click();
      await waitFor(() => !get('.ant-tag')?.checkVisibility(), 'Tag did not close');
    } else if (mode === 'group') {
      const selected = () => get('[aria-checked=true]')?.textContent.trim();
      if (selected() !== 'Books') throw new Error('Missing defaultValue');
      get('.ant-tag-checkable-group-item').click();
      await waitFor(() => selected() === 'Movies', 'Select a different tag');
      get('[aria-checked=true]').dispatchEvent(new KeyboardEvent('keydown', { key: ' ', bubbles: true }));
      await waitFor(() => !selected(), 'Uncheck with space');
    } else if (mode === 'tour') {
      const next = () => get('.ant-tour-next-btn').click();
      const show = () => get('span > button.ant-btn').click();
      const first = () => get('.ant-tour-cover') && get('.ant-tour-indicator:first-child.ant-tour-indicator-active');
      const second = () => get('.ant-tour-title')?.textContent === 'Save' && get('.ant-tour-prev-btn');
      const closed = () => !get('.ant-tour') && !get('.ant-tour-mask');
      const box = get('.ant-tour-mask').getBoundingClientRect();
      if (box.height !== 600 || box.width > content.clientWidth || getComputedStyle(document.body).overflow === 'hidden')
        throw new Error('Tour must be confined to the demo');
      if (!first() || !get('.ant-tour-placement-bottom > .ant-tour-arrow')) throw new Error('Tour target or arrow missing');
      next();
      await waitFor(second, 'Next step');
      get('.ant-tour-prev-btn').click();
      await waitFor(first, 'Previous step');
      next();
      await waitFor(second, 'Next after Previous');
      next();
      await waitFor(closed, 'Finish');
      show();
      await waitFor(first, 'Reopen after finishing');
      get('.ant-tour-close').click();
      await waitFor(closed, 'Close');
      show();
      await waitFor(first, 'Reopen after close');
    } else {
      const source = '.ant-transfer-section:first-child ';
      const target = '.ant-transfer-section:last-child ';
      const row = '.ant-transfer-list-content-item-text';
      const query = get(source + 'input.ant-input');
      const filter = value => {
        query.value = value;
        query.dispatchEvent(new Event('input', { bubbles: true }));
      };
      filter('content 12');
      await waitFor(() => content.querySelectorAll(source + row).length === 1, 'Search source');
      get(source + row).click();
      await waitFor(() => get('.ant-transfer-actions button:enabled'), 'Enable transfer');
      get('.ant-transfer-actions button').click();
      await waitFor(() => !get(source + row) && get(target + row)?.textContent.trim() === 'content 12', 'Move to target');
      get(target + row).click();
      await waitFor(() => get('.ant-transfer-actions button:last-child:enabled'), 'Enable return');
      get('.ant-transfer-actions button:last-child').click();
      await waitFor(() => get(source + row)?.textContent.trim() === 'content 12', 'Move to source');
      filter('');
      await waitFor(() => content.querySelectorAll(source + row).length === 18, 'Clear search');
    }
    return checked;
  }
  if (component === 'float-button') {
    const items = root.querySelectorAll('li[data-semantic-node]');
    const group = instance === 1;
    const mode = group ? 'group' : 'button';
    const open = () => !group || content.querySelector('.ant-float-btn-group-list')
      ?.checkVisibility({ opacityProperty: true, visibilityProperty: true });
    if (items.length !== (group ? 8 : 3)) throw new Error('FloatButton ' + mode + ' slots');
    for (const item of items) {
      const expected = item.dataset.semanticNode.startsWith('item') ? 3 : 1;
      const targets = content.querySelectorAll(item.dataset.selector);
      if (targets.length !== expected || [...targets].some(el =>
          !el.classList.contains('semantic-mark-' + item.dataset.semanticNode) ||
          el.style.getPropertyValue('--semantic-mark-' + item.dataset.semanticNode) !== '1')) {
        throw new Error('Wrong FloatButton ' + mode + ' target for ' + item.dataset.semanticNode);
      }
    }
    await checkSlots(items, mode, open);
    if (group) {
      const buttons = content.querySelectorAll('.ant-float-btn-group-list button');
      if (Math.abs(buttons[1].getBoundingClientRect().top - buttons[0].getBoundingClientRect().bottom + 1) > 0.5 ||
          getComputedStyle(buttons[1]).borderRadius !== '0px') throw new Error('Square buttons are not compact');
    }
    return checked;
  }

  if (component === 'carousel') {
    const items = root.querySelectorAll('li[data-semantic-node]');
    const track = content.querySelector('.slick-track');
    const list = content.querySelector('.slick-list');
    const current = () => content.querySelector('.slick-current[aria-hidden=false]');
    const aligned = () => current() && Math.abs(current().getBoundingClientRect().left - list.getBoundingClientRect().left) < 1;
    if (items.length !== 7 || !content.querySelector('.slick-prev').disabled || list.offsetWidth < 100 ||
        current()?.offsetWidth !== list.offsetWidth) {
      throw new Error('Carousel initial geometry or controls ' + JSON.stringify({
        slots: items.length, disabled: content.querySelector('.slick-prev').disabled,
        slide: current()?.offsetWidth, list: list.offsetWidth,
      }));
    }
    await checkSlots(items, component, aligned);
    const firstTransform = track.style.transform;
    for (const [selector, expected] of [['.slick-next', '2'], ['.slick-dots li:last-child button', '4'], ['.slick-prev', '3']]) {
      content.querySelector(selector).click();
      await waitFor(() => current()?.innerText.trim() === expected && aligned() && !track.getAnimations().length &&
        content.querySelector('.slick-dots [aria-current=true]')?.innerText.trim() === expected, 'Carousel slide ' + expected);
      if (track.style.transform === firstTransform || content.querySelector('.slick-next').disabled !== (expected === '4')) {
        throw new Error('Carousel navigation state ' + expected);
      }
    }
    return checked;
  }

  if (component === 'image') {
    const popup = () => content.querySelector('.ant-image-preview');
    const open = () => popup()?.checkVisibility({ opacityProperty: true, visibilityProperty: true });
    await waitFor(open, 'Missing local gallery');
    const items = root.querySelectorAll('li[data-semantic-node]');
    if (items.length !== 13) throw new Error('Missing image slots');
    if (getComputedStyle(popup()).position !== 'absolute' || popup().offsetHeight < 360 ||
        popup().getBoundingClientRect().bottom > content.getBoundingClientRect().bottom + 1) {
      throw new Error('Image preview escaped its container');
    }
    await checkSlots(items, component, open);
    const progress = () => popup()?.querySelector('.ant-image-preview-progress').innerText.trim();
    if (progress() !== '1 / 2') throw new Error('Wrong initial index ' + progress());
    const src = () => popup().querySelector('img').src;
    const first = src();
    popup().querySelector('button[aria-label="next"]').click();
    await waitFor(() => progress() === '2 / 2' && first !== src(), 'Image switch failed');
    popup().querySelector('button[aria-label="zoomIn"]').click();
    await waitFor(() => popup().querySelector('img').style.transform.includes('1.5'), 'Cannot zoom image');
    popup().querySelector('button[aria-label="close"]').click();
    await waitFor(() => !popup() && content.querySelector('button.ant-btn'), 'Gallery did not close');
    content.querySelector('button.ant-btn').click();
    await waitFor(() => open() && progress() === '2 / 2', 'Gallery failed to reopen at the last index');
    if (popup().querySelector('img').style.transform.includes('1.5')) throw new Error('Stale zoom');
    return checked;
  }

  if (['input', 'mentions', 'color-picker', 'popover'].includes(component)) {
    const popup = { mentions: '.ant-mentions-dropdown', 'color-picker': '.ant-color-picker.ant-popover', popover: '.ant-popover' }[component];
    const open = () => !popup || content.querySelector(popup)?.checkVisibility({ opacityProperty: true, visibilityProperty: true });
    await waitFor(open, 'Missing local popup ' + component);
    await checkSlots(root.querySelectorAll('li[data-semantic-node]'), component, open);
    if (component === 'input') {
      const password = content.querySelector('input[type=password]');
      const toggle = content.querySelector('.ant-input-password-icon');
      toggle.click();
      await waitFor(() => password.type === 'text', 'Cannot reveal password');
      toggle.click();
      await waitFor(() => password.type === 'password', 'Cannot hide password');
      if (content.querySelectorAll('.ant-otp-separator').length !== 5) throw new Error('OTP separators');
      content.querySelector('.ant-input-clear-icon .anticon').click();
      await waitFor(() => !content.querySelector('input').value && content.querySelector('textarea').value === 'Hello, Ant Design',
        'Clearing Input must leave the TextArea intact');
    } else if (component === 'mentions') {
      const options = content.querySelectorAll('.ant-mentions-dropdown-menu-item');
      if (options.length !== 4) throw new Error('Expected four options');
      const textarea = content.querySelector('textarea');
      textarea.setSelectionRange(textarea.value.length, textarea.value.length);
      options[1].click();
      await waitFor(() => textarea.value === 'Hi, @zombieJ ', 'Mention selection failed');
      content.querySelector('.ant-mentions-clear-icon').click();
      await waitFor(() => !textarea.value && content.querySelector('.ant-mentions-clear-icon').disabled, 'Mention clear failed');
    } else if (component === 'color-picker') {
      const input = content.querySelector('.ant-color-picker-hex-input input');
      input.value = '52c41a';
      input.dispatchEvent(new Event('input', { bubbles: true }));
      await waitFor(() => content.querySelector('.ant-color-picker-trigger-text').innerText.toLowerCase() === '#52c41a',
        'Color change failed');
    }
    return checked;
  }

  const tabs = content.querySelectorAll('.ant-segmented-item');
  if (tabs.length !== (auto ? 0 : 2)) throw new Error('Unexpected mode switch');
  for (const mode of auto ? ['single'] : ['single', 'multiple']) {
    if (mode === 'multiple') tabs[1].click();
    if (component === 'date-picker' || component === 'time-picker') {
      const time = component === 'time-picker';
      const range = mode === 'multiple';
      const dropdown = () => content.querySelector('.ant-picker-dropdown');
      const open = () => dropdown()?.checkVisibility({ opacityProperty: true, visibilityProperty: true });
      await waitFor(() => open() && content.querySelectorAll('.ant-picker-input input').length === (range ? 2 : 1),
        'Missing local ' + mode + ' picker');
      await waitFor(() => dropdown().querySelector('.ant-picker-footer .ant-picker-ok'), 'Missing confirmation');
      const panels = dropdown().querySelectorAll(time ? '.ant-picker-time-panel' : '.ant-picker-date-panel');
      if (panels.length !== (range && !time ? 2 : 1)) throw new Error('Unexpected panel count ' + panels.length);
      const items = [...root.querySelectorAll('li[data-semantic-node]')];
      if (items.length !== (time ? 9 : 11)) throw new Error('Unexpected picker slots ' + items.length);
      await checkSlots(items, mode, open);
      continue;
    }
    await waitFor(() => content.querySelector('.ant-select-' + mode), 'Select mode ' + mode);
    const items = [...root.querySelectorAll('li[data-semantic-node]')];
    const single = mode === 'single';
    const count = single ? (tree || auto ? 9 : 10) : 13;
    if (items.length !== count) throw new Error('Missing ' + mode + ' slots');
    const value = () => content.querySelector('.ant-select-content').innerText.trim();
    const read = () => auto ? content.querySelector('input.ant-select-input').value : value();
    const initial = cascader ? 'thinkasany' : tree && single ? 'Please select' : 'aojunhao123';
    await waitFor(() => read().includes(initial), 'Missing initial selection ' + initial);
    const dropdown = () => content.querySelector('.ant-select-dropdown');
    await waitFor(() => dropdown()?.checkVisibility({ opacityProperty: true, visibilityProperty: true }), 'Missing local popup');
    const gap = dropdown().getBoundingClientRect().top - content.querySelector('.ant-select').getBoundingClientRect().bottom;
    if (gap < -1 || gap > 12) throw new Error('Unexpected popup gap ' + gap);
    if (cascader) {
      const columns = [...dropdown().querySelectorAll('.ant-cascader-menu')];
      if (!columns.length || columns.some(col => col.getBoundingClientRect().right > dropdown().getBoundingClientRect().right + 1
        || col.getBoundingClientRect().left < dropdown().getBoundingClientRect().left - 1)) {
        throw new Error('Cascader popup clips a column');
      }
      if (getComputedStyle(columns[0].querySelector('li')).marginInlineStart !== '0px') {
        throw new Error('Markdown list indent leaked into the popup');
      }
    }
    const options = () => [...content.querySelectorAll('.ant-select-item-option')];
    const selected = () => options().filter(el => el.classList.contains('ant-select-item-option-selected'))
      .map(el => el.innerText.trim()).join(',');
    // Exercise non-default choices so resetting to the initial state cannot pass.
    let expected = initial;
    if (component === 'select' || auto) {
      await waitFor(() => options().some(el => el.innerText.trim() === 'thinkasany'), 'Missing popup');
      options().find(el => el.innerText.trim() === 'thinkasany').click();
      expected = 'thinkasany';
      if (!auto) await waitFor(() => selected().includes(expected), 'Options did not reflect selection');
    } else if (cascader && single) {
      await waitFor(() => content.querySelector('li[title="aojunhao123"]'), 'Missing child column');
      content.querySelector('li[title="aojunhao123"]').click();
      expected = 'aojunhao123';
    }
    await waitFor(() => read().includes(expected), 'Selection did not change for ' + mode);
    const previous = selected();
    if (!single) {
      await waitFor(() => content.querySelectorAll('.ant-select-content-item:not([aria-hidden]) .ant-select-selection-item-remove').length === 1,
        'Expected a visible removable tag');
    }
    await checkSlots(items, mode, () => selected() === previous && read().includes(expected));
    if (auto) {
      const input = content.querySelector('input.ant-select-input');
      input.focus();
      input.value = 'zx';
      input.dispatchEvent(new Event('input', { bubbles: true }));
      await waitFor(() => options().map(el => el.innerText.trim()).join(',') === 'zx,zxzx,zxzxzx',
        'Search did not refresh AutoComplete options');
      content.querySelector('button.ant-select-clear').click();
      await waitFor(() => read() === '' && !dropdown()?.checkVisibility({ opacityProperty: true, visibilityProperty: true }),
        'Clearing AutoComplete left an empty popup');
    }
  }
  return checked;
}

async function checkGallery(page) {
  const demo = '#components-image-demo-preview-group-visible';
  await page.$eval(demo, node => node.scrollIntoView({ block: 'center' }));
  const cover = demo + ' .ant-image-cover';
  await page.waitForSelector(cover, { visible: true, timeout: 15000 });
  await page.click(cover);
  const popup = 'body > .ant-image-preview';
  await page.waitForSelector(popup, { visible: true, timeout: 10000 });
  await page.click(popup + ' button[aria-label="next"]');
  await page.waitForFunction(selector => document.querySelector(selector)?.innerText.trim() === '2 / 3',
    { timeout: 8000 }, popup + ' .ant-image-preview-progress');
  await page.keyboard.press('Escape');
  await page.waitForSelector(popup, { hidden: true, timeout: 8000 });
  if (!await page.$('[data-semantic-component="image"] .ant-image-preview')) throw new Error('Unrelated gallery closed');
}

// Only run in a disposable English context so user preferences are untouched.
async function checkPreviewThemes(page, component) {
  for (const [label, file] of [['Dark', 'dark'], ['Compact', 'dark-compact'], ['Light', 'light-compact'], ['Compact', 'light']]) {
    await page.mouse.move(85, 440);
    await new Promise(resolve => setTimeout(resolve, 350));
    await page.hover('.docs-theme-switch-button');
    await page.waitForSelector('.docs-theme-switch-popup .ant-menu-item', { visible: true });
    await page.evaluate(label => {
      const option = [...document.querySelectorAll('.docs-theme-switch-popup .ant-menu-item')]
        .find(item => item.innerText.toLowerCase().includes(label.toLowerCase()));
      if (!option) throw new Error('Missing theme switch ' + label);
      option.click();
    }, label);
    await page.waitForFunction((file, component) => {
      if (!document.querySelector('#docs-theme-v6')?.href.endsWith('/' + file + '.css')) return false;
      if (component === 'tour') {
        const root = document.querySelector('[data-semantic-component="tour"]');
        const section = root.querySelector('.ant-tour-section');
        if (!section || !root.querySelector('.ant-tour-cover')) return false;
        const css = getComputedStyle(section);
        return css.backgroundColor === (file.startsWith('dark') ? 'rgb(31, 31, 31)' : 'rgb(255, 255, 255)')
          && css.lineHeight === (file.endsWith('compact') ? '20px' : '22px');
      }
      if (component === 'carousel') {
        const root = document.querySelector('[data-semantic-component="carousel"]');
        const list = root.querySelector('.slick-list');
        const current = list.querySelector('.slick-current');
        return current.innerText.trim() === '3' && current.offsetWidth === list.offsetWidth &&
          Math.abs(current.getBoundingClientRect().left - list.getBoundingClientRect().left) < 1 &&
          !list.querySelector('.slick-track').getAnimations().length &&
          getComputedStyle(list).lineHeight === (file.endsWith('compact') ? '20px' : '22px');
      }
      const preview = document.querySelector('[data-semantic-component="image"] .ant-image-preview-progress');
      if (!preview || preview.innerText.trim() !== '2 / 2') return false;
      const css = getComputedStyle(preview);
      return css.getPropertyValue('--ant-color-bg-container').trim() === (file.startsWith('dark') ? '#141414' : '#ffffff')
        && css.lineHeight === (file.endsWith('compact') ? '18px' : '21px');
    }, { timeout: 10000 }, file, component);
  }
}

async function checkMobileHome(page, lang) {
  await page.setViewport({ width: 390, height: 844 });
  await page.goto(new URL('/' + lang + '/', page.url()).href, { waitUntil: 'domcontentloaded' });
  const root = '.home-rich-mobile .ant-carousel';
  await page.waitForSelector(root + ' .slick-current', { visible: true, timeout: 30000 });
  await page.$eval(root, el => el.scrollIntoView({ block: 'center', behavior: 'instant' }));
  const fits = await page.evaluate(() => {
    const swatches = [...document.querySelectorAll('.home-theme-swatch')];
    return document.documentElement.scrollWidth === innerWidth && swatches.length === 14 && swatches.every(el => {
      const box = el.getBoundingClientRect();
      return box.width > 0 && box.left >= 0 && box.right <= innerWidth;
    });
  });
  if (!fits) throw new Error('Mobile theme preview overflows or has missing swatches');
  const dots = await page.$$(root + ' .slick-dots button');
  if (dots.length !== 5) throw new Error('Mobile carousel must have five slides');
  for (const [index, component] of [[0, 'DatePicker'], [2, 'FloatButton'], [4, 'Masonry'], [0, 'DatePicker']]) {
    await dots[index].click();
    await page.waitForFunction((selector, expected) => {
      const carousel = document.querySelector(selector);
      const current = carousel.querySelector('.slick-current');
      const list = carousel.querySelector('.slick-list');
      return current.querySelector('.home-rich-card')?.dataset.component === expected &&
        current.offsetWidth === list.offsetWidth && Math.abs(current.getBoundingClientRect().left - list.getBoundingClientRect().left) < 1;
    }, { timeout: 8000 }, root, component);
  }
}

async function checkTransferDemos(page) {
  const load = async demo => {
    const id = '#components-transfer-demo-' + demo;
    await page.$eval(id, el => el.scrollIntoView({ block: 'center', behavior: 'instant' }));
    await page.waitForSelector(id + ' .ant-transfer-list-content-item-text', { visible: true });
    return id + ' .ant-transfer ';
  };
  const source = '.ant-transfer-section:first-child ';
  const target = '.ant-transfer-section:last-child ';
  const row = '.ant-transfer-list-content-item-text';
  const click = selector => page.$eval(selector, el => el.click());
  const waitCount = (selector, count) => page.waitForFunction((sel, n) => document.querySelectorAll(sel).length === n,
    { timeout: 6000 }, selector, count);
  const oneWay = await load('oneway');
  const remove = oneWay + target + '.ant-transfer-list-content-item-remove';
  await waitCount(oneWay + '.ant-transfer-actions button', 1);
  await waitCount(remove, 6);
  await click(remove);
  await waitCount(remove, 5);
  await click(oneWay + source + '.ant-transfer-list-content-item-disabled ' + row);
  await waitCount(oneWay + '.ant-transfer-actions button:enabled', 0);
  await click(oneWay + source + '.ant-transfer-list-content-item:not(.ant-transfer-list-content-item-disabled) ' + row);
  await waitCount(oneWay + '.ant-transfer-actions button:enabled', 1);
  await click(oneWay + '.ant-transfer-actions button');
  await waitCount(remove, 6);

  const actions = await load('actions');
  const move = actions + '.ant-transfer-actions button:first-child';
  await click(actions + source + row);
  await waitCount(move + ':enabled', 1);
  await click(move);
  await waitCount(move + '.ant-btn-loading', 1);
  await waitCount(actions + target + row, 10);
  await waitCount(move + '.ant-btn-loading', 0);

  const large = await load('large-data');
  await waitCount(large + source + row, 10);
  await click(large + source + '.ant-pagination-next button');
  await page.waitForFunction(selector => document.querySelector(selector)?.textContent.trim() === 'content22',
    { timeout: 6000 }, large + source + row);
  await click(large + source + '.ant-transfer-selection-trigger');
  const menu = '.ant-dropdown:not(.ant-dropdown-hidden) .ant-dropdown-menu-item';
  await page.waitForSelector(menu, { visible: true, timeout: 6000 });
  await click(menu);
  await waitCount(large + source + '.ant-transfer-list-content-item-checked', 10);
  await waitCount(large + target + '.ant-transfer-list-content-item-checked', 0);
}

async function checkFloatButtonDemos(page) {
  const load = async name => {
    const id = '#components-floatbutton-demo-' + name;
    await page.$eval(id, el => el.scrollIntoView({ block: 'center' }));
    const iframe = await page.waitForSelector(id + ' iframe', { visible: true, timeout: 15000 });
    const frame = await iframe.contentFrame();
    await frame.waitForFunction(() => document.querySelector('.ant-float-btn')?.getAttributeNames()
      .some(attr => attr.startsWith('_bl_')), { timeout: 30000 });
    // Deferred demos can replace skeletons above this iframe during startup.
    await iframe.evaluate(el => el.scrollIntoView({ block: 'center', behavior: 'instant' }));
    return frame;
  };
  const menu = await load('group-menu');
  const trigger = mode => '.ant-float-btn-group-' + mode + ' .ant-float-btn-group-trigger';
  const check = (mode, open) => menu.waitForFunction((selector, state) => {
    const button = document.querySelector(selector);
    const list = button.previousElementSibling;
    return button.getAttribute('aria-expanded') === String(state) && list.inert !== state &&
      getComputedStyle(list).visibility === (state ? 'visible' : 'hidden') && +getComputedStyle(list).opacity === +state;
  }, { timeout: 6000 }, trigger(mode), open).catch(() => { throw new Error('FloatButton ' + mode + ' open=' + open); });
  const point = async selector => {
    const button = await menu.$(selector);
    const rect = await button.boundingBox();
    if (!rect || !rect.width || !rect.height) throw new Error('Empty ' + selector);
    return [rect.x + rect.width / 2, rect.y + rect.height / 2];
  };
  await page.mouse.click(...await point(trigger('click')));
  await check('click', true);
  await page.mouse.click(...await point('.ant-float-btn-group-click .ant-float-btn-group-list button'));
  await check('click', true);
  const [tx, ty] = await point(trigger('click'));
  await page.mouse.click(tx - 10, ty - 215);
  await check('click', false);
  await page.mouse.click(...await point(trigger('click')));
  await check('click', true);
  await page.mouse.click(...await point(trigger('click')));
  await check('click', false);
  await page.mouse.move(...await point(trigger('hover')));
  await check('hover', true);
  await page.mouse.move(1, 1);
  await check('hover', false);

  const drag = await load('draggable');
  await drag.waitForFunction(() => document.querySelector('.ant-float-btn').style.touchAction === 'none');
  const button = await drag.$('.ant-float-btn');
  const box = await button.boundingBox();
  const x = box.x + box.width / 2;
  const y = box.y + box.height / 2;
  await page.mouse.move(x, y);
  await page.mouse.down();
  await page.mouse.move(x - 50, y - 70, { steps: 8 });
  await page.mouse.up();
  const moved = await button.boundingBox();
  if (Math.abs(box.x - moved.x - 50) > 1 || Math.abs(box.y - moved.y - 70) > 1) {
    throw new Error('FloatButton drag failed ' + JSON.stringify({ box, moved }));
  }
}

async function checkMentionKeys(page) {
  // Ordinary demos mount on demand when the page initially targets #semantic-dom.
  const input = '#components-mentions-demo-basic textarea';
  await page.$eval('#components-mentions-demo-basic', el => el.scrollIntoView({ block: 'center' }));
  await page.waitForSelector(input, { visible: true, timeout: 10000 });
  const waitFor = (step, predicate, argument) => page.waitForFunction(predicate, { timeout: 8000 }, argument)
    .catch(error => { throw new Error('Mentions ' + step + ' – ' + error.message); });
  const selected = expected => waitFor('active option ' + expected, expected =>
    [...document.querySelectorAll('.ant-mentions-dropdown-menu-item-active')].some(el =>
      !el.closest('[data-semantic-component]') && el.innerText === expected &&
      el.checkVisibility({ opacityProperty: true, visibilityProperty: true })),
  expected);
  await page.focus(input);
  await waitFor('focus', selector => document.activeElement === document.querySelector(selector), input);
  await page.keyboard.type('Hi, @');
  await selected('afc163');
  await page.keyboard.press('ArrowDown');
  await selected('zombieJ');
  await page.keyboard.press('Enter');
  await waitFor('Enter and caret', selector => {
    const textarea = document.querySelector(selector);
    return textarea.value === 'Hi, @zombieJ ' && textarea.selectionStart === textarea.value.length;
  }, input);
  await page.keyboard.type('@ye');
  await selected('yesmeck');
  await page.keyboard.press('Escape');
  await waitFor('Escape', () => [...document.querySelectorAll('.ant-mentions-dropdown')]
    .every(el => el.closest('[data-semantic-component]') || !el.checkVisibility({ visibilityProperty: true, opacityProperty: true })));
  await page.evaluate(selector => document.querySelector(selector).closest('.ant-mentions').querySelector('button').click(), input);
  await waitFor('clear', selector => document.querySelector(selector).value === '', input);
}

async function checkFeedback(page, name) {
  const scope = '[data-semantic-component="' + name + '"] .adb-semantic-preview-content';
  const go = async (id, target) => {
    const root = '#components-' + name + '-demo-' + id;
    await page.$eval(root, el => el.scrollIntoView({ block: 'center', behavior: 'instant' }));
    await page.waitForSelector(root + ' ' + target, { visible: true, timeout: 12000 });
    return root + ' ';
  };
  const drag = async (prefix, vertical, size) => {
    const edge = prefix + '.ant-drawer-resizable-dragger';
    const panel = prefix + '.ant-drawer-content-wrapper';
    await page.waitForFunction((el, v, n) => document.querySelector(el)?.getBoundingClientRect()[v ? 'height' : 'width'] === n,
      { timeout: 6000 }, panel, vertical, size);
    const box = await (await page.$(edge)).boundingBox();
    const x = box.x + box.width / 2;
    const y = box.y + box.height / 2;
    await page.mouse.move(x, y);
    await page.mouse.down();
    await page.mouse.move(x - (vertical ? 0 : 40), y + (vertical ? 40 : 0), { steps: 4 });
    await page.mouse.up();
    await page.waitForFunction((el, v, n) => {
      const panel = document.querySelector(el);
      return panel?.getBoundingClientRect()[v ? 'height' : 'width'] === n + 40
        && !panel.classList.contains('ant-drawer-content-wrapper-dragging');
    }, { timeout: 5000 }, panel, vertical, size);
  };
  if (name === 'spin') {
    const progress = await go('percent', '.ant-switch');
    await page.click(progress + '.ant-switch');
    await page.waitForFunction(root => {
      const bars = [...document.querySelectorAll(root + '[role=progressbar]')];
      return bars.length === 3 && bars.every(el => +el.getAttribute('aria-valuenow') > 0 && +el.getAttribute('aria-valuenow') < 100);
    }, { timeout: 5000 }, progress);
    await page.click(progress + '.ant-switch');
    const demo = await go('fullscreen', 'button');
    await page.click(demo + 'button');
    await page.waitForSelector(demo + '.ant-spin-fullscreen.ant-spin-spinning [role=progressbar]', { visible: true, timeout: 5000 });
    await page.waitForSelector(demo + '.ant-spin-fullscreen.ant-spin-spinning', { hidden: true, timeout: 6000 });
    return;
  }
  await page.$eval(scope, el => el.scrollIntoView({ block: 'center', behavior: 'instant' }));
  if (name === 'drawer') await drag(scope + ' ', false, 300);
  await page.click(scope + ' .ant-' + name + '-close');
  await page.waitForSelector(scope + ' > button', { visible: true, timeout: 5000 });
  await page.waitForSelector(scope + (name === 'drawer' ? ' .ant-drawer-open' : ' [role=dialog]'), { hidden: true, timeout: 5000 });
  await new Promise(resolve => setTimeout(resolve, 400));
  await page.click(scope + ' > button');
  await page.waitForSelector(scope + ' [role=dialog]', { visible: true, timeout: 5000 });
  if (name === 'drawer') {
    const demo = await go('resizable', 'button.ant-btn-primary');
    await page.click(demo + '.ant-radio-button-wrapper:first-child');
    await page.click(demo + 'button.ant-btn-primary');
    await page.waitForSelector(demo + '.ant-drawer-top.ant-drawer-open', { timeout: 5000 });
    await new Promise(resolve => setTimeout(resolve, 400));
    await drag(demo, true, 256);
    await page.keyboard.press('Escape');
    await page.waitForSelector(demo + '.ant-drawer-open', { hidden: true, timeout: 5000 });
  } else {
    const demo = await go('basic', 'button');
    const before = await page.evaluate(() => document.body.style.overflow);
    await page.click(demo + 'button');
    await page.waitForFunction(() => document.querySelector('body > div > .ant-modal-root.ant-modal-open') &&
      document.body.style.overflow === 'hidden', { timeout: 5000 });
    await page.waitForFunction(() => document.activeElement?.closest('body > div > .ant-modal-root'), { timeout: 5000 });
    const tabTo = async (selector, reverse = false) => {
      if (reverse) await page.keyboard.down('Shift');
      await page.keyboard.press('Tab');
      if (reverse) await page.keyboard.up('Shift');
      await page.waitForFunction(target => document.activeElement?.matches('body > div > .ant-modal-root ' + target),
        { timeout: 3000 }, selector);
    };
    await tabTo('.ant-modal-close');
    await tabTo('.ant-modal-footer > button:first-child');
    await tabTo('.ant-modal-footer > button:last-child');
    await tabTo('[role=dialog] > [tabindex="0"]:last-child');
    await tabTo('.ant-modal-close');
    await tabTo('[role=dialog] > [tabindex="0"]:first-child', true);
    await tabTo('.ant-modal-footer > button:last-child', true);
    await page.keyboard.press('Escape');
    await page.waitForFunction(value => !document.querySelector('body > div > .ant-modal-root.ant-modal-open')
      && document.body.style.overflow === value, { timeout: 5000 }, before);
  }
}

async function checkTabCard(page) {
  const demo = '#components-tabs-demo-card-top';
  await page.$eval(demo, el => el.scrollIntoView({ block: 'center', behavior: 'instant' }));
  const second = demo + ' .ant-tabs-tab:nth-child(2) [role=tab]';
  await page.waitForSelector(second, { visible: true, timeout: 10000 });
  await page.click(second);
  await page.waitForFunction(selector => {
    const root = document.querySelector(selector);
    const panels = [...root.querySelectorAll('[role=tabpanel]')].filter(el => el.offsetWidth);
    if (panels.length !== 1 || !panels[0].textContent.includes('Content of Tab Pane 2')) return false;
    const style = name => getComputedStyle(root.querySelector(name));
    const body = style('.ant-tabs-body');
    return style('.ant-tabs-nav').marginBottom === '0px' && body.paddingTop === body.getPropertyValue('--ant-padding').trim()
      && body.backgroundColor === style('.ant-tabs-tab-active').backgroundColor
      && body.backgroundColor !== style('.card-container').backgroundColor;
  }, { timeout: 5000 }, demo);
}

async function checkSlider(page) {
  const root = '[data-semantic-component=slider] ';
  const handle = root + '.ant-slider-handle-2';
  const waitForValue = value => page.waitForFunction((selector, expected) =>
    document.querySelector(selector)?.getAttribute('aria-valuenow') === String(expected),
    { timeout: 4000 }, handle, value).catch(async () => {
    const actual = await page.$$eval(root + '[role=slider]', els => els.map(el => el.getAttribute('aria-valuenow')));
    throw new Error('Expected second handle at ' + value + ', actual values ' + actual.join(', '));
  });
  await page.$eval(handle, async el => {
    el.scrollIntoView({ block: 'center', behavior: 'instant' });
    el.focus({ preventScroll: true });
    await new Promise(resolve => requestAnimationFrame(() => requestAnimationFrame(resolve)));
  });
  const scroll = await page.evaluate(() => scrollY);
  for (const [key, value] of [['ArrowRight', 31], ['PageUp', 33], ['ArrowLeft', 32], ['PageDown', 30]]) {
    await page.keyboard.press(key);
    await waitForValue(value);
  }
  if (Math.abs(await page.evaluate(() => scrollY) - scroll) > 1) throw new Error('Slider keys scrolled the document');
  const { x, y, width } = await (await page.$(root + '.ant-slider-rail')).boundingBox();
  await page.mouse.move(x + width * 0.3, y + 2);
  await page.mouse.down();
  await page.mouse.move(x + width * 0.4, y + 2, { steps: 6 });
  await page.mouse.up();
  await waitForValue(40);
  const rail = await (await page.$(root + '.ant-slider-rail')).boundingBox();
  await page.mouse.click(rail.x + rail.width * 0.32, rail.y + rail.height / 2);
  await waitForValue(32);
}

const puppeteer = require('puppeteer');
const isolated = endpoint === '--headless';
const browser = isolated
  ? await puppeteer.launch({ channel: 'chrome', pipe: true, defaultViewport: { width: 1440, height: 930 } })
  : await puppeteer.connect({ browserURL: endpoint, defaultViewport: null });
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
    const theme = process.env.DOCS_THEME;
    try {
      if (theme) {
        if (!isolated) throw new Error('Theme overrides require --headless');
        await page.evaluateOnNewDocument(value => localStorage.setItem('ant-design-blazor-doc-theme', value), theme);
      }
      const url = new URL('/' + lang + '/components/' + name.replaceAll('-', '') + '#semantic-dom', origin);
      const response = await page.goto(url.href, { waitUntil: 'domcontentloaded', timeout: 60000 });
      if (!response.ok()) throw new Error('HTTP ' + response.status());
      // ElementReference attributes appear only once WebAssembly takes over.
      await page.waitForFunction(() => document.querySelector('[data-semantic-node] button[aria-pressed]')
        ?.getAttributeNames().some(attr => attr.startsWith('_bl_')), { timeout: 60000 });
      await new Promise(resolve => setTimeout(resolve, 650));
      if (theme) {
        await page.waitForFunction(value => (value.startsWith('dark')
          ? document.documentElement.dataset.theme === 'dark'
          : document.documentElement.dataset.theme == null || document.documentElement.dataset.theme === 'default')
          && (value.endsWith('-compact')
            ? document.documentElement.dataset.themeCompact === 'true'
            : document.documentElement.dataset.themeCompact == null || document.documentElement.dataset.themeCompact === 'false')
          && document.querySelector('#docs-theme-v6')?.href.endsWith('/' + value + '.css'),
          { timeout: 8000 }, theme).catch(async error => {
            const actual = await page.evaluate(() => [
              document.documentElement.dataset.theme,
              document.documentElement.dataset.themeCompact,
              document.querySelector('#docs-theme-v6')?.href
            ]);
            throw new Error('Expected theme ' + theme + ', got ' + JSON.stringify(actual) + '. ' + error.message);
          });
      }
      if (name === 'tabs') {
        // The overflow menu mounts after the initial tab measurements.
        await page.waitForSelector('[data-semantic-component="tabs"] .ant-tabs-dropdown [role=option]',
          { visible: true, timeout: 10000 });
      }
      data = await page.evaluate(inspectPreview);
      if (['select', 'cascader', 'tree-select', 'auto-complete', 'date-picker', 'time-picker', 'input', 'mentions', 'color-picker', 'popover', 'image', 'float-button', 'carousel', 'tag', 'tour', 'transfer', 'form', 'menu', 'tabs', 'slider', 'drawer', 'modal', 'spin', 'input-number', 'skeleton', 'splitter', 'typography', 'checkbox', 'radio'].includes(name)) {
        checkedSlots = await page.evaluate(inspectControl, name);
        if (name === 'float-button' || name === 'tag' || name === 'skeleton' || name === 'checkbox' || name === 'radio') {
          checkedSlots.push(...await page.evaluate(inspectControl, name, 1));
          if (name === 'float-button') await checkFloatButtonDemos(page);
        }
        if (name === 'transfer') await checkTransferDemos(page);
        if (['drawer', 'modal', 'spin'].includes(name)) await checkFeedback(page, name);
        if (name === 'tabs') await checkTabCard(page);
        if (name === 'slider') await checkSlider(page);
        if (name === 'splitter') {
          const handle = await page.$('[data-semantic-component="splitter"] [role=separator]');
          await handle.evaluate(el => el.scrollIntoView({ block: 'center' }));
          const box = await handle.boundingBox();
          const active = (el, state) => el.classList.contains('semantic-mark-dragger-' + state)
            && getComputedStyle(el).getPropertyValue('--semantic-mark-dragger-' + state).trim() === '1';
          await page.mouse.move(box.x + box.width / 2, box.y + box.height / 2);
          await page.mouse.down();
          await page.waitForFunction(active, { timeout: 4000 }, handle, 'active');
          await page.mouse.move(box.x + box.width / 2 + 56, box.y + box.height / 2, { steps: 5 });
          await page.mouse.up();
          await page.waitForFunction(active, { timeout: 4000 }, handle, 'default');
          if (Math.abs((await handle.boundingBox()).x - box.x - 56) > 1) throw new Error('Dragger did not retain size');
          checkedSlots.push('dragger.active', 'dragger.default');
        }
        if (['image', 'carousel', 'tour'].includes(name) && isolated && lang === 'en-US' && theme === 'light') {
          await checkPreviewThemes(page, name);
        }
        if (name === 'carousel' && isolated) await checkMobileHome(page, lang);
        if (name === 'mentions') await checkMentionKeys(page);
        if (name === 'image') {
          await checkGallery(page);
        }
      }
      if (!data.some(item => item.key === name)) errors.push('Wrong component');
    } catch (error) {
      errors.push(error.message);
    } finally {
      await page.close();
    }
    console.log(JSON.stringify({ name, lang, theme, data, checkedSlots, errors }));
    if (errors.length || data.some(d => !d.pinned || !d.changed || !d.released)) process.exitCode = 1;
  }
} finally {
  if (isolated) await browser.close();
  else browser.disconnect();
}
