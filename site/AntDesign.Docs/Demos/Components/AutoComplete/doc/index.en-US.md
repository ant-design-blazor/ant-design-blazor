---
category: Components
type: Data Entry
title: AutoComplete
cover: https://gw.alipayobjects.com/zos/alicdn/qtJm4yt45/AutoComplete.svg
---

Autocomplete function of input field.

## When To Use

- When you need an input box instead of a selector.
- When you need input suggestions or helping text.

The differences with Select are:

- AutoComplete is an input box with text hints, and users can type freely. The keyword is aiding **input**.
- Select is selecting among given choices. The keyword is **select**.

Use `Status` to set `error` or `warning` validation styling, `Suffix` to add content after the input, and `AllowClear` to show the clear control. `AllowClearOptions` configures its icon, disabled state, accessible label, and tab order; the clear icon and accessibility options can also be set globally with `ConfigProvider.AutoComplete.AllowClear`. `OnClear` is called when the value is cleared. `Variant` supports `outlined`, `filled`, `borderless`, and `underlined`.

### AllowClearOptions

| Property | Description | Type | Default | Version | Global Config |
| --- | --- | --- | --- | --- | --- |
| ClearIcon | Custom clear icon | RenderFragment | - | 6.7.0 | 6.7.0 |
| Disabled | Hide the clear control while preserving the input value | bool? | false | 6.7.0 | 6.7.0 |
| Label | Accessible name of the clear control | string | Current locale clear text | 6.6.0 | 6.7.0 |
| TabIndex | Tab order of the clear control; use -1 to remove it from tab navigation | int? | 0 | 6.7.0 | 6.7.0 |

Use `ClassNames` and `Styles` to customize the `root`, `prefix`, `input`, `clear`, `popup.root`, `popup.list`, and `popup.listItem` semantic nodes with a map or callback. `prefix` and `clear` are applied when those nodes are rendered; `content` and `placeholder` do not have separate nodes in this single-value input implementation.
