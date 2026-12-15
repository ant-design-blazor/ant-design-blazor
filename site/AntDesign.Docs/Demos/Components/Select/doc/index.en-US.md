---
category: Components
type: Data Entry
title: Select
cover: https://gw.alipayobjects.com/zos/alicdn/_0XzgOis7/Select.svg
---

A dropdown menu for displaying choices.

## When To Use

- A dropdown menu for displaying choices - an elegant alternative to the native `<Select>` element.
- Utilizing [Radio](/components/radio/) is recommended when there are fewer total options (less than 5).
- Use [AutoComplete](/components/auto-complete/) when users should be able to type freely or choose a suggestion from an input box.

## API


### Select props


| Property | Description | Type | Default | Version | [Global Config](/components/config-provider#component-config) |
| --- | --- | --- | --- | --- | --- |
| allowClear | Whether to show a clear button | boolean &#124; <a href="/components/select#allowclearconfig">AllowClearConfig</a> | false | - | 6.4.0 |
| ~~autoClearSearchValue~~ | Whether the current search will be cleared on selecting an item. Only applies when <code>mode</code> is set to <code>multiple</code> or <code>tags</code> | boolean | true |  | × |
| autoComplete | The HTML <code>autocomplete</code> attribute of the input | string | <code>new-password</code> | - | 6.7.0 |
| ~~bordered~~ | Whether has border style, please use <code>variant</code> instead | boolean | true | - | × |
| classNames | Customize class for each semantic structure inside the Select component. Supports object or function. | Record&lt;<a href="/components/select#semantic-dom">SemanticDOM</a>, string&gt; &#124; (info: &#123; props &#125;)=&gt; Record&lt;<a href="/components/select#semantic-dom">SemanticDOM</a>, string&gt; | - |  | 5.25.0 |
| defaultActiveFirstOption | Whether active first option by default | boolean | true |  | × |
| defaultOpen | Initial open state of dropdown | boolean | - |  | × |
| defaultValue | Initial selected option | string &#124; string[] &#124; <br>number &#124; number[] &#124; <br>LabeledValue &#124; LabeledValue[] | - |  | × |
| disabled | Whether disabled select | boolean | false |  | × |
| ~~dropdownClassName~~ | The className of dropdown menu, please use <code>classNames.popup.root</code> instead | string | - | - | × |
| ~~dropdownMatchSelectWidth~~ | Determine whether the popup menu and the select input are the same width, please use <code>popupMatchSelectWidth</code> instead | boolean &#124; number | true | - | × |
| ~~popupClassName~~ | The className of dropdown menu, use <code>classNames.popup.root</code> instead | string | - | 4.23.0 | × |
| popupMatchSelectWidth | Determine whether the popup menu and the select input are the same width. Default set <code>min-width</code> same as input. Will ignore when value less than select width. <code>false</code> will disable virtual scroll | boolean &#124; number | true | 5.5.0 | × |
| ~~dropdownRender~~ | Customize dropdown content, use <code>popupRender</code> instead | (originNode: ReactElement) =&gt; ReactNode | - |  | × |
| popupRender | Customize dropdown content | (originNode: ReactElement) =&gt; ReactNode | - | 5.25.0 | × |
| ~~dropdownStyle~~ | The style of dropdown menu, use <code>styles.popup.root</code> instead | CSSProperties | - |  | × |
| fieldNames | Customize node label, value, options，groupLabel field name | object | { label: <code>label</code>, value: <code>value</code>, options: <code>options</code>, groupLabel: <code>label</code> } | 4.17.0 (<code>groupLabel</code> added in 5.6.0) | × |
| ~~filterOption~~ | If true, filter options by input, if function, filter options against it. The function will receive two arguments, <code>inputValue</code> and <code>option</code>, if the function returns <code>true</code>, the option will be included in the filtered set; Otherwise, it will be excluded | boolean &#124; function(inputValue, option) | true |  | × |
| ~~filterSort~~ | Sort function for search options sorting, see <a href="https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Array/sort">Array.sort</a>'s compareFunction | (optionA: Option, optionB: Option, info: &#123; searchValue: string &#125;) =&gt; number | - | <code>searchValue</code>: 5.19.0 | × |
| getPopupContainer | Parent Node which the selector should be rendered to. Default to <code>body</code>. When position issues happen, try to modify it into scrollable content and position it relative. <a href="https://codesandbox.io/s/4j168r7jw0">Example</a> | function(triggerNode) | () =&gt; document.body |  | × |
| labelInValue | Whether to embed label in value, turn the format of value from <code>string</code> to { value: string, label: ReactNode } | boolean | false |  | × |
| listHeight | Config popup height | number | 256 |  | × |
| loading | Indicate loading state | boolean | false |  | × |
| loadingIcon | Customize the loading icon | ReactNode | <code>&lt;LoadingOutlined spin /&gt;</code> | 6.4.0 | 6.4.0 |
| maxCount | The max number of items can be selected, only applies when <code>mode</code> is <code>multiple</code> or <code>tags</code> | number | - | 5.13.0 | × |
| maxTagCount | Max tag count to show. <code>responsive</code> will cost render performance | number &#124; <code>responsive</code> | - | responsive: 4.10 | × |
| maxTagPlaceholder | Placeholder for not showing tags | ReactNode &#124; function(omittedValues) | - |  | × |
| maxTagTextLength | Max tag text length to show | number | - |  | × |
| menuItemSelectedIcon | The custom menuItemSelected icon with multiple options | ReactNode | <code>&lt;CheckOutlined /&gt;</code> |  | 6.4.0 |
| mode | Set mode of Select | <code>multiple</code> &#124; <code>tags</code> | - |  | × |
| notFoundContent | Specify content to show when no result matches | ReactNode | <code>No data</code> |  | × |
| open | Controlled open state of dropdown | boolean | - |  | × |
| ~~optionFilterProp~~ | Deprecated, see <code>showSearch.optionFilterProp</code> |  |  |  | × |
| optionLabelProp | Which prop value of option will render as content of select. <a href="https://codesandbox.io/s/antd-reproduction-template-tk678">Example</a> | string | <code>children</code> |  | × |
| options | Select options. Will get better perf than jsx definition | { label, value }[] | - |  | × |
| optionRender | Customize the rendering dropdown options | (option: FlattenOptionData&lt;BaseOptionType&gt; , info: &#123; index: number &#125;) =&gt; React.ReactNode | - | 5.11.0 | × |
| placeholder | Placeholder of select | ReactNode | - |  | × |
| placement | The position where the selection box pops up | <code>bottomLeft</code> <code>bottomRight</code> <code>topLeft</code> <code>topRight</code> | bottomLeft |  | × |
| prefix | The custom prefix | ReactNode | - | 5.22.0 | × |
| removeIcon | The custom remove icon | ReactNode | <code>&lt;CloseOutlined /&gt;</code> |  | 6.4.0 |
| ~~searchValue~~ | The current input "search" text | string | - |  | × |
| ~~showArrow~~ | Whether to show the arrow icon, please use <code>suffix=&#123;null&#125;</code> instead | boolean | true | - | × |
| showSearch | Whether select is searchable | boolean &#124; <a href="/components/select#showsearch">Object</a> | single: false, multiple: true | Object: 6.0.0 | 6.4.0 |
| size | Size of Select input | <code>large</code> &#124; <code>medium</code> &#124; <code>small</code> | <code>medium</code> |  | × |
| status | Set validation status | 'error' &#124; 'warning' | - | 4.19.0 | × |
| styles | Customize inline style for each semantic structure inside the Select component. Supports object or function. | Record&lt;<a href="/components/select#semantic-dom">SemanticDOM</a>, CSSProperties&gt; &#124; (info: &#123; props &#125;)=&gt; Record&lt;<a href="/components/select#semantic-dom">SemanticDOM</a>, CSSProperties&gt; | - |  | 5.25.0 |
| suffix | The custom suffix. Custom suffixes will not respond to clicks to open, because the replaced suffix may be designed for other interactions. You can use <code>pointer-events: none</code> style to bypass | ReactNode &#124; (props) =&gt; ReactNode | <code>&lt;DownOutlined /&gt;</code> | 6.7.0 | 6.7.0 |
| ~~suffixIcon~~ | The custom suffix icon. Please use <code>suffix</code> instead | ReactNode | <code>&lt;DownOutlined /&gt;</code> |  | 6.4.0 |
| tagRender | Customize tag render, only applies when <code>mode</code> is set to <code>multiple</code> or <code>tags</code> | (props) =&gt; ReactNode | - |  | × |
| labelRender | Customize selected label render (LabelInValueType definition see <a href="https://github.com/react-component/select/blob/b39c28aa2a94e7754ebc570f200ab5fd33bd31e7/src/Select.tsx#L70">LabelInValueType</a>) | (props: LabelInValueType) =&gt; ReactNode | - | 5.15.0 | × |
| tokenSeparators | Separator used to tokenize, only applies when <code>mode="tags"</code> or <code>mode="multiple"</code> | string[] &#124; ((input: string) =&gt; string[]) | - | function: 6.5.0 | × |
| value | Current selected option (considered as a immutable array) | string &#124; string[] &#124; <br>number &#124; number[] &#124; <br>LabeledValue &#124; LabeledValue[] | - |  | × |
| variant | Variants of selector | <code>outlined</code> &#124; <code>borderless</code> &#124; <code>filled</code> &#124; <code>underlined</code> | <code>outlined</code> | 5.13.0 &#124; <code>underlined</code>: 5.24.0 | 5.19.0 |
| virtual | Disable virtual scroll when set to false | boolean | true | 4.1.0 | × |
| onActive | Called when keyboard or mouse interaction occurs | function(value: string &#124; number &#124; LabeledValue) | - |  | × |
| onBlur | Called when blur | function | - |  | × |
| onChange | Called when select an option or input value change | function(value, option:Option &#124; Array&lt;Option&gt;) | - |  | × |
| onClear | Called when clear | function | - | 4.6.0 | × |
| onDeselect | Called when an option is deselected, param is the selected option's value. Only called for <code>multiple</code> or <code>tags</code>, effective in multiple or tags mode only | function(value: string &#124; number &#124; LabeledValue) | - |  | × |
| ~~onDropdownVisibleChange~~ | Called when dropdown open, use <code>onOpenChange</code> instead | (open: boolean) =&gt; void | - |  | × |
| onOpenChange | Called when dropdown open | (open: boolean) =&gt; void | - |  | × |
| onFocus | Called when focus | (event: FocusEvent) =&gt; void | - |  | × |
| onInputKeyDown | Called when key pressed | (event: KeyboardEvent) =&gt; void | - |  | × |
| onPopupScroll | Called when dropdown scrolls | (event: UIEvent) =&gt; void | - |  | × |
| ~~onSearch~~ | Callback function that is fired when input changed | function(value: string) | - |  | × |
| onSelect | Called when an option is selected, the params are option's value (or key) and option instance | function(value: string &#124; number &#124; LabeledValue, option: Option) | - |  | × |

<details class="docs-blazor-api"><summary>Blazor API mapping (C# parameters)</summary>

The rows below document the Blazor component parameters and explain their mapping to React v6.

| Property | Description | Type | Default | Version | [Global Config](/components/config-provider#component-config) |
| --- | --- | --- | --- | --- | --- |
| AllowClear | Show the clear button with a boolean, or configure it with `SelectAllowClearOptions`, matching React's `allowClear` object. | OneOf&lt;bool, SelectAllowClearOptions> | false | 6.7.0 | 6.4.0 |
| ~~AutoClearSearchValue~~ | Legacy top-level setting; configure `ShowSearch.AutoClearSearchValue` to match React v6. | bool | true |  | × |
| AutoComplete | The HTML autocomplete attribute of the input. | string | `new-password` | 6.7.0 | × |
| ~~Bordered~~ | **Obsolete:** legacy border toggle retained for backward compatibility. Use `Variant` to choose the selector style. | bool | true |  | × |
| ClassNames | Customize classes for semantic parts of the Select component. Use dotted keys such as `popup.root` for nested popup parts. | IReadOnlyDictionary&lt;string, string> | - | 6.0.0 | 5.25.0 |
| DefaultActiveFirstOption | Whether to activate the first enabled option when the dropdown opens. | bool | true |  | × |
| DefaultOpen | Whether the dropdown is open on the first render. Use `Open` to control it after initialization. | bool | false | 6.0.0 | × |
| ShowAction | Actions that open the dropdown. Supports `click` and `focus`; defaults to `click`. | string[] | `click` | Blazor extension | × |
| DefaultValue | The initial selected option. | TItemValue | - |  | × |
| Disabled | Whether the Select component is disabled. | bool | false |  | × |
| ~~DropdownClassName~~ | **Obsolete:** legacy popup class name. Use `PopupClassName`, matching React's `popupClassName`. | string | - |  | × |
| ~~DropdownMatchSelectWidth~~ | **Legacy alias:** controls popup width. Use `PopupMatchSelectWidth` for the React v6 API name. | OneOf<bool, double, string> | true |  | × |
| ~~PopupClassName~~ | **Legacy popup class:** use `ClassNames` with the `popup.root` key, matching React v6. | string | - | 6.0.0 | × |
| PopupMatchSelectWidth | Controls popup width using React v6 semantics: `true` matches the trigger, `false` fits content and disables virtual scrolling, and a number sets a pixel minimum width. A string CSS width remains available as a Blazor extension. | OneOf<bool, double, string> | true | 6.0.0 | × |
| ~~DropdownRender~~ | Legacy custom dropdown content. Use `PopupRender` to match React v6. | Renderfragment | - |  | × |
| PopupRender | Customize dropdown content. React-compatible alias for `DropdownRender`. | RenderFragment&lt;RenderFragment> | - | 6.0.0 | × |
| ~~DropdownStyle~~ | **Obsolete:** legacy inline style for the popup, matching React's `dropdownStyle`. | string | - |  | × |
| FieldNames | Maps custom option fields for `Label`, `Value`, nested `Options`, and group `GroupLabel`; optional `Title`, `GroupClassName`, and `GroupTitle` map native option/group attributes. | SelectFieldNames | `{ label: "label", value: "value", options: "options", groupLabel: "label" }` | 6.0.0 | × |
| ~~FilterOption~~ | Legacy top-level filter setting. Configure a boolean or `(searchValue, option) => bool` inside `ShowSearch`; the predicate is available on `SelectShowSearchOptions<TItemValue, TItem>`. | bool? | true | 6.0.0 | × |
| ~~FilterSort~~ | Legacy top-level sort callback. Configure sorting in `ShowSearch`; the callback receives the current search text. | Func&lt;SelectOptionItem&lt;TItemValue, TItem&gt;, SelectOptionItem&lt;TItemValue, TItem&gt;, string, int&gt; | - | 6.0.0 | × |
| GetPopupContainer | Select the popup container from the trigger element, matching React's `getPopupContainer`. By default the popup is hosted under `body` through `PopupContainerSelector`; set this callback to choose a container from the trigger element. | Func&lt;ElementReference, ElementReference> | `body` (via `PopupContainerSelector`) | 6.0.0 | × |
| LabelInValue | Whether to embed label in value, turn the format of value from `TItemValue` to string (JSON) e.g. { "value": `TItemValue`, "label": "`Label value`" } | bool | false |  | × |
| ListHeight | Configures the maximum height of the option list. React-compatible alias for `PopupContainerMaxHeight`. | int? | 256 | 6.0.0 | × |
| Loading | Show loading indicator. You have to write the loading logic on your own. | bool | false |  | × |
| LoadingIcon | Custom loading icon; the built-in icon is shown when omitted. | RenderFragment | Built-in loading icon | 6.0.0 | 6.4.0 |
| MaxCount | Maximum number of options that can be selected in multiple or tags mode. | int? | - | 6.0.0 | × |
| MaxTagCount | Maximum number of tags to show. Use `ResponsiveTag.Responsive` to collapse tags based on width; responsive measurement has a performance cost. | `OneOf<int, ResponsiveTag>` | - (unlimited) |  | × |
| MaxTagPlaceholder | Placeholder for hidden tags. If used with `ResponsiveTag.Responsive`, implement your own handling logic. | RenderFragment<IEnumerable<TItem>>> | - |  | × |
| MaxTagTextLength | Max tag text length (number of characters) to show. | int | - |  | × |
| MenuItemSelectedIcon | Custom icon shown for selected options in multiple or tags mode. | RenderFragment | Check icon | 6.0.0 | 6.4.0 |
| Mode | Set mode of Select - `default` \| `multiple` \| `tags` | string | default |  | × |
| NotFoundContent | Specify content to show when no result matches. | RenderFragment | `No data` |  | × |
| Open | Controlled open state of dropdown. | bool | false |  | × |
| ~~OptionFilterProp~~ | **Obsolete:** legacy top-level alias; configure this inside `ShowSearch` to match React v6.1. Multiple fields use OR matching. | OneOf&lt;string, string[]> | value | 6.0.0 | × |
| OptionLabelProp | **Obsolete:** React-compatible legacy name for `LabelName`, the option field used as the selected label. | string | - |  | × |
| Options | Select options. React-compatible alias for `DataSource`. | IEnumerable&lt;TItem> | - | 6.0.0 | × |
| OptionRender | Customize each dropdown option, matching React's `optionRender(option, { index })`. The template receives `SelectOptionRenderInfo<TItemValue, TItem>` with the option metadata/source item and its zero-based index in the visible, sorted list. | RenderFragment&lt;SelectOptionRenderInfo&lt;TItemValue, TItem>> | - | 6.0.0 | × |
| Placeholder | Placeholder of select. | string | - |  | × |
| Placement | Placement of the popup. | Placement | `BottomLeft` |  | × |
| Prefix | The custom prefix content. React-compatible alias for `PrefixIcon`. | RenderFragment | - | 6.0.0 | × |
| RemoveIcon | Custom icon used to remove a selected tag. | RenderFragment | Close icon | 6.0.0 | 6.4.0 |
| ~~SearchValue~~ | Legacy top-level controlled search text. Configure it in `ShowSearch` to match React v6; bind with `SearchValueChanged` or `@bind-SearchValue`. | string | - | 6.0.0 | × |
| ~~ShowArrow~~ | Deprecated in React; use `SuffixIcon` to customize or hide the suffix. | bool | true | 6.0.0 | × |
| ShowSearch | Enables search with a boolean or config object. The config supports `AutoClearSearchValue`, `FilterOption`, `FilterSort`, `OptionFilterProp`, `SearchValue`, `OnSearch`, and `SearchIcon`; use `SelectShowSearchOptions<TItemValue, TItem>` for a typed filter predicate. | OneOf&lt;bool?, SelectShowSearchOptions> | mode-based | 6.0.0 | 6.4.0 |
| Size | Select input size. Blazor `Default` corresponds to React `medium`. | `InputSize` | `Default` (React `medium`) |  | × |
| Status | Set validation status to `error` or `warning`; inherits from `FormItem` when omitted. | string | - |  | × |
| Styles | Customize inline styles for semantic parts of the Select component. Use dotted keys such as `popup.root` for nested popup parts. | IReadOnlyDictionary&lt;string, string> | - | 6.0.0 | 5.25.0 |
| Suffix | Custom suffix content. React-compatible alias for `SuffixIcon`. | RenderFragment | - | 6.7.0 | × |
| ~~SuffixIcon~~ | Legacy name for the custom suffix icon. Use `Suffix`, matching React's `suffix` API. | RenderFragment | Built-in arrow |  | 6.4.0 |
| TagRender | Customize a selected tag in `multiple` or `tags` mode. The template receives `SelectTagRenderInfo<TItemValue, TItem>`. | RenderFragment&lt;SelectTagRenderInfo&lt;TItemValue, TItem>> | - | 6.0.0 | × |
| LabelRender | Customize the currently selected label. React-compatible name for `LabelTemplate`; the template receives the selected source item. | RenderFragment&lt;TItem> | - | 6.0.0 | × |
| TokenSeparators | Characters used to split tags, or a function that maps the current input to committed values, matching React v6. | `OneOf<char[], Func<string, IEnumerable<string>>>` | - | 6.5.0 | × |
| Value | Get or set the selected value. | TItemValue | - |  | × |
| Variant | Selector appearance: `Outlined`, `Borderless`, `Filled`, or `Underlined`. Defaults to `Outlined` through the legacy `Bordered` value. | `InputVariant?` | `Outlined` (effective default) | 6.0.0 | 5.19.0 |
| Virtual | Whether to use virtual scrolling. React-compatible alias for `EnableVirtualization`. | bool | true | 6.0.0 | × |
| OnActive | Called with the active option value when the highlighted option changes while the popup is open. | EventCallback&lt;TItemValue> | - | 6.0.0 | × |
| OnBlur | Called when the Select input loses focus; receives the focus event. | EventCallback&lt;FocusEventArgs> | - |  | × |
| ValueChanged / ValuesChanged | Called when the selection changes; maps to React's `onChange`. Use `ValueChanged` in single mode and `ValuesChanged` in multiple or tags mode. Both support two-way binding. | `EventCallback<TItemValue>` (single) / `EventCallback<IEnumerable<TItemValue>>` (multiple or tags) | - |  | × |
| OnClear | React-compatible callback invoked after the clear action. | EventCallback | - | 6.0.0 | × |
| OnDeselect | Called when an option is deselected in multiple or tags mode. Receives the option item. | EventCallback&lt;SelectOptionItem&lt;TItemValue, TItem>> | - | 6.0.0 | × |
| ~~OnDropdownVisibleChange~~ | Deprecated. Called when the dropdown visibility changes; use `OnOpenChange` instead. | Action&lt;bool> | - |  | × |
| OnOpenChange | Called when the dropdown open state changes. React-compatible callback name. | EventCallback&lt;bool> | - | 6.0.0 | × |
| OnFocus | Called when the Select input receives focus; receives the focus event. | EventCallback&lt;FocusEventArgs> | - |  | × |
| OnInputKeyDown | Called when a key is pressed while the Select input is focused. | EventCallback&lt;KeyboardEventArgs> | - | 6.0.0 | × |
| OnPopupScroll | Called when the dropdown popup scrolls. | EventCallback&lt;EventArgs> | - | 6.0.0 | × |
| ~~OnSearch~~ | Deprecated top-level callback for search input changes. Configure `OnSearch` inside `ShowSearch` instead. | Action&lt;string> | - |  | × |
| OnSelect | Called when an option is selected. Receives the option item, including its value, label, and source data. | EventCallback&lt;SelectOptionItem&lt;TItemValue, TItem>> | - | 6.0.0 | × |

</details>

### AllowClearConfig

| Property | Description | Type | Default |
| --- | --- | --- | --- |
| ClearIcon | Custom clear icon. | RenderFragment | Built-in clear icon |
| Disabled | Disables the clear action when true. | bool? | false |
| Label | Accessible name of the clear button. | string | `Clear` |
| TabIndex | Optional explicit tab order of the clear button. The native button is focusable by default. | int? | — |

### showSearch

| Property | Description | Type | Default |
| --- | --- | --- | --- |
| AutoClearSearchValue | Whether to clear search text after selecting an option in multiple or tags mode. | bool? | true |
| FilterOption | Enables built-in filtering, or supplies a `(searchValue, option) => bool` predicate with `SelectShowSearchOptions<TItemValue, TItem>`. The typed option context exposes `Value`, `Label`, and source `Item`. | bool? or `Func<string, SelectOptionItem<TItemValue, TItem>, bool>` | true |
| FilterSort | Sorts filtered items. The generic type preserves the option item type. | Func&lt;SelectOptionItem&lt;TItemValue, TItem&gt;, SelectOptionItem&lt;TItemValue, TItem&gt;, string, int&gt; | - |
| OptionFilterProp | Option field or fields used for matching; multiple fields use OR matching. | OneOf&lt;string, string[]> | `value` |
| SearchValue | Controlled search text. | string | - |
| OnSearch | Called when the search input changes. | Action&lt;string> | - |
| SearchIcon | Custom suffix icon shown while searching. | RenderFragment | Built-in search icon |

<details class="docs-blazor-api"><summary>Blazor-only ShowSearch extensions</summary>

| Property | Description | Type | Default |
| --- | --- | --- | --- |
| FilterOptionEnabled | Enables or disables filtering when a typed `FilterOption` predicate is configured. | bool? | true |
</details>

<details class="docs-blazor-api"><summary>Blazor-specific and legacy parameters (48)</summary>

The following parameters extend or preserve the Blazor API. They remain available alongside the React-compatible names above.

| Property | Description | Type | Default | Version |
| --- | --- | --- | --- | --- |
| AccessKey | The [accesskey](https://developer.mozilla.org/en-US/docs/Web/HTML/Global_attributes/accesskey) global attribute.  | string | |
| AutoFocus | get focus when component mounted                             | boolean        | false         |
| BoundaryAdjustMode | `Dropdown` adjustment strategy (when for example browser resize is happening)         | TriggerBoundaryAdjustMode    | TriggerBoundaryAdjustMode.InView         |
| CustomTagLabelToValue | Converts custom tag (a string) to TItemValue type. | Func<string, TItemValue> | (label) => <br/>    (TItemValue)TypeDescriptor<br/>    .GetConverter(typeof(TItemValue))<br/>    .ConvertFromInvariantString(label) |  |
| DataSource | The datasource for this component. | IEnumerable&lt;TItem> | - |  |
| DataSourceEqualityComparer | EqualityComparer that will be used during DataSource change detection. If no comparer set, default comparer will be used that is going to compare only equiality of label & value properties. | IEqualityComparer&lt;TItem> | - |  |
| DefaultValues | Initial selected values, also used when resetting a Form. | IEnumerable&lt;TItemValue> | - |  |
| DisabledName | The name of the property to be used as a disabled indicator. | string |  |  |
| DisabledPredicate | Specifies predicate for disabled options |  -  |  -  |
| DropdownMaxWidth | Will not allow dropdown width to grow above stated in here value (eg. "768px"). | string | "auto" |  |
| SearchDebounceMilliseconds | Delays the processing of the search input event until the user has stopped typing for a predetermined amount of time | int        |  250         |
| EnableSearch | Enables search in single mode. Multiple and tags modes are searchable by default, matching Ant Design v6. | bool | false |  |
| GroupName | The name of the property to be used as a group indicator. If the value is set, the entries are displayed in groups. Use additional `SortByGroup` and `SortByLabel`. | string | - |  |
| HideSelected | Hides the selected items when they are selected. | bool | false |  |
| IgnoreItemChanges | Is used to increase the speed. If you expect changes to the label name, group name or disabled indicator, disable this property. | bool | true |  |
| ItemTemplate | Is used to customize the item style. | RenderFragment&lt;TItem> |  |  |
| LabelName | The name of the property to be used for the label. | string |  |  |
| LabelTemplate | Is used to customize the label style. | RenderFragment&lt;TItem> |  |  |
| LabelProperty | Specifies the label property in the option object. | Func<TItem, string> | - |
| ListboxStyle | custom listbox styles | string | display: flex; flex-direction: column; |  |
| OnClearSelected | Called when the user clears the selection. | Action | - |  |
| OnCreateCustomTag | Called when custom tag is created. | Action | - |  |
| OnDataSourceChanged | Called when the datasource changes. | Action | - |  |
| OnMouseEnter | Called when mouse enter. | Action | - |  |
| OnMouseLeave | Called when mouse leave. | Action | - |  |
| SearchValueChanged | Called when the controlled search text changes. | EventCallback&lt;string> | - | 6.0.0 |
| OnSelectedItemChanged | Called when the selected item changes. | Action&lt;TItem> | - |  |
| OnSelectedItemsChanged | Called when the selected items changes. | Action&lt;IEnumerable&lt;TItem>> | - |  |
| PopupContainerMaxHeight | The maximum height of the popup container. | string | `256px` |  |
| PopupContainerSelector | Use this to fix overlay problems e.g. #area | string | body |  |
| PrefixIcon | The custom prefix icon. For mode `multiple` and `tags` visible only when no data selected. | RenderFragment | - |  |
| SelectOptions | Used for rendering select options manually. | RenderFragment | - |  |
| ShowArrowIcon | Whether to show the drop-down arrow | bool | true |  |
| ShowSearchIcon | Whether show search input in single mode. | bool | true |  |
| SortByGroup | Sort items by group name. `None` \| `Ascending` \| `Descending` | SortDirection | SortDirection.None |  |
| SortByLabel | Sort items by label value. `None` \| `Ascending` \| `Descending` | SortDirection | SortDirection.None |  |
| Style | Set CSS style. | string | `width: 100%` |  |
| Tokenize | Legacy callback alias for function-valued `TokenSeparators`. Applies to multiple and tags modes; return an empty sequence until the input is ready to commit. | Func&lt;string, IEnumerable&lt;string&gt;&gt; | - |  |
| Values | Get or set the selected values in `multiple` or `tags` mode. | IEnumerable&lt;TItemValue> | - |  |
| ValueName | The name of the property to be used for the value. | string | - |  |
| ValueOnClear | When Clear button is pressed, Value will be set to whatever is set in ValueOnClear. | TItemValue | - | 0.11 |
| ValueProperty | Specifies the value property in the option object. | Func<TItem, TItemValue> | - |

| ClearIcon | Legacy top-level custom icon. Prefer `AllowClear.ClearIcon` in the config object. | RenderFragment | Built-in clear icon | 6.0.0 |
| ClassNamesFunc | Compute semantic classes from the current Select instance. Blazor callback form of React's function-valued `classNames`; takes precedence over `ClassNames`. | Func&lt;Select&lt;TItemValue, TItem>, IReadOnlyDictionary&lt;string, string>> | - | 6.0.0 |
| Direction | Text direction for this Select. Overrides the direction inherited from `ConfigProvider`. | string | inherited |  |
| FilterExpression | Customize the logic to filter when searching. | Func<SelectOptionItem<TItemValue, TItem>, string, bool> | (item, searchValue) => item.Label.Contains(searchValue, StringComparison.InvariantCultureIgnoreCase) |  |
| ListItemHeight | Configures the estimated option row height in pixels for virtual scrolling. Set this for custom options with a different fixed height; non-positive values use the default 32px. | int? | 32 |  |
| StylesFunc | Compute semantic inline styles from the current Select instance. Blazor callback form of React's function-valued `styles`; takes precedence over `Styles`. | Func&lt;Select&lt;TItemValue, TItem>, IReadOnlyDictionary&lt;string, string>> | - | 6.0.0 |
</details>

### Select Methods

Call these methods through a component reference. They correspond to React Select's `blur()` and `focus()` methods.

| Method | Description | .NET return type |
| --- | --- | --- |
| Blur() | Removes focus from the Select input. | Task |
| Focus() | Focuses the Select input. | Task |

### Option props

| Property | Description | Type | Default | Version |
| --- | --- | --- | --- | --- |
| Class | The additional CSS class for the option; equivalent to React's `className`. | string | - |  |
| Disabled | Whether to disable this option. | bool | false |  |
| Title | Native `title` attribute rendered on the option. | string | - | 6.0.0 |
| Value | The option value. | TItemValue | - |  |

Use `ChildContent` as the option's label content, corresponding to React's `Option` children.

<details class="docs-blazor-api"><summary>Blazor-only SelectOption parameters</summary>

| Parameter | Description | Type | Default |
| --- | --- | --- | --- |
| Label | Label displayed after this option is selected. | string | - |
| Item | Source item associated with this option when rendering `SelectOption` directly. | TItem | - |

</details>

### OptGroup props

React v6 exposes these properties on `OptGroup`. Blazor represents groups in option data and has no separate `OptGroup` component:

| React property | Description | React type | Blazor equivalent |
| --- | --- | --- | --- |
| `key` | Group key. | string | No component parameter; keep a stable key in the source data when rendering groups. |
| `label` | Group label. | ReactNode | `FieldNames.GroupLabel` for nested data, or `GroupName` for a flat data source. |
| `className` | Additional CSS class for the group. | string | `FieldNames.GroupClassName` on nested group data. |
| `title` | Native `title` attribute for the group. | string | `FieldNames.GroupTitle` on nested group data. |

For nested data, group class and title are read from the group record. For flat data, they are read from the first option rendered in each group. Nested group options use `FieldNames.Options`. See the [Option Group example](#components-select-demo-optgroup) for flat data, or the [Field Names example](#components-select-demo-fieldnames) for nested groups.

## FAQ

### Why does search show duplicate options in `tags` mode?

This can happen when an option's `label` differs from its `value`. Set `ShowSearch.OptionFilterProp` to `label` so filtering uses the displayed text.

### How can I control whether clicking content from `PopupRender` closes the dropdown?

The popup normally closes when Select loses focus. Use the controlled `Open` parameter and `OnOpenChange` callback when the application needs to decide when it closes.

```razor
<Select TItemValue="string" TItem="string"
        Open="@_open"
        OnOpenChange="HandleOpenChange">
    <SelectOption Value="one">One</SelectOption>
    <SelectOption Value="two">Two</SelectOption>
</Select>

@code {
    private bool _open;

    private Task HandleOpenChange(bool open)
    {
        _open = open;
        return Task.CompletedTask;
    }
}
```

### How do I keep the dropdown open while interacting with custom popup content?

Prevent the custom content's mouse-down from moving focus away from Select. In Razor, use `@onmousedown:preventDefault` (and, when needed, `@onmousedown:stopPropagation`) on the content rendered by `PopupRender`.

```razor
<Select TItemValue="string" TItem="string">
    <SelectOption Value="one">One</SelectOption>
    <PopupRender Context="options">
        <div @onmousedown:preventDefault @onmousedown:stopPropagation>
            <Button>Custom action</Button>
            @options
        </div>
    </PopupRender>
</Select>
```

### Why can custom option heights make virtual scrolling jump?

Virtual scrolling estimates a fixed row height of 32px by default in Blazor (React's FAQ documents an internal 24px estimate). For custom options with a different fixed height, set `ListItemHeight` to the row height; use `Virtual="false"` when option heights vary. `ListHeight` controls the popup list's maximum height.

### Why does an accessibility audit report missing `aria-*` attributes?

Select creates some accessibility relationships only while it is active. Open the control before inspecting it, and provide an `aria-label` or `aria-labelledby` when the input needs an accessible name. Virtual scrolling renders only part of a long list; set `Virtual="false"` when assistive technology must traverse every option in the DOM.

### Why does clicking a custom tag's close control open the dropdown?

The mouse-down can bubble to the Select trigger before the tag closes. Use the tag's `PreventMouseDownDefault` and `StopMouseDownPropagation` options (or apply the equivalent behavior in `TagRender`) so the close action does not open the popup.

```razor
<TagRender Context="tag">
    <Tag Closable="@tag.Closable"
         OnClose="@tag.OnClose"
         PreventMouseDownDefault="true"
         StopMouseDownPropagation="true">
        @tag.Label
    </Tag>
</TagRender>
```
