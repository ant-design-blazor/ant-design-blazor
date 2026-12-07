---
category: Components
type: Data Display
title: Timeline
cover: https://gw.alipayobjects.com/zos/antfincdn/vJmo00mmgR/Timeline.svg
---

Vertical display timeline.

## When To Use

- When a series of information needs to be ordered by time (ascending or descending).
- When you need a timeline to make a visual connection.

## API

Common props ref: [Common props](/docs/react/common-props)

### Timeline

| Property | Description | Type | Default | Version | [Global Config](/components/config-provider#component-config) |
| --- | --- | --- | --- | --- | --- |
| classNames | Customize class for each semantic structure inside the component. Supports an object or function. | `Record<SemanticDOM, string> \| (info: { props }) => Record<SemanticDOM, string>` | - | 6.0.0 | × |
| items | Each node of the timeline. | `Timeline.Items[]` | - |  | × |
| mode | Distribute nodes to the left and right with `alternate`. | `start \| alternate \| end` | `start` |  | × |
| orientation | Set the direction of the timeline. | `vertical \| horizontal` | `vertical` |  | × |
| reverse | Whether to reverse the nodes. | `boolean` | `false` |  | × |
| styles | Customize inline styles for each semantic structure inside the component. Supports an object or function. | `Record<SemanticDOM, CSSProperties> \| (info: { props }) => Record<SemanticDOM, CSSProperties>` | - | 6.0.0 | × |
| titleSpan | Set the title span space, measured to the center of the dot. | `number \| string` | `12` |  | × |
| variant | Configure the visual style. | `filled \| outlined` | `outlined` | 6.7.0 | × |

### Items

Each item is a node in the timeline.

| Property | Description | Type | Default |
| --- | --- | --- | --- |
| color | Set the circle color to `blue`, `red`, `green`, `gray`, or another custom color. | `string` | `blue` |
| content | Set the node content. | `ReactNode` | - |
| icon | Customize the node icon. | `ReactNode` | - |
| loading | Set the loading state. | `boolean` | `false` |
| placement | Customize the node placement. | `start \| end` | - |
| title | Set the node title. | `ReactNode` | - |

<details class="docs-blazor-api"><summary>Blazor-specific API</summary>

The Blazor API maps `Mode.Left` / `Mode.Right` to React `start` / `end`. `Orientation`, `Items`, and `Variant` map directly to the corresponding React props.

### Timeline parameters

| Parameter | Description | Type | Default |
| --- | --- | --- | --- |
| Items | Data-driven timeline nodes. Use this or `TimelineItem` children. | `IReadOnlyList<TimelineItemData>` | - |
| Mode | Places nodes at the start, end, or alternately on both sides. | `TimelineMode?` (`Left`, `Right`, `Alternate`) | `Left` |
| Orientation | Timeline direction. | `TimelineOrientation` (`Vertical`, `Horizontal`) | `Vertical` |
| Reverse | Reverses the node order. | `bool` | `false` |
| Variant | Visual style of the nodes. | `TimelineVariant` (`Outlined`, `Filled`) | `Outlined` |
| TitleSpan | Spacing reserved for item titles; accepts a number, CSS length, or percentage. | `OneOf<double, string>` | `12` |
| Pending | Legacy ghost node content. Prefer an item with `Loading` and `Content`. | `OneOf<string, RenderFragment>` | - |
| PendingDot | Legacy dot for the `Pending` node. Prefer an item's `Icon`. | `RenderFragment` | Loading icon |
| ClassNames | Classes keyed by semantic slot. Blazor accepts a slot dictionary. | `IReadOnlyDictionary<string, string>` | - |
| Styles | Inline styles keyed by semantic slot. Blazor accepts a slot dictionary. | `IReadOnlyDictionary<string, string>` | - |
| ChildContent | `TimelineItem` child components. | `RenderFragment` | - |

### TimelineItemData

| Property | Description | Type |
| --- | --- | --- |
| Content | Plain text node content. | `string` |
| ContentContent | Rich node content; takes precedence over `Content`. | `RenderFragment` |
| Title | Plain text title. | `string` |
| TitleContent | Rich title; takes precedence over `Title`. | `RenderFragment` |
| Loading | Shows the loading icon for this node. | `bool` |
| Icon | Custom node icon. | `RenderFragment` |
| Color | Named or custom node color. | `OneOf<TimelineDotColor, string>` |
| Placement | Overrides the node's placement within the timeline mode. | `TimelineMode?` |
| Class / Style | Additional class and inline style for the node. | `string` |

### TimelineItem

| Parameter | Description | Type |
| --- | --- | --- |
| ChildContent | Node content. | `RenderFragment` |
| Label | Plain text title. | `string` |
| Dot | Custom node dot; use `TimelineItemData.Icon` with `Items`. | `RenderFragment` |
| Color | Named or custom node color. | `OneOf<TimelineDotColor, string>` |
| Placement | Overrides placement within the timeline mode. | `TimelineMode?` |
</details>
