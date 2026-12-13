---
category: Components
type: Data Display
title: Image
cols: 2
cover: https://gw.alipayobjects.com/zos/antfincdn/D1dXz9PZqa/image.svg
---

Previewable image.

## When To Use

- When you need to display pictures.
- Display when loading a large image or fault tolerant handling when loading fail.

## API

### Image

| Property | Description | Type | Default | Version |
| --- | --- | --- | --- | --- |
| Alt | Image description | string | - | 0.6.0 |
| Fallback | Load failure fault-tolerant src | string | - | 0.6.0 |
| Height | Image height | string | - | 4.6.0 |
| Locale | Locale Object | ImageLocale | - |- |
| Placeholder | Load placeholder | RenderFragment | - | 0.6.0 |
| ProgressPercent | Show the determinate loading progress placeholder; values are rounded and clamped to 0–100 | `double?` | - | 6.0.0 |
| ProgressRender | Customize the determinate progress placeholder; context exposes normalized percent and default progress UI | `RenderFragment<ImageProgressRenderContext>` | built-in progress | 6.0.0 |
| Preview | Whether to enable the preview function | boolean  | true | 0.6.0 |
| PreviewSettings | Configure preview zoom, wheel, dragging, mask closing, close content, and callbacks | `ImagePreviewOptions` | built-in defaults | 6.0.0 |
| ActionsRender | Customize the preview toolbar action group; context exposes transform state and action callbacks | `RenderFragment<ImagePreviewActionsRenderContext>` | default actions | 6.0.0 |
| ImageRender | Customize preview image content; context includes the default image node and transform/image metadata | `RenderFragment<ImagePreviewImageRenderContext>` | default image | 6.0.0 |
| PreviewMaskVisible | Whether the preview popup mask is visible | bool | true |  |
| PreviewMaskBlur | Whether to blur the background through the preview popup mask | bool | false |  |
| PreviewCover | Custom content rendered over the image thumbnail on hover | RenderFragment | built-in preview icon |  |
| PreviewCoverPlacement | Placement of the custom thumbnail cover: `Center`, `Top`, or `Bottom` | ImageCoverPlacement | Center |  |
| ClassNames | Customize classes for semantic slots `root`, `image`, `cover`, `popup.*`, and progress placeholder `placeholder.progress.*` (`root`, `content`, `rail`, `indicator`) | `IReadOnlyDictionary<string, string>` | - | 6.0.0 |
| Styles | Customize inline styles for semantic slots `root`, `image`, `cover`, `popup.*`, and progress placeholder `placeholder.progress.*` (`root`, `content`, `rail`, `indicator`) | `IReadOnlyDictionary<string, string>` | - | 6.0.0 |
| PreviewSrc | path of the preview image before loading is complete | string | the same as `Src` | 0.6.0 |
| PreviewVisible | Whether to open the preview image when clicking the preview button | bool | true | 0.10.0 |
| Src | Image path | string | - | 0.6.0 |
| Width | Image width | string | - | 0.6.0 |
| OnClick | Triggered when the image is clicked | `EventCallback<MouseEventArgs>` | - | 0.10.0 |
| OnError | Triggered when image loading fails, after applying `Fallback` | `EventCallback<ErrorEventArgs>` | - | 6.0.0 |

### ImagePreviewOptions

`PreviewSettings` can be set on `Image` or `ImagePreviewGroup`. Group settings apply to each image in that group.

| Property | Description | Type | Default |
| --- | --- | --- | --- |
| MinScale | Minimum zoom scale | `double` | 1 |
| MaxScale | Maximum zoom scale | `double` | 50 |
| ScaleStep | Each toolbar step multiplies the scale by `1 + ScaleStep` | `double` | 0.5 |
| Wheel | Enable mouse-wheel zoom | `bool` | true |
| Movable | Enable image dragging in preview | `bool` | true |
| FocusTrap | Keep keyboard focus within an open preview | `bool` | true |
| GetContainer | Mount into a CSS selector or `ElementReference`, resolve the target from the trigger element, or set `false` to keep the preview inline | `object` | `"body"` |
| RootClassName | Extra class on the thumbnail and the preview root | `string` | - |
| Mask | Pass a boolean or configure Enabled, Blur and Closable. Omitted settings use the existing mask parameters. | `ImagePreviewMask` | - |
| MaskClosable | Close preview when clicking the mask | `bool` | true |
| CloseIcon | Custom close button content | `RenderFragment` | close icon |
| OnOpenChange | Callback when the preview opens or closes | `EventCallback<bool>` | - |
| OnTransform | Callback after zoom, rotate, flip, or reset | `EventCallback<ImagePreviewTransformEventArgs>` | - |
| OnChange | Callback when the active image changes in a group | `EventCallback<ImagePreviewChangeEventArgs>` | - |
| CountRender | Customize the current/total count for a preview group | `RenderFragment<ImagePreviewCountRenderContext>` | `current / total` |

### ImagePreviewGroup

| Property | Description | Type | Default | Version |
| --- | --- | --- | --- | --- |
| PreviewVisible | Open the preview, including on first render. Supports two-way binding. | bool | false | 0.10.0 |
| Items | Ordered preview sources. Can be used without child images. | `IReadOnlyList<ImagePreviewItem>` | child images | 6.0.0 |
| ClassNames | Additional CSS classes for popup.root, popup.mask, popup.body, popup.footer, popup.actions and popup.close | `IReadOnlyDictionary<string, string>` | - | 6.0.0 |
| Styles | Inline styles for the same preview nodes. Set GetContainer to false to render at the group location. | `IReadOnlyDictionary<string, string>` | - | 6.0.0 |
| Fallback | Fallback image URL for preview sources | string | - | 6.0.0 |
| Current | Controlled zero-based index of the active preview image | `int?` | - | 6.0.0 |
| CurrentChanged | Callback when the active preview index changes | `EventCallback<int>` | - | 6.0.0 |
| PreviewSettings | Shared preview options for this group | `ImagePreviewOptions` | built-in defaults | 6.0.0 |
| ActionsRender | Customize group toolbar content, including galleries without thumbnails | `RenderFragment<ImagePreviewActionsRenderContext>` | - | 6.0.0 |
| ImageRender | Render the active image with the default fragment and transform state | `RenderFragment<ImagePreviewImageRenderContext>` | - | 6.0.0 |
