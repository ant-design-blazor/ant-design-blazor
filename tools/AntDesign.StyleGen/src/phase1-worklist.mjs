#!/usr/bin/env node
import { execFileSync } from 'node:child_process';
import { existsSync, readFileSync, readdirSync, writeFileSync } from 'node:fs';
import { dirname, join, resolve } from 'node:path';
import { pathToFileURL } from 'node:url';
import { extractBlazorApi, extractParameters } from './extract-blazor-api-to-json.mjs';
import { extractReactApi } from './extract-react-api-to-json.mjs';
import { findParameter, mapReactApiToBlazor } from './map-react-api-to-blazor.mjs';

const normalize = name => name.replaceAll('-', '').toLowerCase();
const languages = ['en-US', 'zh-CN'];

// Account for subordinate option objects, events and methods without merging
// different tables that happen to use the same property name.
export function readTables(markdown) {
  const result = [];
  const lines = markdown.replaceAll('\r', '').replace(/^```[^\n]*\n[\s\S]*?^```.*$/gm, '').split('\n');
  let inApi = false, heading = '';
  for (let i = 0; i < lines.length; ++i) {
    const title = lines[i].match(/^## (.+)/);
    if (title) {
      heading = title[1].split(' {#')[0].trim();
      if (/^API$/i.test(heading)) inApi = true;
      if (/^(FAQ|Semantic DOM|Design Token)$/i.test(heading)) inApi = false;
    }
    if (!inApi) continue;
    const sub = lines[i].match(/^#{3,6} (.+)/);
    if (sub) heading = sub[1].split(' {#')[0];
    const header = lines[i].match(/^\|\s*(Property|Name|Shape)\s*\|/i);
    if (!header || !/^\|\s*:?-+/.test(lines[i + 1] ?? '')) continue;
    i += 2;
    for (;i < lines.length && lines[i].startsWith('|');++i) {
      const key = lines[i].split('|')[1].trim().replace(/^\[([^\]]+)\]\(.+\)$/, '$1');
      result.push({ heading, column: header[1], key: key.replaceAll('~~', ''), deprecated: key.startsWith('~~') });
    }
    i--;
  }
  return result;
}

export function inspectPage(html, doc) {
  const issues = [];
  for (const [title, id] of [['API','api'],['Semantic DOM','semantic-dom'],['Design Token','design-token']]) {
    if (new RegExp('^## ' + title + '(?:\\s|$)', 'm').test(doc) && !html.includes('id="' + id + '"')) issues.push(id);
  }
  if (/^## Semantic DOM(?:\s|$)/m.test(doc) && !issues.includes('semantic-dom')) {
    if (html.split('id="semantic-dom"').length !== 2) issues.push('duplicate-semantic-dom');
    const previews = html.split(/<div\b[^>]*\bdata-semantic-component="[^"]+"[^>]*>/).slice(1);
    if (!previews.length || previews.some(block =>
      !/<div\b[^>]*\bsemantic-preview-content-[\w-]+/.test(block) ||
      !/<li\b[^>]*\bdata-semantic-node="[^"]+"[^>]*\bdata-selector="[^"]+"/.test(block) ||
      !/<button\b[^>]*\baria-pressed="(?:true|false)"/.test(block))) {
      issues.push('semantic-preview');
    }
  }
  if (/^## Examples\s*$/m.test(doc) && !/id="components-[^"]+?-demo-(?!_semantic)[^"]+"/.test(html)) issues.push('examples');
  return issues;
}

// Tooltip, Popover, Popconfirm and Skeleton embed shared Markdown tables.
function readDoc(file, root) {
  return readFileSync(file, 'utf8').replace(/<embed src="([^"]+\.md)"><\/embed>/g, (_, ref) => {
    const path = resolve(dirname(file), ref);
    if (!path.startsWith(root + '/')) throw new Error('Invalid shared documentation path ' + ref);
    return readFileSync(path, 'utf8');
  });
}

