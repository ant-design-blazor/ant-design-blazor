import test from 'node:test';
import assert from 'node:assert/strict';
import { mapReactApiToBlazor } from '../src/map-react-api-to-blazor.mjs';

test('maps Notification service config fields and root props to NotificationConfig', () => {
  const names = ['title', 'actions', 'closable', 'pauseOnHover', 'showProgress', 'classNames', 'styles', 'props'];
  const result = mapReactApiToBlazor({ props: [{
    component: 'notification', declaration: 'ArgsProps', properties: names.map(name => ({ name, type: 'unknown', kind: 'value' })),
  }] }, { components: [{
    component: 'notification', parameters: [
      { name: 'Title' }, { name: 'Actions' }, { name: 'Closable' }, { name: 'PauseOnHover' },
      { name: 'ShowProgress' }, { name: 'ClassNames' }, { name: 'Styles' }, { name: 'Props' },
    ],
  }] });

  assert.deepEqual(result.components[0].props.map(prop => prop.status), names.map(() => 'exact'));
  assert.deepEqual(result.components[0].props.map(prop => prop.blazorParameter), names.map(name => name[0].toUpperCase() + name.slice(1)));
});

test('keeps every React prop and reports target-side mapping gaps', () => {
  const reactApi = {
    props: [{
      component: 'button',
      declaration: 'ButtonProps',
      properties: [
        { name: 'disabled', type: 'boolean', kind: 'value' },
        { name: 'children', type: 'ReactNode', kind: 'value' },
        { name: 'onClick', type: 'MouseEventHandler', kind: 'callback' },
        { name: 'unknownReactProp', type: 'string', kind: 'value' },
      ],
    }],
  };
  const blazorApi = {
    components: [{
      component: 'button',
      parameters: [
        { name: 'Disabled', type: 'bool', optional: true, releaseVersion: null },
        { name: 'ChildContent', type: 'RenderFragment', optional: true },
        { name: 'OnClick', type: 'EventCallback<MouseEventArgs>', optional: true, releaseVersion: '1.6.3' },
      ],
    }],
  };

  const result = mapReactApiToBlazor(reactApi, blazorApi);
  const props = result.components[0].props;
  assert.equal(result.summary.reactProps, 4);
  assert.deepEqual(props.map(property => property.status), ['exact', 'alias', 'exact', 'missing']);
  assert.equal(props[1].blazorParameter, 'ChildContent');
  assert.equal(props[2].blazorReleaseVersion, '1.6.3');
  assert.equal(props[3].blazorParameter, null);
});

test('does not treat demo-local helper props as a public component API', () => {
  const result = mapReactApiToBlazor({
    props: [
      {
        component: 'select',
        declaration: 'SelectProps',
        sourceFile: 'components/select/index.tsx',
        properties: [{ name: 'mode', type: 'SelectMode', kind: 'value' }],
      },
      {
        component: 'select',
        declaration: 'DebounceSelectProps',
        sourceFile: 'components/select/demo/select-users.tsx',
        properties: [{ name: 'fetchOptions', type: 'FetchOptions', kind: 'callback' }],
      },
    ],
  }, {
    components: [{ component: 'select', parameters: [{ name: 'Mode', type: 'SelectMode', optional: true }] }],
  });

  assert.deepEqual(result.components[0].declarations, ['SelectProps']);
  assert.deepEqual(result.components[0].props.map(property => property.reactProp), ['mode']);
  assert.equal(result.summary.missing, 0);
});

test('applies semantic aliases only in their declared component scope', () => {
  const result = mapReactApiToBlazor({
    props: [{
      component: 'progress',
      declaration: 'ProgressProps',
      properties: [{ name: 'railColor', type: 'string', kind: 'value' }],
    }],
  }, {
    components: [{ component: 'progress', parameters: [{ name: 'TrailColor', type: 'string', optional: true }] }],
  });
  assert.equal(result.components[0].props[0].status, 'alias');
  assert.equal(result.components[0].props[0].blazorParameter, 'TrailColor');
});

test('maps controlled visibility and open-state callbacks to Blazor counterparts', () => {
  const result = mapReactApiToBlazor({
    props: [
      { component: 'drawer', declaration: 'DrawerProps', properties: [{ name: 'open', type: 'boolean', kind: 'value' }] },
      { component: 'modal', declaration: 'ModalProps', properties: [{ name: 'open', type: 'boolean', kind: 'value' }] },
      { component: 'select', declaration: 'SelectProps', properties: [{ name: 'onOpenChange', type: '(open: boolean) => void', kind: 'callback' }] },
    ],
  }, {
    components: [
      { component: 'drawer', parameters: [{ name: 'Visible', type: 'bool', optional: true }] },
      { component: 'modal', parameters: [{ name: 'Visible', type: 'bool', optional: true }] },
      { component: 'select', parameters: [{ name: 'OpenChanged', type: 'EventCallback<bool>', optional: true }] },
    ],
  });
  assert.deepEqual(result.components.flatMap(c => c.props.map(p => [p.status, p.blazorParameter])), [
    ['alias', 'Visible'], ['alias', 'Visible'], ['alias', 'OpenChanged'],
  ]);
});

