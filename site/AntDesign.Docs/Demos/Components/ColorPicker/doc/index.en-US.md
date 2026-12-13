---
category: Components
subtitle: Color Picker
type: Data Entry
title: ColorPicker
---

ColorPicker lets users select a color and control the panel state.

## When to use

Use it when a color value needs to be selected or previewed.

## API

| Parameter | Description | Type | Default |
| --- | --- | --- | --- |
| ClassNames | CSS classes for `root`, `body`, `content`, `description`, `popup.root`, `popup.container` | `IReadOnlyDictionary<string, string>` | — |
| Styles | Inline styles keyed by the same names as `ClassNames` | `IReadOnlyDictionary<string, string>` | — |
| Value | Current color value | string | `#1677ff` |
| ValueChanged | Callback raised when the color changes; use `@bind-Value` for two-way binding | `EventCallback<string>` | — |
| ChildContent | Optional content used as a custom trigger instead of the built-in swatch | `RenderFragment` | — |
| Size | Trigger size: `small`, `middle`, or `large` | string | `middle` |
| Open | Whether the panel is open | bool | false |
| OpenChanged | Callback when the panel open state changes; React `onOpenChange` equivalent | `EventCallback<bool>` | — |
| Placement | Popup placement relative to the trigger | `Placement` | `BottomLeft` |
| Trigger | Events that open the popup | `Trigger[]` | `[Click]` |
| Arrow | Whether to render the popup arrow | bool | true |
| ArrowPointAtCenter | Align the arrow to the center of the trigger | bool | false |
| GetPopupContainer | Resolve the popup container from the trigger element | `Func<ElementReference, ElementReference>` | body |
| AutoAdjustOverflow | Whether to reposition the popup to fit the viewport | bool | true |
| DestroyOnHidden | Whether to remove popup content after it is hidden | bool | false |
| ShowText | Whether to show the color text; `ShowTextFormatter` can customize it from the current color | bool | false |
| ShowTextFormatter | Formats the current color into trigger text; React `showText(color)` equivalent, returning text instead of arbitrary ReactNode | `Func<string, string>` | — |
| Disabled | Whether the control is disabled | bool | false |
| AllowClear | Whether the selected color can be cleared | bool | false |
| Presets | Labeled color preset groups | `IReadOnlyList<ColorPickerPreset>` | empty |
| OnClear | Callback invoked when the color is cleared | `EventCallback` | — |
| Format | Color input format: `hex`, `rgb`, or `hsb` | string | `hex` |
| FormatChanged | Raised when the input format changes | `EventCallback<string>` | — |
| DisabledAlpha | Hide the opacity slider | bool | false |
| DisabledFormat | Hide the format selector | bool | false |
| AriaLabel | Accessible label for the color button | string | Choose color |

React `onChange` provides an `AggregationColor` and a `pickColor` flag; Blazor
`ValueChanged` emits the formatted string. `@bind-Value` is the controlled-value
pattern. React `arrow.pointAtCenter` is represented by `ArrowPointAtCenter`.
