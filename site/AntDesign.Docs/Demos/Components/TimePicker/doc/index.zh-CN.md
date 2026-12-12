---
category: Components
subtitle: 时间选择框
type: 数据录入
title: TimePicker
cover: https://gw.alipayobjects.com/zos/alicdn/h04Zsl98I/TimePicker.svg
---

输入或选择时间的控件。

## 何时使用

---

当用户需要输入一个时间，可以点击标准输入框，弹出时间面板进行选择。

## API

目前已经支持 4 种类型的值:

- DateTime
- DateTimeOffset
- DateOnly
- TimeOnly

设置 `RangePicker` 的 `Picker="DatePickerType.Time"` 即可选择时间范围。下列参数适用于两种模式。

| 参数 | 说明 | 类型 | 默认值 | 版本 |
| --- | --- | --- | --- | --- |
| GetPopupContainer | 根据触发元素选择面板挂载容器 | `Func<ElementReference, ElementReference>` | - |  |
| ClassNames / Styles | 按语义节点设置类名或行内样式，支持 `popup.root`、`popup.container`、`popup.content`、`popup.item` 和 `popup.footer` | `IReadOnlyDictionary<string, string>` | - |  |