test('maps established component API renames without global name guessing', () => {
  const result = mapReactApiToBlazor({
    props: [
      { component: 'alert', declaration: 'AlertProps', properties: [{ name: 'title', type: 'ReactNode', kind: 'value' }, { name: 'isClosable', type: 'boolean', kind: 'value' }] },
      { component: 'button', declaration: 'ButtonProps', properties: [{ name: 'href', type: 'string', kind: 'value' }] },
      { component: 'form', declaration: 'FormItemProps', properties: [{ name: 'isRequired', type: 'boolean', kind: 'value' }] },
    ],
  }, {
    components: [
      { component: 'alert', parameters: [{ name: 'Message', type: 'string', optional: true }, { name: 'Closable', type: 'bool', optional: true }] },
      { component: 'button', parameters: [{ name: 'Url', type: 'string', optional: true }] },
      { component: 'form', parameters: [{ name: 'Required', type: 'bool', optional: true }] },
    ],
  });
  assert.deepEqual(result.components.flatMap(c => c.props.map(p => p.blazorParameter)), ['Message', 'Closable', 'Url', 'Required']);
});

test('maps Select onChange to mode-specific value callbacks', () => {
  const result = mapReactApiToBlazor({
    props: [{
      component: 'select',
      declaration: 'SelectProps',
      properties: [{ name: 'onChange', type: '(value, option) => void', kind: 'callback' }],
    }],
  }, {
    components: [{
      component: 'select',
      parameters: [
        { name: 'ValueChanged', type: 'EventCallback<TItemValue>' },
        { name: 'ValuesChanged', type: 'EventCallback<IEnumerable<TItemValue>>' },
      ],
    }],
  });

  assert.equal(result.components[0].props[0].status, 'alias');
  assert.equal(result.components[0].props[0].blazorParameter, 'ValueChanged');
  assert.match(result.components[0].props[0].shapeNote, /ValueChanged.*ValuesChanged/);
});

test('maps TreeSelect React names to typed Blazor selection and tree APIs', () => {
  const result = mapReactApiToBlazor({
    props: [{
      component: 'tree-select',
      declaration: 'TreeSelectProps',
      properties: [
        { name: 'showSearch', type: 'boolean | object', kind: 'value' },
        { name: 'onChange', type: '(value, label, extra) => void', kind: 'callback' },
        { name: 'treeData', type: 'DataNode[]', kind: 'value' },
        { name: 'loadData', type: '(node) => Promise<void>', kind: 'callback' },
        { name: 'treeExpandedKeys', type: 'string[]', kind: 'value' },
        { name: 'onTreeExpand', type: '(keys, node, expanded) => void', kind: 'callback' },
        { name: 'switcherIcon', type: 'ReactNode', kind: 'value' },
        { name: 'treeIcon', type: 'boolean', kind: 'value' },
        { name: 'showArrow', type: 'boolean', kind: 'value' },
        { name: 'treeLine', type: 'boolean | object', kind: 'value' },
      ],
    }],
  }, {
    components: [{
      component: 'tree-select',
      parameters: [
        { name: 'EnableSearch', type: 'bool' },
        { name: 'ValueChanged', type: 'EventCallback<TItemValue>' },
        { name: 'ValuesChanged', type: 'EventCallback<IEnumerable<TItemValue>>' },
        { name: 'DataSource', type: 'IEnumerable<TItem>' },
        { name: 'OnNodeLoadDelayAsync', type: 'EventCallback<TreeEventArgs<TItem>>' },
        { name: 'ExpandedKeys', type: 'string[]' },
        { name: 'OnExpand', type: 'EventCallback<(string[], TreeNode<TItem>, bool)>' },
        { name: 'SwitcherIcon', type: 'string' },
        { name: 'ShowIcon', type: 'bool' },
        { name: 'ShowArrowIcon', type: 'bool' },
        { name: 'ShowTreeLine', type: 'bool' },
      ],
    }],
  });

  const props = result.components[0].props;
  assert.deepEqual(props.map(prop => [prop.status, prop.blazorParameter]), [
    ['alias', 'EnableSearch'],
    ['alias', 'ValueChanged'],
    ['alias', 'DataSource'],
    ['alias', 'OnNodeLoadDelayAsync'],
    ['alias', 'ExpandedKeys'],
    ['alias', 'OnExpand'],
    ['exact', 'SwitcherIcon'],
    ['alias', 'ShowIcon'],
    ['alias', 'ShowArrowIcon'],
    ['alias', 'ShowTreeLine'],
  ]);
  assert.match(props[0].shapeNote, /configuration object/i);
  assert.match(props[1].shapeNote, /ValuesChanged/);
  assert.match(props[9].shapeNote, /ShowLeafIcon/);
  assert.match(props[5].shapeNote, /TreeNode/);
  assert.match(props[6].shapeNote, /SwitcherIconTemplate/);
});

