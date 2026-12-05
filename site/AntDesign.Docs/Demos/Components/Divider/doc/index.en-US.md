---
category: Components
type: Layout
title: Divider
cover: https://gw.alipayobjects.com/zos/alicdn/5swjECahe/Divider.svg
---

A divider line separates different content.

## When To Use

- Divide sections of article.
- Divide inline text and links such as the operation column of table.


## API



| Property | Description | Type | Default | Version | Global Config |
| --- | --- | --- | --- | --- | --- |
| ChildContent | Content displayed inside the divider. | RenderFragment | - | - | × |
| ClassNames | Customize classes for the `root`, `rail`, and `content` semantic nodes. | IReadOnlyDictionary&lt;string, string&gt; | - | 6.0.0 | × |
| Dashed | Render the divider as a dashed line. | bool | false | - | × |
| Orientation | Divider direction: `Horizontal` or `Vertical`. Legacy `Left`, `Right`, and `Center` values continue to align a title. | DividerOrientation | Center | - | × |
| OrientationMargin | Distance between a title and the nearest edge; accept a 0–1 ratio or a CSS value such as `32px` or `10%`. | object | - | - | × |
| Plain | Use regular text styling for a divider title. | bool | false | 4.2.0 | × |
| Size | Horizontal divider spacing: `small`, `middle`, or `large`. | string | - | 5.25.0 | × |
| Styles | Customize inline styles for the `root`, `rail`, and `content` semantic nodes. | IReadOnlyDictionary&lt;string, string&gt; | - | 6.0.0 | × |
| TitlePlacement | Place the title at `start`, `end`, or `center`. | string | center | - | × |
| Type | Divider direction: `horizontal` or `vertical`. | DividerType | Horizontal | - | × |
| Variant | Line style: `solid`, `dashed`, or `dotted`. | string | solid | 5.20.0 | × |
| Vertical | Render the divider vertically; takes precedence over `Type` and `Orientation`. | bool | false | - | × |
