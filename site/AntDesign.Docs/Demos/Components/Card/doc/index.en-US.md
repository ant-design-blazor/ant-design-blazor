---
category: Components
type: Data Display
title: Card
cols: 1
cover: https://gw.alipayobjects.com/zos/antfincdn/NqXt8DJhky/Card.svg
---

Simple rectangular container.

## When To Use

- A card can display content related to a single subject. The content can consist of elements of varying types and sizes.

## API

### Card

| Property | Description | Type | Default | Version | Global Config |
| --- | --- | --- | --- | --- | --- |
| Actions | Action list shown at the bottom of the Card. | `IList<RenderFragment>` | - |  | × |
| Bordered | Toggles the border. Use `Variant` instead. | `bool` | `true` | Deprecated | × |
| BodyStyle | Inline styles for the body. Use `Styles["body"]` instead. | `string` | - | Deprecated | × |
| Variant | Card variant: `Outlined` or `Borderless`. | `CardVariant` | `Outlined` | 5.24.0 | × |
| ClassNames | Classes for semantic nodes, provided as a map or callback. | `OneOf<Dictionary<string,string>, Func<CardSemanticContext, Dictionary<string,string>>>` | - | 5.14.0 | × |
| Cover | Card cover content. | `RenderFragment` | - |  | × |
| Extra | Content in the top-right corner. | `RenderFragment` | - |  | × |
| Hoverable | Lift the Card when hovered. | `bool` | `false` |  | × |
| HeadStyle | Inline styles for the header. Use `Styles["header"]` instead. | `string` | - | Deprecated | × |
| Loading | Show a loading placeholder while content is being fetched. | `bool` | `false` |  | × |
| Size | Card size. | `CardSize` | `Default` (medium) |  | × |
| TabList | Tab headers displayed in the Card header. | `IList<CardTabListItem>` | - |  | × |
| ActiveTabKey | Controlled active tab key. | `string` | - |  | × |
| DefaultActiveTabKey | Initial active tab key. | `string` | First tab |  | × |
| TabBarExtraContent | Additional content in the tab bar. | `RenderFragment` | - |  | × |
| TabProps | Additional parameters passed to the embedded `Tabs`. | `IDictionary<string, object>` | - |  | × |
| OnTabChange | Callback invoked when the active tab changes. | `EventCallback<string>` | - |  | × |
| Title | Card title. | `string` | - |  | × |
| Type | Card style type. | `CardType` | - |  | × |
| Styles | Inline styles for semantic nodes, provided as a map or callback. | `OneOf<Dictionary<string, Dictionary<string,string>>, Func<CardSemanticContext, Dictionary<string, Dictionary<string,string>>>>` | - | 5.14.0 | × |
| RootClassName | Additional class name on the root element. | `string` | - | 5.14.0 | × |

### Card.Grid

| Property | Description | Type | Default |
| --- | --- | --- | --- |
| Hoverable | Lift the grid cell when hovered. | `bool` | `true` |

### Card.Meta

| Property | Description | Type | Default | Version | Global Config |
| --- | --- | --- | --- | --- | --- |
| Avatar | Avatar image URL. | `string` | - |  | × |
| AvatarTemplate | Avatar or icon content. | `RenderFragment` | - |  | × |
| ClassNames | Classes for `root`, `section`, `avatar`, `title`, and `description`, supplied as a map or callback. | `OneOf<Dictionary<string,string>, Func<CardMetaSemanticContext, Dictionary<string,string>>>` | - | 6.0.0 | × |
| Description | Description text. | `string` | - |  | × |
| DescriptionTemplate | Custom description content. | `RenderFragment` | - |  | × |
| Styles | Inline styles for Card.Meta semantic nodes, supplied as a map or callback. | `OneOf<Dictionary<string, Dictionary<string,string>>, Func<CardMetaSemanticContext, Dictionary<string, Dictionary<string,string>>>>` | - | 6.0.0 | × |
| Title | Title text. | `string` | - |  | × |
| TitleTemplate | Custom title content. | `RenderFragment` | - |  | × |

`CardTabListItem` provides `Key`, `Title` or `Label`, `Disabled`, `Closable`, and `ForceRender`. Use `TabProps` for additional `Tabs` options; these can override the size inferred from the Card.

### Blazor-specific parameters

| Property | Description | Type | Default |
| --- | --- | --- | --- |
| ActionTemplate | Template for composing `CardAction` components. | `RenderFragment` | - |
| Body | Legacy body content slot. Prefer `ChildContent`. | `RenderFragment` | - |
| ChildContent | Card body content. | `RenderFragment` | - |

## Semantic DOM

| Node | Description |
| --- | --- |
| root | Card container. |
| header | Card header area. |
| title | Card title. |
| extra | Header extra content. |
| cover | Card cover wrapper. |
| body | Card body area. |
| actions | Card action list. |

### Card.Meta

| Node | Description |
| --- | --- |
| root | Card.Meta container. |
| section | Text content section. |
| avatar | Avatar wrapper. |
| title | Title text. |
| description | Description text wrapper. |

## Design Token

| Token | Description | Type | Default |
| --- | --- | --- | --- |
| actionsBg | Background color of the action area. | `string` | `#ffffff` |
| actionsLiMargin | Margin of each action item. | `string` | `12px 0` |
| bodyPadding | Padding of the card body. | `number` | `24` |
| bodyPaddingSM | Padding of the small card body. | `number` | `12` |
| extraColor | Text color of the extra content. | `string` | `rgba(0,0,0,0.88)` |
| headerBg | Background color of the card header. | `string` | `transparent` |
| headerFontSize | Font size of the card header. | `string \| number` | `16` |
| headerFontSizeSM | Font size of the small card header. | `string \| number` | `14` |
| headerHeight | Height of the card header. | `string \| number` | `56` |
| headerHeightSM | Height of the small card header. | `string \| number` | `38` |
| headerPadding | Padding of the card header. | `number` | `24` |
| headerPaddingSM | Padding of the small card header. | `number` | `12` |
| tabsMarginBottom | Bottom margin of the tabs within the card header. | `number` | `-17` |
