---
category: Components
type: Data Display
title: Empty
cols: 1
cover: https://gw.alipayobjects.com/zos/alicdn/MNbKfLBVb/Empty.svg
---

Empty state placeholder.

## When To Use

- When there is no data provided, display for friendly tips.
- User tutorial to create something in fresh new situation.

## API

### Empty

| Parameter | Description | Type | Default |
| --- | --- | --- | --- |
| Image | Image URL. Takes priority over Simple. | `string` | - |
| ImageTemplate | Custom illustration. Takes priority over Image. | `RenderFragment` | - |
| ImageStyle | Inline style for the illustration container. | `string` | - |
| Simple | Use the simple illustration. | `bool` | false |
| Small | Use the compact layout. | `bool` | false |
| Description | Localized by default. Set to false to hide the description. | `string or bool?` | - |
| DescriptionTemplate | Custom content in place of Description. | `RenderFragment` | - |
| ChildContent | Actions below the description. | `RenderFragment` | - |
| ClassNames | CSS classes for root, image, description and footer. | `IReadOnlyDictionary<string, string>` | - |
| Styles | Inline styles for the same semantic nodes. | `IReadOnlyDictionary<string, string>` | - |