// A preview table describes options on a particular component. A match in
// a sibling component (e.g. Image.ImageRender on a group) is a false positive.
export function imageTableResolver(imageSource, groupSource, optionsSource) {
  const image = extractParameters(imageSource);
  const group = extractParameters(groupSource);
  const options = optionsSource.match(/public sealed class ImagePreviewOptions\s*\{([\s\S]*?)^\}/m)?.[1] ?? '';
  const members = new Set([...options.matchAll(/^\s*public [\w<>,?. ]+ (\w+)\s*\{\s*get;\s*set;\s*\}/gm)]
    .map(match => match[1]));
  const aliases = {
    'PlaceholderType.progress': 'PlaceholderProgress', 'ImageProgressConfig.percent': 'ProgressPercent',
    'ImageProgressConfig.render': 'ProgressRender', 'PreviewType.cover': 'PreviewCover',
    'PreviewType.src': 'PreviewSrc', 'PreviewType.open': 'PreviewVisible', 'PreviewGroupType.open': 'PreviewVisible',
  };
  return ({ heading, key }) => {
    const grouped = heading === 'PreviewGroupType';
    const path = heading + '.' + key;
    if (!grouped && heading !== 'PreviewType' && !aliases[path]) return null;
    const owner = grouped ? 'ImagePreviewGroup' : 'Image';
    const params = grouped ? group : image;
    const member = aliases[path] ?? (key[0].toUpperCase() + key.slice(1));
    const config = params.some(p => p.name === 'PreviewSettings' && p.type === 'ImagePreviewOptions');
    if (config && members.has(member)) {
      const shape = ['getContainer', 'onChange', 'onTransform', 'countRender'].includes(key)
        || (grouped && key === 'onOpenChange');
      return { target: owner + '.PreviewSettings.' + member, shape };
    }
    if (!params.some(p => p.name === member)) return { target: null, shape: false };
    return { target: owner + '.' + member, shape: ['PreviewType.open', 'PreviewType.cover', 'PlaceholderType.progress',
      'ImageProgressConfig.render', 'PreviewType.imageRender', 'PreviewType.actionsRender',
      'PreviewGroupType.imageRender', 'PreviewGroupType.actionsRender'].includes(path) };
  };
}

