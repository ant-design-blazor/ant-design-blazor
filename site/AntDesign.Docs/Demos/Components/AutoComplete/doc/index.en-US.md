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

Use `Status` to set `error` or `warning` validation styling, `Suffix` to add content after the input, and `AllowClear` with `ClearIcon` to customize the clear control. `OnClear` is called when the value is cleared. `Variant` supports `outlined`, `filled`, `borderless`, and `underlined`.

Use `ClassNames` and `Styles` to customize the `root`, `prefix`, `input`, `clear`, `popup.root`, `popup.list`, and `popup.listItem` semantic nodes with a map or callback. `prefix` and `clear` are applied when those nodes are rendered; `content` and `placeholder` do not have separate nodes in this single-value input implementation.
