---
category: Components
type: Data Display
title: Descriptions
cols: 1
cover: https://gw.alipayobjects.com/zos/alicdn/MjtG9_FOI/Descriptions.svg
---

Display multiple read-only fields in groups.

## When To Use

Commonly displayed on the details page.

## API

### Descriptions

| Parameter | Description | Type | Default |
| --- | --- | --- | --- |
| Title | Text shown in the header. | `string` | - |
| TitleTemplate | Custom title. Takes priority over Title. | `RenderFragment` | - |
| Extra | Additional actions at the end of the header. | `RenderFragment` | - |
| Bordered | Draw borders around cells. | `bool` | false |
| Column | Items per row. Use a breakpoint map for responsive layouts. | `int or Dictionary<string, int>` | 3 |
| Layout | Place labels beside or above their values. | `DescriptionsLayout` | Horizontal |
| Size | Size of the description cells. | `DescriptionsSize` | Default |
| Colon | Show a colon after each unbordered label. | `bool` | false |
| ClassNames | CSS classes for root, header, title, extra, label and content. | `IReadOnlyDictionary<string, string>` | - |
| Styles | Inline styles for the same nodes. Item styles take precedence. | `IReadOnlyDictionary<string, string>` | - |
| ChildContent | DescriptionsItem children in display order. | `RenderFragment` | - |

### DescriptionsItem

| Parameter | Description | Type | Default |
| --- | --- | --- | --- |
| Title | Item label. | `string` | - |
| TitleTemplate | Custom label content. | `RenderFragment` | - |
| Span | Number of columns occupied by this item. | `int` | 1 |
| LabelStyle | Inline style for this label. | `string` | - |
| ContentStyle | Inline style for this value. | `string` | - |
| ChildContent | Value displayed for the label. | `RenderFragment` | - |