test('maps Upload picker, paste and drop behavior while preserving showUploadList shape', () => {
  const result = mapReactApiToBlazor({
    props: [{
      component: 'upload',
      declaration: 'UploadProps',
      properties: [
        { name: 'openFileDialogOnClick', type: 'boolean', kind: 'value' },
        { name: 'pastable', type: 'boolean', kind: 'value' },
        { name: 'onDrop', type: '(event) => void', kind: 'callback' },
        { name: 'showUploadList', type: 'boolean | object', kind: 'value' },
        { name: 'customRequest', type: '(options) => void', kind: 'callback' },
      ],
    }],
  }, {
    components: [{
      component: 'upload',
      parameters: [
        { name: 'OpenFileDialogOnClick', type: 'bool' },
        { name: 'Pastable', type: 'bool' },
        { name: 'OnDrop', type: 'EventCallback<DragEventArgs>' },
        { name: 'ShowUploadList', type: 'bool' },
      ],
    }],
  });

  const props = result.components[0].props;
  assert.deepEqual(props.map(prop => [prop.status, prop.blazorParameter]), [
    ['exact', 'OpenFileDialogOnClick'],
    ['exact', 'Pastable'],
    ['shape-difference', 'OnDrop'],
    ['shape-difference', 'ShowUploadList'],
    ['missing', null],
  ]);
  assert.match(props[3].shapeNote, /per-file configuration object/i);
});

test('maps Form tooltip to the typed tooltip config instead of the legacy text parameter', () => {
  const result = mapReactApiToBlazor({ props: [{
    component: 'form',
    declaration: 'FormProps',
    properties: [{ name: 'tooltip', type: 'TooltipProps | undefined', kind: 'value' }],
  }] }, { components: [{
    component: 'form',
    parameters: [
      { name: 'ToolTip', type: 'string' },
      { name: 'TooltipConfig', type: 'FormTooltipConfig' },
    ],
  }] });

  const tooltip = result.components[0].props[0];
  assert.equal(tooltip.blazorParameter, 'TooltipConfig');
  assert.equal(tooltip.status, 'shape-difference');
  assert.equal(tooltip.reason, 'form-tooltip-config-adapter');
});

test('maps React Avatar gap and the grouped max config to Blazor parameters', () => {
  const result = mapReactApiToBlazor({ props: [{
    component: 'avatar',
    declaration: 'AvatarGroupProps',
    sourceFile: 'components/avatar/AvatarGroup.tsx',
    properties: [
      { name: 'gap', type: 'number', kind: 'value' },
      { name: 'max', type: '{ count?: number; style?: CSSProperties; popover?: PopoverProps }', kind: 'value' },
      { name: 'maxPopoverTrigger', type: '"hover" | "focus" | "click"', kind: 'value' },
    ],
  }] }, { components: [{ component: 'avatar', parameters: [
    { name: 'Gap', type: 'int' },
    { name: 'MaxCount', type: 'int' },
    { name: 'MaxPopoverTrigger', type: 'Trigger' },
  ] }] });

  const props = Object.fromEntries(result.components[0].props.map(prop => [prop.reactProp, prop]));
  assert.equal(props.gap.blazorParameter, 'Gap');
  assert.equal(props.max.blazorParameter, 'MaxCount');
  assert.equal(props.max.status, 'shape-difference');
  assert.match(props.max.shapeNote, /MaxStyle.*MaxPopoverPlacement.*MaxPopoverTrigger/);
  assert.equal(props.maxPopoverTrigger.blazorParameter, 'MaxPopoverTrigger');
});

test('maps only public Badge and Ribbon declarations, excluding scroll-number internals', () => {
  const reactApi = {
    props: [
      { component: 'badge', declaration: 'BadgeProps', sourceFile: 'components/badge/Badge.tsx', properties: [{ name: 'count', type: 'ReactNode', kind: 'value' }, { name: 'classNames', type: 'object', kind: 'value' }] },
      { component: 'badge', declaration: 'RibbonProps', sourceFile: 'components/badge/Ribbon.tsx', properties: [{ name: 'placement', type: 'string', kind: 'value' }] },
      { component: 'badge', declaration: 'ScrollNumberProps', sourceFile: 'components/badge/ScrollNumber.tsx', properties: [{ name: 'motionClassName', type: 'string', kind: 'value' }] },
    ],
  };
  const blazorApi = { components: [{ component: 'badge', parameters: [{ name: 'Count', type: 'int?' }, { name: 'ClassNames', type: 'IReadOnlyDictionary<string,string>' }, { name: 'Placement', type: 'string' }] }] };
  const badge = mapReactApiToBlazor(reactApi, blazorApi).components.find(item => item.component === 'badge');
  assert.deepEqual(badge.declarations, ['BadgeProps', 'RibbonProps']);
  assert.equal(badge.props.some(item => item.reactProp === 'motionClassName'), false);
});

