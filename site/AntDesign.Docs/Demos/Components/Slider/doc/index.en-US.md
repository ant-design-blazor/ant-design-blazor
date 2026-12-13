---
category: Components
type: Data Entry
title: Slider
cover: https://gw.alipayobjects.com/zos/alicdn/HZ3meFc6W/Silder.svg
---

A Slider component for displaying current value and intervals in range.

## When To Use

- To input a value in a range.



## API

Arrow keys move one step. Page Up and Page Down move two steps. Home and End jump to the bounds. In editable mode, Delete and Backspace remove a handle.

| Property | Description | Type | Default |
| --- | --- | --- | --- |
| TValue | Use `double` for a single handle, `(double, double)` for two, or `double[]` for multiple. This determines range mode. | type | - |
| DefaultValue | Initial value. | TValue | - |
| Value | Current value. Supports `@bind-Value`. | TValue | - |
| Min / Max | Lower and upper bounds. | double | 0 / 100 |
| Step | Positive step relative to Min. Set to null to use only marks and bounds. | double? | 1 |
| Marks | Tick labels. | SliderMark[] | - |
| Dots | Display a dot at each step. | bool | false |
| Included | Fill the selected interval. | bool | true |
| StartPoint | Start of the single-handle track. | double? | Min |
| Orientation | Horizontal or Vertical. Overrides Vertical. | SliderOrientation? | null |
| Vertical | Vertical layout. | bool | false |
| Reverse | Reverse the direction. | bool | false |
| Keyboard | Enable keyboard interaction. | bool | true |
| Disabled | Disable all handles. | bool | false |
| DisabledHandles | Disable handles by index. | bool[] | - |
| DraggableTrack | Move the selected range as a unit. | bool | false |
| Editable | Add or remove handles in array mode. | bool | false |
| MinCount / MaxCount | Editable handle limits. A maximum of zero is unlimited. | int | 0 / 0 |
| OnChange | Fires when the value changes. | EventCallback&lt;TValue&gt; | - |
| OnChangeComplete | Fires on pointer release and navigation key release. | EventCallback&lt;TValue&gt; | - |
| OnAfterChange | Legacy callback after OnChangeComplete. | EventCallback&lt;TValue&gt; | - |
| HasTooltip | Enable tooltips. | bool | true |
| TipFormatter | Format the number in the tooltip. | Func&lt;double, string&gt; | - |
| TooltipPlacement | Tooltip position for horizontal and vertical sliders. | Placement | Top / Right |
| TooltipAutoAdjustOverflow | Flip tooltips at the viewport boundary. | bool | true |
| TooltipVisible | Keep tooltips open. | bool | false |
| GetTooltipPopupContainer | Resolve the tooltip container. | Func&lt;ElementReference, ElementReference&gt; | - |
| Focus(int? index = null) | Focus the first enabled handle or a handle at a given index. | Task | - |
| Blur() | Blur the focused handle. | Task | - |
| ClassNames / Styles | Style root, rail, track, tracks, and handle. | IReadOnlyDictionary&lt;string, string&gt; | - |
