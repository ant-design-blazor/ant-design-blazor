---
category: Components
subtitle: 树选择
type: 数据录入
title: TreeSelect
cover: https://gw.alipayobjects.com/zos/alicdn/Ax4DA0njr/TreeSelect.svg
---

树型选择控件。

## 何时使用

类似 Select 的选择控件，可选择的数据结构是一个树形结构时，可以使用 TreeSelect，例如公司层级、学科系统、分类目录等等。

## API

### TreeSelect props

| 参数 | 说明 | 类型 | 默认值 | 版本 |
| --- | --- | --- | --- | --- |
| AccessKey | 指定 [accesskey](https://developer.mozilla.org/en-US/docs/Web/HTML/Global_attributes/accesskey) 全局属性。  | string | |
| AllowClear | 支持清除. Has no effect if Value type default is also in the list of options, unless used with `ValueOnClear`. | bool | false |  |
| MaxCount | 多选模式下最多可选择的项目数。 | int? | - |  |
| ClassNames | 通过语义路径自定义各节点 class，使用 `root`、`item`、`popup.root` 等扁平键。 | IReadOnlyDictionary&lt;string, string&gt; | - |  |
| AutoClearSearchValue | 是否在选中项后清空搜索框 | bool | true |  |
| BoundaryAdjustMode | `Dropdown` 调整策略（例如当浏览器调整大小时）        | TriggerBoundaryAdjustMode    | TriggerBoundaryAdjustMode.InView         |
| CustomTagLabelToValue | 将自定义标签（字符串）转换为 TItemValue 类型 | Func<string, TItemValue> | (label) => <br/>    (TItemValue)TypeDescriptor<br/>    .GetConverter(typeof(TItemValue))<br/>    .ConvertFromInvariantString(label) |  |
| DefaultValues | 当`Mode = multiple` \| `tags` - 在初始化期间和在表单中按下重置按钮时使用这些值. | IEnumerable&lt;TItemValues> | - |  |
| Disabled | 是否禁用 | bool | false |  |
| DropdownMatchSelectWidth |  将匹配下拉宽度： <br/>- for boolean: `true` - 下拉列表中最宽的项目 <br/> - for string: with value (e.g.: `256px`). | OneOf<bool, string> | true |  |
| DropdownMaxWidth | 不允许下拉菜单的宽度超过此处的值（例如“768px”）. | string | "auto" |  |
| DropdownRender | 自定义下拉框内容 | Renderfragment | - |  |
| SearchDebounceMilliseconds |推迟对搜索输入事件的处理，直到用户停止输入一个预定的时间。 | int        | 250    |
| EnableSearch | 指示搜索功能是否处于活动状态。 对于Mode = `tags` 始终为 `true`。 | bool | false |  |
| HideSelected | 是否隐藏选中项. | bool | false |  |
| ItemValue    | 指定 Item 中作为选项 Value 的属性，也可以指定 Item 本身。(替代 ValueName）| Func<TITem,TItemValue> |  -  |
| ItemLabel    | 指定 Item 中作为选项 Label 的属性。(替代 LabelName）| Func<TITem,string> |  -  |
| LabelInValue | 是否在 value 中嵌入标签，将 value 的格式从 `TItemValue` 转换为 string (JSON) e.g. { "value": `TItemValue`, "label": "`标签值`" } | bool | false |  |
| LabelName | 用于标签的属性名称. | string |  |  |
| LabelTemplate | 用于自定义标签样式. | RenderFragment&lt;TItem> |  |  |
| Loading | 显示加载指示器。 必须编写加载逻辑. | bool | false |  |
| MaxTagCount | 最多显示多少个 tag，响应式模式会对性能产生损耗 | int | `ResponsiveTag.Responsive` | - |  |
| MaxTagTextLength | 最大显示的 tag 文本长度. | int | - |  |
| Mode | 设置 Select 的模式为多选或标签 - `default` \| `multiple` \| `tags` | string | default |  |
| OnClearSelected | 当用户清除选择时调用. | Action | - |  |
| OnFocus | 获得焦点时回调 | Action | - |  |
| OnMouseEnter | 鼠标移入时回调 | Action | - |  |
| OnMouseLeave | 鼠标移出时回调 | Action | - |  |
| OnSearch | 文本框值变化时回调 | EventCallback&lt;string> | - |  |
| OnSelectedItemChanged | 当所选Item更改时调用. | Action&lt;TItem> | - |  |
| OnSelectedItemsChanged | 当所选Items(多选)更改时调用. | Action&lt;IEnumerable&lt;TItem>> | - |  |
| Open | 下拉菜单的打开状态. | bool | false |  |
| Placeholder | 选择框默认文本 | string | - |  |
| PopupContainerMaxHeight | 弹出容器的最大高度. | string | `256px` |  |
| PopupContainerSelector | 使用它来修复覆盖问题，例如 #area | string | body |  |
| PrefixIcon | 自定义前缀图标。 对于模式 `multiple` 和 `tags` 仅在未选择数据时可见. | RenderFragment | - |  |
| SelectOptions | 用于手动渲染选择Option. | RenderFragment | - |  |
| ShowArrowIcon | 是否显示下拉小箭头 | bool | true |  |
| ShowSearchIcon | 使单选模式可搜索 | bool | true |  |
| Size | 组件大小,可选: `small` \| `default` \| `large` | string | default |  |
| SortByGroup | 按组名排序项目. `None` \| `Ascending` \| `Descending` | SortDirection | SortDirection.None |  |
| SortByLabel | 按标签名对项目进行排序. `None` \| `Ascending` \| `Descending` | SortDirection | SortDirection.None |  |
| Style | 设置样式. | string | `width: 100%` |  |
| Status | 校验状态，可选 `error` 或 `warning`；未设置时继承所在 FormItem 的状态。 | string | - |  |
| Styles | 通过语义路径自定义各节点行内 CSS，使用 `root`、`item`、`popup.root` 等扁平键。 | IReadOnlyDictionary&lt;string, string&gt; | - |  |
| SuffixIcon | 自定义的选择框后缀图标 | RenderFragment | - |  |
| Variant | 选择器外观：`outlined`、`filled`、`borderless` 或 `underlined`。未设置时根据 `Bordered` 推导。 | InputVariant? | `outlined` |  |
| Value |获取或设置选定的值。 | TItemValue | - |  |
| Values | 获取或设置选定的值(多选). | IEnumerable&lt;TItemValues> | - |  |
| ValueChanged | 用于双向绑定. | EventCallback&lt;TItemValue> | - |  |
| ValuesChanged | 用于双向绑定(多选). | EventCallback&lt;IEnumerable&lt;TItemValue>> | - |  |
| ValueName | 用于值的属性的名称. | string | - |  |
| ValueOnClear | 按下清除按钮时，值将设置为 ValueOnClear 中设置的值. | TItemValue | - | 0.11 |

### Tree props

| 参数 | 说明 | 类型 | 默认值 | 版本 |
| --- | --- | --- | --- | --- |
| ShowExpand | 显示展开图标 | boolean | true |  |
| ShowTreeLine | 显示连接线 | boolean | false |  |
| ShowIcon | 显示节点图标 | boolean | false |  |
| ShowLeafIcon | 显示子叶图标（如果 ShowLeafIcon 未赋值, 会等于 `ShowLine` 的值） | boolean | false |  |
| Multiple  |  允许选择多个树节点 | boolean | false  |   |
| TreeCheckable |  是否可勾选节点 | boolean  | false  |   |
| TreeCheckStrictly | checkable 状态下节点选择完全受控（父子节点选中状态不再关联） | boolean  | false  |   |
| ShowCheckedStrategy | 配置 treeCheckable 时，定义选中项回填的方式。ShowAll: 显示所有选中节点(包括父节点)。ShowParent: 只显示父节点(当父节点下所有子节点都选中时)。 默认只显示子节点 | TreeCheckedStrategy  | ShowChild  |   |
| CheckOnClickNode |  点击节点标题选中或取消选中节点 | boolean  | true  |   |
| SearchExpression  | 自定义搜索匹配方法  |  Func\<TreeNode\<TItem\>, bool\> | null  |   |
| MatchedStyle  | 搜索匹配关键字高亮样式 | string  | null  |   |
| MatchedClass  | 搜索匹配关键字高亮样式 | string  | null  |   |
| DataSource | 数据源 | List  |  null  |   |
| TitleExpression  |  指定一个方法，该表达式返回节点的文本。 | Func  |   |   |
| KeyExpression |  指定一个返回节点Key的方法。 |  Func |   |   |
| IconExpression  |  指定一个返回节点名称的方法。 | Func  |   |   |
| IsLeafExpression  | 返回一个值是否是页节点  | Func  |   |   |
| ChildrenExpression  | 返回子节点的方法  | Func  |   |   |
| DisabledExpression  |  指定一个返回禁用节点的方法 | Func  |   |   |
| CheckableExpression  |  指定一个返回可勾选节点的方法 | Func  |   |   |
| SelectableExpression  |  指定一个返回可选择节点的方法 | Func  |   |   |
| TreeDefaultExpandAll  |  默认展开所有节点 |  boolean  | false  |   |
| TreeDefaultExpandParent  |  默认展开顶级父节点 | boolean  | false  |   |
| TreeDefaultExpandedKeys  |  默认展开的节点 | string[]  | null |   |
| ExpandedKeys  |  （受控）展开指定的树节点 | string[]  |  null  |   |
| ExpandOnClickNode |  点击节点标题展开或收缩节点 | boolean  | false  |   |

### Tree EventCallback

| 参数 | 说明 | 类型 | 默认值 | 版本 |
| --- | --- | --- | --- | --- |
| OnNodeLoadDelayAsync  |  异步加载时回调，方法异步使用 async  | EventCallback  |   |   |
| OnTreeNodeSelect  |  选择节点时触发  | EventCallback  |   |   |

### Tree RenderFragment

| 参数 | 说明 | 类型 | 默认值 | 版本 |
| --- | --- | --- | --- | --- |
| TitleTemplate |  自定义标题模板 | RenderFragment  |   |   |
| TitleIconTemplate | 自定义标题Icon  |  RenderFragment |   |   |

### TreeNode props

| 参数 | 说明 | 类型 | 默认值 | 版本 |
| --- | --- | --- | --- | --- |
| Key  |  节点key  | string  |   |   |
| Disabled |  是否禁用 | string  |   |   |
| Checkable | 是否可勾选  |  boolean |  true |   |
| Checked | 是否勾选（支持双向绑定）  |  boolean |  false |   |
| DisableCheckbox | 禁用复选框  |  boolean |  false |   |
| Selectable | 是否可选择  |  boolean |  true |   |
| Selected | 是否选中（支持双向绑定）  |  boolean |  false |   |
| Expanded | 是否展开（支持双向绑定）  |  boolean |  false |   |
| Title | 标题  |  string |  false |   |
| TitleTemplate | 标题模板 | RenderFragment | null |  |
| Icon | 标题前图标  |  string |  false |   |
| IconTemplate | 标题前图标模板 | RenderFragment | null |  |
| DataItem | 数据项  |  Type |  |   | 
| SwitcherIcon | 该节点的展开图标 | string | null | |
| SwitcherIconTemplate | 该节点的展开图标 | RenderFragment | null | |

### React API mapping

上方表格描述 Blazor 原生 API。以下列出 React TreeSelect 中命名或参数形状不同的主要属性：

| React 属性 | Blazor API | 映射说明 |
| --- | --- | --- |
| `value` / `onChange` | `Value` / `ValueChanged`；`Values` / `ValuesChanged` | 单选使用单值绑定，多选或可勾选模式使用集合绑定。回调参数与 React 的 `label`、`extra` 不同。 |
| `defaultValue` | `Value` 或 `DefaultValues` | 单选初始值使用 `Value`，多选初始值使用 `DefaultValues`；Blazor 没有单独的非受控 `defaultValue` 参数。 |
| `showSearch` | `EnableSearch`、`SearchExpression`、`SearchValue`、`OnSearch` | 提供启用搜索及搜索操作；React 嵌套的 `showSearch` 配置对象没有对应的单一参数。 |
| `fieldNames` | `ItemValue`、`ItemLabel`、`ChildrenExpression`、`TitleExpression`、`KeyExpression` | 使用强类型表达式描述数据项结构，而不是字段名称对象。 |
| `treeData` | `DataSource` 及树表达式 | 提供层级数据；数据项字段与默认约定不同时，通过表达式指定 key、标题、子节点和叶子节点。 |
| `loadData` | `OnNodeLoadDelayAsync` | Blazor 回调接收 `TreeEventArgs<TItem>`，并等待异步加载完成。 |
| `popupMatchSelectWidth` | `DropdownMatchSelectWidth` | Blazor 接受 `bool` 或 CSS 宽度文本；React 数值宽度可用 CSS 字符串表示。React 的 `false` 还会关闭虚拟滚动，Blazor 此参数不联动该行为。 |
| `treeExpandedKeys` | `ExpandedKeys`、`ExpandedKeysChanged` | 设置受控展开节点，并通过回调进行双向绑定。 |
| `onTreeExpand` | `OnExpand` | 提供展开键、受影响的 `TreeNode<TItem>` 和展开状态。 |
| `switcherIcon` | `SwitcherIcon`、`SwitcherIconTemplate` | 内置图标使用图标类型字符串；自定义内容使用 RenderFragment。 |
| `treeIcon` | `ShowIcon`、`TitleIconTemplate` | 控制节点图标显示或提供自定义图标模板。 |
| `showArrow` | `ShowArrowIcon` | 使用继承自选择器的箭头设置。 |
| `treeLine` | `ShowTreeLine`、`ShowLeafIcon` | Blazor 将连线开关和叶子图标开关拆开；React 还接受配置对象。 |
| `treeTitleRender` | `TitleTemplate` | RenderFragment 接收 `TreeNode<TItem>`，与 React 节点数据参数形状不同。 |
| `treeDataSimpleMode` | — | 没有扁平数据模式开关；请传入层级 `DataSource` 并提供 `ChildrenExpression`。 |
| `notFoundContent` | — | TreeSelect 当前没有按实例设置空内容的参数。 |

## Semantic DOM

`ClassNames` 和 `Styles` 使用语义路径作为字典键；`Styles` 的值为 CSS 声明字符串。弹层节点使用点分隔路径。

| 语义路径 | 对应元素 |
| --- | --- |
| `root` | 选择器触发器根节点 |
| `prefix` | 前缀元素 |
| `input` | 输入元素 |
| `suffix` | 后缀元素 |
| `content` | 已选值/输入内容 |
| `placeholder` | 占位符 |
| `item` | 已选标签 |
| `itemContent` | 已选标签内容 |
| `itemRemove` | 已选标签移除按钮 |
| `popup.root` | 弹层根节点 |
| `popup.item` | 树节点 |
| `popup.itemTitle` | 树节点标题 |
| `popup.itemSwitcher` | 树节点展开/收起切换器 |


