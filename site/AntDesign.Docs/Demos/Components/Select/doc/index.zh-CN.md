---
category: Components
subtitle: 选择器
type: 数据录入
title: Select
cover: https://gw.alipayobjects.com/zos/alicdn/_0XzgOis7/Select.svg
---

下拉选择器。

## 何时使用

- 弹出一个下拉菜单给用户选择操作，用于代替原生的选择器，或者需要一个更优雅的多选器时。
- 当选项少时（少于 5 项），建议直接将选项平铺，使用 [Radio](/components/radio/) 是更好的选择。
- 如果需要用户自由输入，或在输入框中键入并选择建议项，请使用 [AutoComplete](/components/auto-complete/)。

## API


### Select props


| 参数 | 说明 | 类型 | 默认值 | 版本 | [全局配置](/components/config-provider#component-config) |
| --- | --- | --- | --- | --- | --- |
| allowClear | 是否显示清除按钮 | boolean &#124; <a href="/components/select-cn#allowclearconfig">AllowClearConfig</a> | false | - | 6.4.0 |
| ~~autoClearSearchValue~~ | 是否在选中项后清空搜索框，只在 <code>mode</code> 为 <code>multiple</code> 或 <code>tags</code> 时有效 | boolean | true |  | × |
| autoComplete | 输入框的 HTML <code>autocomplete</code> 属性 | string | <code>new-password</code> | - | 6.7.0 |
| ~~bordered~~ | 是否带边框，请使用 <code>variant</code> 替代 | boolean | true | - | × |
| classNames | 用于自定义 Select 组件内部各语义化结构的 class，支持对象或函数 | Record&lt;<a href="/components/select-cn#semantic-dom">SemanticDOM</a>, string&gt; &#124; (info: &#123; props &#125;) =&gt; Record&lt;<a href="/components/select-cn#semantic-dom">SemanticDOM</a>, string&gt; | - |  | 5.25.0 |
| defaultActiveFirstOption | 是否默认高亮第一个选项 | boolean | true |  | × |
| defaultOpen | 是否默认展开下拉菜单 | boolean | - |  | × |
| defaultValue | 指定默认选中的条目 | string &#124; string[] &#124;<br>number &#124; number[] &#124; <br>LabeledValue &#124; LabeledValue[] | - |  | × |
| disabled | 是否禁用 | boolean | false |  | × |
| ~~dropdownClassName~~ | 下拉菜单的 className 属性，请使用 <code>classNames.popup.root</code> 替代 | string | - | - | × |
| ~~dropdownMatchSelectWidth~~ | 下拉菜单和选择器是否同宽，请使用 <code>popupMatchSelectWidth</code> 替代 | boolean &#124; number | true | - | × |
| ~~popupClassName~~ | 下拉菜单的 className 属性，使用 <code>classNames.popup.root</code> 替换 | string | - | 4.23.0 | × |
| popupMatchSelectWidth | 下拉菜单和选择器同宽。默认将设置 <code>min-width</code>，当值小于选择框宽度时会被忽略。false 时会关闭虚拟滚动 | boolean &#124; number | true | 5.5.0 | × |
| ~~dropdownRender~~ | 自定义下拉框内容，使用 <code>popupRender</code> 替换 | (originNode: ReactElement) =&gt; ReactNode | - |  | × |
| popupRender | 自定义下拉框内容 | (originNode: ReactElement) =&gt; ReactNode | - | 5.25.0 | × |
| ~~dropdownStyle~~ | 下拉菜单的 style 属性，使用 <code>styles.popup.root</code> 替换 | CSSProperties | - |  | × |
| fieldNames | 自定义节点 label、value、options、groupLabel 的字段 | object | { label: <code>label</code>, value: <code>value</code>, options: <code>options</code>, groupLabel: <code>label</code> } | 4.17.0（<code>groupLabel</code> 在 5.6.0 新增） | × |
| ~~filterOption~~ | 是否根据输入项进行筛选。当其为一个函数时，会接收 <code>inputValue</code> <code>option</code> 两个参数，当 <code>option</code> 符合筛选条件时，应返回 true，反之则返回 false。<a href="/components/select-cn#select-demo-search">示例</a> | boolean &#124; function(inputValue, option) | true |  | × |
| ~~filterSort~~ | 搜索时对筛选结果项的排序函数, 类似<a href="https://developer.mozilla.org/en-US/docs/Web/JavaScript/Reference/Global_Objects/Array/sort">Array.sort</a>里的 compareFunction | (optionA: Option, optionB: Option, info: &#123; searchValue: string &#125;) =&gt; number | - | <code>searchValue</code>: 5.19.0 | × |
| getPopupContainer | 菜单渲染父节点。默认渲染到 body 上，如果你遇到菜单滚动定位问题，试试修改为滚动的区域，并相对其定位。<a href="https://codesandbox.io/s/4j168r7jw0">示例</a> | function(triggerNode) | () =&gt; document.body |  | × |
| labelInValue | 是否把每个选项的 label 包装到 value 中，会把 Select 的 value 类型从 <code>string</code> 变为 { value: string, label: ReactNode } 的格式 | boolean | false |  | × |
| listHeight | 设置弹窗滚动高度 | number | 256 |  | × |
| loading | 加载中状态 | boolean | false |  | × |
| loadingIcon | 自定义的加载图标 | ReactNode | <code>&lt;LoadingOutlined spin /&gt;</code> | 6.4.0 | 6.4.0 |
| maxCount | 指定可选中的最多 items 数量，仅在 <code>mode</code> 为 <code>multiple</code> 或 <code>tags</code> 时生效 | number | - | 5.13.0 | × |
| maxTagCount | 最多显示多少个 tag，响应式模式会对性能产生损耗 | number &#124; <code>responsive</code> | - | responsive: 4.10 | × |
| maxTagPlaceholder | 隐藏 tag 时显示的内容 | ReactNode &#124; function(omittedValues) | - |  | × |
| maxTagTextLength | 最大显示的 tag 文本长度 | number | - |  | × |
| menuItemSelectedIcon | 自定义多选时当前选中的条目图标 | ReactNode | <code>&lt;CheckOutlined /&gt;</code> |  | 6.4.0 |
| mode | 设置 Select 的模式为多选或标签 | <code>multiple</code> &#124; <code>tags</code> | - |  | × |
| notFoundContent | 当下拉列表为空时显示的内容 | ReactNode | <code>暂无数据</code> |  | × |
| open | 是否展开下拉菜单 | boolean | - |  | × |
| ~~optionFilterProp~~ | 已废弃，见 <code>showSearch.optionFilterProp</code> |  |  |  | × |
| optionLabelProp | 回填到选择框的 Option 的属性值，默认是 Option 的子元素。比如在子元素需要高亮效果时，此值可以设为 <code>value</code>。<a href="https://codesandbox.io/s/antd-reproduction-template-tk678">示例</a> | string | <code>children</code> |  | × |
| options | 数据化配置选项内容，相比 jsx 定义会获得更好的渲染性能 | { label, value }[] | - |  | × |
| optionRender | 自定义渲染下拉选项 | (option: FlattenOptionData&lt;BaseOptionType&gt; , info: &#123; index: number &#125;) =&gt; React.ReactNode | - | 5.11.0 | × |
| placeholder | 选择框默认文本 | ReactNode | - |  | × |
| placement | 选择框弹出的位置 | <code>bottomLeft</code> <code>bottomRight</code> <code>topLeft</code> <code>topRight</code> | bottomLeft |  | × |
| prefix | 自定义前缀 | ReactNode | - | 5.22.0 | × |
| removeIcon | 自定义的多选框清除图标 | ReactNode | <code>&lt;CloseOutlined /&gt;</code> |  | 6.4.0 |
| ~~searchValue~~ | 控制搜索文本 | string | - |  | × |
| ~~showArrow~~ | 是否显示箭头图标，请使用 <code>suffix=&#123;null&#125;</code> 替代 | boolean | true | - | × |
| showSearch | 配置是否可搜索 | boolean &#124; <a href="/components/select-cn#showsearch">Object</a> | 单选为 false，多选为 true | Object: 6.0.0 | 6.4.0 |
| size | 选择框大小 | <code>large</code> &#124; <code>medium</code> &#124; <code>small</code> | <code>medium</code> |  | × |
| status | 设置校验状态 | 'error' &#124; 'warning' | - | 4.19.0 | × |
| styles | 用于自定义 Select 组件内部各语义化结构的行内 style，支持对象或函数 | Record&lt;<a href="/components/select-cn#semantic-dom">SemanticDOM</a>, CSSProperties&gt; &#124; (info: &#123; props &#125;) =&gt; Record&lt;<a href="/components/select-cn#semantic-dom">SemanticDOM</a>, CSSProperties&gt; | - |  | 5.25.0 |
| suffix | 自定义的选择框后缀。以防止后缀被用于其他交互，替换的后缀默认不会响应展开、收缩事件，可以通过添加 <code>pointer-events: none</code> 样式透传。 | ReactNode &#124; (props) =&gt; ReactNode | <code>&lt;DownOutlined /&gt;</code> | 6.7.0 | 6.7.0 |
| ~~suffixIcon~~ | 自定义的选择框后缀图标，请使用 <code>suffix</code> 替代 | ReactNode | <code>&lt;DownOutlined /&gt;</code> |  | 6.4.0 |
| tagRender | 自定义 tag 内容 render，仅在 <code>mode</code> 为 <code>multiple</code> 或 <code>tags</code> 时生效 | (props) =&gt; ReactNode | - |  | × |
| labelRender | 自定义当前选中的 label 内容 render （LabelInValueType的定义见 <a href="https://github.com/react-component/select/blob/b39c28aa2a94e7754ebc570f200ab5fd33bd31e7/src/Select.tsx#L70">LabelInValueType</a>） | (props: LabelInValueType) =&gt; ReactNode | - | 5.15.0 | × |
| tokenSeparators | 自动分词的分隔符或自定义分词函数，仅在 <code>mode="tags"</code> 或 <code>mode="multiple"</code> 时生效 | string[] &#124; ((input: string) =&gt; string[]) | - | function: 6.5.0 | × |
| value | 指定当前选中的条目，多选时为一个数组。（value 数组引用未变化时，Select 不会更新） | string &#124; string[] &#124; <br>number &#124; number[] &#124; <br>LabeledValue &#124; LabeledValue[] | - |  | × |
| variant | 形态变体 | <code>outlined</code> &#124; <code>borderless</code> &#124; <code>filled</code> &#124; <code>underlined</code> | <code>outlined</code> | 5.13.0 &#124; <code>underlined</code>: 5.24.0 | 5.19.0 |
| virtual | 设置 false 时关闭虚拟滚动 | boolean | true | 4.1.0 | × |
| onActive | 键盘和鼠标交互时触发 | function(value: string &#124; number &#124; LabeledValue) | - |  | × |
| onBlur | 失去焦点时回调 | function | - |  | × |
| onChange | 选中 option，或 input 的 value 变化时，调用此函数 | function(value, option:Option &#124; Array&lt;Option&gt;) | - |  | × |
| onClear | 清除内容时回调 | function | - | 4.6.0 | × |
| onDeselect | 取消选中时调用，参数为选中项的 value (或 key) 值，仅在 <code>multiple</code> 或 <code>tags</code> 模式下生效 | function(value: string &#124; number &#124; LabeledValue) | - |  | × |
| ~~onDropdownVisibleChange~~ | 展开下拉菜单的回调，使用 <code>onOpenChange</code> 替换 | (open: boolean) =&gt; void | - |  | × |
| onOpenChange | 展开下拉菜单的回调 | (open: boolean) =&gt; void | - |  | × |
| onFocus | 获得焦点时回调 | (event: FocusEvent) =&gt; void | - |  | × |
| onInputKeyDown | 按键按下时回调 | (event: KeyboardEvent) =&gt; void | - |  | × |
| onPopupScroll | 下拉列表滚动时的回调 | (event: UIEvent) =&gt; void | - |  | × |
| ~~onSearch~~ | 文本框值变化时回调 | function(value: string) | - |  | × |
| onSelect | 被选中时调用，参数为选中项的 value (或 key) 值 | function(value: string &#124; number &#124; LabeledValue, option: Option) | - |  | × |

<details class="docs-blazor-api"><summary>Blazor API 映射（C# 参数）</summary>

以下折叠表格列出 Blazor 参数及其与 React v6 API 的映射。

| 参数 | 说明 | 类型 | 默认值 | 版本 | [全局配置](/components/config-provider#component-config) |
| --- | --- | --- | --- | --- | --- |
| AllowClear | 使用布尔值显示清除按钮，或传入 `SelectAllowClearOptions` 配置对象，对应 React 的 `allowClear`。 | OneOf&lt;bool, SelectAllowClearOptions> | false | 6.7.0 | 6.4.0 |
| ~~AutoClearSearchValue~~ | 旧版顶层设置；使用 `ShowSearch.AutoClearSearchValue` 与 React v6 的配置方式保持一致。 | bool | true |  | × |
| AutoComplete | 输入框的 HTML `autocomplete` 属性。 | string | `new-password` | 6.7.0 | × |
| ~~Bordered~~ | **已弃用：**为兼容旧代码而保留。请使用 `Variant` 设置选择器外观。 | bool | true |  | × |
| ClassNames | 自定义 Select 语义节点的类名。弹出层等嵌套节点使用 `popup.root` 这样的点分键。 | IReadOnlyDictionary&lt;string, string> | - | 6.0.0 | 5.25.0 |
| DefaultActiveFirstOption | 下拉菜单打开时是否默认激活第一个未禁用选项。 | bool | true |  | × |
| DefaultOpen | 首次渲染时是否打开下拉菜单。初始化后可使用 `Open` 控制开合状态。 | bool | false | 6.0.0 | × |
| ShowAction | 打开下拉菜单的触发方式，支持 `click` 和 `focus`；默认为 `click`。 | string[] | `click` | Blazor 扩展 | × |
| DefaultValue | 初始选中的选项。 | TItemValue | - |  | × |
| Disabled | 是否禁用 | bool | false |  | × |
| ~~DropdownClassName~~ | **已弃用：**旧版弹出层类名。请使用与 React `popupClassName` 对应的 `PopupClassName`。 | string | - |  | × |
| ~~DropdownMatchSelectWidth~~ | **旧版别名：**控制弹出层宽度。请使用 React v6 API 名称 `PopupMatchSelectWidth`。 | OneOf<bool, double, string> | true |  | × |
| ~~PopupClassName~~ | **旧版弹出层类名：**请改用 `ClassNames` 的 `popup.root` 键，与 React v6 保持一致。 | string | - | 6.0.0 | × |
| PopupMatchSelectWidth | 按 React v6 语义控制弹层宽度：`true` 与触发器同宽；`false` 按内容适配并关闭虚拟滚动；数字表示像素最小宽度。字符串 CSS 宽度作为 Blazor 扩展保留。 | OneOf<bool, double, string> | true | 6.0.0 | × |
| ~~DropdownRender~~ | 旧版自定义下拉内容参数。请使用 `PopupRender` 与 React v6 保持一致。 | Renderfragment | - |  | × |
| PopupRender | 自定义下拉框内容，与 React 的 `popupRender` 对应，为 `DropdownRender` 的兼容别名。 | RenderFragment&lt;RenderFragment> | - | 6.0.0 | × |
| ~~DropdownStyle~~ | **已弃用：**旧版弹出层内联样式，对应 React 的 `dropdownStyle`。 | string | - |  | × |
| FieldNames | 将自定义选项字段映射到 `Label`、`Value`、嵌套 `Options` 和分组 `GroupLabel`；可选的 `Title`、`GroupClassName`、`GroupTitle` 用于映射选项或分组的原生属性。 | SelectFieldNames | `{ label: "label", value: "value", options: "options", groupLabel: "label" }` | 6.0.0 | × |
| ~~FilterOption~~ | 旧版顶层过滤设置。请在 `ShowSearch` 中配置布尔值或 `(searchValue, option) => bool`；谓词形式可通过 `SelectShowSearchOptions<TItemValue, TItem>` 使用。 | bool? | true | 6.0.0 | × |
| ~~FilterSort~~ | 旧版顶层排序回调。请在 `ShowSearch` 中配置排序；回调会接收当前搜索文本。 | Func&lt;SelectOptionItem&lt;TItemValue, TItem&gt;, SelectOptionItem&lt;TItemValue, TItem&gt;, string, int&gt; | - | 6.0.0 | × |
| GetPopupContainer | 根据触发器元素选择弹出层容器，对应 React 的 `getPopupContainer`。默认通过 `PopupContainerSelector` 将弹层挂载到 `body`；设置此回调后可根据触发器选择容器。 | Func&lt;ElementReference, ElementReference> | `body`（通过 `PopupContainerSelector`） | 6.0.0 | × |
| LabelInValue | 是否在 value 中嵌入标签，将 value 的格式从 `TItemValue` 转换为 string (JSON) e.g. { "value": `TItemValue`, "label": "`标签值`" } | bool | false |  | × |
| ListHeight | 设置选项列表的最大高度，与 React `listHeight` 同名；别名对应 `PopupContainerMaxHeight`。 | int? | 256 | 6.0.0 | × |
| Loading | 显示加载指示器。 必须编写加载逻辑. | bool | false |  | × |
| LoadingIcon | 自定义下拉加载图标；未设置时显示内置图标。 | RenderFragment | 内置加载图标 | 6.0.0 | 6.4.0 |
| MaxCount | 多选或标签模式下可选择的最大数量 | int? | - | 6.0.0 | × |
| MaxTagCount | 最多显示的标签数量。设置为 `ResponsiveTag.Responsive` 时，会根据宽度折叠标签；响应式测量会增加性能开销。 | `OneOf<int, ResponsiveTag>` | -（不限制） |  | × |
| MaxTagPlaceholder | 隐藏 tag 时显示的内容.如果与 ResponsiveTag.Responsive 一起使用，请实现处理逻辑。 | RenderFragment<IEnumerable<TItem>>> | - |  | × |
| MaxTagTextLength | 最大显示的 tag 文本长度. | int | - |  | × |
| MenuItemSelectedIcon | 多选或标签模式下，已选选项显示的自定义图标。 | RenderFragment | 勾选图标 | 6.0.0 | 6.4.0 |
| Mode | 设置 Select 的模式为多选或标签 - `default` \| `multiple` \| `tags` | string | default |  | × |
| NotFoundContent | 当没有匹配结果时显示的内容 | RenderFragment | `暂无数据` |  | × |
| Open | 下拉菜单的打开状态. | bool | false |  | × |
| ~~OptionFilterProp~~ | **已弃用：**旧的顶层别名；请放到 `ShowSearch` 配置中以匹配 React v6.1。多个字段按 OR 方式匹配。 | OneOf&lt;string, string[]> | value | 6.0.0 | × |
| OptionLabelProp | **已弃用：**与 React 旧参数名称兼容，对应设置选中标签字段的 `LabelName`。 | string | - |  | × |
| Options | 选择项数据源，与 React 的 `options` 同名对应，为 `DataSource` 的兼容别名。 | IEnumerable&lt;TItem> | - | 6.0.0 | × |
| OptionRender | 自定义下拉选项，匹配 React 的 `optionRender(option, { index })`。模板接收 `SelectOptionRenderInfo<TItemValue, TItem>`，其中包含选项元数据、源数据项，以及当前可见排序列表中的从零开始的索引。 | RenderFragment&lt;SelectOptionRenderInfo&lt;TItemValue, TItem>> | - | 6.0.0 | × |
| Placeholder | 选择框默认文本 | string | - |  | × |
| Placement | 弹出层的位置。 | Placement | `BottomLeft` |  | × |
| Prefix | 自定义前缀内容，与 React `prefix` 同名，对应 `PrefixIcon`。 | RenderFragment | - | 6.0.0 | × |
| RemoveIcon | 自定义已选标签的移除图标。 | RenderFragment | 关闭图标 | 6.0.0 | 6.4.0 |
| ~~SearchValue~~ | 旧版顶层受控搜索文本。请在 `ShowSearch` 中配置以匹配 React v6；可使用 `SearchValueChanged` 或 `@bind-SearchValue` 进行绑定。 | string | - | 6.0.0 | × |
| ~~ShowArrow~~ | React 中已弃用；请使用 `SuffixIcon` 自定义或隐藏后缀。 | bool | true | 6.0.0 | × |
| ShowSearch | 使用布尔值启用搜索，或传入配置对象。配置支持 `AutoClearSearchValue`、`FilterOption`、`FilterSort`、`OptionFilterProp`、`SearchValue`、`OnSearch` 和 `SearchIcon`；使用 `SelectShowSearchOptions<TItemValue, TItem>` 可配置强类型过滤谓词。 | OneOf&lt;bool?, SelectShowSearchOptions> | 按模式决定 | 6.0.0 | 6.4.0 |
| Size | Select 输入框大小。Blazor 的 `Default` 对应 React 的 `medium`。 | `InputSize` | `Default`（对应 React 的 `medium`） |  | × |
| Status | 设置 `error` 或 `warning` 校验状态；未设置时继承 `FormItem` 的校验状态 | string | - |  | × |
| Styles | 自定义 Select 语义节点的内联样式。弹出层等嵌套节点使用 `popup.root` 这样的点分键。 | IReadOnlyDictionary&lt;string, string> | - | 6.0.0 | 5.25.0 |
| Suffix | 自定义后缀内容，与 React 兼容的 `SuffixIcon` 别名。 | RenderFragment | - | 6.7.0 | × |
| ~~SuffixIcon~~ | 自定义后缀图标的旧名称。请使用与 React `suffix` API 对应的 `Suffix`。 | RenderFragment | 内置箭头 |  | 6.4.0 |
| TagRender | 自定义 `multiple` 或 `tags` 模式下的已选标签。模板上下文为 `SelectTagRenderInfo<TItemValue, TItem>`。 | RenderFragment&lt;SelectTagRenderInfo&lt;TItemValue, TItem>> | - | 6.0.0 | × |
| LabelRender | 自定义当前选中项的标签。与 React 参数名称对应；模板上下文为选项源数据项。 | RenderFragment&lt;TItem> | - | 6.0.0 | × |
| TokenSeparators | 创建标签时用于分词的字符，或将当前输入映射为已提交值的函数，与 React v6 一致。 | `OneOf<char[], Func<string, IEnumerable<string>>>` | - | 6.5.0 | × |
| Value | 获取或设置选定的值。 | TItemValue | - |  | × |
| Variant | 选择器外观：`Outlined`、`Borderless`、`Filled` 或 `Underlined`。默认通过旧版 `Bordered` 值使用 `Outlined`。 | `InputVariant?` | `Outlined`（实际默认值） | 6.0.0 | 5.19.0 |
| Virtual | 是否启用虚拟滚动，与 React 的 `virtual` 对应，为 `EnableVirtualization` 的兼容别名。 | bool | true | 6.0.0 | × |
| OnActive | 弹出层打开时，高亮选项变化后传入该选项的值。 | EventCallback&lt;TItemValue> | - | 6.0.0 | × |
| OnBlur | Select 输入框失去焦点时调用，并接收焦点事件。 | EventCallback&lt;FocusEventArgs> | - |  | × |
| ValueChanged / ValuesChanged | 选中项变化时调用，对应 React 的 `onChange`。单选模式使用 `ValueChanged`，多选或标签模式使用 `ValuesChanged`；两者均支持双向绑定。 | `EventCallback<TItemValue>`（单选）/ `EventCallback<IEnumerable<TItemValue>>`（多选或标签） | - |  | × |
| OnClear | 清除操作完成后调用，与 React `onClear` 对应。 | EventCallback | - | 6.0.0 | × |
| OnDeselect | 多选或标签模式下取消选择选项时调用，参数为选项对象。 | EventCallback&lt;SelectOptionItem&lt;TItemValue, TItem>> | - | 6.0.0 | × |
| ~~OnDropdownVisibleChange~~ | 已弃用。下拉菜单可见状态变化时调用，请使用 `OnOpenChange`。 | Action&lt;bool> | - |  | × |
| OnOpenChange | 下拉菜单开合状态变化时的回调，与 React 的 `onOpenChange` 同名对应。 | EventCallback&lt;bool> | - | 6.0.0 | × |
| OnFocus | Select 输入框获得焦点时调用，并接收焦点事件。 | EventCallback&lt;FocusEventArgs> | - |  | × |
| OnInputKeyDown | Select 输入框获得焦点时按键调用。 | EventCallback&lt;KeyboardEventArgs> | - | 6.0.0 | × |
| OnPopupScroll | 下拉弹层滚动时调用。 | EventCallback&lt;EventArgs> | - | 6.0.0 | × |
| ~~OnSearch~~ | 已弃用的顶层搜索回调。请改在 `ShowSearch` 中配置 `OnSearch`。 | Action&lt;string> | - |  | × |
| OnSelect | 选择选项时调用，参数为包含值、标签和源数据的选项对象。 | EventCallback&lt;SelectOptionItem&lt;TItemValue, TItem>> | - | 6.0.0 | × |

</details>

### AllowClearConfig

| 参数 | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| ClearIcon | 自定义清除图标。 | RenderFragment | 内置清除图标 |
| Disabled | 为 true 时禁用清除操作。 | bool? | false |
| Label | 清除按钮的辅助技术名称。 | string | `Clear` |
| TabIndex | 可选的清除按钮键盘顺序。原生按钮默认可通过键盘聚焦。 | int? | — |

### showSearch

| 参数 | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| AutoClearSearchValue | 多选或标签模式下，选中后是否清空搜索文本。 | bool? | true |
| FilterOption | 启用内置过滤，或在 `SelectShowSearchOptions<TItemValue, TItem>` 中提供 `(searchValue, option) => bool` 谓词。强类型 option 上下文包含 `Value`、`Label` 和源数据 `Item`。 | bool? 或 `Func<string, SelectOptionItem<TItemValue, TItem>, bool>` | true |
| FilterSort | 对过滤结果排序，并保留选项源类型。 | Func&lt;SelectOptionItem&lt;TItemValue, TItem&gt;, SelectOptionItem&lt;TItemValue, TItem&gt;, string, int&gt; | - |
| OptionFilterProp | 用于匹配的选项字段；多个字段按 OR 方式匹配。 | OneOf&lt;string, string[]> | `value` |
| SearchValue | 受控搜索文本。 | string | - |
| OnSearch | 搜索输入变化时调用。 | Action&lt;string> | - |
| SearchIcon | 搜索时显示的自定义后缀图标。 | RenderFragment | 内置搜索图标 |

<details class="docs-blazor-api"><summary>Blazor 专属 ShowSearch 扩展</summary>

| 参数 | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| FilterOptionEnabled | 配置强类型 `FilterOption` 谓词时，用于启用或关闭过滤。 | bool? | true |
</details>

<details class="docs-blazor-api"><summary>Blazor 专属及旧版参数 (48)</summary>

以下参数用于扩展或保留 Blazor API，可与上方兼容 React 的参数同时使用。

| 参数 | 说明 | 类型 | 默认值 | 版本 |
| --- | --- | --- | --- | --- |
| AccessKey | 指定 [accesskey](https://developer.mozilla.org/en-US/docs/Web/HTML/Global_attributes/accesskey) 全局属性。  | string | |
| AutoFocus | 组件挂载后自动获取焦点。 | bool | false |  |
| BoundaryAdjustMode | `Dropdown` 调整策略（例如当浏览器调整大小时）        | TriggerBoundaryAdjustMode    | TriggerBoundaryAdjustMode.InView         |
| CustomTagLabelToValue | 将自定义标签（字符串）转换为 TItemValue 类型 | Func<string, TItemValue> | (label) => <br/>    (TItemValue)TypeDescriptor<br/>    .GetConverter(typeof(TItemValue))<br/>    .ConvertFromInvariantString(label) |  |
| DataSource | 此组件的数据源 | IEnumerable&lt;TItem> | - |  |
| DataSourceEqualityComparer | 将在 DataSource 更改检测期间使用的 EqualityComparer。 如果没有设置比较器，将使用默认比较器，它将仅比较标签和值属性的相等性. | IEqualityComparer&lt;TItem> | - |  |
| DefaultValues | 初始选中值，也用于重置 Form 时恢复选项。 | IEnumerable&lt;TItemValue> | - |  |
| DisabledName | 用作禁用指示器的属性名称. | string |  |  |
| DisabledPredicate | 指定禁用选项的判断条件 |  -  |  -  |
| DropdownMaxWidth | 不允许下拉菜单的宽度超过此处的值（例如“768px”）. | string | "auto" |  |
| SearchDebounceMilliseconds |推迟对搜索输入事件的处理，直到用户停止输入一个预定的时间。 | int        | 250    |
| EnableSearch | 为单选启用搜索。多选和标签模式默认可搜索，与 Ant Design v6 保持一致。 | bool | false |  |
| GroupName | 用作组指示符的属性的名称。 如果设置了该值，则条目将按组显示。 使用额外的 `SortByGroup` 和 `SortByLabel`. | string | - |  |
| HideSelected | 是否隐藏选中项. | bool | false |  |
| IgnoreItemChanges |用于提高速度。 如果希望更改标签名称、组名称或禁用指示器，请禁用此属性。 | bool | true |  |
| ItemTemplate | 用于自定义Item样式. | RenderFragment&lt;TItem> |  |  |
| LabelName | 用于标签的属性名称. | string |  |  |
| LabelTemplate | 用于自定义标签样式. | RenderFragment&lt;TItem> |  |  |
| LabelProperty | 指定 option 对象的 label属性 | `Func<TItem, string>` | - |
| ListboxStyle | 自定义下拉列表样式 | string | display: flex; flex-direction: column; |  |
| OnClearSelected | 当用户清除选择时调用. | Action | - |  |
| OnCreateCustomTag | 创建自定义标签时调用. | Action | - |  |
| OnDataSourceChanged | 数据源更改时调用. | Action | - |  |
| OnMouseEnter | 鼠标移入时回调 | Action | - |  |
| OnMouseLeave | 鼠标移出时回调 | Action | - |  |
| SearchValueChanged | 搜索文本变化时触发，可用于受控绑定。 | EventCallback&lt;string> | - | 6.0.0 |
| OnSelectedItemChanged | 当所选Item更改时调用. | Action&lt;TItem> | - |  |
| OnSelectedItemsChanged | 当所选Items(多选)更改时调用. | Action&lt;IEnumerable&lt;TItem>> | - |  |
| PopupContainerMaxHeight | 弹出容器的最大高度. | string | `256px` |  |
| PopupContainerSelector | 使用它来修复覆盖问题，例如 #area | string | body |  |
| PrefixIcon | 自定义前缀图标。 对于模式 `multiple` 和 `tags` 仅在未选择数据时可见. | RenderFragment | - |  |
| SelectOptions | 用于手动渲染选择Option. | RenderFragment | - |  |
| ShowArrowIcon | 是否显示下拉小箭头 | bool | true |  |
| ShowSearchIcon | 使单选模式可搜索 | bool | true |  |
| SortByGroup | 按组名排序项目. `None` \| `Ascending` \| `Descending` | SortDirection | SortDirection.None |  |
| SortByLabel | 按标签名对项目进行排序. `None` \| `Ascending` \| `Descending` | SortDirection | SortDirection.None |  |
| Style | 设置样式. | string | `width: 100%` |  |
| Tokenize | 可选回调，将搜索文本转换为已提交的值。仅适用于多选和标签模式；输入尚未完成时返回空序列。 | Func&lt;string, IEnumerable&lt;string&gt;&gt; | - |  |
| Values | 获取或设置 `multiple` 或 `tags` 模式下的选中值。 | IEnumerable&lt;TItemValue> | - |  |
| ValueName | 用于值的属性的名称. | string | - |  |
| ValueOnClear | 按下清除按钮时，值将设置为 ValueOnClear 中设置的值. | TItemValue | - | 0.11 |
| ValueProperty | 指定 option 对象的 value 属性. | `Func<TItem, TItemValue>` | - |

| ClearIcon | 旧版顶层自定义图标参数；配置对象中优先使用 `AllowClear.ClearIcon`。 | RenderFragment | 内置清除图标 | 6.0.0 |
| ClassNamesFunc | 根据当前 Select 实例计算语义类名，是 React 函数形式 `classNames` 在 Blazor 中的回调写法；设置后优先于 `ClassNames`。 | Func&lt;Select&lt;TItemValue, TItem>, IReadOnlyDictionary&lt;string, string>> | - | 6.0.0 |
| Direction | 此 Select 的文本方向，优先级高于从 `ConfigProvider` 继承的方向。 | string | 继承 |  |
| FilterExpression | 自定义搜索时过滤的逻辑。 | Func<SelectOptionItem<TItemValue, TItem>, string, bool> | (item, searchValue) => item.Label.Contains(searchValue, StringComparison.InvariantCultureIgnoreCase) |  |
| ListItemHeight | 设置虚拟滚动时估算的单个选项行高（像素）。自定义选项具有不同的固定行高时可设置；小于等于 0 时使用默认 32px。 | int? | 32 |  |
| StylesFunc | 根据当前 Select 实例计算语义内联样式，是 React 函数形式 `styles` 在 Blazor 中的回调写法；设置后优先于 `Styles`。 | Func&lt;Select&lt;TItemValue, TItem>, IReadOnlyDictionary&lt;string, string>> | - | 6.0.0 |
</details>

### Select 方法

通过组件引用调用以下方法，对应 React Select 的 `blur()` 和 `focus()`。

| 方法 | 说明 | .NET 返回类型 |
| --- | --- | --- |
| Blur() | 移除 Select 输入框的焦点。 | Task |
| Focus() | 聚焦 Select 输入框。 | Task |

### Option props

| 参数 | 说明 | 类型 | 默认值 | 版本 |
| --- | --- | --- | --- | --- |
| Class | 选项的附加 CSS 类名，对应 React 的 `className`。 | string | - |  |
| Disabled | 是否禁用此选项。 | bool | false |  |
| Title | 渲染在选项上的原生 `title` 属性。 | string | - | 6.0.0 |
| Value | 选项值。 | TItemValue | - |  |

使用 `ChildContent` 作为选项标签内容，对应 React `Option` 的 children。

<details class="docs-blazor-api"><summary>Blazor 专属 SelectOption 参数</summary>

| 参数 | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| Label | 选中此选项后显示的标签。 | string | - |
| Item | 直接渲染 `SelectOption` 时与选项关联的源数据。 | TItem | - |

</details>

### OptGroup props

React v6 的 `OptGroup` 提供以下属性。Blazor 通过选项数据表达分组，不提供独立的 `OptGroup` 组件：

| React 属性 | 说明 | React 类型 | Blazor 对应方式 |
| --- | --- | --- | --- |
| `key` | 分组 key。 | string | 没有对应的组件参数；渲染分组时请在源数据中保留稳定的 key。 |
| `label` | 分组标签。 | ReactNode | 嵌套数据使用 `FieldNames.GroupLabel`，平铺数据使用 `GroupName`。 |
| `className` | 分组的附加 CSS 类名。 | string | 嵌套分组数据使用 `FieldNames.GroupClassName`。 |
| `title` | 分组的原生 `title` 属性。 | string | 嵌套分组数据使用 `FieldNames.GroupTitle`。 |

嵌套数据会从分组对象读取 class 和 title；平铺数据则从每个分组中最先渲染的选项读取。嵌套分组选项使用 `FieldNames.Options`。平铺数据用法见[选项分组示例](#components-select-demo-optgroup)，嵌套数据见[字段名示例](#components-select-demo-fieldnames)。

## 常见问题

### 为什么 `tags` 模式搜索会出现重复选项？

当选项的 `label` 与 `value` 不同时可能出现这种情况。将 `ShowSearch.OptionFilterProp` 设为 `label`，即可按显示文本筛选。

### 如何控制点击 `PopupRender` 的内容时是否关闭下拉菜单？

Select 失去焦点时通常会关闭下拉菜单。若要由应用决定关闭时机，请使用受控参数 `Open` 和 `OnOpenChange` 回调。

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

### 如何在操作自定义弹出内容时保持下拉菜单打开？

阻止自定义内容的鼠标按下事件将焦点从 Select 移走。在 Razor 的 `PopupRender` 内容上使用 `@onmousedown:preventDefault`；必要时还可使用 `@onmousedown:stopPropagation`。

```razor
<Select TItemValue="string" TItem="string">
    <SelectOption Value="one">One</SelectOption>
    <PopupRender Context="options">
        <div @onmousedown:preventDefault @onmousedown:stopPropagation>
            <Button>自定义操作</Button>
            @options
        </div>
    </PopupRender>
</Select>
```

### 为什么自定义选项高度会导致虚拟滚动跳动？

Blazor 虚拟滚动默认按 32px 固定行高估算位置（React FAQ 中记录的内部估算值为 24px）。自定义选项具有不同的固定行高时，可通过 `ListItemHeight` 设置；如果选项行高不一致，请设置 `Virtual="false"`。`ListHeight` 用于控制弹出列表的最大高度。

### 为什么无障碍检查会报告缺少 `aria-*` 属性？

Select 的部分无障碍关联只会在控件激活时创建。检查前请先打开控件；如果输入框需要可访问名称，请提供 `aria-label` 或 `aria-labelledby`。虚拟滚动只把长列表的一部分渲染进 DOM；若辅助技术需要遍历全部选项，可设置 `Virtual="false"`。

### 为什么点击自定义标签的关闭按钮会打开下拉菜单？

鼠标按下事件可能在标签关闭前冒泡到 Select 触发器。使用 Tag 的 `PreventMouseDownDefault` 和 `StopMouseDownPropagation` 参数，或在 `TagRender` 中实现相同行为，避免关闭操作打开弹层。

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