test('maps React Tag.CheckableTag onChange to Blazor CheckedChanged in Tag scope', () => {
  const result = mapReactApiToBlazor({
    props: [{
      component: 'tag',
      declaration: 'CheckableTagProps',
      properties: [{ name: 'onChange', type: '(checked: boolean) => void', kind: 'callback' }],
    }],
  }, {
    components: [{ component: 'tag', parameters: [{ name: 'CheckedChanged', type: 'EventCallback<bool>' }] }],
  });

  assert.equal(result.components[0].props[0].status, 'alias');
  assert.equal(result.components[0].props[0].blazorParameter, 'CheckedChanged');
});

test('maps React Table Column.filterOnClose to the Blazor Column API', () => {
  const result = mapReactApiToBlazor({
    props: [{
      component: 'table',
      declaration: 'ColumnProps',
      sourceFile: 'components/table/Column.ts',
      properties: [{ name: 'filterOnClose', type: 'boolean', kind: 'value' }],
    }],
  }, {
    components: [{
      component: 'table',
      parameters: [{ name: 'FilterOnClose', type: 'bool', optional: true }],
    }],
  });

  assert.deepEqual(result.components[0].props[0], {
    reactProp: 'filterOnClose',
    reactType: 'boolean',
    kind: 'value',
    blazorComponent: 'table',
    blazorParameter: 'FilterOnClose',
    blazorType: 'bool',
    blazorReleaseVersion: null,
    status: 'exact',
    reason: 'case-insensitive-name-match',
    shapeNote: null,
  });
});

test('maps React Table Column.onCellClick to the Blazor Column API', () => {
  const result = mapReactApiToBlazor({
    props: [{
      component: 'table',
      declaration: 'ColumnProps',
      sourceFile: 'components/table/Column.ts',
      properties: [{ name: 'onCellClick', type: '(record: RecordType, event: MouseEvent) => void', kind: 'callback' }],
    }],
  }, {
    components: [{ component: 'table', parameters: [{ name: 'OnCellClick', type: 'Func<object, MouseEventArgs, Task>' }] }],
  });

  assert.equal(result.components[0].props[0].status, 'exact');
  assert.equal(result.components[0].props[0].blazorParameter, 'OnCellClick');
  assert.match(result.components[0].props[0].shapeNote, /row record.*MouseEventArgs/i);
});

test('maps React Table summary to the data-aware Blazor Summary template', () => {
  const result = mapReactApiToBlazor({
    props: [{
      component: 'table',
      declaration: 'TableProps',
      sourceFile: 'components/table/interface.ts',
      properties: [{ name: 'summary', type: '(currentData: RecordType[]) => ReactNode', kind: 'callback' }],
    }],
  }, {
    components: [{ component: 'table', parameters: [{ name: 'Summary', type: 'RenderFragment<IEnumerable<TItem>>' }] }],
  });

  assert.equal(result.components[0].props[0].status, 'exact');
  assert.equal(result.components[0].props[0].blazorParameter, 'Summary');
  assert.match(result.components[0].props[0].shapeNote, /currently displayed rows.*summary table rows/i);
});

test('maps React Table expandable.expandIcon to the Blazor custom icon template', () => {
  const result = mapReactApiToBlazor({
    props: [{
      component: 'table',
      declaration: 'TableProps',
      sourceFile: 'components/table/interface.ts',
      properties: [{ name: 'expandIcon', type: '(props: ExpandIconProps<RecordType>) => ReactNode', kind: 'callback' }],
    }],
  }, {
    components: [{ component: 'table', parameters: [{ name: 'ExpandIcon', type: 'RenderFragment<TableExpandIconContext<TItem>>' }] }],
  });

  assert.equal(result.components[0].props[0].status, 'exact');
  assert.equal(result.components[0].props[0].blazorParameter, 'ExpandIcon');
  assert.match(result.components[0].props[0].shapeNote, /row record.*expanded state.*OnExpand/i);
});

test('maps React Table shouldCellUpdate to the per-column record predicate', () => {
  const result = mapReactApiToBlazor({
    props: [{
      component: 'table',
      declaration: 'ColumnProps',
      properties: [{ name: 'shouldCellUpdate', type: '(record: RecordType, prevRecord: RecordType) => boolean', kind: 'callback' }],
    }],
  }, {
    components: [{ component: 'table', parameters: [{ name: 'ShouldCellUpdate', type: 'Func<object, object, bool>', optional: true }] }],
  });

  const [prop] = result.components[0].props;
  assert.equal(prop.blazorParameter, 'ShouldCellUpdate');
  assert.equal(prop.status, 'exact');
  assert.match(prop.shapeNote, /current and previous row records/);
});

