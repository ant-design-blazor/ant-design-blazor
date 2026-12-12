---
category: Components
subtitle: 高性能列表
type: 数据展示
title: Listy
cols: 1
tag: 6.6.0
---

Listy 将数据渲染为列表，支持分组、吸顶标题和虚拟滚动。

## API

| 参数 | 说明 | 类型 | 默认值 | 版本 |
| --- | --- | --- | --- | --- |
| Items | 列表数据。 | `IReadOnlyList<TItem>` | - | 6.6.0 |
| ItemRender | 渲染一行。 | `RenderFragment<TItem>` | - | 6.6.0 |
| RowKey | 为列表项指定稳定的键。 | `Func<TItem, object>` | index | 6.6.0 |
| Height | 滚动区域最大高度，单位为像素。 | `int` | 0 | 6.6.0 |
| Virtual | 当 Height 大于零时，仅渲染视口附近的行。 | `bool` | false | 6.6.0 |
| ItemHeight | 虚拟滚动时的行高估计值，单位为像素。 | `int` | 32 | - |
| ScrollWidth | 虚拟列表横向滚动的内容宽度，单位为像素。 | `int` | 0 | 6.7.0 |
| Group | 使用 KeySelector 分组，通过 Title 渲染标题。 | `ListyGroupOptions<TItem>` | - | 6.6.0 |
| Sticky | 滚动时将分组标题固定在顶部。 | `bool` | false | 6.6.0 |
| RowHoverable | 鼠标悬停时高亮列表项。 | `bool` | true | 6.7.0 |
| ClassNames | 设置 root、groupHeader 和 item 的类名。 | `Dictionary<string, string>` 或回调 | - | 6.6.0 |
| Styles | 为语义节点设置内联样式。 | `Dictionary<string, Dictionary<string, string>>` 或回调 | - | 6.6.0 |
| OnScroll | 滚动时接收滚动位置与容器尺寸。 | `EventCallback<ListyScrollEventArgs>` | - | 6.6.0 |
| DataSource | 用可枚举数据替代 Items。 | `IEnumerable<TItem>` | - | - |
| ItemTemplate | 未指定 ItemRender 时使用的模板。 | `RenderFragment<TItem>` | - | - |
| GroupBy | 根据字符串键分组。 | `Func<TItem, string>` | - | - |
| GroupHeaderTemplate | 渲染分组名称。 | `RenderFragment<string>` | - | - |

### ScrollToAsync

通过 `ListyScrollToConfig` 的 `Top`、`Left` 指定像素位置，或使用 `Key`、`GroupKey` 定位已渲染的列表项或分组。
