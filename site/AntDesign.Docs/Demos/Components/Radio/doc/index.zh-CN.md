---
category: Components
type: 数据录入
title: Radio
subtitle: 单选框
cover: https://gw.alipayobjects.com/zos/alicdn/8cYb5seNB/Radio.svg
---

单选框。

## 何时使用

-用于在多个备选项中选中单个状态。
-和 `Select` 的区别是，`Radio` 所有选项默认可见，方便用户在比较中选择，因此选项不宜过多。



## API
Radio/Radio.Button

| 参数             | 说明                                         | 类型          | 默认值    |
| ---------------- | -------------------------------------------- | ------------- | --------- |
| ClassNames | 语义节点类名 `root`, `icon`, `label` | `IReadOnlyDictionary<string, string>` | - |
| Styles | 语义节点内联样式 `root`, `icon`, `label` | `IReadOnlyDictionary<string, string>` | - |
| OnChange | 选择该项时触发，先于组回调，参数为选项的值 | `EventCallback<TValue>` | - |
| AutoFocus | 自动获取焦点                               | boolean        | -         |
| Checked            | 指定当前是否选中           | boolean         |
| DefaultChecked            | 初始是否选中          | boolean         |-       |
| Disabled |	禁用 Radio        | bool        | -         |
| RadioButton | 设置为 `true` 以将radio风格设置为按钮组 | bool | false |
| Value              | 根据 value 进行比较，判断是否选中        | string        | -        |

RadioGroup

| 参数             | 说明                                         | 类型          | 默认值    |
| ---------------- | -------------------------------------------- | ------------- | --------- |
| ClassNames | 语义节点类名 `root`, `item`, `itemIcon`, `itemLabel` | `IReadOnlyDictionary<string, string>` | - |
| Styles | 语义节点内联样式 `root`, `item`, `itemIcon`, `itemLabel` | `IReadOnlyDictionary<string, string>` | - |
| Orientation | 排列方向，优先于 `Vertical` | RadioOrientation | - |
| Vertical | 垂直排列 | bool | false |
| OptionType | 可选 `Default`、`Button`。省略时仍可通过 `ButtonStyle` 将选项显示为按钮。 | RadioOptionType | - |
| Block | 选项均分整组宽度 | bool | false |
| Options | 字符串数组或选项数组。每个选项可独立设置 `OnChange`。 | `string[]` 或 `RadioOption<TValue>[]` | - |
| DefaultValue | 初始选中值 | TValue | - |
| ButtonStyle            | RadioButton 的风格样式，目前有描边和填色两种风格          | RadioButtonStyle |-       |
| Disabled |禁选所有子单选器       | bool        | -         |
| Value              | 用于设置当前选中的值        | string        | -        |
| Name            | RadioGroup 下所有 `input[type="radio"]` 的 name 属性          | string         |-       |
| Size |	大小，只对按钮样式生效        | InputSize | `InputSize.Default` |
| OnChange              | 选项变化时的回调函数       | function(e)        | -        |
