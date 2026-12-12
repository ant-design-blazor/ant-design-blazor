import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import test from 'node:test';
import vm from 'node:vm';
import ts from 'typescript';

const source = readFileSync(new URL('../../../components/core/JsInterop/modules/components/collapseHelper.ts', import.meta.url), 'utf8');
const script = ts.transpileModule(source, { compilerOptions: { target: ts.ScriptTarget.ES2020, module: ts.ModuleKind.CommonJS } }).outputText;

function fixture(hiddenClass, reduced = false) {
  const exports = {};
  const window = { matchMedia: () => ({ matches: reduced }), clearTimeout, setTimeout };
  const classes = new Set([hiddenClass]);
  const listeners = new Set();
  const style = {
    setProperty(key, value) { this[key] = value; },
    removeProperty(key) { delete this[key]; },
  };
  const panel = {
    hidden: true, offsetHeight: 0, scrollHeight: 140, opacity: '0', style,
    classList: {
      contains: name => classes.has(name),
      remove: name => classes.delete(name),
      toggle: (name, add) => add ? classes.add(name) : classes.delete(name),
    },
    addEventListener: (_, handler) => listeners.add(handler),
    removeEventListener: (_, handler) => listeners.delete(handler),
  };
  const getComputedStyle = () => ({ opacity: panel.opacity, transitionDuration: '0.2s, 0.2s', transitionDelay: '0s' });
  window.getComputedStyle = getComputedStyle;
  vm.runInNewContext(script, { exports, window, getComputedStyle });
  return {
    panel, listeners, toggle: open => exports.collapseHelper.toggle(panel, open, hiddenClass),
    end(propertyName, target = panel) {
      for (const handler of listeners) handler({ target, propertyName });
    },
  };
}

for (const hiddenClass of ['ant-menu-hidden', 'ant-collapse-panel-hidden']) {
  test(hiddenClass + ' cancels a reversal and ignores child and opacity completions', async () => {
    const { panel, listeners, toggle, end } = fixture(hiddenClass);
    const opening = toggle(true);
    assert.equal(panel.style.height, '140px');
    panel.offsetHeight = 65;
    panel.opacity = '0.46';
    const closing = toggle(false);
    assert.equal(await opening, false);
    assert.equal(panel.style.height, '0px');
    assert.equal(panel.hidden, false);
    end('height', {});
    end('opacity');
    assert.equal(listeners.size, 1);
    panel.scrollHeight = 185;
    const reopening = toggle(true);
    assert.equal(await closing, false);
    assert.equal(panel.style.height, '185px');
    end('height');
    assert.equal(await reopening, true);
    assert.equal(panel.hidden, false);
    assert.equal(panel.classList.contains(hiddenClass), false);
    assert.equal(panel.style.height, undefined);
    assert.equal(panel.style.opacity, undefined);
    assert.equal(listeners.size, 0);
  });

  test(hiddenClass + ' respects reduced motion and leaves no transition overrides', async () => {
    const { panel, listeners, toggle } = fixture(hiddenClass, true);
    for (const open of [true, false]) {
      await toggle(open);
      assert.equal(panel.hidden, !open);
      assert.equal(panel.classList.contains(hiddenClass), !open);
      assert.equal(panel.style.transition, undefined);
      assert.equal(listeners.size, 0);
    }
  });
}