test('documents the supported portions of React Table sticky, caption, and onExpand APIs', () => {
  const result = mapReactApiToBlazor({
    props: [{
      component: 'table',
      declaration: 'TableProps',
      properties: [
        { name: 'sticky', type: 'boolean | TableSticky', kind: 'value' },
        { name: 'caption', type: 'ReactNode', kind: 'value' },
        { name: 'onExpand', type: '(expanded: boolean, record: RecordType) => void', kind: 'callback' },
        { name: 'childrenColumnName', type: 'string', kind: 'value' },
      ],
    }],
  }, {
    components: [{
      component: 'table',
      parameters: [
        { name: 'Sticky', type: 'bool' },
        { name: 'Caption', type: 'RenderFragment' },
        { name: 'OnExpand', type: 'EventCallback<RowData<TItem>>' },
        { name: 'ChildrenColumnName', type: 'string' },
      ],
    }],
  });

  const [sticky, caption, onExpand, childrenColumnName] = result.components[0].props;
  assert.equal(sticky.blazorParameter, 'Sticky');
  assert.match(sticky.shapeNote, /StickyOffsetHeader.*StickyOffsetScroll.*StickyContainer/);
  assert.match(sticky.shapeNote, /getContainer maps to the StickyContainer ElementReference/);
  assert.match(caption.shapeNote, /native table caption/);
  assert.match(onExpand.shapeNote, /record and expanded state/);
  assert.equal(childrenColumnName.blazorParameter, 'ChildrenColumnName');
  assert.match(childrenColumnName.shapeNote, /TreeChildren accessor takes precedence/);
});

test('maps React Table filterResetToDefaultFilteredValue to the Blazor Column API', () => {
  const result = mapReactApiToBlazor(
    { props: [{ component: 'table', declaration: 'ColumnProps', sourceFile: 'components/table/Column.ts', properties: [{ name: 'filterResetToDefaultFilteredValue', type: 'boolean', kind: 'value' }] }] },
    { components: [{ component: 'table', parameters: [{ name: 'FilterResetToDefaultFilteredValue', type: 'bool' }] }] },
  );

  assert.deepEqual(result.components[0].props[0], {
    reactProp: 'filterResetToDefaultFilteredValue',
    reactType: 'boolean',
    kind: 'value',
    blazorComponent: 'table',
    blazorParameter: 'FilterResetToDefaultFilteredValue',
    blazorType: 'bool',
    blazorReleaseVersion: null,
    status: 'exact',
    reason: 'case-insensitive-name-match',
    shapeNote: null,
  });
});

test('maps controlled React Table filteredValue to the Blazor binding API', () => {
  const result = mapReactApiToBlazor({
    props: [{
      component: 'table',
      declaration: 'ColumnProps',
      sourceFile: 'components/table/interface.ts',
      properties: [{ name: 'filteredValue', type: 'FilterValue[] | null', kind: 'value' }],
    }],
  }, {
    components: [{
      component: 'table',
      parameters: [
        { name: 'FilteredValue', type: 'IEnumerable', optional: true, releaseVersion: '1.7.0' },
        { name: 'FilteredValueChanged', type: 'EventCallback<IEnumerable>', optional: true, releaseVersion: '1.7.0' },
      ],
    }],
  });

  assert.equal(result.components[0].props[0].status, 'exact');
  assert.equal(result.components[0].props[0].blazorParameter, 'FilteredValue');
  assert.match(result.components[0].props[0].shapeNote, /two-way binding/);
});

test('maps controlled React Table expandedRowKeys to the Blazor binding API', () => {
  const result = mapReactApiToBlazor({
    props: [{
      component: 'table',
      declaration: 'TableProps',
      sourceFile: 'components/table/interface.ts',
      properties: [{ name: 'expandedRowKeys', type: 'Key[]', kind: 'value' }],
    }],
  }, {
    components: [{
      component: 'table',
      parameters: [
        { name: 'ExpandedRowKeys', type: 'IEnumerable<string>', optional: true, releaseVersion: '1.7.0' },
        { name: 'ExpandedRowKeysChanged', type: 'EventCallback<IEnumerable<string>>', optional: true, releaseVersion: '1.7.0' },
      ],
    }],
  });

  assert.equal(result.components[0].props[0].status, 'exact');
  assert.equal(result.components[0].props[0].blazorParameter, 'ExpandedRowKeys');
  assert.match(result.components[0].props[0].shapeNote, /OnExpandedRowsChange.*ExpandedRowKeysChanged/);
});

test('documents flattened React Table expandable options including forceRender', () => {
  const result = mapReactApiToBlazor({
    props: [{
      component: 'table',
      declaration: 'TableProps',
      sourceFile: 'components/table/interface.ts',
      properties: [{ name: 'expandable', type: 'ExpandableConfig<RecordType>', kind: 'value' }],
    }],
  }, { components: [{ component: 'table', parameters: [] }] });

  assert.match(result.components[0].props[0].shapeNote, /forceRender.*ForceRender/);
  assert.match(result.components[0].props[0].shapeNote, /expandedRowRender.*ExpandTemplate/);
});

