import test from 'node:test';
import assert from 'node:assert/strict';
import { readTables, inspectPage } from '../src/phase1-worklist.mjs';
import { compareTokens } from '../src/verify-preview-tokens.mjs';

test('Public API audit preserves nested fields, methods and deprecations but ignores code and FAQ', () => {
  const table = '| Property | Description |\n| --- | --- |\n| id | Row |';
  const rows = readTables(['## API', table, '| ~~old~~ | Deprecated |', '### Option', table,
    '```md', table, '```', '## Form.Item', table, '## Methods', '| Name | Description |', '| :--- | --- |',
    '| focus() | Focus |', '## FAQ', table].join('\r\n'));
  assert.deepEqual(rows.map(r => [r.heading, r.key, r.deprecated]), [
    ['API', 'id', false], ['API', 'old', true], ['Option', 'id', false], ['Form.Item', 'id', false], ['Methods', 'focus()', false],
  ]);
});

test('SSR checks only require sections present upstream, including real example links', () => {
  const reference = '## Examples\n\n## API\n\n## Design Token\n';
  assert.deepEqual(inspectPage('<h2 id="api"></h2>', reference), ['design-token', 'examples']);
  assert.deepEqual(inspectPage('<h2 id="api"></h2><h2 id="design-token"></h2><div id="components-test-demo-basic"></div>', reference), []);
});

test('Preview checks compare concrete CSS values, including units and absent variables', () => {
  const expected = { colorText: '#fff', controlHeight: 32, opacityLoading: 0.65, borderRadiusSM: 4 };
  const css = { '--ant-color-text': '#FFFFFF', '--ant-control-height': '32px', '--ant-opacity-loading': '.65' };
  const unitless = { opacityLoading: true };
  assert.deepEqual(compareTokens(expected, css, unitless).map(d => d.name), ['borderRadiusSM']);
  css['--ant-border-radius-sm'] = '4px';
  css['--ant-control-height'] = '32';
  assert.deepEqual(compareTokens(expected, css, unitless).map(d => d.name), ['controlHeight']);
});
