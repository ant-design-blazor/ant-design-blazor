#!/usr/bin/env node

import fs from 'node:fs';
import path from 'node:path';

const [reactApiPath = 'docs/antd-v6/react-api.json', blazorApiPath = 'docs/antd-v6/blazor-api.json', outputPath = 'docs/antd-v6/react-to-blazor-api-map.json'] = process.argv.slice(2);

// These are deliberate API translations. They are not heuristics and must not
// be used to remove or rewrite a React scenario from the canonical React IR.
const aliases = new Map([
  ['children', 'ChildContent'],
  ['className', 'Class'],
  ['onClick', 'OnClick'],
  ['onChange', 'OnChange'],
  ['onBlur', 'OnBlur'],
  ['onFocus', 'OnFocus'],
  ['onMouseEnter', 'OnMouseEnter'],
  ['onMouseLeave', 'OnMouseLeave'],
]);

// Component-scoped aliases are used only where the React and Blazor APIs have
// the same semantic field but different established names. Keeping these
// scoped prevents a name such as `isActive` from being applied to unrelated
// components.
const scopedAliases = new Map([
  ['notification:props', 'AdditionalAttributes'],
  ['collapse:isActive', 'Active'],
  ['alert:title', 'Message'],
  ['alert:isClosable', 'Closable'],
  ['button:href', 'Url'],
  ['form:isRequired', 'Required'],
  ['form:tooltip', 'TooltipConfig'],
  ['form:initialValues', 'InitialValues'],
  ['form-item:tooltip', 'TooltipConfig'],
  ['progress:railColor', 'TrailColor'],
  ['drawer:open', 'Visible'],
  ['modal:open', 'Visible'],
  ['select:onOpenChange', 'OpenChanged'],
  ['select:onChange', 'ValueChanged'],
  ['tree-select:onOpenChange', 'OpenChanged'],
  ['tree-select:onPopupVisibleChange', 'OpenChanged'],
  ['tree-select:onChange', 'ValueChanged'],
  ['tree-select:showSearch', 'EnableSearch'],
  ['tree-select:popupMatchSelectWidth', 'DropdownMatchSelectWidth'],
  ['tree-select:loadData', 'OnNodeLoadDelayAsync'],
  ['tree-select:treeData', 'DataSource'],
  ['tree-select:treeExpandedKeys', 'ExpandedKeys'],
  ['tree-select:onTreeExpand', 'OnExpand'],
  ['tree-select:switcherIcon', 'SwitcherIcon'],
  ['tree-select:treeIcon', 'ShowIcon'],
  ['tree-select:showArrow', 'ShowArrowIcon'],
  ['upload:openFileDialogOnClick', 'OpenFileDialogOnClick'],
  ['upload:pastable', 'Pastable'],
  ['upload:onDrop', 'OnDrop'],
  ['tree-select:treeLine', 'ShowTreeLine'],
  ['tree-select:treeTitleRender', 'TitleTemplate'],
  ['select:popupStyle', 'DropdownStyle'],
  ['table:render', 'CellRender'],
  ['table:shouldCellUpdate', 'ShouldCellUpdate'],
  ['table:onCellClick', 'OnCellClick'],
  ['table:expandedRowRender', 'ExpandTemplate'],
  ['color-picker:onOpenChange', 'OpenChanged'],
  ['color-picker:destroyTooltipOnHide', 'DestroyOnHidden'],
  ['color-picker:destroyOnHidden', 'DestroyOnHidden'],
  ['color-picker:onChange', 'ValueChanged'],
  ['color-picker:defaultValue', 'Value'],
  ['color-picker:rootClassName', 'Class'],
  ['color-picker:onFormatChange', 'FormatChanged'],
  ['tag:onChange', 'CheckedChanged'],
  ['flex:flex', 'FlexValue'],
  ['badge:rootClassName', 'RootClassName'],
  ['calendar:rootClassName', 'RootClassName'],
  ['card:rootClassName', 'RootClassName'],
  ['card:tabList', 'TabList'],
  ['card:tabBarExtraContent', 'TabBarExtraContent'],
  ['card:onTabChange', 'OnTabChange'],
  ['card:activeTabKey', 'ActiveTabKey'],
  ['card:defaultActiveTabKey', 'DefaultActiveTabKey'],
  ['card:tabProps', 'TabProps'],
]);

