---
category: Components
type: 布局
title: Splitter
subtitle: 分隔面板
cols: 1
cover: https://gw.alipayobjects.com/zos/antfincdn/lkI2hNEDr2V/Tabs.svg
---

## 何时使用

- 可以水平或垂直地分隔区域。
- 当需要自由拖拽调整各区域大小。
- 当需要指定区域的最大最小宽高时。

在 `SplitterPanel` 上设置 `ShowCollapsibleIcon`，可控制折叠按钮始终显示、始终隐藏或仅在悬停分隔线时显示。

在 `Splitter` 上设置 `DestroyOnHidden`，可在面板折叠时从渲染树中移除其内容。也可以在单个 `SplitterPanel` 上设置该参数，以覆盖父级配置。

`自定义操作元素` 示例还演示了自定义拖动手柄、折叠图标以及 Splitter 组件 Design Token。

## API

### Splitter

| 参数 | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| Orientation | 设置排列方向，优先于 Vertical 和 Layout。 | `SplitterLayout?` | - |
| Vertical | 是否垂直排列。 | `bool?` | - |
| Collapsible | 配置折叠动画 Motion 和自定义图标 StartIcon、EndIcon。面板单独开启折叠。 | `SplitterCollapsibleOptions` | - |
| OnResizeStart | 开始拖动时的各面板尺寸。 | `EventCallback<string[]>` | - |
| OnResizeEnd | 拖动或折叠完成后的尺寸。 | `EventCallback<string[]>` | - |
| OnCollapse | 各面板的折叠状态和新尺寸。 | `EventCallback<SplitterCollapseEventArgs>` | - |
| Layout | 设置面板水平或垂直排列。 | `SplitterLayout` | Horizontal |
| ChildContent | 要分隔的 SplitterPanel 面板。 | `RenderFragment` | - |
| Lazy | 拖动结束后再调整面板尺寸。 | `bool` | false |
| DestroyOnHidden | 收起时从渲染树中移除面板内容。 | `bool` | false |
| DraggerIcon | 自定义拖动图标。 | `RenderFragment` | - |
| HideDraggerIndicator | 隐藏拖动指示器。 | `bool` | false |
| CollapseIconStart | 向起始方向折叠的图标。 | `RenderFragment` | - |
| CollapseIconEnd | 向结束方向折叠的图标。 | `RenderFragment` | - |
| ClassNames | 设置分隔面板和拖动条各节点的类名。 | `IReadOnlyDictionary<string, string>` | - |
| Styles | 设置相同语义节点的内联样式。 | `IReadOnlyDictionary<string, string>` | - |
| OnResize | 尺寸发生变化时接收各面板的尺寸。 | `EventCallback<string[]>` | - |
| OnDraggerDoubleClick | 接收被双击的拖动条索引。 | `EventCallback<int>` | - |

### SplitterPanel

| 参数 | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| DefaultSize | 初始尺寸，例如 30%。 | `string` | - |
| Size | 受控尺寸。 | `string` | - |
| Min | 最小尺寸。 | `string` | - |
| Max | 最大尺寸。 | `string` | - |
| Collapsible | 允许收起当前面板。 | `bool` | false |
| Resizable | 允许调整当前面板尺寸。 | `bool` | true |
| ShowCollapsibleIcon | 选择总是显示、隐藏或仅在悬停时显示折叠按钮（null）。 | `bool?` | null |
| DestroyOnHidden | 覆盖父组件的同名设置。 | `bool?` | null |
| ChildContent | 面板内容。 | `RenderFragment` | - |
