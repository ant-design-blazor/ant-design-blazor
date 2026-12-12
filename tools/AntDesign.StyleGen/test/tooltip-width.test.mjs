import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import test from 'node:test';
import vm from 'node:vm';
import { JSDOM } from 'jsdom';
import ts from 'typescript';

const source = readFileSync(new URL('../../../components/core/JsInterop/modules/components/overlayHelper.ts', import.meta.url), 'utf8');
const script = ts.transpileModule(source, { compilerOptions: { target: ts.ScriptTarget.ES2020, module: ts.ModuleKind.CommonJS } }).outputText;

for (const wrapped of [false, true]) {
  test(`Tooltip measures with the final trigger font before positioning (wrapped=${wrapped})`, t => {
    const dom = new JSDOM('<body><div><button style="font-family:AlibabaSans">Theme</button></div><div class="ant-tooltip">Cartoon</div></body>');
    t.after(() => dom.window.close());
    const { document } = dom.window;
    const trigger = document.querySelector(wrapped ? 'div' : 'button');
    const popup = document.querySelector('.ant-tooltip');
    const exports = {};
    vm.runInNewContext(script, {
      exports, window: dom.window, document,
      require: name => name === '../dom/exports' ? { domInfoHelper: { get: element => element } } : {},
    });
    const { overlayHelper } = exports;
    popup.getBoundingClientRect = () => ({ width: popup.style.fontFamily === 'AlibabaSans' ? 69.21875 : 67.859375 });
    const width = overlayHelper.prepareOverlayWidthForShow(popup, trigger, document.body, 'content-only', '', '', wrapped);
    assert.equal(width, '69.21875');
    assert.match(overlayHelper.getInheritedAntDesignTokenStyle(trigger, popup, wrapped), /font-family:AlibabaSans/);
    assert.equal(popup.style.whiteSpace, '', 'long tooltip text must still be allowed to wrap');
  });
}