// React has a separate TimePicker type, while the Blazor TimePicker inherits
// the DatePicker parameter surface and is inventoried under that base type.
const componentAliases = new Map([
  ['timepicker', 'date-picker'],
]);

// Some component folders also declare private hook/overlay contracts that are
// discovered by the canonical React type extractor. They are useful in the
// source IR but are not props accepted by the public component. Restrict these
// components to the declarations exported by their public entry point.
const componentPublicDeclarations = new Map([
  ['badge', new Set(['BadgeProps', 'RibbonProps'])],
  ['select', new Set(['SelectProps'])],
  ['table', new Set(['TableProps', 'ColumnProps', 'ColumnGroupProps'])],
  ['upload', new Set(['UploadProps', 'DraggerProps'])],
]);

// Same-name properties can still expose a different subset or shape. Keep
// these cases visible in the generated inventory instead of implying that a
// casing match means full API parity.
const scopedShapeNotes = new Map([
  ['tag:icon', 'React accepts any ReactNode; Blazor supports named Icon strings and IconTemplate RenderFragments.'],
  ['tag:classNames', 'React accepts semantic slot objects or callbacks receiving { props }; Blazor exposes dictionaries and callbacks receiving the Tag or CheckableTagGroup instance.'],
  ['tag:styles', 'React accepts semantic style objects or callbacks receiving { props }; Blazor exposes dictionaries and callbacks receiving the Tag or CheckableTagGroup instance.'],
  ['tag:options', 'React options accept string or number values and ReactNode labels; Blazor CheckableTagOption currently uses string values and string labels.'],
  ['tag:defaultValue', 'React values support strings, numbers, and arrays of either; Blazor supports string values or IReadOnlyList<string>.'],
  ['tag:onChange', 'CheckableTag.onChange maps to CheckedChanged; CheckableTagGroup uses ValueChanged or ValuesChanged depending on Multiple.'],
  ['dropdown:menu', 'Blazor DropdownMenuOptions supports data-driven items, groups, submenus, selection, activeKey, icons, state, and click callbacks; verify remaining React MenuProps fields separately.'],
  ['dropdown:getPopupContainer', 'Blazor accepts Func<ElementReference, ElementReference> to select the popup parent; the callback intent matches React, with Blazor DOM-reference types.'],
  ['dropdown:align', 'React accepts rc-trigger AlignType (points, offset, targetOffset, and overflow); Blazor currently exposes Placement and scalar offsets, so arbitrary alignment objects are not yet represented.'],
  ['dropdown:autoFocus', 'React focuses the popup menu when opened; Blazor does not yet provide equivalent popup focus management.'],
  ['button:classNames', 'React classNames accepts an object or a callback; Blazor exposes the object as ClassNames and the callback as ClassNamesFunc receiving the current Button instance.'],
  ['button:styles', 'React styles accepts an object or a callback; Blazor exposes the object as Styles and the callback as StylesFunc receiving the current Button instance.'],
  ['select:classNames', 'React classNames accepts an object or a props callback; Blazor exposes the semantic dictionary as ClassNames and a ClassNamesFunc callback receiving the current Select instance.'],
  ['select:styles', 'React styles accepts an object or a props callback; Blazor exposes the semantic dictionary as Styles and a StylesFunc callback receiving the current Select instance.'],
  ['select:showSearch', 'React showSearch accepts a boolean or search config object; Blazor accepts the equivalent SelectShowSearchOptions, including SearchIcon for the nested searchIcon field.'],
  ['select:onChange', 'React onChange uses one callback whose value shape depends on mode; Blazor exposes ValueChanged for single mode and ValuesChanged for multiple/tags mode.'],
  ['treeselect:showSearch', 'React showSearch accepts a boolean or configuration object; Blazor maps the enable/disable behavior to EnableSearch and exposes matching, search text, and callback behavior through SearchExpression, SearchValue, and OnSearch.'],
  ['treeselect:onChange', 'React onChange changes its value shape by selection mode; Blazor uses ValueChanged for single selection and ValuesChanged for multiple/checkable selection.'],
  ['treeselect:onOpenChange', 'React onOpenChange reports popup visibility changes; Blazor maps this callback to OpenChanged while Open supplies the controlled state.'],
  ['treeselect:onPopupVisibleChange', 'Legacy popup visibility callback; Blazor maps it to OpenChanged.'],
  ['carousel:dots', 'React supports boolean or an options object with className; Blazor maps the object to CarouselDotsOptions.ClassName and retains DotsClass as a legacy additive parameter.'],
  ['treeselect:popupMatchSelectWidth', 'React accepts boolean or numeric width; Blazor DropdownMatchSelectWidth accepts boolean or CSS width text. React false also disables virtual scrolling, which is not part of this mapped parameter.'],
  ['treeselect:loadData', 'React lazy loading callback maps to OnNodeLoadDelayAsync; Blazor supplies a TreeEventArgs<TItem> context and expects asynchronous completion.'],
  ['treeselect:treeData', 'React treeData maps to DataSource; Blazor additionally requires expressions for key, label, children, and leaf state when the item shape is not the default.'],
  ['treeselect:treeExpandedKeys', 'React controlled expanded keys map to ExpandedKeys and ExpandedKeysChanged for two-way binding.'],
  ['treeselect:onTreeExpand', 'Blazor OnExpand reports the expanded key list, TreeNode<TItem>, and expanded state; React uses node data plus the event.'],
  ['treeselect:switcherIcon', 'Blazor SwitcherIcon accepts an icon type string; arbitrary ReactNode icons map to SwitcherIconTemplate.'],
  ['treeselect:treeIcon', 'React treeIcon maps to the boolean ShowIcon setting; custom node icons use TitleIconTemplate.'],
  ['treeselect:showArrow', 'React showArrow maps to the inherited ShowArrowIcon selector setting.'],
  ['upload:showUploadList', 'React supports a boolean or per-file configuration object; Blazor exposes the list toggle, per-action booleans, and typed icon/extra render fragments as separate parameters.'],
  ['upload:pastable', 'Paste upload can be enabled alongside click-to-select using Pastable; the legacy Trigger=Paste mode remains available.'],
  ['upload:onDrop', 'The callback intent is equivalent; React supplies a SyntheticEvent and Blazor supplies DragEventArgs.'],
  ['avatar:gap', 'React uses gap as the horizontal padding around avatar text; Blazor Gap uses pixel units and defaults to 4.'],
  ['avatar:maxPopoverTrigger', 'Controls the trigger for the overflow-avatar popover; React v6 deprecates this in favor of max.popover.trigger.'],
  ['avatar:max', 'React max combines count, style, and popover settings; Blazor maps count to MaxCount, style to MaxStyle, popover placement to MaxPopoverPlacement, and its trigger to MaxPopoverTrigger.'],
  ['badge:classNames', 'React classNames accepts an object or props callback; Blazor exposes semantic slot dictionaries and callbacks receiving the current Badge or BadgeRibbon instance.'],
  ['badge:styles', 'React styles accepts an object or props callback; Blazor exposes semantic slot dictionaries and callbacks receiving the current Badge or BadgeRibbon instance.'],
  ['calendar:classNames', 'React accepts semantic class objects or a props callback; Blazor exposes slot dictionaries as ClassNames and a ClassNamesFunc callback receiving the current Calendar instance.'],
  ['calendar:styles', 'React accepts semantic style objects or a props callback; Blazor exposes slot dictionaries as Styles and a StylesFunc callback receiving the current Calendar instance.'],
  ['treeselect:treeLine', 'React treeLine accepts boolean or an object configuring leaf icons; Blazor ShowTreeLine is boolean and ShowLeafIcon is configured separately.'],
  ['treeselect:treeTitleRender', 'React title renderer maps to Blazor TitleTemplate with a TreeNode<TItem> context; render-fragment shape differs.'],
  ['treeselect:fieldNames', 'React fieldNames maps conceptually to Blazor ItemLabel, ItemValue, and ChildrenExpression; Blazor uses typed expressions instead of a field-name object.'],
  ['treeselect:treeDataSimpleMode', 'React simple-mode flat tree data has no direct switch in Blazor; supply hierarchical DataSource items and ChildrenExpression.'],
  ['select:prefixCls', 'React prefixCls is supplied through ConfigProvider in Blazor; Select does not expose a per-instance prefix override.'],
  ['select:direction', 'Blazor accepts a per-Select Direction override and inherits ConfigProvider direction when omitted.'],
  ['select:popupStyle', 'React popupStyle is represented by Blazor DropdownStyle.'],
  ['select:showScrollBar', 'rc-select virtual-list scrollbar rendering option; Blazor virtualization does not expose this presentation flag.'],
  ['select:choiceTransitionName', 'rc-select internal choice animation override; Blazor uses the shared component motion tokens.'],
  ['select:animation', 'Legacy rc-trigger animation API; Blazor uses the Overlay motion configuration.'],
  ['select:transitionName', 'Legacy rc-trigger transition API; Blazor uses the Overlay motion configuration.'],
  ['select:popupAlign', 'React rc-trigger alignment object is represented by Placement and overlay boundary adjustment settings in Blazor; arbitrary AlignType offsets are not exposed.'],
  ['select:builtinPlacements', 'React rc-trigger placement map is represented by Blazor Placement; custom placement maps are not exposed.'],
  ['select:showAction', 'Blazor ShowAction accepts the React click/focus trigger names as string values.'],
  ['select:components', 'React virtual-list component injection API has no direct Blazor extension point.'],
  ['select:listItemHeight', 'React virtual-list row height tuning is fixed to the component option height in Blazor.'],
  ['table:sorter', 'React sorter accepts a boolean, comparator, or object with comparator and priority; Blazor splits these into Sortable, SorterCompare, and SorterMultiple.'],
  ['table:sortOrder', 'React sortOrder uses ascend, descend, or null; Blazor uses SortDirection.Ascending, SortDirection.Descending, or SortDirection.None/null. An explicitly supplied SortOrder parameter controls the column, and Table.OnChange reports requested sorting changes.'],
  ['table:filterDropdownProps', 'Blazor FilterDropdownProps exposes TableFilterDropdownOptions for placement, arrow, overflow adjustment, root class, popup container, and popup rendering; visibility is controlled separately by FilterDropdownOpen, FilterDropdownAutoClose, and OnFilterDropdownOpenChange.'],
  ['table:filteredValue', 'React filteredValue maps to Blazor FilteredValue; FilteredValueChanged supports two-way binding, while DefaultFilteredValue remains the uncontrolled initial value.'],
  ['table:shouldCellUpdate', 'Blazor ShouldCellUpdate receives the current and previous row records as object; return false to retain the prior cell content.'],
  ['table:onCellClick', 'React onCellClick receives a typed record and mouse event; Blazor OnCellClick receives the row record as object plus MouseEventArgs because Column is generic over the cell value type.'],
  ['table:dropdownPrefixCls', 'Blazor has no public equivalent for React dropdownPrefixCls; ConfigProvider does not expose prefix customization.'],
  ['table:columns', 'React passes a data array of column configs; Blazor declares columns with Column child components or ColumnDefinitions templates.'],
  ['table:pagination', 'React pagination config is represented by Blazor page parameters and PaginationTemplate; see the Table API mapping notes.'],
  ['table:rowSelection', 'Blazor selection is composed with a <Selection> column (Type, CheckStrictly, GetCheckboxProps, GetTitleCheckboxProps, HideSelectAll, PreserveSelectedRowKeys, ColumnTitle, ColumnTitleTemplate, Selections, and CellRender) plus Table SelectedRows binding and OnSelectAll; Selections accepts true for the built-in select-all-data, invert-current-page, and clear-selection actions, or TableSelectionMenuItem custom actions.'],
  ['table:scroll', 'React scroll.x/y map to Blazor ScrollX/ScrollY string dimensions, and scrollToFirstRowOnChange maps to ScrollToFirstRowOnChange; React x=true and numeric values do not have a direct equivalent.'],
  ['table:prefixCls', 'Blazor has no public equivalent for React prefixCls; ConfigProvider does not expose prefix customization.'],
  ['table:direction', 'React direction is inherited from ConfigProvider direction in Blazor.'],
  ['table:components', 'React can replace internal table elements; Blazor Table has no equivalent component override API.'],
  ['table:expandIcon', 'React expandable.expandIcon maps to Blazor ExpandIcon, a RenderFragment<TableExpandIconContext<TItem>> with the row record, expanded state, and an OnExpand callback.'],
  ['table:summary', 'React summary receives current page data; Blazor Summary receives the currently displayed rows and renders summary table rows as a RenderFragment.'],
  ['table:expandedRowKeys', 'React expandedRowKeys maps to Blazor ExpandedRowKeys; OnExpandedRowsChange reports requested changes and ExpandedRowKeysChanged supports @bind-ExpandedRowKeys. DefaultExpandedRowKeys remains the uncontrolled initial value.'],
  ['table:expandedRowRender', 'React expandedRowRender maps to Blazor ExpandTemplate with RowData context.'],
  ['table:childrenColumnName', 'Maps to Blazor ChildrenColumnName and reads the named public IEnumerable<TItem> property; the existing TreeChildren accessor takes precedence when both are supplied.'],
  ['table:expandable', 'React expandable config is flattened into Blazor parameters: expandedRowRender→ExpandTemplate, forceRender→ForceRender, expandRowByClick→ExpandRowByClick, plus expansion keys, callbacks, and row templates; see the Table API mapping notes.'],
  ['table:sticky', 'Blazor maps sticky enablement and offsets to Sticky, StickyOffsetHeader, and StickyOffsetScroll; React getContainer maps to the StickyContainer ElementReference (browser window by default).'],
  ['table:onExpand', 'Blazor OnExpand receives RowData<TItem>, which exposes the record and expanded state; React receives expanded and record as separate callback arguments.'],
  ['table:caption', 'Blazor renders Caption as a native table caption before the column group and header.'],
  ['table:tailor', 'Low-level rc-table implementation option; it is not part of the Ant Design Table documentation API.'],
  ['table:getContainerWidth', 'Low-level rc-table measurement callback; it is not part of the Ant Design Table documentation API.'],
  ['table:measureRowRender', 'Low-level rc-table measurement renderer; it is not part of the Ant Design Table documentation API.'],
  ['table:render', 'React render maps to Blazor CellRender using a CellData context; callback argument shapes differ.'],
  ['table:onCell', 'The callback intent matches, but React receives record/index and Blazor receives a CellData object.'],
  ['table:onHeaderCell', 'The callback intent matches, but React receives a column and Blazor supplies a parameterless attribute factory.'],
  ['table:footer', 'React footer is a callback receiving current page data; Blazor FooterTemplate has no data argument and Footer is string-valued.'],
  ['table:rowClassName', 'React rowClassName receives record/index; Blazor RowClassName receives a RowData object.'],
  ['table:loading', 'React accepts Spin props as well as a boolean; Blazor Loading currently accepts only a boolean.'],
  ['colorpicker:onOpenChange', 'React onOpenChange maps to Blazor OpenChanged; Open supplies the controlled state.'],
  ['colorpicker:onChange', 'React onChange receives an AggregationColor and a pickColor flag; Blazor ValueChanged emits the formatted color string.'],
  ['colorpicker:defaultValue', 'React defaultValue is uncontrolled initial state; Blazor Value defaults to #1677ff and can be controlled with ValueChanged or @bind-Value.'],
  ['colorpicker:arrow', 'React arrow accepts a boolean or pointAtCenter config; Blazor exposes Arrow and ArrowPointAtCenter separately.'],
  ['colorpicker:autoAdjustOverflow', 'Blazor AutoAdjustOverflow supports the boolean enable/disable behavior; detailed React AdjustOverflow options are not exposed.'],
  ['colorpicker:destroyTooltipOnHide', 'Legacy React destroyTooltipOnHide maps to Blazor DestroyOnHidden; prefer React destroyOnHidden.'],
  ['colorpicker:destroyOnHidden', 'React destroyOnHidden maps to Blazor DestroyOnHidden; both default to false.'],
  ['colorpicker:onFormatChange', 'React onFormatChange maps to Blazor FormatChanged; format is a non-null string in Blazor.'],
  ['colorpicker:showText', 'React showText accepts a boolean or a callback returning ReactNode; Blazor splits these into ShowText and ShowTextFormatter, and the formatter returns string only.'],
  ['colorpicker:rootClassName', 'React rootClassName maps to Blazor Class.'],
  ['form:tooltip', 'React accepts TooltipProps and ReactNode for Form and Form.Item. Blazor maps these to FormTooltipConfig for title templates, icon, placement, arrow, color, and disabled state, while retaining the legacy string ToolTip parameter.'],
  ['form:validateFirst', 'Boolean true stops after the first failing rule. React parallel mode evaluates all rules concurrently and returns the first error; Blazor evaluates its synchronous rules in declaration order and displays only the first error.'],
  ['card:classNames', 'React accepts semantic slot objects or callbacks receiving { props }; Blazor exposes dictionaries and callbacks receiving the Card instance.'],
  ['card:styles', 'React accepts semantic style objects or callbacks receiving { props }; Blazor exposes dictionaries and callbacks receiving the Card instance.'],
  ['segmented:classNames', 'React accepts a semantic slot object or a callback receiving { props }; Blazor exposes ClassNames and ClassNamesFunc, with the callback receiving the current Segmented instance.'],
  ['segmented:styles', 'React accepts a semantic style object or a callback receiving { props }; Blazor exposes Styles and StylesFunc, with the callback receiving the current Segmented instance.'],
  ['card:tabList', 'React accepts CardTabListType items with the rc-tabs tab fields; Blazor CardTabListItem currently exposes Key, Label/Tab, and Disabled.'],
  ['card:tabBarExtraContent', 'React Tabs extra content also accepts a left/right object; Blazor Card exposes one right-side RenderFragment.'],
  ['card:tabProps', 'Blazor CardTabsOptions forwards the supported active state, change callback, animation, alignment, placement, gutter, bar style/class, and indicator options; remaining React TabsProps are not exposed through this wrapper.'],
]);

