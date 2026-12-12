---
category: Components
subtitle: High-performance List
type: Data Display
title: Listy
cols: 1
tag: 6.6.0
---

Listy displays rows with optional groups, sticky headings and virtual scrolling.

## API

| Parameter | Description | Type | Default | Version |
| --- | --- | --- | --- | --- |
| Items | List data. | `IReadOnlyList<TItem>` | - | 6.6.0 |
| ItemRender | Render a row. | `RenderFragment<TItem>` | - | 6.6.0 |
| RowKey | Get a stable key for a row. | `Func<TItem, object>` | index | 6.6.0 |
| Height | Maximum scrollable height in pixels. | `int` | 0 | 6.6.0 |
| Virtual | Render rows near the viewport when Height is positive. | `bool` | false | 6.6.0 |
| ItemHeight | Estimated row height in pixels for virtual scrolling. | `int` | 32 | - |
| ScrollWidth | Content width in pixels for horizontal scrolling in a virtual list. | `int` | 0 | 6.7.0 |
| Group | Group items with KeySelector and render headings with Title. | `ListyGroupOptions<TItem>` | - | 6.6.0 |
| Sticky | Keep group headings visible while scrolling. | `bool` | false | 6.6.0 |
| RowHoverable | Highlight a row when the pointer is over it. | `bool` | true | 6.7.0 |
| ClassNames | Assign classes to root, groupHeader and item. | `Dictionary<string, string>` or callback | - | 6.6.0 |
| Styles | Set inline styles for each semantic element. | `Dictionary<string, Dictionary<string, string>>` or callback | - | 6.6.0 |
| OnScroll | Receive the scroll position and size. | `EventCallback<ListyScrollEventArgs>` | - | 6.6.0 |
| DataSource | Alternative to Items for enumerable data. | `IEnumerable<TItem>` | - | - |
| ItemTemplate | Fallback template when ItemRender is omitted. | `RenderFragment<TItem>` | - | - |
| GroupBy | Group items by a string key. | `Func<TItem, string>` | - | - |
| GroupHeaderTemplate | Render the group name. | `RenderFragment<string>` | - | - |

### ScrollToAsync

Pass `Top` and `Left` in `ListyScrollToConfig` to scroll to a pixel position. Use `Key` or `GroupKey` to scroll to a rendered item or group.
