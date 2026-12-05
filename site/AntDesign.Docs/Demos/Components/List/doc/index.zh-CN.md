---
category: Components
type: 数据展示
title: List
subtitle: 列表
cols: 1
cover: https://gw.alipayobjects.com/zos/alicdn/5FrZKStG_/List.svg
tag: DEPRECATED
---

通用列表。

> **已废弃：**List 计划在下一个主版本中移除。新项目请使用 [Listy](/components/listy)，迁移方式参见[如何从 List 迁移](#faq-migrate-from-list)。

## 何时使用

最基础的列表展示，可承载文字、列表、图片、段落，常用于后台数据展示页面。

## API

### List

| 参数 | 说明 | 类型 | 默认值 | 版本 |
| --- | --- | --- | --- | --- |
| Bordered | 是否展示边框 | bool | false |  |
| Footer | 列表底部 | `RenderFragment` | - |  |
| Grid | 列表栅格配置 | `ListGridType` | - |  |
| Header | 列表头部 | `RenderFragment` | - |  |
| ItemLayout | 设置列表项的布局 | `ListItemLayout` | `Horizontal` |  |
| DataSource | 列表项数据源 | `IEnumerable<TItem>` | - |  |
| Loading | 加载数据时显示加载指示器 | bool | false |  |
| LoadMore | 加载更多内容 | `RenderFragment` | - |  |
| Pagination | 分页配置；设为 `null` 可隐藏分页 | `PaginationOptions` | - |  |
| NoResult | 旧参数，目前未使用 | string | - |  |
| Size | 列表尺寸 | `ListSize` | `Default` |  |
| Split | 是否显示列表项分割线 | bool | true |  |
| ChildContent | 根据 `DataSource` 渲染每个列表项的模板 | `RenderFragment<TItem>` | - |  |

### pagination

分页的配置项。

| 参数     | 说明               | 类型                        | 默认值   |
| -------- | ------------------ | --------------------------- | -------- |
| position | 指定分页显示的位置 | `top` \| `bottom` \| `both` | `bottom` |
| align | 指定分页对齐的位置 | `start` \| `center` \| `end` | `end` |

更多配置项，请查看 [`Pagination`](/components/pagination/)。

### List grid props

| 参数   | 说明                 | 类型   | 默认值 | 版本 |
| ------ | -------------------- | ------ | ------ | ---- |
| column | 列数                 | number | -      |      |
| gutter | 栅格间隔             | number | 0      |      |
| xs     | `<576px` 展示的列数  | number | -      |      |
| sm     | `≥576px` 展示的列数  | number | -      |      |
| md     | `≥768px` 展示的列数  | number | -      |      |
| lg     | `≥992px` 展示的列数  | number | -      |      |
| xl     | `≥1200px` 展示的列数 | number | -      |      |
| xxl    | `≥1600px` 展示的列数 | number | -      |      |
| xxxl   | `≥1920px` 展示的列数 | number | -      | 6.3.0 |

React 6.3.0 及以上版本支持 `xxxl`；当前 Blazor 版 `ListGridType` 的响应式断点最多支持到 `xxl`。

### List.Item

| 参数 | 说明 | 类型 | 默认值 | 版本 |
| --- | --- | --- | --- | --- |
| Actions | 列表操作组 | `RenderFragment[]` | - |  |
| ClassNames | 自定义 `actions` 和 `extra` 语义槽位的类名 | `IReadOnlyDictionary<string, string>` | - | 6.0.0 |
| OnClick | 列表项点击时触发 | `EventCallback` | - |  |
| NoFlex | 禁用列表项默认的 flex 布局 | bool | false |  |
| Extra | 列表项额外内容 | `RenderFragment` | - |  |
| Styles | 自定义 `actions` 和 `extra` 语义槽位的内联样式 | `IReadOnlyDictionary<string, string>` | - | 6.0.0 |

### List.Item.Meta

| 参数        | 说明               | 类型              | 默认值 | 版本 |
| ----------- | ------------------ | ----------------- | ------ | ---- |
| Avatar | 头像图片地址 | string | - |  |
| AvatarTemplate | 自定义头像内容，优先于 `Avatar` | `RenderFragment` | - |  |
| Description | 列表项描述 | string | - |  |
| DescriptionTemplate | 自定义描述内容，优先于 `Description` | `RenderFragment` | - |  |
| Title | 列表项标题 | string | - |  |
| TitleTemplate | 自定义标题内容，优先于 `Title` | `RenderFragment` | - |  |

### Blazor 专属 List 参数

Blazor 使用 `DataSource` 和 `ChildContent` 渲染列表项，对应 React 的 `dataSource` 与 `renderItem`。`ListItem.OnClick`、`ListItem.NoFlex` 和 `List.NoResult` 是 Blazor 专属参数。`Loading` 目前只接受 `bool`（React 还接受 `SpinProps`）；将 `Pagination` 设为 `null` 可隐藏分页（React 使用 `false`）。空状态文本通过 LocaleProvider 配置，React 对应 `locale.emptyText`。Blazor 列表通过模板渲染，因此不需要 `RowKey`。

## 常见问题

### List 废弃后有什么替代组件？

请使用 Ant Design 6.6.0 起提供的 [Listy](/components/listy)。它是 List 的继任者，内置虚拟滚动、分组吸顶、程序化滚动，并支持灵活的列表项渲染。

### 如何从 List 迁移？ {#faq-migrate-from-list}

列表在不同场景中的结构各异，因此很难逐项对应迁移。Listy 的 `itemRender` 可以直接组合 List 原先提供的预设结构。

- **数据和渲染：**将 `dataSource` 映射为 `items`，将 `renderItem` 映射为 `itemRender`。`rowKey` 含义不变，但在 Listy 中必填；若依赖旧默认值，请显式设置 `rowKey="key"`。大数据量场景可配合 `height` 开启 `virtual`。
- **行内容：**在 `itemRender` 中组合 `List.Item`、`List.Item.Meta`、`actions` 和 `extra`。
- **列表外围内容：**在 Listy 外部放置 `header` 和 `footer`，加载状态可用 [Spin](/components/spin) 包裹；分页时自行切片 `items` 并搭配 [Pagination](/components/pagination)。加载更多可参考 [无限加载示例](/components/listy#listy-demo-infinite)。
- **栅格布局：**建议用 [Row 和 Col](/components/grid) 搭配 [Card](/components/card) 代替 List 的 `grid`。