const normalize = value => value.replace(/[^a-z0-9]/gi, '').toLowerCase();

export function findParameter(componentName, component, reactName) {
  if (normalize(componentName) === 'avatar' && normalize(reactName) === 'max') {
    const parameter = component?.parameters.find(item => item.name === 'MaxCount');
    if (parameter) return { parameter, status: 'shape-difference', reason: 'group-overflow-config-split' };
  }
  if (normalize(componentName) === 'upload' && ['showUploadList', 'onDrop'].includes(reactName)) {
    const parameter = component?.parameters.find(item => normalize(item.name) === normalize(reactName));
    if (parameter) return { parameter, status: 'shape-difference', reason: 'react-config-or-event-shape' };
  }
  if (normalize(componentName) === 'colorpicker' && normalize(reactName) === 'showtext') {
    const parameter = component?.parameters.find(item => item.name === 'ShowText');
    if (parameter) return { parameter, status: 'shape-difference', reason: 'boolean-and-formatter-split' };
  }
  if (normalize(componentName) === 'form' && normalize(reactName) === 'tooltip') {
    const parameter = component?.parameters.find(item => item.name === 'TooltipConfig');
    if (parameter) return { parameter, status: 'shape-difference', reason: 'form-tooltip-config-adapter' };
  }
  if (normalize(componentName) === 'card' && ['tablist', 'tabbarextracontent', 'tabprops'].includes(normalize(reactName))) {
    const parameterName = scopedAliases.get(`${componentName}:${reactName}`);
    const parameter = component?.parameters.find(item => item.name === parameterName);
    if (parameter) return { parameter, status: 'shape-difference', reason: 'card-tabs-wrapper-shape' };
  }
  const exact = component?.parameters.find(parameter => normalize(parameter.name) === normalize(reactName));
  if (exact) return { parameter: exact, status: 'exact', reason: 'case-insensitive-name-match' };

  const alias = scopedAliases.get(`${componentName}:${reactName}`) ?? aliases.get(reactName);
  if (alias) {
    const translated = component?.parameters.find(parameter => parameter.name === alias);
    if (translated) return { parameter: translated, status: 'alias', reason: `explicit-alias:${reactName}->${alias}` };
  }

  return { parameter: null, status: 'missing', reason: alias ? `explicit-alias-not-found:${reactName}->${alias}` : 'no-explicit-mapping' };
}

