---
category: Components
type: Layout
title: Grid
cols: 1
cover: https://gw.alipayobjects.com/zos/alicdn/5rWLU27so/Grid.svg
---

24 Grids System。


## Design concept#

In most business situations, Ant Design needs to solve a lot of information storage problems within the design area, so based on 12 Grids System, we divided the design area into 24 sections.

We name the divided area 'box'. We suggest four boxes for horizontal arrangement at most, one at least. Boxes are proportional to the entire screen as shown in the picture above. To ensure a high level of visual comfort, we customize the typography inside of the box based on the box unit.


## Outline 

In the grid system, we define the frame outside the information area based on row and column, to ensure that every area can have stable arrangement.

Following is a brief look at how it works:

- Establish a set of column in the horizontal space defined by row (abbreviated col)
- Your content elements should be placed directly in the col, and only col should be placed directly in row
- The column grid system is a value of 1-24 to represent its range spans. For example, three columns of equal width can be created by <Col span={8} />.
- If the sum of col spans in a row are more than 24, then the overflowing col as a whole will start a new line arrangement.

Our grid systems base on Flex layout to allow the elements within the parent to be aligned horizontally - left, center, right, wide arrangement, and decentralized arrangement. The Grid system also supports vertical alignment - top aligned, vertically centered, bottom-aligned. You can also define the order of elements by using order.

Layout uses a 24 grid layout to define the width of each "box", but does not rigidly adhere to the grid layout.

## API

GridRow

| Property | Description | Type | Default | Version | Global Config |
| --- | --- | --- | --- | --- | --- |
| align | Vertical alignment of the flex layout: `top`, `middle`, `bottom`. Accepts one value or a breakpoint dictionary such as `{ xs: RowAlign.Top, md: RowAlign.Middle }`. | `RowAlign`, `Dictionary<string, RowAlign>` | `top` | - | - |
| gutter | Spacing between columns. Accepts a number, a responsive breakpoint dictionary, a horizontal/vertical tuple, or a CSS length string. | `number`, `string`, `object`, `tuple` | `0` | - | - |
| justify | Horizontal arrangement: `start`, `end`, `center`, `space-around`, `space-between`, `space-evenly`. Accepts one value or a breakpoint dictionary such as `{ xs: RowJustify.Start, md: RowJustify.Center }`. | `RowJustify`, `Dictionary<string, RowJustify>` | `start` | - | - |
| wrap | Whether columns wrap onto multiple lines. | `bool` | `true` | - | - |

When a breakpoint dictionary is used, the closest configured breakpoint at or below the current viewport breakpoint is applied. `GridRow.Type` is retained as a compatibility parameter and is not part of the React v6 API.

GridCol

| Property | Description | Type | Default | Version | Global Config |
| --- | --- | --- | --- | --- | --- |
| flex | Flex layout value for the column. | `string`, `number` | - | - | - |
| offset | Number of grid cells to offset the column from the left. | `int` | `0` | - | - |
| order | Visual order of the column in flex layout. | `int` | `0` | - | - |
| pull | Number of grid cells to move the column to the left. | `int` | `0` | - | - |
| push | Number of grid cells to move the column to the right. | `int` | `0` | - | - |
| span | Number of grid cells to occupy; `0` hides the column. | `int` | - | - | - |
| xs | Responsive column settings below `576px`. | `int`, `object` | - | - | - |
| sm | Responsive column settings at `576px` and above. | `int`, `object` | - | - | - |
| md | Responsive column settings at `768px` and above. | `int`, `object` | - | - | - |
| lg | Responsive column settings at `992px` and above. | `int`, `object` | - | - | - |
| xl | Responsive column settings at `1200px` and above. | `int`, `object` | - | - | - |
| xxl | Responsive column settings at `1600px` and above. | `int`, `object` | - | - | - |
| xxxl | Responsive column settings at `1920px` and above. | `int`, `object` | - | `6.3.0` | - |

The responsive grid breakpoints extend the Bootstrap 4 media query rules.