test('maps React Table filter dropdown open change callback', () => {
  const result = mapReactApiToBlazor({
    props: [{
      component: 'table',
      declaration: 'ColumnProps',
      sourceFile: 'components/table/interface.ts',
      properties: [{ name: 'onFilterDropdownOpenChange', type: '(open: boolean) => void', kind: 'callback' }],
    }],
  }, {
    components: [{ component: 'table', parameters: [{ name: 'OnFilterDropdownOpenChange', type: 'EventCallback<bool>', optional: true, releaseVersion: '1.7.0' }] }],
  });

  assert.deepEqual(result.components[0].props[0], {
    reactProp: 'onFilterDropdownOpenChange',
    reactType: '(open: boolean) => void',
    kind: 'callback',
    blazorComponent: 'table',
    blazorParameter: 'OnFilterDropdownOpenChange',
    blazorType: 'EventCallback<bool>',
    blazorReleaseVersion: '1.7.0',
    status: 'exact',
    reason: 'case-insensitive-name-match',
    shapeNote: null,
  });
});

test('maps React Table filterDropdownProps to the popup options object', () => {
  const result = mapReactApiToBlazor({
    props: [{
      component: 'table',
      declaration: 'ColumnProps',
      sourceFile: 'components/table/interface.ts',
      properties: [{ name: 'filterDropdownProps', type: 'CoverableDropdownProps', kind: 'value' }],
    }],
  }, {
    components: [{
      component: 'table',
      parameters: [{ name: 'FilterDropdownProps', type: 'TableFilterDropdownOptions' }],
    }],
  });

  const prop = result.components[0].props[0];
  assert.equal(prop.blazorParameter, 'FilterDropdownProps');
  assert.equal(prop.blazorType, 'TableFilterDropdownOptions');
  assert.equal(prop.status, 'exact');
  assert.match(prop.shapeNote, /placement, arrow, overflow adjustment/);
});

test('maps controlled React Table sortOrder to SortOrder with enum shape note', () => {
  const result = mapReactApiToBlazor({
    props: [{
      component: 'table',
      declaration: 'ColumnProps',
      sourceFile: 'components/table/interface.ts',
      properties: [{ name: 'sortOrder', type: 'SortOrder | undefined', kind: 'value' }],
    }],
  }, {
    components: [{ component: 'table', parameters: [{ name: 'SortOrder', type: 'SortDirection?', optional: true, releaseVersion: '1.7.0' }] }],
  });

  assert.equal(result.components[0].props[0].status, 'exact');
  assert.equal(result.components[0].props[0].blazorParameter, 'SortOrder');
  assert.equal(result.components[0].props[0].blazorReleaseVersion, '1.7.0');
  assert.match(result.components[0].props[0].shapeNote, /SortDirection\.Ascending.*SortDirection\.Descending.*SortDirection\.None/);
});

test('maps the React TimePicker API to the inherited Blazor DatePicker surface', () => {
  const result = mapReactApiToBlazor({
    props: [{
      component: 'time-picker',
      declaration: 'TimePickerProps',
      properties: [{ name: 'use12Hours', type: 'boolean', kind: 'value' }],
    }],
  }, {
    components: [{ component: 'date-picker', parameters: [{ name: 'Use12Hours', type: 'bool' }] }],
  });

  assert.equal(result.components[0].status, 'mapped');
  assert.equal(result.components[0].blazorComponent, 'date-picker');
  assert.equal(result.components[0].props[0].status, 'exact');
  assert.equal(result.components[0].props[0].blazorParameter, 'Use12Hours');
});

test('maps only public React Table props and column declarations', () => {
  const result = mapReactApiToBlazor({
    props: [
      { component: 'table', declaration: 'TableProps', sourceFile: 'components/table/InternalTable.tsx', properties: [{ name: 'dataSource', type: 'Record[]', kind: 'value' }] },
      { component: 'table', declaration: 'ColumnProps', sourceFile: 'components/table/Column.ts', properties: [{ name: 'filterOnClose', type: 'boolean', kind: 'value' }] },
      { component: 'table', declaration: 'FilterDropdownProps', sourceFile: 'components/table/hooks/useFilter/FilterDropdown.tsx', properties: [{ name: 'confirm', type: '() => void', kind: 'callback' }] },
      { component: 'table', declaration: 'SorterTooltipProps', sourceFile: 'components/table/interface.ts', properties: [{ name: 'target', type: 'string', kind: 'value' }] },
    ],
  }, {
    components: [{ component: 'table', parameters: [{ name: 'DataSource', type: 'IEnumerable<T>' }, { name: 'FilterOnClose', type: 'bool' }] }],
  });

  assert.deepEqual(result.components[0].declarations, ['TableProps', 'ColumnProps']);
  assert.deepEqual(result.components[0].props.map(property => property.reactProp), ['dataSource', 'filterOnClose']);
});

test('maps only the exported React SelectProps declaration', () => {
  const result = mapReactApiToBlazor({
    props: [
      { component: 'select', declaration: 'InternalSelectProps', sourceFile: 'components/select/index.tsx', properties: [{ name: 'getInputElement', type: '() => ReactElement', kind: 'callback' }] },
      { component: 'select', declaration: 'SelectProps', sourceFile: 'components/select/index.tsx', properties: [{ name: 'open', type: 'boolean', kind: 'value' }] },
    ],
  }, {
    components: [{ component: 'select', parameters: [{ name: 'Open', type: 'bool' }] }],
  });

  assert.deepEqual(result.components[0].declarations, ['SelectProps']);
  assert.deepEqual(result.components[0].props.map(property => property.reactProp), ['open']);
  assert.equal(result.components[0].props[0].status, 'exact');
});

