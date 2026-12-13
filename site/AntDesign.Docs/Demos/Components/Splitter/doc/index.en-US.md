---
category: Components
type: Layout
title: Splitter
cols: 1
cover: https://gw.alipayobjects.com/zos/antfincdn/lkI2hNEDr2V/Tabs.svg
---

## When To Use

Can be used to separate areas horizontally or vertically. When you need to freely drag and adjust the size of each area. When you need to specify the maximum and minimum width and height of an area.

Set `ShowCollapsibleIcon` on `SplitterPanel` to always show or hide collapse buttons, or show them only while hovering the divider.

Set `DestroyOnHidden` on `Splitter` to remove every collapsed panel's content from the render tree. Set it on an individual `SplitterPanel` to override the parent setting.

The `customize` demo also shows custom dragger/collapse icons and Splitter component tokens.

## API

### Splitter

| Parameter | Description | Type | Default |
| --- | --- | --- | --- |
| Orientation | Set the axis, taking precedence over Vertical and Layout. | `SplitterLayout?` | - |
| Vertical | Stack the panels vertically. | `bool?` | - |
| Collapsible | Configure Motion, StartIcon and EndIcon. Enable collapsing per panel. | `SplitterCollapsibleOptions` | - |
| OnResizeStart | Panel sizes when dragging starts. | `EventCallback<string[]>` | - |
| OnResizeEnd | Sizes after dragging, collapsing or restoring a panel. | `EventCallback<string[]>` | - |
| OnCollapse | Collapsed flags and new sizes for all panels. | `EventCallback<SplitterCollapseEventArgs>` | - |
| Layout | Arrange panels side by side or vertically. | `SplitterLayout` | Horizontal |
| ChildContent | SplitterPanel children. | `RenderFragment` | - |
| Lazy | Defer resizing until dragging ends. | `bool` | false |
| DestroyOnHidden | Remove collapsed content from the render tree. | `bool` | false |
| DraggerIcon | Custom drag handle icon. | `RenderFragment` | - |
| HideDraggerIndicator | Hide the handle indicator. | `bool` | false |
| CollapseIconStart | Icon for collapsing toward the start. | `RenderFragment` | - |
| CollapseIconEnd | Icon for collapsing toward the end. | `RenderFragment` | - |
| ClassNames | CSS classes for the splitter, panels and handles. | `IReadOnlyDictionary<string, string>` | - |
| Styles | Inline styles for the same semantic nodes. | `IReadOnlyDictionary<string, string>` | - |
| OnResize | Receives panel sizes when resized. | `EventCallback<string[]>` | - |
| OnDraggerDoubleClick | Receives the index of the double-clicked handle. | `EventCallback<int>` | - |

### SplitterPanel

| Parameter | Description | Type | Default |
| --- | --- | --- | --- |
| DefaultSize | Initial panel size, for example 30%. | `string` | - |
| Size | Controlled panel size. | `string` | - |
| Min | Minimum panel size. | `string` | - |
| Max | Maximum panel size. | `string` | - |
| Collapsible | Allow collapsing this panel. | `bool` | false |
| Resizable | Allow resizing this panel. | `bool` | true |
| ShowCollapsibleIcon | Show the collapse button always, never or only on hover (null). | `bool?` | null |
| DestroyOnHidden | Override the parent setting for this panel. | `bool?` | null |
| ChildContent | Panel content. | `RenderFragment` | - |