export function mapReactApiToBlazor(reactApi, blazorApi) {
  const blazorByComponent = new Map(blazorApi.components.map(component => [normalize(component.component), component]));
  const componentRows = new Map();
  for (const declaration of reactApi.props) {
    // Demo-local helpers may be declared inside a component's demo folder, but
    // they are not part of the public component API. Keep them in the canonical
    // React API IR; omit them only from this component-to-component mapping.
    if (/(?:^|\/)demo\//i.test(declaration.sourceFile ?? '')) continue;
    const publicDeclarations = componentPublicDeclarations.get(normalize(declaration.component));
    if (publicDeclarations && !publicDeclarations.has(declaration.declaration)) continue;
    const row = componentRows.get(declaration.component) ?? { component: declaration.component, declarations: [], props: [] };
    row.declarations.push(declaration.declaration);
    for (const property of declaration.properties) {
      if (!row.props.some(existing => existing.name === property.name)) row.props.push(property);
    }
    componentRows.set(declaration.component, row);
  }

  const components = [...componentRows.values()].map(row => {
    const targetComponent = componentAliases.get(normalize(row.component)) ?? row.component;
    const blazorComponent = blazorByComponent.get(normalize(targetComponent));
    const props = row.props.map(property => {
      const mapping = findParameter(row.component, blazorComponent, property.name);
      return {
        reactProp: property.name,
        reactType: property.type,
        kind: property.kind,
        blazorComponent: blazorComponent?.component ?? null,
        blazorParameter: mapping.parameter?.name ?? null,
        blazorType: mapping.parameter?.type ?? null,
        blazorReleaseVersion: mapping.parameter?.releaseVersion ?? null,
        status: blazorComponent ? mapping.status : 'missing-component',
        reason: blazorComponent ? mapping.reason : 'no-blazor-component',
        shapeNote: scopedShapeNotes.get(`${normalize(row.component)}:${property.name}`) ?? null,
      };
    });
    return {
      component: row.component,
      declarations: row.declarations,
      blazorComponent: blazorComponent?.component ?? null,
      status: blazorComponent ? 'mapped' : 'missing-component',
      props,
    };
  });

  const allProps = components.flatMap(component => component.props);
  const summary = {
    reactComponents: components.length,
    reactProps: allProps.length,
    mappedComponents: components.filter(component => component.status === 'mapped').length,
    missingComponents: components.filter(component => component.status === 'missing-component').length,
    exact: allProps.filter(property => property.status === 'exact').length,
    alias: allProps.filter(property => property.status === 'alias').length,
    shapeDifferences: allProps.filter(property => property.shapeNote).length,
    missing: allProps.filter(property => property.status === 'missing' || property.status === 'missing-component').length,
    callbacks: allProps.filter(property => property.kind === 'callback').length,
  };
  return { summary, components };
}

if (process.argv[1] && path.resolve(process.argv[1]) === path.resolve(new URL(import.meta.url).pathname)) {
  const reactApi = JSON.parse(fs.readFileSync(reactApiPath, 'utf8'));
  const blazorApi = JSON.parse(fs.readFileSync(blazorApiPath, 'utf8'));
  const result = mapReactApiToBlazor(reactApi, blazorApi);
  const output = {
    schemaVersion: 1,
    source: { reactApi: path.relative(process.cwd(), reactApiPath), blazorApi: path.relative(process.cwd(), blazorApiPath), mapping: 'react-primary-explicit-target-mapping' },
    summary: result.summary,
    aliases: Object.fromEntries(aliases),
    scopedAliases: Object.fromEntries(scopedAliases),
    componentAliases: Object.fromEntries(componentAliases),
    componentPublicDeclarations: Object.fromEntries([...componentPublicDeclarations].map(([component, declarations]) => [component, [...declarations]])),
    scopedShapeNotes: Object.fromEntries(scopedShapeNotes),
    components: result.components,
  };

  fs.mkdirSync(path.dirname(outputPath), { recursive: true });
  fs.writeFileSync(outputPath, `${JSON.stringify(output, null, 2)}\n`);
  console.log(JSON.stringify({ output: outputPath, ...result.summary }, null, 2));
}
