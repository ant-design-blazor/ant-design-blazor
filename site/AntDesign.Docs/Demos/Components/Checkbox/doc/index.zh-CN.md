---
category: Components
type: 数据录入
title: Checkbox
subtitle: 多选框
cover: https://gw.alipayobjects.com/zos/alicdn/8nbVbHEm_/CheckBox.svg
---

多选框。

## 何时使用

- 在一组可选项中进行多项选择时；
- 单独使用可以表示两种状态之间的切换，和 switch 类似。区别在于切换 switch 会直接触发状态改变，而 checkbox 一般用于状态标记，需要和提交操作配合。


## API
Checkbox

| 参数             | 说明                                         | 类型          | 默认值    |
| ---------------- | -------------------------------------------- | ------------- | --------- |
| ClassNames | 语义节点类名 `root`, `icon`, `label` | `IReadOnlyDictionary<string, string>` | - |
| Styles | 语义节点内联样式 `root`, `icon`, `label` | `IReadOnlyDictionary<string, string>` | - |
| DefaultChecked | 单独使用且未传入 Checked 和 Value 时的初始选中状态 | bool | false |
| OnFocus | 输入框获得焦点时触发 | `EventCallback<FocusEventArgs>` | - |
| OnBlur | 输入框失去焦点时触发 | `EventCallback<FocusEventArgs>` | - |
| AutoFocus | 自动获取焦点                             | boolean        | false         |
| Checked            | 指定当前是否选中         | boolean         |false|
| Disabled            | 失效状态         | boolean         |false       |
| Indeterminate |设置 indeterminate 状态，只负责样式控制       | boolean        | false         |
| OnChange |变化时回调函数| function(e)|-     |

Checkbox Group

| 参数             | 说明                                         | 类型          | 默认值    |
| ---------------- | -------------------------------------------- | ------------- | --------- |
| ClassNames | 语义节点类名 `root`, `item`, `itemIcon`, `itemLabel` | `IReadOnlyDictionary<string, string>` | - |
| Styles | 语义节点内联样式 `root`, `item`, `itemIcon`, `itemLabel` | `IReadOnlyDictionary<string, string>` | - |
| DefaultValue | 未设置 `Value` 时的初始选项 | `TValue[]` | - |
| Name | 组内复选框共用的输入名称 | string | - |
| Disabled | 整组失效                             | boolean        | false         |
| MixedMode            | 混合模式。用于当 `Options` 和 `ChildContent` 同时设置选项时，选择渲染的顺序。 | (enum)CheckboxGroupMixedMode         |ChildContentFirst       |
| Options            |指定可选项         | CheckboxOption[]         |-       |
| Value |选中组的值列表     | `TValue[]`        | Array.Empty<string>()         |
| ValueChanged |变化时回调函数| function(e)|-     |