test('documents the React Select showSearch config shape mapping', () => {
  const result = mapReactApiToBlazor({
    props: [{
      component: 'select',
      declaration: 'SelectProps',
      properties: [{ name: 'showSearch', type: 'boolean | SearchConfig', kind: 'value' }],
    }],
  }, {
    components: [{ component: 'select', parameters: [{ name: 'ShowSearch', type: 'OneOf<bool?, SelectShowSearchOptions>' }] }],
  });

  assert.equal(result.components[0].props[0].status, 'exact');
  assert.match(result.components[0].props[0].shapeNote, /SelectShowSearchOptions.*SearchIcon/);
});

test('maps React ColorPicker popup options to the shared Popover configuration', () => {
  const result = mapReactApiToBlazor({ props: [{
    component: 'color-picker',
    declaration: 'ColorPickerProps',
    properties: [
      { name: 'onOpenChange', type: '(open: boolean) => void', kind: 'callback' },
      { name: 'onChange', type: '(color: AggregationColor) => void', kind: 'callback' },
      { name: 'defaultValue', type: 'ColorValueType', kind: 'value' },
      { name: 'arrow', type: 'boolean | { pointAtCenter?: boolean }', kind: 'value' },
      { name: 'placement', type: 'TooltipPlacement', kind: 'value' },
      { name: 'destroyOnHidden', type: 'boolean', kind: 'value' },
      { name: 'showText', type: 'boolean | ((color: AggregationColor) => ReactNode)', kind: 'callback' },
    ],
  }] }, { components: [{
    component: 'color-picker',
    parameters: [
      { name: 'OpenChanged', type: 'EventCallback<bool>' },
      { name: 'ValueChanged', type: 'EventCallback<string>' },
      { name: 'Value', type: 'string' },
      { name: 'Arrow', type: 'bool' },
      { name: 'ArrowPointAtCenter', type: 'bool' },
      { name: 'Placement', type: 'Placement' },
      { name: 'DestroyOnHidden', type: 'bool' },
      { name: 'ShowText', type: 'bool' },
      { name: 'ShowTextFormatter', type: 'Func<string, string>' },
    ],
  }] });

  const props = Object.fromEntries(result.components[0].props.map(prop => [prop.reactProp, prop]));
  assert.equal(props.onOpenChange.blazorParameter, 'OpenChanged');
  assert.equal(props.onChange.blazorParameter, 'ValueChanged');
  assert.match(props.onChange.shapeNote, /formatted color string/);
  assert.equal(props.defaultValue.blazorParameter, 'Value');
  assert.equal(props.arrow.blazorParameter, 'Arrow');
  assert.match(props.arrow.shapeNote, /ArrowPointAtCenter/);
  assert.equal(props.placement.blazorParameter, 'Placement');
  assert.equal(props.destroyOnHidden.blazorParameter, 'DestroyOnHidden');
  assert.match(props.destroyOnHidden.shapeNote, /default to false/);
  assert.equal(props.showText.blazorParameter, 'ShowText');
  assert.equal(props.showText.status, 'shape-difference');
  assert.match(props.showText.shapeNote, /ShowTextFormatter/);
});

test('maps Card rootClassName and records semantic callback shape differences', () => {
  const result = mapReactApiToBlazor({ props: [{
    component: 'card',
    declaration: 'CardProps',
    properties: [
      { name: 'rootClassName', type: 'string', kind: 'value' },
      { name: 'classNames', type: 'SemanticClassNames | ((info) => SemanticClassNames)', kind: 'callback' },
      { name: 'styles', type: 'SemanticStyles | ((info) => SemanticStyles)', kind: 'callback' },
      { name: 'tabList', type: 'CardTabListType[]', kind: 'value' },
      { name: 'tabBarExtraContent', type: 'TabBarExtraContent', kind: 'value' },
      { name: 'onTabChange', type: '(key: string) => void', kind: 'callback' },
      { name: 'activeTabKey', type: 'string', kind: 'value' },
      { name: 'defaultActiveTabKey', type: 'string', kind: 'value' },
      { name: 'tabProps', type: 'TabsProps', kind: 'value' },
    ],
  }] }, { components: [{
    component: 'card',
    parameters: [
      { name: 'RootClassName', type: 'string' },
      { name: 'ClassNames', type: 'IReadOnlyDictionary<string, string>' },
      { name: 'Styles', type: 'IReadOnlyDictionary<string, string>' },
      { name: 'TabList', type: 'IReadOnlyList<CardTabListItem>' },
      { name: 'TabBarExtraContent', type: 'RenderFragment' },
      { name: 'OnTabChange', type: 'EventCallback<string>' },
      { name: 'ActiveTabKey', type: 'string' },
      { name: 'DefaultActiveTabKey', type: 'string' },
      { name: 'TabProps', type: 'CardTabsOptions' },
    ],
  }] });

  const props = Object.fromEntries(result.components[0].props.map(prop => [prop.reactProp, prop]));
  assert.equal(props.rootClassName.blazorParameter, 'RootClassName');
  assert.match(props.classNames.shapeNote, /callbacks receiving the Card instance/);
  assert.match(props.styles.shapeNote, /callbacks receiving the Card instance/);
  assert.equal(props.tabList.blazorParameter, 'TabList');
  assert.equal(props.tabList.status, 'shape-difference');
  assert.equal(props.tabBarExtraContent.blazorParameter, 'TabBarExtraContent');
  assert.match(props.tabBarExtraContent.shapeNote, /left\/right object/);
  assert.equal(props.onTabChange.blazorParameter, 'OnTabChange');
  assert.equal(props.activeTabKey.blazorParameter, 'ActiveTabKey');
  assert.equal(props.defaultActiveTabKey.blazorParameter, 'DefaultActiveTabKey');
  assert.equal(props.tabProps.blazorParameter, 'TabProps');
  assert.equal(props.tabProps.status, 'shape-difference');
});

