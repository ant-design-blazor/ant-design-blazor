---
category: Components
type: Data Display
title: Avatar
cover: https://gw.alipayobjects.com/zos/antfincdn/aBcnbw68hP/Avatar.svg
---

Avatars can be used to represent people or objects. It supports images, icons, or letters.

## API

### Avatar

| Property | Description | Type | Default | Version | Global Config |
| --- | --- | --- | --- | --- | --- |
| Alt | Alternative text describing the image. | `string` | - |  | × |
| ChildContent | Content displayed inside the avatar; used as an image-error fallback after `Icon`. | `RenderFragment` | - |  | × |
| Gap | Horizontal spacing between text and the avatar edge. | `int` | `4` | 4.3.0 | × |
| Icon | Custom icon type for an icon avatar. | `string` | - |  | × |
| OnError | Callback when the image fails to load. | `EventCallback<ErrorEventArgs>` | - |  | × |
| Shape | Avatar shape. | `AvatarShape?` | `Circle` |  | × |
| Size | Preset avatar size or CSS length. React breakpoint-object sizing is not currently exposed. | `OneOf<AvatarSize, string>` | `Default` |  | × |
| Src | Image URL. | `string` | - |  | × |
| SrcSet | Responsive image sources. | `string` | - |  | × |
| Text | Text displayed in the avatar. | `string` | - |  | × |

### Avatar.Group

| Property | Description | Type | Default | Version | Global Config |
| --- | --- | --- | --- | --- | --- |
| ChildContent | Avatars to display. | `RenderFragment` | - |  | × |
| MaxCount | Maximum number of visible avatars. | `int` | `0` (unlimited) |  | × |
| MaxPopoverPlacement | Placement of the overflow popover. | `Placement` | `Top` |  | × |
| MaxPopoverTrigger | Trigger actions for the overflow popover. | `Trigger[]` | `Hover` | 6.7.0 | × |
| MaxStyle | Inline style for the overflow avatar. | `string` | - |  | × |

Blazor `OnError` is an `EventCallback` and does not support React's `onError` return-false contract. React's responsive `size` object is also not represented by the current `Size` parameter.
