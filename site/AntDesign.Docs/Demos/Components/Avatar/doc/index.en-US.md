---
category: Components
type: Data Display
title: Avatar
cover: https://gw.alipayobjects.com/zos/antfincdn/aBcnbw68hP/Avatar.svg
---

Avatars can be used to represent people or objects. It supports images, `Icon`s, or letters.

## API

### Avatar Props

| Property | Description | Type | Default | Version |
| --- | --- | --- | --- | --- |
| Alt | This attribute defines the alternative text describing the image | string | - |  |
| Gap | Distance between avatar text and the left and right edges, in pixels | int | 4 | 6.7.0 |
| Icon | Custom icon type for an icon avatar | string | - |  |
| OnError | Handler when img load error | EventCallback&lt;ErrorEventArgs> | - |  |
| Shape | The shape of avatar | string | - |  |
| Size | The size of the avatar `default` \| `small` \| `large` | string | `default` |  |
| ResponsiveSize | Responsive avatar sizes keyed by `xs`, `sm`, `md`, `lg`, `xl`, and `xxl` breakpoints | `Dictionary<string, int>` | - |  |
| Src | The address of the image for an image avatar | string | - |  |
| SrcSet | A list of sources to use for different screen resolutions | string | - |  |

> Tip: You can set `Icon` or `ChildContent` as the fallback for image load error, with the priority of `Icon` > `ChildContent`

### AvatarGroup Props

| Property | Description | Type | Default | Version |
| --- | --- | --- | --- | --- |
| MaxCount | Max avatars to show | int | - |  |
| MaxPopoverPlacement | The placement of excess avatar Popover | `top` \| `bottom` | `top` |  |
| MaxPopoverTrigger | Trigger used to open the excess avatar Popover | `hover` \| `focus` \| `click` | `hover` | 6.7.0 |
| MaxStyle | The style of excess avatar style | string | - |  |

### React API mapping

| React API | Blazor API | Notes |
| --- | --- | --- |
| `gap` | `Gap` | Sets the horizontal text inset in pixels (default `4`). |
| `max.count` | `MaxCount` | The React `max` object is split into the existing count, style, placement, and trigger parameters. |
| `max.style` | `MaxStyle` | Applies styles to the overflow avatar. |
| `max.popover` | `MaxPopoverPlacement`, `MaxPopoverTrigger` | Placement and trigger are exposed individually; other Popover options are not currently represented. |
| `maxPopoverTrigger` | `MaxPopoverTrigger` | React v6 deprecates this field in favor of `max.popover.trigger`. |