test('maps Carousel rootClassName and Slick controls to public Blazor parameters', () => {
  const result = mapReactApiToBlazor({ props: [{
    component: 'carousel',
    declaration: 'CarouselProps',
    properties: [
      { name: 'rootClassName', type: 'string | undefined', kind: 'value' },
      { name: 'vertical', type: 'boolean | undefined', kind: 'value' },
      { name: 'initialSlide', type: 'number | undefined', kind: 'value' },
      { name: 'adaptiveHeight', type: 'boolean | undefined', kind: 'value' },
      { name: 'waitForAnimate', type: 'boolean | undefined', kind: 'value' },
      { name: 'slidesToShow', type: 'number | undefined', kind: 'value' },
      { name: 'slidesToScroll', type: 'number | undefined', kind: 'value' },
      { name: 'draggable', type: 'boolean | undefined', kind: 'value' },
      { name: 'swipe', type: 'boolean | undefined', kind: 'value' },
      { name: 'dots', type: 'boolean | { className?: string | undefined; } | undefined', kind: 'value' },
    ],
  }] }, { components: [{
    component: 'carousel',
    parameters: [
      { name: 'RootClassName', type: 'string', releaseVersion: '6.7.0' },
      { name: 'Vertical', type: 'bool', releaseVersion: '6.7.0' },
      { name: 'InitialSlide', type: 'int', releaseVersion: '6.7.0' },
      { name: 'AdaptiveHeight', type: 'bool', releaseVersion: '6.7.0' },
      { name: 'WaitForAnimate', type: 'bool', releaseVersion: '6.7.0' },
      { name: 'SlidesToShow', type: 'int', releaseVersion: '6.7.0' },
      { name: 'SlidesToScroll', type: 'int', releaseVersion: '6.7.0' },
      { name: 'Draggable', type: 'bool', releaseVersion: '6.7.0' },
      { name: 'Swipe', type: 'bool', releaseVersion: '6.7.0' },
      { name: 'Dots', type: 'OneOf<bool, CarouselDotsOptions>' },
    ],
  }] });

  const prop = result.components[0].props[0];
  assert.equal(prop.blazorParameter, 'RootClassName');
  assert.equal(prop.blazorReleaseVersion, '6.7.0');
  assert.equal(prop.status, 'exact');
  assert.equal(result.components[0].props[1].blazorParameter, 'Vertical');
  assert.equal(result.components[0].props[1].status, 'exact');
  assert.equal(result.components[0].props[2].blazorParameter, 'InitialSlide');
  assert.equal(result.components[0].props[2].status, 'exact');
  assert.equal(result.components[0].props[3].blazorParameter, 'AdaptiveHeight');
  assert.equal(result.components[0].props[3].status, 'exact');
  assert.equal(result.components[0].props[4].blazorParameter, 'WaitForAnimate');
  assert.equal(result.components[0].props[4].status, 'exact');
  assert.equal(result.components[0].props[5].blazorParameter, 'SlidesToShow');
  assert.equal(result.components[0].props[5].status, 'exact');
  assert.equal(result.components[0].props[6].blazorParameter, 'SlidesToScroll');
  assert.equal(result.components[0].props[6].status, 'exact');
  assert.equal(result.components[0].props[7].blazorParameter, 'Draggable');
  assert.equal(result.components[0].props[7].status, 'exact');
  assert.equal(result.components[0].props[8].blazorParameter, 'Swipe');
  assert.equal(result.components[0].props[8].status, 'exact');
  assert.equal(result.components[0].props[9].blazorParameter, 'Dots');
  assert.equal(result.components[0].props[9].status, 'exact');
  assert.match(result.components[0].props[9].shapeNote, /CarouselDotsOptions.ClassName/);
});
