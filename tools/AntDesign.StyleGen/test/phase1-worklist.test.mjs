import test from 'node:test';
import assert from 'node:assert/strict';
import { readTables, inspectPage, imageTableResolver, nestedTableResolver, componentOwnerResolver } from '../src/phase1-worklist.mjs';
import { compareTokens } from '../src/verify-preview-tokens.mjs';

test('Public API audit preserves nested fields, methods and deprecations but ignores code and FAQ', () => {
  const table = '| Property | Description |\n| --- | --- |\n| id | Row |';
  const rows = readTables(['## API', table, '| ~~old~~ | Deprecated |', '### Option', table, '#### ChildConfig', table,
    '```md', table, '```', '## Form.Item', table, '## Methods', '| Name | Description |', '| :--- | --- |',
    '| focus() | Focus |', '## FAQ', table].join('\r\n'));
  assert.deepEqual(rows.map(r => [r.heading, r.key, r.deprecated]), [
    ['API', 'id', false], ['API', 'old', true], ['Option', 'id', false], ['ChildConfig', 'id', false], ['Form.Item', 'id', false], ['Methods', 'focus()', false],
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

test('Semantic DOM needs a unique heading, real controls and separate regular examples', () => {
  const reference = '## Examples\n\n## Semantic DOM\n';
  const heading = '<h2 id="semantic-dom"></h2>';
  const demo = '<section id="components-test-demo-_semantic"></section>';
  const preview = '<div data-semantic-component="test"><div class="ant-col adb-semantic-preview-content"></div>' +
    '<ul><li data-semantic-node="root" data-selector=".ant-test"><button aria-pressed="false"></button></li></ul></div>';
  assert.deepEqual(inspectPage(heading + demo, reference), ['semantic-preview', 'examples']);
  const page = heading + demo + preview + '<section id="components-test-demo-basic"></section>';
  assert.deepEqual(inspectPage(page, reference), []);
  assert.deepEqual(inspectPage(page + heading, reference), ['duplicate-semantic-dom']);
  assert.deepEqual(inspectPage(page.replace('data-selector', 'title'), reference), ['semantic-preview']);
  assert.deepEqual(inspectPage(page.replace('aria-pressed', 'title'), reference), ['semantic-preview']);
});

test('Image preview options require a real owner and preserve group callback differences', () => {
  const settings = '[Parameter] public ImagePreviewOptions PreviewSettings { get; set; }';
  const image = settings + '[Parameter] public RenderFragment ImageRender { get; set; }';
  const options = `public sealed class ImagePreviewOptions
{
    public double MinScale { get; set; }
    public EventCallback<bool> OnOpenChange { get; set; }
}
public class Unrelated { public double MaxScale { get; set; } }`;
  const resolve = imageTableResolver(image, settings, options);
  const group = key => resolve({ heading: 'PreviewGroupType', key });
  assert.equal(group('minScale').target, 'ImagePreviewGroup.PreviewSettings.MinScale');
  assert.equal(group('maxScale').target, null);
  assert.equal(group('imageRender').target, null);
  assert.equal(group('onOpenChange').shape, true);
  assert.equal(resolve({ heading: 'PreviewType', key: 'onOpenChange' }).shape, false);
  assert.equal(imageTableResolver(image, '', options)({ heading: 'PreviewGroupType', key: 'minScale' }).target, null);
});

test('Tour and Transfer template parameters must exist on the nested owner', () => {
  const resolve = nestedTableResolver(`public sealed class TourStep
{
    public object Target { get; set; }
    public bool? Arrow { get; set; }
}
public sealed class Tour
{
    public bool Keyboard { get; set; }
}`, `public sealed class TransferSidePanelContext<TItem>
{
    public IReadOnlyList<TItem> FilteredItems => DataSource;
    public Task SelectItemAsync(string key, bool selected) => Task.CompletedTask;
    public async Task OnItemSelectAll(IEnumerable<string> keys, bool selected) { }
}`);
  const step = key => resolve('tour', { heading: 'TourStep', key });
  const panel = key => resolve('transfer', { heading: 'Render Props', key });
  assert.deepEqual(step('target'), { target: 'TourStep.Target', shape: true });
  assert.equal(step('keyboard').target, null);
  assert.equal(panel('filteredItems').target, 'TransferSidePanelContext.FilteredItems');
  assert.equal(panel('onItemSelect').target, 'TransferSidePanelContext.SelectItemAsync');
  assert.equal(panel('onItemSelectAll').target, 'TransferSidePanelContext.OnItemSelectAll');
  assert.equal(resolve('transfer', { heading: 'Transfer', key: 'disabled' }), null);
});

test('Menu, Tabs and Slider map aliases only on the appropriate public type', () => {
  const resolve = componentOwnerResolver({
    Menu: ['public partial class Menu : Base {\n    [Parameter] public RenderFragment ChildContent { get; set; }\n}',
      'public partial class Menu {\n    [Parameter]\n    [PublicApi("6.0.0")]\n    public RenderFragment OverflowedIndicator { get; set; }\n}'],
    TabPane: 'public partial class TabPane {\n    [Parameter] public RenderFragment Icon { get; set; }\n}',
    TabsMore: 'public sealed class TabsMore {\n    public RenderFragment PopupRender { get; set; }\n}',
    Slider: 'public partial class Slider<TValue> : Base<TValue> {\n    public bool Range { get; }\n    [Parameter]\n    public bool TooltipVisible { get; set; }\n    public int Keyboard { get; }\n}'
  });
  assert.equal(resolve('tabs', { heading: 'MoreProps', key: 'icon' }).target, null);
  assert.equal(resolve('tabs', { heading: 'TabItemType', key: 'icon' }).target, 'TabPane.Icon');
  assert.equal(resolve('tabs', { heading: 'MoreProps', key: 'popupRender' }).target, 'TabsMore.PopupRender');
  assert.equal(resolve('menu', { heading: 'Menu', key: 'overflowedIndicator' }).target, 'Menu.OverflowedIndicator');
  assert.equal(resolve('menu', { heading: 'Menu', key: 'items' }).target, 'Menu.ChildContent');
  assert.equal(resolve('menu', { heading: 'SubMenuType', key: 'children' }).target, null);
  assert.deepEqual(resolve('slider', { heading: 'API', key: 'range' }), { target: 'Slider.Range', shape: true });
  assert.equal(resolve('slider', { heading: 'tooltip', key: 'open' }).target, 'Slider.TooltipVisible');
  assert.equal(resolve('slider', { heading: 'API', key: 'keyboard' }).target, null);
});

test('Feedback API tables distinguish Modal parameters, service options and inherited members', () => {
  const resolve = componentOwnerResolver({
    AntDomComponentBase: 'public abstract class AntDomComponentBase {\n    [Parameter] public string Class { get; set; }\n}',
    Drawer: 'public partial class Drawer {\n    [Parameter] public EventCallback OnResizeStart { get; set; }\n}',
    Modal: 'public partial class Modal {\n    [Parameter] public bool Closable { get; set; }\n}',
    ConfirmOptions: 'public class ConfirmOptions : DialogOptionsBase {\n    public string AutoFocusButton { get; set; }\n}',
    DialogOptionsBase: 'public class DialogOptionsBase {\n    public bool ScrollLock { get; set; }\n}',
    Spin: 'public partial class Spin {\n    [Parameter] public OneOf<double, string> Percent { get; set; }\n}'
  });
  assert.equal(resolve('drawer', { heading: 'API', key: 'className' }).target, 'AntDomComponentBase.Class');
  assert.equal(resolve('drawer', { heading: 'ResizableConfig', key: 'onResizeStart' }).target, 'Drawer.OnResizeStart');
  assert.equal(resolve('modal', { heading: 'API', key: 'closable' }).target, 'Modal.Closable');
  const method = key => resolve('modal', { heading: 'Modal.method()', key });
  assert.equal(method('closable').target, null);
  assert.equal(method('scrollLock').target, 'DialogOptionsBase.ScrollLock');
  assert.deepEqual(method('focusable.autoFocusButton'), { target: 'ConfirmOptions.AutoFocusButton', shape: true });
  assert.equal(resolve('modal', { heading: 'ClosableType', key: 'onClose' }).target, null);
  assert.deepEqual(resolve('spin', { heading: 'API', key: 'percent' }), { target: 'Spin.Percent', shape: true });
});

test('Numeric fields, skeletons, splitter panels and text configs stay on their declaring types', () => {
  const resolve = componentOwnerResolver({
    AntInputComponentBase: `public abstract class AntInputComponentBase<TValue> {
    [Parameter] public virtual TValue Value { get; set; }
}`,
    InputNumberAllowClearOptions: `public sealed class InputNumberAllowClearOptions {
    public bool Disabled { get; set; }
}`,
    Skeleton: `public partial class Skeleton {
    [Parameter] public int? ParagraphRows { get; set; }
}`,
    SplitterPanel: `public class SplitterPanel {
    [Parameter] public string Size { get; set; }
}`,
    TypographyBase: `public abstract class TypographyBase {
    [Parameter] public bool Editable { get; set; }
}`,
    TypographyEditableConfig: `public class TypographyEditableConfig {
    public Action OnStart { get; set; }
}`
  });
  const target = (name, heading, key) => resolve(name, { heading, key }).target;
  assert.equal(target('input-number', 'API', 'value'), 'AntInputComponentBase.Value');
  assert.equal(target('input-number', 'AllowClearConfig', 'disabled'), 'InputNumberAllowClearOptions.Disabled');
  assert.equal(target('input-number', 'API', 'disabled'), null);
  assert.equal(target('skeleton', 'SkeletonParagraphProps', 'rows'), 'Skeleton.ParagraphRows');
  assert.equal(target('splitter', 'Panel', 'size'), 'SplitterPanel.Size');
  assert.equal(target('splitter', 'Splitter', 'size'), null);
  assert.equal(target('typography', 'Typography.Text', 'editable'), 'TypographyBase.Editable');
  assert.equal(target('typography', 'editable', 'onStart'), 'TypographyEditableConfig.OnStart');
  assert.equal(target('typography', 'copyable', 'onStart'), null);
});

test('Choice group slots, option fields and event handlers resolve on their own types', () => {
  const resolve = componentOwnerResolver({
    Checkbox: 'public class Checkbox {\n  [Parameter] public string Styles { get; set; }\n}',
    CheckboxGroup: 'public class CheckboxGroup<TValue> {\n  [Parameter] public string Name { get; set; }\n}',
    CheckboxOption: 'public class CheckboxOption<TValue> {\n  public string Title { get; set; }\n}',
    RadioGroup: 'public class RadioGroup<TValue> {\n  [Parameter] public object OnChange { get; set; }\n}',
    RadioOption: 'public class RadioOption<TValue> {\n  public string Label { get; set; }\n}'
  });
  const checkbox = key => resolve('checkbox', { heading: 'Checkbox.Group', key });
  const option = key => resolve('radio', { heading: 'CheckboxOptionType', key });
  assert.equal(checkbox('name').target, 'CheckboxGroup.Name');
  assert.equal(checkbox('styles').target, null);
  assert.equal(checkbox('title').target, 'CheckboxOption.Title');
  assert.equal(option('onChange').target, null);
  assert.equal(option('label').target, 'RadioOption.Label');
  assert.equal(resolve('radio', { heading: 'Radio.Group', key: 'onChange' }).shape, true);
});
