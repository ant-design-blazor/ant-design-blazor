---
category: Components
type: 数据录入
title: Slider
subtitle: 滑动输入条
cover: https://gw.alipayobjects.com/zos/alicdn/HZ3meFc6W/Silder.svg
---

滑动型输入器，展示当前值和可选范围。

## 何时使用

- 当用户需要在数值区间/自定义区间内进行选择时，可为连续或离散值。



## API

使用方向键移动一步，Page Up 和 Page Down 移动两步，Home 和 End 跳到两端。启用编辑后可用 Delete 或 Backspace 删除滑块。

| 属性 | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| TValue | `double` 表示单值，`(double, double)` 表示双滑块，`double[]` 表示多滑块。类型决定范围模式。 | type | - |
| DefaultValue | 初始值。 | TValue | - |
| Value | 当前值，支持 `@bind-Value`。 | TValue | - |
| Min / Max | 上下界。 | double | 0 / 100 |
| Step | 以 Min 为起点的步长。设为 null 时仅选择刻度和边界。 | double? | 1 |
| Marks | 刻度标签。 | SliderMark[] | - |
| Dots | 显示每一步的刻度点。 | bool | false |
| Included | 填充选中区间。 | bool | true |
| StartPoint | 单滑块填充轨道的起点。 | double? | Min |
| Orientation | Horizontal 或 Vertical，优先于 Vertical。 | SliderOrientation? | null |
| Vertical | 垂直排列。 | bool | false |
| Reverse | 反转方向。 | bool | false |
| Keyboard | 启用键盘操作。 | bool | true |
| Disabled | 禁用全部滑块。 | bool | false |
| DisabledHandles | 按索引禁用滑块。 | bool[] | - |
| DraggableTrack | 整体拖拽选中区间。 | bool | false |
| Editable | 数组模式下增删滑块。 | bool | false |
| MinCount / MaxCount | 编辑时的滑块数量限制，最大值为零表示不限制。 | int | 0 / 0 |
| OnChange | 值改变时触发。 | EventCallback&lt;TValue&gt; | - |
| OnChangeComplete | 松开指针或导航键时触发。 | EventCallback&lt;TValue&gt; | - |
| OnAfterChange | 兼容旧版，在 OnChangeComplete 后触发。 | EventCallback&lt;TValue&gt; | - |
| HasTooltip | 启用提示。 | bool | true |
| TipFormatter | 格式化提示值。 | Func&lt;double, string&gt; | - |
| TooltipPlacement | 水平和垂直模式的提示位置。 | Placement | Top / Right |
| TooltipAutoAdjustOverflow | 提示接近边界时自动调整方向。 | bool | true |
| TooltipVisible | 保持提示可见。 | bool | false |
| GetTooltipPopupContainer | 指定提示容器。 | Func&lt;ElementReference, ElementReference&gt; | - |
| Focus(int? index = null) | 聚焦第一个可用滑块或指定索引的滑块。 | Task | - |
| Blur() | 移除滑块焦点。 | Task | - |
| ClassNames / Styles | 设置 root、rail、track、tracks 和 handle 的类名或样式。 | IReadOnlyDictionary&lt;string, string&gt; | - |
