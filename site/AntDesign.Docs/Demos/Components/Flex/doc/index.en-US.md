---
category: Components
type: Layout
title: Flex
cols: 1
cover: https://mdn.alipayobjects.com/huamei_7uahnr/afts/img/A*SMzgSJZE_AwAAAAAAAAAAAAADrJ8AQ/original
coverDark: https://mdn.alipayobjects.com/huamei_7uahnr/afts/img/A*8yArQ43EGccAAAAAAAAAAAAADrJ8AQ/original
tag: New
---

Flex. Available since `0.17.0`.

## When To Use

- Good for setting spacing between elements.
- Suitable for setting various horizontal and vertical alignments.

### Difference with Space component

- Space is used to set the spacing between inline elements. It will add a wrapper element for each child element for inline alignment. Suitable for equidistant arrangement of multiple child elements in rows and columns.
- Flex is used to set the layout of block-level elements. It does not add a wrapper element. Suitable for layout of child elements in vertical or horizontal direction, and provides more flexibility and control.


## API

> This component is available since `0.17.0`. The default behavior of Flex in horizontal mode is to align upward, In vertical mode, aligns the stretch, You can adjust this via properties.

| Property | Description | Type | Default | Version | Global Config |
| --- | --- | --- | --- | --- | --- |
| Vertical | Is the flex direction vertical (flex-direction: column). | boolean | false | 5.10.0 | × |
| Wrap | Sets whether the element is displayed on one line or multiple lines. | nowrap \| wrap \| wrap-reverse \| boolean | nowrap | 5.17.0 (boolean) | × |
| Justify | Alignment of elements along the main axis (justify-content). | normal \| string | normal | - | × |
| Align | Alignment of elements along the cross axis (align-items). | normal \| string | normal | - | × |
| FlexValue (React `flex`) | CSS flex shorthand value. Accepts the same string or number values as React. | string \| number | normal | 6.0.0 | × |
| Gap | Gap between items. | small \| medium \| large \| string \| number | - | - | × |
| Component | Custom root element type. | string | div | - | × |
| Orientation | Direction of the flex layout. | horizontal \| vertical | horizontal | - | × |
| RootClassName | Adds a class name to the root element. | string | - | 6.0.0 | × |

### Blazor compatibility parameters

| Property | Description | Type | Default |
| --- | --- | --- | --- |
| Direction | Legacy direction parameter; Orientation takes precedence when set. | FlexDirection | Horizontal |
| FlexCss | Legacy alias for `FlexValue`; `FlexValue` takes precedence when both are set. | string | normal |
