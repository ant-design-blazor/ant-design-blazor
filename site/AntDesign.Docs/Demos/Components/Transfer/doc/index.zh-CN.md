---
category: Components
subtitle: 穿梭框
type: 数据录入
cols: 1
title: Transfer
cover: https://gw.alipayobjects.com/zos/alicdn/QAXskNI4G/Transfer.svg
---

双栏穿梭选择框。

## 何时使用

- 需要在多个可选项中进行多选时。
- 比起 Select 和 TreeSelect，穿梭框占据更大的空间，可以展示可选项的更多信息。

穿梭选择框用直观的方式在两栏中移动元素，完成选择行为。

选择一个或以上的选项后，点击对应的方向键，可以把选中的选项移动到另一栏。其中，左边一栏为 `source`，右边一栏为 `target`，API 的设计也反映了这两个概念。

## API

### Transfer

| 参数 | 说明 | 类型 | 默认值 | 版本 |
| --- | --- | --- | --- | --- |
| DataSource | 数据源，其中的数据将会被渲染到左边一栏中，`targetKeys` 中指定的除外。 | List\<TransferItem> | null |  |
| Disabled | 是否禁用 | bool | false |  |
| Status | 设置穿梭框列表的校验状态（`error` 或 `warning`）。 | string | - |  |
| Footer | 两侧面板的页脚文字 | string | - |  |
| FooterTemplate | 自定义页脚内容，优先于 Footer | RenderFragment | - |  |
| Style | 修改整个组件的样式 | string |  |  |
| ClassNames | 自定义语义节点的 CSS 类。可使用 `header` 等通用键，或 `source.header`、`target.header` 等方向限定键。 | IReadOnlyDictionary<string, string> | null |  |
| Styles | 自定义语义节点的行内 CSS。通用样式与方向限定样式会合并，方向限定声明优先。 | IReadOnlyDictionary<string, string> | null |  |
| Operations | 默认按钮的文案，依次对应向右、向左 | string[] | - |  |
| Actions | 自定义每个操作按钮。通过上下文读取 Direction、Disabled，调用 MoveAsync() 移动选中项 | RenderFragment&lt;TransferActionContext&gt; | - |  |
| SelectionsIcon | 自定义列表标题中的批量操作图标 | RenderFragment | - |  |
| OneWay | 单向移动。目标列表改为逐项删除，禁用项不可移除 | bool | false |  |
| Pagination | 内置列表分页。使用自定义列表模板时由模板自行分页 | bool | false |  |
| PageSize | 每页显示的条数 | int | 10 |  |
| Render | 每行数据渲染函数，该函数的入参为 `DataSource` 中的项，返回值为 OneOf<string, RenderFragment>。 | Func<TransferItem, OneOf<string, RenderFragment>> |  |  |
| SelectedKeys | 设置选中项。支持 `@bind-SelectedKeys` 双向绑定；单向传入时，需在变更回调中更新该值以控制选中状态。 | string\[] | \[] |  |
| SelectedKeysChanged | 选中项变化时触发，也用于 `@bind-SelectedKeys`。 | EventCallback\<IEnumerable\<string\>> |  |  |
| ShowSearch | 是否显示搜索框 | bool | false |  |
| FilterOption | 自定义搜索过滤谓词。 | Func<string, TransferItem, bool> | 搜索标题 |  |
| ShowSelectAll | 是否展示全选勾选框 | bool | true |  |
| TargetKeys | 目标列表的键及显示顺序，支持 @bind-TargetKeys | IEnumerable&lt;string&gt; | `[]` |  |
| TargetKeysChanged | 移动或移除条目后返回新的目标键集合 | EventCallback&lt;IEnumerable&lt;string&gt;&gt; | - |  |
| Titles | 标题集合，顺序从左至右 | string\[] | \['', ''] |  |
| SelectAllLabels | 自定义源和目标面板全选复选框旁的标签，可传入文本或接收已选数和总数的模板。 | `OneOf<string, RenderFragment<TransferSelectAllLabelInfo>>[]` | `null` |  |
| Locale | 语言配置，包括过filter，空文本，项目单元等 | TransferLocale |  |  |
| ListStyle | 两个穿梭框的自定义样式 | Func<TransferDirection,string> | | |
| OnChange | 选项在两栏之间转移时的回调函数 | TransferSelectChangeArgs |  |  |
| OnScroll | 选项列表滚动时的回调函数 | TransferScrollArgs |  |  |
| OnSearch | 搜索框内容时改变时的回调函数 | TransferSearchArgs | - |  |
| OnSelectChange | 选中项发生改变时的回调函数 | TransferSelectChangeArgs |  |  |

### 语义节点样式

`ClassNames` 和 `Styles` 支持 `root`、`section`、`header`、`title`、`body`、`list`、`item`、`itemIcon`、`itemContent`、`footer`、`actions` 等通用语义节点。`source` 和 `target` 分别表示左侧和右侧区域；使用 `source.item`、`target.header` 等点分隔键可以只定制一侧的对应节点。

<code src="./demo/SemanticStyle.razor">Semantic DOM 样式</code>

### Render Props

Transfer 的 `ChildContent` 是一个带 `TransferSidePanelContext<TransferItem>` 的模板。Transfer 会将同一个模板用于左右面板；Table demo 根据当前方向显示对应数据，Tree demo 只在左侧显示树，并通过 `DefaultContent` 在右侧回退到默认列表。

| 属性             | 说明                     | 类型                                      |
| ---------------- | ------------------------ | ----------------------------------------- |
| Direction        | 当前面板方向（左/右）    | `TransferDirection`                       |
| DataSource       | 当前面板过滤后的数据     | `IReadOnlyList<TransferItem>`              |
| SelectedKeys     | 当前面板选中的 key       | `IReadOnlySet<string>`                     |
| TargetKeys       | 目标面板中的 key         | `IReadOnlySet<string>`                     |
| Disabled         | Transfer 是否禁用        | `bool`                                     |
| KeySelector      | 获取数据项 key 的函数    | `Func<TransferItem, string>`               |
| SelectItemAsync  | 更新当前面板条目选中状态 | `Task SelectItemAsync(string key, bool selected)` |
| FilteredItems | 当前侧已筛选的数据，与 DataSource 相同 | IReadOnlyList&lt;TransferItem&gt; |
| OnItemSelectAll | 批量选择或取消选择指定键，跳过禁用项并保留其他选项 | Task OnItemSelectAll(IEnumerable&lt;string&gt; keys, bool selected) |
| DefaultContent   | 默认条目列表模板         | `RenderFragment`                           |

## 注意

按照 Blazor 的[规范](http://facebook.github.io/react/docs/lists-and-keys.html#keys)，所有的组件数组必须绑定 key。在 Transfer 中，`DataSource`里的数据值需要指定 `Key` 值。对于 `DataSource` 默认将每列数据的 `Key` 属性作为唯一的标识。

如果你的数据没有这个属性，务必使用 `rowKey` 来指定数据列的主键。
