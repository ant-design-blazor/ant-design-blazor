import assert from 'node:assert/strict';
import { readFileSync } from 'node:fs';
import test from 'node:test';
import vm from 'node:vm';
import ts from 'typescript';

const source = readFileSync(new URL('../../../components/core/JsInterop/modules/components/segmentedHelper.ts', import.meta.url), 'utf8');
const script = ts.transpileModule(source, { compilerOptions: { target: ts.ScriptTarget.ES2020, module: ts.ModuleKind.CommonJS } }).outputText;

function fixture(direction, reducedMotion = false) {
  const exports = {};
  vm.runInNewContext(script, {
    exports, getComputedStyle: () => ({ direction }),
    window: { matchMedia: () => ({ matches: reducedMotion }) },
  });
  const group = { clientWidth: 300 };
  const classes = new Set();
  const positions = [];
  const thumb = {
    parentElement: group,
    classList: { contains: name => classes.has(name), add: (...names) => names.forEach(name => classes.add(name)) },
    style: { set transform(value) { positions.push(value); } },
    getAnimations: () => [],
  };
  const item = (offsetLeft, clientWidth) => ({ parentElement: group, offsetParent: group, offsetLeft, clientWidth });
  const move = (from, to) => exports.segmentedHelper.moveThumb(thumb, from, to);
  return { item, move, positions, thumb };
}

test('Segmented starts at the selected item and retargets the existing transition', async () => {
  const { item, move, positions, thumb } = fixture('ltr');
  const sales = item(96, 84);
  const expenses = item(180, 120);
  let cancel;
  thumb.getAnimations = () => [{ finished: new Promise((_, reject) => { cancel = reject; }) }];
  const first = move(sales, expenses);
  assert.equal(thumb.style.width, '120px');
  thumb.getAnimations = () => [];
  await move(expenses, sales);
  cancel(new Error('transition cancelled'));
  await first;
  assert.deepEqual(positions, ['translateX(96px)', 'translateX(180px)', 'translateX(96px)']);
  assert.equal(thumb.style.width, '84px');
});

test('Segmented measures relative to inline-start in RTL', async () => {
  const { item, move, positions } = fixture('rtl');
  await move(item(120, 84), item(0, 120));
  assert.deepEqual(positions, ['translateX(-96px)', 'translateX(-180px)']);
});

test('Segmented skips motion for reduced motion or a detached label', async () => {
  const reduced = fixture('ltr', true);
  await reduced.move(reduced.item(0, 96), reduced.item(96, 84));
  assert.deepEqual(reduced.positions, []);
  const detached = fixture('ltr');
  await detached.move(null, detached.item(96, 84));
  assert.deepEqual(detached.positions, []);
});
