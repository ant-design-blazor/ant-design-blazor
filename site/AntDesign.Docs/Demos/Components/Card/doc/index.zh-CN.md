---
category: Components
type: 数据展示
title: Card
subtitle: 卡片
cols: 1
cover: https://gw.alipayobjects.com/zos/antfincdn/NqXt8DJhky/Card.svg
---

通用卡片容器，可承载与单一主题相关的多种内容。

## 何时使用

- Card 可用于展示与单一主题相关的内容，包括不同类型和尺寸的元素。

## API

### Card

| 参数 | 说明 | 类型 | 默认值 | 版本 | 全局配置 |
| --- | --- | --- | --- | --- | --- |
| Actions | 位于 Card 底部的操作列表。 | `IList<RenderFragment>` | - |  | × |
| Bordered | 是否显示边框；建议使用 `Variant`。 | `bool` | `true` | 已弃用 | × |
| BodyStyle | 卡片内容区样式；建议使用 `Styles["body"]`。 | `string` | - | 已弃用 | × |
| Variant | 卡片形态：`Outlined` 或 `Borderless`。 | `CardVariant` | `Outlined` | 5.24.0 | × |
| ClassNames | 通过字典或回调设置语义节点的类名。 | `OneOf<Dictionary<string,string>, Func<CardSemanticContext, Dictionary<string,string>>>` | - | 5.14.0 | × |
| Cover | 卡片封面内容。 | `RenderFragment` | - |  | × |
| Extra | 卡片右上角的内容。 | `RenderFragment` | - |  | × |
| HeadStyle | 卡片头部样式；建议使用 `Styles["header"]`。 | `string` | - | 已弃用 | × |
| Hoverable | 鼠标移入时卡片是否浮起。 | `bool` | `false` |  | × |
| Loading | 内容加载时是否显示占位。 | `bool` | `false` |  | × |
| Size | 卡片尺寸。 | `CardSize` | `Default`（medium） |  | × |
| TabList | 显示在卡片头部的页签列表。 | `IList<CardTabListItem>` | - |  | × |
| ActiveTabKey | 受控的当前页签 key。 | `string` | - |  | × |
| DefaultActiveTabKey | 初始激活页签 key。 | `string` | 第一个页签 |  | × |
| TabBarExtraContent | 页签栏中的附加内容。 | `RenderFragment` | - |  | × |
| TabProps | 传递给内部 `Tabs` 的其他参数。 | `IDictionary<string, object>` | - |  | × |
| OnTabChange | 当前页签变化时触发。 | `EventCallback<string>` | - |  | × |
| Title | 卡片标题。 | `string` | - |  | × |
| Type | 卡片样式类型。 | `CardType` | - |  | × |
| Styles | 通过字典或回调设置语义节点的行内样式。 | `OneOf<Dictionary<string, Dictionary<string,string>>, Func<CardSemanticContext, Dictionary<string, Dictionary<string,string>>>>` | - | 5.14.0 | × |
| RootClassName | 添加到根节点的类名。 | `string` | - | 5.14.0 | × |

### Card.Grid

| 参数 | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| Hoverable | 鼠标移入网格单元时是否浮起。 | `bool` | `true` |

### Card.Meta

| 参数 | 说明 | 类型 | 默认值 | 版本 | 全局配置 |
| --- | --- | --- | --- | --- | --- |
| Avatar | 头像图片 URL。 | `string` | - |  | × |
| AvatarTemplate | 头像或图标内容。 | `RenderFragment` | - |  | × |
| ClassNames | 通过字典或回调设置 `root`、`section`、`avatar`、`title`、`description` 类名。 | `OneOf<Dictionary<string,string>, Func<CardMetaSemanticContext, Dictionary<string,string>>>` | - | 6.0.0 | × |
| Description | 描述文本。 | `string` | - |  | × |
| DescriptionTemplate | 自定义描述内容。 | `RenderFragment` | - |  | × |
| Styles | 通过字典或回调设置 Card.Meta 语义节点的行内样式。 | `OneOf<Dictionary<string, Dictionary<string,string>>, Func<CardMetaSemanticContext, Dictionary<string, Dictionary<string,string>>>>` | - | 6.0.0 | × |
| Title | 标题文本。 | `string` | - |  | × |
| TitleTemplate | 自定义标题内容。 | `RenderFragment` | - |  | × |

### Blazor 扩展参数

| 参数 | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| ActionTemplate | 用于组合 `CardAction` 的模板。 | `RenderFragment` | - |
| Body | 旧版卡片内容插槽，建议使用 `ChildContent`。 | `RenderFragment` | - |
| ChildContent | 卡片主体内容。 | `RenderFragment` | - |

`CardTabListItem` 支持 `Key`、`Title` 或 `Label`、`Disabled`、`Closable` 和 `ForceRender`。其他 `Tabs` 选项可通过 `TabProps` 传入；其中的尺寸可以覆盖 Card 推导出的默认值。

## Semantic DOM

| 节点 | 说明 |
| --- | --- |
| root | 卡片容器。 |
| header | 卡片头部。 |
| title | 卡片标题。 |
| extra | 头部附加内容。 |
| cover | 卡片封面容器。 |
| body | 卡片主体。 |
| actions | 卡片操作列表。 |

### Card.Meta

| 节点 | 说明 |
| --- | --- |
| root | Card.Meta 容器。 |
| section | 文本内容区域。 |
| avatar | 头像容器。 |
| title | 标题文本。 |
| description | 描述文本容器。 |

## Design Token

| Token | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| actionsBg | 操作区域的背景色。 | `string` | `#ffffff` |
| actionsLiMargin | 每个操作项的外边距。 | `string` | `12px 0` |
| bodyPadding | 卡片内容区内边距。 | `number` | `24` |
| bodyPaddingSM | 小尺寸卡片内容区内边距。 | `number` | `12` |
| extraColor | 额外内容的文字颜色。 | `string` | `rgba(0,0,0,0.88)` |
| headerBg | 卡片头部背景色。 | `string` | `transparent` |
| headerFontSize | 卡片头部字号。 | `string \| number` | `16` |
| headerFontSizeSM | 小尺寸卡片头部字号。 | `string \| number` | `14` |
| headerHeight | 卡片头部高度。 | `string \| number` | `56` |
| headerHeightSM | 小尺寸卡片头部高度。 | `string \| number` | `38` |
| headerPadding | 卡片头部内边距。 | `number` | `24` |
| headerPaddingSM | 小尺寸卡片头部内边距。 | `number` | `12` |
| tabsMarginBottom | 卡片头部页签的底部外边距。 | `number` | `-17` |
