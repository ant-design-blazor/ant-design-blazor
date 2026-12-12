---
category: Components
type: Data Entry
title: TimePicker
cover: https://gw.alipayobjects.com/zos/alicdn/h04Zsl98I/TimePicker.svg
---

To select/input a time.

## When To Use

---

By clicking the input box, you can select a time from a popup panel.

## API

There are four types of values supported:

- DateTime
- DateTimeOffset
- DateOnly
- TimeOnly

Use `RangePicker` with `Picker="DatePickerType.Time"` for a time interval. The following options apply to both modes.

| Property | Description | Type | Default | Version |
| --- | --- | --- | --- | --- |
| GetPopupContainer | Choose the container for the panel from the trigger element. | `Func<ElementReference, ElementReference>` | - |  |
| ClassNames / Styles | Set a class or inline style per semantic slot, including `popup.root`, `popup.container`, `popup.content`, `popup.item` and `popup.footer`. | `IReadOnlyDictionary<string, string>` | - |  |
