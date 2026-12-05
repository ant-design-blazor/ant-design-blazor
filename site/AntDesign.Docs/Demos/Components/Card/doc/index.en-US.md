---
category: Components
type: Data Display
title: Card
cols: 1
cover: https://gw.alipayobjects.com/zos/antfincdn/NqXt8DJhky/Card.svg
---

Simple rectangular container.

## When To Use

- A card can be used to display content related to a single subject. The content can consist of multiple elements of varying types and sizes.


## API

Common props: [Common props](/docs/react/common-props).

### Card

| Property | Description | Type | Default | Version | [Global Config](/components/config-provider#component-config) |
| --- | --- | --- | --- | --- | --- |
| Actions | Action list displayed at the bottom of the Card. | `IList<RenderFragment>` | - |  | × |
| ActiveTabKey | Current tab key. | string | - | 6.7.0 | × |
| Bordered | Toggles the border. Prefer `Variant`. | bool | true | - | × |
| BodyStyle | Deprecated body style. Prefer `Styles` with the `body` slot. | string | - | - | × |
| Variant | Card appearance: `Outlined` or `Borderless`. | `CardVariant` | `Outlined` | 5.24.0 | 5.24.0 |
| ClassNames | Classes for the Card semantic slots. | `IReadOnlyDictionary<string, string>` | - | 5.14.0 | × |
| Cover | Card cover content. | `RenderFragment` | - |  | × |
| DefaultActiveTabKey | Initial tab key when `ActiveTabKey` is unset. The first tab is selected when omitted. | string | first tab |  | × |
| Extra | Content in the top-right corner of the Card. | `RenderFragment` | - |  | × |
| Hoverable | Lifts the Card on hover. | bool | false |  | × |
| HeadStyle | Deprecated header style. Prefer `Styles` with the `header` slot. | string | - | - | × |
| Loading | Shows a loading placeholder while content is being fetched. | bool | false |  | × |
| Size | Card size. | `CardSize` | `Default` (medium) |  | × |
| TabBarExtraContent | Extra content at the end of the tab bar. | `RenderFragment` | - | 6.7.0 | × |
| TabList | Tabs rendered in the Card header. Each item supports `Key`, `Label` (or legacy `Tab`), `Disabled`, and `Closable`. | `IReadOnlyList<CardTabListItem>` | - | 6.7.0 | × |
| TabProps | Supported options forwarded to the nested Tabs: type, active key, left extra content, animation, alignment, placement, size, gutter, bar class/style, and indicator. Card's `ActiveTabKey`, `DefaultActiveTabKey`, `TabBarExtraContent`, and `OnTabChange` take precedence for the values they manage. | `CardTabsOptions` | - | 6.7.0 | × |
| Title | Card title. | string or `RenderFragment` | - |  | × |
| Type | Card style type. | `CardType` | - |  | × |
| Styles | Inline styles for Card semantic slots. | `IReadOnlyDictionary<string, string>` | - | 5.14.0 | × |
| OnTabChange | Called when the active tab changes. | `EventCallback<string>` | - | 6.7.0 | × |

#### Blazor API additions

| Property | Description | Type | Default | Version | [Global Config](/components/config-provider#component-config) |
| --- | --- | --- | --- | --- | --- |
| ChildContent | Card body content. | `RenderFragment` | - |  | × |
| RootClassName | Additional class on the Card root. | string | - | 6.7.0 | × |
| ClassNamesFunc | Computes semantic classes from the current Card parameters. | `Func<Card, IReadOnlyDictionary<string, string>>` | - |  | × |
| StylesFunc | Computes semantic inline styles from the current Card parameters. | `Func<Card, IReadOnlyDictionary<string, string>>` | - |  | × |
| Body | Legacy body content slot. Prefer `ChildContent`. | `RenderFragment` | - | - | × |
| ActionTemplate | Template for composing `CardAction` components. | `RenderFragment` | - |  | × |

### Card.Grid

| Property | Description | Type | Default | Version | [Global Config](/components/config-provider#component-config) |
| --- | --- | --- | --- | --- | --- |
| Hoverable | Lifts the grid cell on hover. | bool | true |  | × |

Blazor also accepts `ChildContent` and `Style` on `CardGrid`.

### Card.Meta

| Property | Description | Type | Default | Version | [Global Config](/components/config-provider#component-config) |
| --- | --- | --- | --- | --- | --- |
| Avatar | Avatar or icon content. | `RenderFragment` | - |  | × |
| Description | Description content. | string | - |  | × |
| Title | Meta title. | string | - |  | × |
| ClassNames | Classes for `root`, `section`, `avatar`, `title`, and `description`. | `IReadOnlyDictionary<string, string>` | - |  | × |
| Styles | Inline styles for the Meta semantic slots. | `IReadOnlyDictionary<string, string>` | - |  | × |

Blazor `CardMeta` also accepts `ChildContent` and `Style`.