// Render props belong to a template context and TourStep overrides belong
// to the step. Do not borrow a same-named parameter from the top-level control.
export function nestedTableResolver(tourStep, transferContext) {
  const fields = (source, owner) => {
    const start = source.match(new RegExp('^( *)public sealed class ' + owner + '\\s*\\{', 'm'));
    if (!start) return new Set();
    const body = source.slice(start.index + start[0].length).split(new RegExp('^' + start[1] + '}', 'm'))[0];
    return new Set([...body.matchAll(/^ +public (?:async )?[\w<>,?. ]+ (\w+)\s*(?:\{|=>|\()/gm)]
      .map(match => match[1]));
  };
  const step = fields(tourStep, 'TourStep');
  const panel = fields(transferContext, 'TransferSidePanelContext<TItem>');
  return (name, { heading, key }) => {
    const prop = key[0].toUpperCase() + key.slice(1);
    if (name === 'tour' && heading === 'TourStep') {
      return { target: step.has(prop) ? 'TourStep.' + prop : null,
        shape: ['target', 'arrow', 'placement', 'mask'].includes(key) };
    }
    if (name === 'transfer' && heading === 'Render Props') {
      const member = key === 'onItemSelect' ? 'SelectItemAsync' : prop;
      return { target: panel.has(member) ? 'TransferSidePanelContext.' + member : null, shape: false };
    }
    return null;
  };
}

// A property on a tab pane or an inline menu item does not implement a prop
// on the parent. Resolve each nested table against the declaring type.
export function componentOwnerResolver(sources) {
  const owners = {
    'config-provider': { API: 'ConfigProvider' },
    form: { Form: 'Form', 'Form.Item': 'FormItem', 'Form.Provider': 'FormProvider', Rule: 'FormValidationRule' },
    select: { API: 'Select' },
    notification: { API: 'NotificationConfig', 'notification.config': 'NotificationGlobalConfig' },
    menu: { Menu: 'Menu', MenuItemType: 'MenuItem', SubMenuType: 'SubMenu',
      MenuItemGroupType: 'MenuItemGroup', MenuDividerType: 'MenuDivider' },
    tabs: { Tabs: 'Tabs', TabItemType: 'TabPane', MoreProps: 'TabsMore' },
    slider: { API: 'Slider', range: 'Slider', tooltip: 'Slider' },
    drawer: { API: 'Drawer', ResizableConfig: 'Drawer' },
    modal: { API: 'Modal', 'Modal.method()': 'ConfirmOptions' },
    spin: { API: 'Spin' },
    checkbox: { Checkbox: 'Checkbox', 'Checkbox.Group': 'CheckboxGroup' },
    radio: { 'Radio/Radio.Button': 'Radio', 'Radio.Group': 'RadioGroup', CheckboxOptionType: 'RadioOption' },
    'input-number': { API: 'InputNumber', AllowClearConfig: 'InputNumberAllowClearOptions' },
    skeleton: { 'Common API': 'Skeleton', Skeleton: 'Skeleton', SkeletonTitleProps: 'Skeleton',
      SkeletonParagraphProps: 'Skeleton', 'Skeleton.Avatar': 'SkeletonElement',
      'Skeleton.Button': 'SkeletonElement', 'Skeleton.Input': 'SkeletonElement' },
    splitter: { Splitter: 'Splitter', Panel: 'SplitterPanel' },
    message: { API: 'MessageConfig', 'message.config': 'MessageGlobalConfig' },
    typography: { 'Typography.Text': 'Text', 'Typography.Title': 'Title', 'Typography.Paragraph': 'Paragraph',
      actions: 'TypographyActionsConfig', copyable: 'TypographyCopyableConfig', editable: 'TypographyEditableConfig',
      ellipsis: 'TypographyEllipsisConfig', shimmer: 'TypographyShimmerConfig' }
  };
  const aliases = {
    'Menu.items': 'ChildContent', 'Menu.tooltip': 'ShowCollapsedTooltip',
    'Form.component': 'ChildContent', 'Form.onFieldsChange': 'OnFieldChanged',
    'Form.tooltip': 'TooltipConfig', 'Form.Item.tooltip': 'TooltipConfig',
    'MenuItemType.label': 'ChildContent', 'MenuItemType.icon': 'IconTemplate',
    'SubMenuType.children': 'ChildContent', 'MenuItemGroupType.children': 'ChildContent', 'TabItemType.children': 'ChildContent',
    'SubMenuType.label': 'TitleTemplate', 'SubMenuType.icon': 'IconTemplate',
    'MenuItemGroupType.label': 'TitleTemplate', 'Tabs.items': 'ChildContent',
    'TabItemType.label': 'TabTemplate', 'API.tooltip': 'HasTooltip',
    'tooltip.autoAdjustOverflow': 'TooltipAutoAdjustOverflow', 'tooltip.open': 'TooltipVisible',
    'tooltip.placement': 'TooltipPlacement', 'tooltip.getPopupContainer': 'GetTooltipPopupContainer',
    'tooltip.formatter': 'TipFormatter', 'API.className': 'Class',
    'API.placeholder': 'PlaceHolder', 'SkeletonTitleProps.width': 'TitleWidth',
    'SkeletonParagraphProps.rows': 'ParagraphRows', 'SkeletonParagraphProps.width': 'ParagraphWidth',
    'Modal.method().focusable.autoFocusButton': 'AutoFocusButton'
  };
  const shape = new Set(['Menu.items', 'Menu.tooltip', 'Menu.expandIcon', 'Menu.onClick', 'Menu.onSelect',
    'Form.component', 'Form.onFieldsChange', 'Form.tooltip', 'Form.Item.tooltip',
    'Menu.onDeselect', 'SubMenuType.popupOffset', 'SubMenuType.onTitleClick', 'Tabs.items', 'Tabs.more',
    'Tabs.onEdit', 'Tabs.onTabClick', 'Tabs.animated', 'Tabs.tabBarExtraContent', 'API.range', 'API.tooltip',
    'tooltip.open', 'tooltip.formatter', 'tooltip.getPopupContainer', 'API.disabled', 'API.marks',
    'API.classNames', 'API.styles', 'API.closable', 'API.mask', 'API.getContainer', 'API.resizable',
    'API.size', 'API.percent', 'API.style', 'API.rootStyle', 'API.width', 'API.footer', 'API.onClose',
    'API.onOk', 'API.onCancel', 'Modal.method().getContainer', 'Modal.method().mask', 'Modal.method().style',
    'notification.config.getContainer',
    'Modal.method().width', 'Modal.method().focusable.autoFocusButton', 'Modal.method().onOk', 'Modal.method().onCancel']);
  const options = new Set(['RadioOption', 'CheckboxOption', 'TabsMore', 'ConfirmOptions', 'DialogOptionsBase', 'MessageConfig', 'MessageGlobalConfig', 'NotificationConfig', 'NotificationGlobalConfig', 'InputNumberAllowClearOptions',
    'TypographyActionsConfig', 'TypographyCopyableConfig', 'TypographyEditableConfig', 'TypographyEllipsisConfig',
    'TypographyShimmerConfig', 'FormValidationRule']);
  const inheritedTypes = {
    ConfirmOptions: 'DialogOptionsBase', InputNumber: 'AntInputComponentBase',
    Checkbox: 'AntInputBoolComponentBase', CheckboxGroup: 'AntInputComponentBase', RadioGroup: 'AntInputComponentBase',
    Text: 'TypographyBase', Paragraph: 'TypographyBase', Title: 'TypographyBase'
  };
  const componentShapes = {
    select: ['showAction'],
    'date-picker': ['onCalendarChange'],
    message: ['className', 'classNames', 'styles', 'style'],
    checkbox: ['onChange', 'options', 'value', 'style'],
    radio: ['onChange', 'options', 'value', 'style', 'buttonStyle', 'optionType'],
    'input-number': ['allowClear', 'controls', 'formatter', 'parser', 'defaultValue', 'value', 'step', 'onChange', 'onStep'],
    skeleton: ['avatar', 'paragraph', 'title', 'size', 'width'],
    splitter: ['collapsible', 'onResize', 'onResizeStart', 'onResizeEnd', 'onCollapse', 'size', 'defaultSize', 'min', 'max'],
    typography: ['copyable', 'editable', 'ellipsis', 'shimmer', 'autoSize', 'icon', 'tooltips', 'onExpand', 'symbol']
  };
  const declared = new Map();
  for (const [owner, parts] of Object.entries(sources)) {
    const members = new Set();
    for (const source of [parts].flat()) {
      const start = source.match(new RegExp('^( *)public (?:partial |sealed |abstract )?class ' + owner +
        '\\b(?:<\\w+>)?\\s*(?::[^{]+)?\\{', 'm'));
      if (!start && owner !== 'MenuDivider') continue;
      const body = start ? source.slice(start.index + start[0].length).split(new RegExp('^' + start[1] + '}', 'm'))[0] : source;
      for (const [, parameter, key] of body.matchAll(/^ +(\[Parameter\]\s+(?:\[PublicApi\([^\]]+\)\]\s+)?)?public [\w<>,?.()[\] ]+ (\w+)\s*\{/gm)) {
        // Option objects do not use [Parameter]. Slider infers read-only Range from TValue.
        if (parameter || options.has(owner) || (owner === 'Slider' && key === 'Range')) members.add(key);
      }
      // Service configuration objects may expose lifecycle callbacks as
      // public events instead of settable properties (for example MessageConfig.OnClose).
      for (const [, key] of body.matchAll(/^ +public\s+event\s+[\w<>,?.()[\] ]+\s+(\w+)\s*;/gm)) {
        if (options.has(owner)) members.add(key);
      }
    }
    declared.set(owner, members);
  }
  return (name, { heading, key }) => {
    // The standalone ClosableType object is not a Modal instance.
    if (name === 'modal' && heading === 'ClosableType') return { target: null, shape: false };
    // The Checkbox.Group table also documents per-option fields.
    const owner = name === 'checkbox' && heading === 'Checkbox.Group' && ['title', 'className', 'style'].includes(key)
      ? 'CheckboxOption'
      : name === 'notification' && heading === 'API' && ['bottom', 'getContainer', 'maxCount', 'rtl', 'stack', 'top'].includes(key)
        ? 'NotificationGlobalConfig'
        : owners[name]?.[heading];
    if (!owner) return null;
    const path = heading + '.' + key;
    if (owner === 'TypographyShimmerConfig' && key === 'duration') {
      const timing = ['MotionTime', 'WaitTime'];
      const ok = timing.every(member => declared.get(owner)?.has(member));
      return { target: ok ? timing.map(member => owner + '.' + member).join(' + ') : null, shape: ok };
    }
    const member = name === 'message' && key === 'className'
      ? 'ClassName'
      : aliases[path] ?? key[0].toUpperCase() + key.slice(1);
    const base = inheritedTypes[owner] ?? (['Drawer', 'Modal', 'Spin'].includes(owner)
      && ['Class', 'Style'].includes(member) ? 'AntDomComponentBase' : null);
    const declaring = declared.get(owner)?.has(member) ? owner : base && declared.get(base)?.has(member) ? base : null;
    return { target: declaring ? declaring + '.' + member : null, shape: !!declaring &&
      (shape.has(path) || ['classNames', 'styles'].includes(key) || !!componentShapes[name]?.includes(key)) };
  };
}

async function collect(root, upstream, url) {
  const {upstream: baseline} = JSON.parse(readFileSync(join(root, '.vibedev/generated/antd-v6/ir/manifest.json')));
  const sha = execFileSync('git', ['-C', upstream, 'rev-parse', 'HEAD'], { encoding: 'utf8' }).trim();
  if (sha !== baseline.revision) throw new Error('Use the React checkout pinned in the StyleGen manifest: ' + baseline.revision);
  const blazor = extractBlazorApi(root);
  const imageFile = file => readFileSync(join(root, 'components/image', file + '.cs'), 'utf8');
  const resolveImage = imageTableResolver(imageFile('Image.razor'), imageFile('ImagePreviewGroup.razor'), imageFile('ImagePreviewOptions'));
  const resolveNested = nestedTableResolver(
    readFileSync(join(root, 'components/tour/TourStep.cs'), 'utf8'),
    readFileSync(join(root, 'components/transfer/TransferSidePanelContext.cs'), 'utf8'));
  const resolveOwner = componentOwnerResolver(Object.fromEntries(Object.entries({
    AntDomComponentBase: 'core/Base/AntDomComponentBase.cs', ConfigProvider: 'config-provider/ConfigProvider.razor.cs', Drawer: 'drawer/Drawer.razor.cs', Spin: 'spin/Spin.razor.cs',
    AntInputComponentBase: 'core/Base/AntInputComponentBase.cs', InputNumber: 'input-number/InputNumber.razor.cs',
    InputNumberAllowClearOptions: 'input-number/InputNumberStepEventArgs.cs',
    AntInputBoolComponentBase: 'core/Base/AntInputBoolComponentBase.cs',
    Checkbox: 'checkbox/Checkbox.razor.cs', CheckboxGroup: 'checkbox/CheckboxGroup.razor.cs',
    CheckboxOption: 'checkbox/CheckBoxOption.cs', Radio: 'radio/Radio.razor.cs', RadioGroup: 'radio/RadioGroup.razor.cs',
    RadioOption: 'radio/RadioOption.cs',
    Skeleton: 'skeleton/Skeleton.razor.cs', SkeletonElement: 'skeleton/SkeletonElement.razor.cs',
    Splitter: 'splitter/Splitter.razor.cs', SplitterPanel: 'splitter/SplitterPanel.cs',
    Text: 'typography/Text.cs', Paragraph: 'typography/Paragraph.cs', Title: 'typography/Title.cs',
    ...Object.fromEntries(['Base', 'ActionsConfig', 'CopyableConfig', 'EditableConfig', 'EllipsisConfig', 'ShimmerConfig']
      .map(type => ['Typography' + type, 'typography/TypographyBase.cs'])),
    Modal: 'modal/modalDialog/Modal.razor.cs', ConfirmOptions: 'modal/config/ConfirmOptions.cs',
    MessageConfig: 'message/config/MessageConfig.cs', MessageGlobalConfig: 'message/config/MessageGlobalConfig.cs',
    NotificationConfig: 'notification/config/NotificationConfig.cs', NotificationGlobalConfig: 'notification/config/NotificationGlobalConfig.cs', NotificationStackOptions: 'notification/config/NotificationStackOptions.cs',
    DialogOptionsBase: 'modal/config/DialogOptionsBase.cs',
    Form: 'form/Form.razor.cs', FormItem: 'form/FormItem.razor.cs', FormProvider: 'form/FormProvider.razor.cs',
    FormValidationRule: 'form/Validate/Rule/FormValidationRule.cs',
    Menu: ['menu/Menu.razor.cs', 'menu/Menu.Overflow.cs'], MenuItem: 'menu/MenuItem.razor.cs', MenuItemGroup: 'menu/MenuItemGroup.razor.cs',
    SubMenu: 'menu/SubMenu.razor.cs', MenuDivider: 'menu/MenuDivider.razor', Tabs: 'tabs/Tabs.razor.cs',
    TabPane: 'tabs/TabPane.razor.cs', TabsMore: 'tabs/TabsMore.cs', Slider: 'slider/Slider.razor.cs'
  }).map(([owner, parts]) => [owner, [parts].flat().map(path => readFileSync(join(root, 'components', path), 'utf8'))])));
  const raw = mapReactApiToBlazor(extractReactApi(upstream), blazor);
  const target = join(root, 'site/AntDesign.Docs/Demos/Components');
  const docs = readdirSync(target);
  const components = [];
  for (const name of readdirSync(join(upstream, 'components')).sort()) {
    const path = join(upstream, 'components', name, 'index.en-US.md');
    if (name.startsWith('_') || name === 'overview' || !existsSync(path)) continue;
    const markdown = readDoc(path, join(upstream, 'components'));
    const mapped = raw.components.find(c => c.component === name);
    const group = blazor.components.find(c => c.component === (mapped?.blazorComponent ?? name));
    const page = docs.find(d => normalize(d) === normalize(name));
    const rows = readTables(markdown).map(row => {
      if (row.column !== 'Property' || row.deprecated) return row;
      const scoped = name === 'image' ? resolveImage(row) : resolveOwner(name, row) ?? resolveNested(name, row);
      if (scoped) return { ...row, ...scoped };
      const prop = mapped?.props.find(p => p.reactProp === row.key);
      const fallback = findParameter(name, group, row.key);
      return { ...row, target: prop?.blazorParameter ?? fallback.parameter?.name ?? null,
        shape: !!prop?.shapeNote || fallback.status === 'shape-difference'
          || (name === 'tour' && ['arrow', 'placement', 'mask'].includes(row.key))
          || (name === 'transfer' && ['pagination', 'actions', 'filterOption', 'footer'].includes(row.key)) };
    });
    if (!rows.length) throw new Error('No API table parsed for ' + name);
    components.push({ name, page, rows, issues: {}, markdown });
  }
  let next = 0;
  async function worker() {
    while (next < components.length) {
      const item = components[next++];
      for (const lang of languages) {
        const address = new URL('/' + lang + '/components/' + normalize(item.name), url);
        const response = await fetch(address, {signal: AbortSignal.timeout(90000)}).catch(error => {
          throw new Error('Unable to check ' + address, {cause: error});
        });
        const html = await response.text();
        item.issues[lang] = !response.ok ? ['HTTP ' + response.status] :
          !html.includes('docs-main-content') ? ['layout'] : inspectPage(html, item.markdown);
      }
      if (process.env.DEBUG) console.error(item.name);
      delete item.markdown;
    }
  }
  await Promise.all([worker(), worker()]);
  return {baseline, components, raw: raw.summary};
}

export function report({baseline,components,raw}) {
  const freq = new Map();
  const totals = {props:0, missing:0, shape:0, extra:0, events:0, legacy:0, flagged:0};
  const table = [], details = [];
  for (const component of components) {
    const {name, page, rows, issues} = component;
    const props = rows.filter(r => r.column === 'Property' && !r.deprecated);
    const missing = props.filter(p => !p.target);
    const shape = props.filter(p => p.target && p.shape);
    const other = rows.filter(r => r.column !== 'Property' && !r.deprecated);
    const legacy = rows.filter(r => r.deprecated);
    for (const row of missing) {
      if (!freq.has(row.key)) freq.set(row.key,new Set());
      freq.get(row.key).add(page ?? name);
    }
    const flags = languages.flatMap(lang => issues[lang].map(i => lang.slice(0,2) + '/' + i));
    totals.props += props.length;
    totals.shape += shape.length;
    totals.missing += missing.length;
    totals.extra += other.length;
    totals.events += missing.filter(row => /^on[A-Z]/.test(row.key)).length;
    totals.legacy += legacy.length;
    totals.flagged += Number(flags.length > 0);
    table.push({name:page ?? name, count:missing.length, line:'| ' + [page ?? name,props.length,missing.length,shape.length,other.length,legacy.length,flags.join('、') || '—'].join(' | ') + ' |'});
    if (missing.length) details.push('- **' + (page ?? name) + '**　' + [...new Set(missing.map(p => p.key))].join('、'));
  }
  const top = [...freq].sort((a,b) => b[1].size - a[1].size).filter(([,v]) => v.size > 1);
  return [
    '# 第一阶段组件复核清单', '',
    'React ' + baseline.version + '（' + baseline.revision.slice(0,10) + '），' + components.length + ' 个公开组件页。由 phase1-worklist.mjs 读取两端源码并访问本地中英文文档生成。', '',
    '类型扫描得到 ' + raw.reactProps + ' 个候选，其中 ' + raw.missing + ' 个尚未匹配。该扫描还包含内部接口。下表独立统计英文文档从 API 标题到 Semantic DOM、Design Token 或 FAQ 前的 Property、Name 和 Shape 表格，包括通过 embed 引用的共享表格，保留子表同名行，覆盖 Icon 等外部包。', '',
    '共 ' + totals.props + ' 行有效 Property，其中 ' + totals.missing + ' 行未找到同名参数或登记的别名（含 ' + totals.events + ' 行 onXxx 事件候选），' + totals.shape + ' 行已找到参数但带有类型或语义差异标记。另有 ' + totals.extra + ' 行 Name 或 Shape 和 ' + totals.legacy + ' 行弃用项需分别复核。匹配只代表候选，目录内不同子组件可能同名，仍需验证归属、默认值、事件和实际行为。', '',
    '## 共用能力的复核顺序','',
    '按未匹配属性涉及的不同组件数降序，前十项如下。','',
    ...top.slice(0,10).map(([k,v]) => '- `' + k + '` 涉及 ' + v.size + ' 个组件'), '',
    '## 各组件', '',
    '两种语言有 ' + totals.flagged + ' 个组件待查页面结构。检查 React 要求的 API、Semantic DOM、Design Token 标准锚点和普通示例入口。Semantic DOM 还检查重复标题、预览容器、节点选择器和固定按钮。交互和视觉效果需另行复测。— 表示本次未发现这些问题。', '',
    '| 组件 | Property | 待定位 | 已标差异 | Name / Shape | 弃用 | 首屏待查 |',
    '| --- | ---: | ---: | ---: | ---: | ---: | --- |',
    ...table.sort((a,b) => b.count - a.count || a.name.localeCompare(b.name)).map(t => t.line),'',
    '## 待定位属性', '', '同一组件内同名属性仅在此处合并。原始表名和每一行的候选映射可通过命令的 JSON 输出查看。','',...details,'',
  ].join('\n');
}

if (process.argv[1] && import.meta.url === pathToFileURL(resolve(process.argv[1])).href) {
  const [url, output, json] = process.argv.slice(2);
  if (!process.env.ANTD_PATH || !url || !output) throw new Error('Set ANTD_PATH and pass docs origin, markdown output and optional JSON output');
  const data = await collect(process.cwd(), resolve(process.env.ANTD_PATH), url);
  writeFileSync(output, report(data));
  if (json) writeFileSync(json, JSON.stringify(data, null, 2) + '\n');
}
