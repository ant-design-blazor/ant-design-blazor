---
category: Components
type: 数据录入
title: InputNumber
subtitle: 数字输入框
cover: https://gw.alipayobjects.com/zos/alicdn/XOS8qZ0kU/InputNumber.svg
---

通过鼠标或键盘，输入范围内的数值。

## 何时使用

- 当需要获取标准数值时。

## 支持类型

`sbyte`, `byte`, `short`, `ushort`, `int`, `uint`, `long`, `ulong`, `float`, `double`, `decimal`

也支持以上类型的Nullable类型，比如`ushort?`, `int?`等

## API

| 参数             | 说明                                         | 类型          | 默认值    |
| ---------------- | -------------------------------------------- | ------------- | --------- |
| AllowClear | 显示清空按钮，建议配合可空数值使用。 | `bool` | false |
| AllowClearOptions | 自定义清空图标、标签、禁用状态和键盘顺序。 | `InputNumberAllowClearOptions` | - |
| ChangeOnBlur | 失焦时将超出范围的值调整到边界。 | `bool` | true |
| ChangeOnWheel | 聚焦时滚轮步进。 | `bool` | false |
| ClassNames / Styles | 设置 root、prefix、input、suffix、actions、action、clear 的类名或样式。 | `IReadOnlyDictionary<string, string>` | - |
| Controls | 显示步进按钮。 | `bool` | true |
| DecimalSeparator | 小数分隔符。 | `string` | - |
| Keyboard | 允许方向键步进，按住 Shift 时步长为十倍。 | `bool` | true |
| Mode | 设置为 spinner 时在两侧显示减号和加号。 | `string` | input |
| ReadOnly | 保留焦点，禁止修改数值。 | `bool` | false |
| OnChange | 数值改变时触发。 | `EventCallback<TValue>` | - |
| OnClear | 点击清空按钮时触发。 | `EventCallback` | - |
| OnPressEnter | 按回车键提交输入时触发。 | `EventCallback<KeyboardEventArgs>` | - |
| OnStep | 返回数值、步长、方向和触发来源。 | `EventCallback<InputNumberStepEventArgs<TValue>>` | - |
| AutoFocus | 自动获取焦点                              | boolean        | -         |
| CultureInfo  | 设置数值与字符串互相转换时使用的语言     | CultureInfo         | CultureInfo.CurrentCulture       |
| DefaultValue            | 初始值           | number         |
| Disabled            |禁用           | boolean         |-       |
| Formatter | 指定输入框展示值的格式      | Func<TValue, string>        | -         |
| Format | 指定输入框展示值的格式，值为 C# 格式字符串      | string       | -         |
| Max              | 最大值       | number        | -        |
| Min |  	最小值                            | number        | -         |
| Parser | 指定从 `formatter` 里转换回数字的方式，和 `formatter` 搭配使用        | Func<string, string>           |
| Size | 	输入框大小                            | `large` ,`middle`,`small`        | -        |
| Step | 每次改变步数，可以为小数                            | double        | -         |
| Value            |当前值 | TValue  | -         |
| ValueChanged |输入框内容变化时的回调                     | EventCallback<TValue>        | -        |
| MaxLength | 输入框最大长度 | int | - |
| Width | 输入框宽度 | int | - |

