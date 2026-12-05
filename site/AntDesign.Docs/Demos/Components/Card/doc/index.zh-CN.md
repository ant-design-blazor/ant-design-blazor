---
category: Components
type: 数据展示
title: Card 
subtitle: 卡片
cols: 1
cover: https://gw.alipayobjects.com/zos/antfincdn/NqXt8DJhky/Card.svg
---

通用卡片容器.

## 何时使用

- 最基础的卡片容器，可承载文字、列表、图片、段落，常用于后台概览页面。


## API

通用参数见 [Common props](/docs/react/common-props)。

### Card

| 参数 | 说明 | 类型 | 默认值 | 版本 | [全局配置](/components/config-provider#component-config) |
| --- | --- | --- | --- | --- | --- |
| Actions | 显示在 Card 底部的操作项。 | `IList<RenderFragment>` | - |  | × |
| ActiveTabKey | 当前标签的 key。 | string | - | 6.7.0 | × |
| Bordered | 是否显示边框，建议使用 `Variant`。 | bool | true | - | × |
| BodyStyle | 已弃用的内容区样式，建议用 `Styles` 设置 `body` 槽位。 | string | - | - | × |
| Variant | 卡片外观：`Outlined` 或 `Borderless`。 | `CardVariant` | `Outlined` | 5.24.0 | 5.24.0 |
| ClassNames | Card 语义节点的类名。 | `IReadOnlyDictionary<string, string>` | - | 5.14.0 | × |
| Cover | 卡片封面内容。 | `RenderFragment` | - |  | × |
| DefaultActiveTabKey | 未设置 `ActiveTabKey` 时的初始标签 key；省略时选中第一个标签。 | string | 第一个标签 |  | × |
| Extra | 卡片右上角的内容。 | `RenderFragment` | - |  | × |
| Hoverable | 鼠标悬停时是否抬起卡片。 | bool | false |  | × |
| HeadStyle | 已弃用的头部样式，建议用 `Styles` 设置 `header` 槽位。 | string | - | - | × |
| Loading | 是否显示加载占位内容。 | bool | false |  | × |
| Size | 卡片尺寸。 | `CardSize` | `Default`（medium） |  | × |
| TabBarExtraContent | 标签栏末尾的额外内容。 | `RenderFragment` | - | 6.7.0 | × |
| TabList | 显示在卡片头部的标签。每项支持 `Key`、`Label`（或旧字段 `Tab`）、`Disabled`、`Closable`。 | `IReadOnlyList<CardTabListItem>` | - | 6.7.0 | × |
| TabProps | 转发给嵌套 Tabs 的配置：类型、active key、左侧额外内容、动画、对齐、位置、尺寸、间距、栏样式/类名和指示条。Card 自己管理的值以 `ActiveTabKey`、`DefaultActiveTabKey`、`TabBarExtraContent`、`OnTabChange` 为准。 | `CardTabsOptions` | - | 6.7.0 | × |
| Title | 卡片标题。 | string 或 `RenderFragment` | - |  | × |
| Type | 卡片样式类型。 | `CardType` | - |  | × |
| Styles | Card 语义节点的内联样式。 | `IReadOnlyDictionary<string, string>` | - | 5.14.0 | × |
| OnTabChange | 当前标签改变时触发。 | `EventCallback<string>` | - | 6.7.0 | × |

#### Blazor 扩展参数

| 参数 | 说明 | 类型 | 默认值 | 版本 | [全局配置](/components/config-provider#component-config) |
| --- | --- | --- | --- | --- | --- |
| ChildContent | 卡片内容区。 | `RenderFragment` | - |  | × |
| RootClassName | Card 根节点的额外类名。 | string | - | 6.7.0 | × |
| ClassNamesFunc | 根据当前 Card 参数计算语义类名。 | `Func<Card, IReadOnlyDictionary<string, string>>` | - |  | × |
| StylesFunc | 根据当前 Card 参数计算语义样式。 | `Func<Card, IReadOnlyDictionary<string, string>>` | - |  | × |
| Body | 旧版内容区插槽，建议使用 `ChildContent`。 | `RenderFragment` | - | - | × |
| ActionTemplate | 用于组合 `CardAction` 的模板。 | `RenderFragment` | - |  | × |

### Card.Grid

| 参数 | 说明 | 类型 | 默认值 | 版本 | [全局配置](/components/config-provider#component-config) |
| --- | --- | --- | --- | --- | --- |
| Hoverable | 鼠标悬停时是否抬起网格卡片。 | bool | true |  | × |

Blazor 的 `CardGrid` 还支持 `ChildContent` 和 `Style`。

### Card.Meta

| 参数 | 说明 | 类型 | 默认值 | 版本 | [全局配置](/components/config-provider#component-config) |
| --- | --- | --- | --- | --- | --- |
| Avatar | 头像或图标内容。 | `RenderFragment` | - |  | × |
| Description | 描述内容。 | string | - |  | × |
| Title | Meta 标题。 | string | - |  | × |
| ClassNames | `root`、`section`、`avatar`、`title`、`description` 节点的类名。 | `IReadOnlyDictionary<string, string>` | - |  | × |
| Styles | Meta 语义节点的内联样式。 | `IReadOnlyDictionary<string, string>` | - |  | × |

Blazor 的 `CardMeta` 还支持 `ChildContent` 和 `Style`。
