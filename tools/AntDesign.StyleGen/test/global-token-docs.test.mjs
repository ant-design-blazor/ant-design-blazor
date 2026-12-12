import assert from 'node:assert/strict';
import test from 'node:test';
import { globalTokenDefaults, renderGlobalTokenReference } from '../src/global-token-docs.mjs';

const metadata = {
  global: {
    colorPrimary: { desc: '主色', descEn: 'Primary color', type: 'string', source: 'seed' },
    controlHeight: { desc: '控件高度', descEn: 'Control height', type: 'number', source: 'map' },
    colorText: { desc: '文本色 | 基础', descEn: 'Text color', type: 'string', source: 'alias' },
  },
};

test('global token reference keeps React metadata localized, categorized and CSS-variable ready', () => {
  const english = renderGlobalTokenReference(metadata, 'en-US');
  const chinese = renderGlobalTokenReference(metadata, 'zh-CN');

  assert.match(english, /3 tokens in total/);
  assert.match(english, /--ant-color-primary/);
  assert.match(english, /Seed \(foundation\)/);
  assert.match(english, /Primary color/);
  assert.match(chinese, /共 3 项/);
  assert.match(chinese, /主色/);
  assert.match(chinese, /文本色 \\| 基础/);
});

test('global token reference renders upstream defaults and visual color/motion previews', () => {
  const doc = renderGlobalTokenReference({ global: {
    colorPrimary: { descEn: 'Primary color', type: 'string', source: 'seed' },
    motionEaseInOut: { descEn: 'Preset motion curve', type: 'string', source: 'map' },
    controlHeight: { descEn: 'Control height', type: 'number', source: 'map' },
  } }, 'en-US', {
    colorPrimary: '#1677ff',
    motionEaseInOut: 'cubic-bezier(0.645, 0.045, 0.355, 1)',
    controlHeight: '32',
  });

  assert.match(doc, /\| Token Name \| Description \| Type \| Default Value \| CSS variable \|/);
  assert.match(doc, /design-token-color-swatch/);
  assert.match(doc, /design-token-motion-curve/);
  assert.match(doc, /--ant-control-height/);
  assert.match(doc, /<code>32<\/code>/);
});

test('global token reference rejects incomplete React metadata', () => {
  assert.throws(() => renderGlobalTokenReference({}, 'en-US'), /global token map/);
});

test('global defaults come from the React default scenario and only include documented tokens', () => {
  const result = globalTokenDefaults(metadata, { scenarios: [
    { id: 'dark', expected: { colorPrimary: '#000' } },
    { id: 'default', expected: { colorPrimary: '#123456', controlHeight: 0, colorText: 'rgba(0,\n  0, 0, 0.88)', privateValue: 1 } },
  ] });
  assert.deepEqual(result, { colorPrimary: '#123456', controlHeight: '0', colorText: 'rgba(0, 0, 0, 0.88)' });
  assert.match(renderGlobalTokenReference(metadata, 'zh-CN', result), /background-color:#123456/);
});

test('missing defaults fail the sync instead of reusing an outdated value', () => {
  assert.throws(() => globalTokenDefaults(metadata, { scenarios: [
    { id: 'default', expected: { colorPrimary: '#123456' } },
  ] }), /controlHeight, colorText/);
});
