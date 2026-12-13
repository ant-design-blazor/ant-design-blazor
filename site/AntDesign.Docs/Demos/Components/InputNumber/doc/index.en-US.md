---
category: Components
type: Data Entry
title: InputNumber
cover: https://gw.alipayobjects.com/zos/alicdn/XOS8qZ0kU/InputNumber.svg
---

Enter a number within certain range with the mouse or keyboard.

## When To Use

- When a numeric value needs to be provided.


## Types of Supports

`sbyte`, `byte`, `short`, `ushort`, `int`, `uint`, `long`, `ulong`, `float`, `double`, `decimal`

Nullable types of the above types are also supported. For example, `ushort?`, `int?`, etc.

## API

| Property | Description | Type | Default Value |
| --- | --- | --- | --- |
| AllowClear | Show the clear button. Use a nullable value to represent an empty input. | `bool` | false |
| AllowClearOptions | Set ClearIcon, Label, Disabled and TabIndex on the clear button. | `InputNumberAllowClearOptions` | - |
| ChangeOnBlur | Clamp out-of-range values on blur. | `bool` | true |
| ChangeOnWheel | Step on wheel while focused. | `bool` | false |
| ClassNames / Styles | Customize root, prefix, input, suffix, actions, action and clear. | `IReadOnlyDictionary<string, string>` | - |
| Controls | Display step controls. | `bool` | true |
| DecimalSeparator | Override the decimal separator for display and input. | `string` | - |
| Keyboard | Step with arrow keys. Hold Shift to multiply the step by ten. | `bool` | true |
| Mode | Use spinner for minus and plus buttons on either side. | `string` | input |
| ReadOnly | Allow focus but prevent value changes. | `bool` | false |
| OnChange | Fires on value changes. | `EventCallback<TValue>` | - |
| OnClear | Fires when the clear button is activated. | `EventCallback` | - |
| OnPressEnter | Fires after committing with Enter. | `EventCallback<KeyboardEventArgs>` | - |
| OnStep | Reports the value, offset, direction and source of a step. | `EventCallback<InputNumberStepEventArgs<TValue>>` | - |
| AutoFocus |get focus when component mounted                              | boolean        | -         |
| CultureInfo          | What Culture will be used when converting string to value and value to string           | CultureInfo         | CultureInfo.CurrentCulture       |
| DefaultValue            |initial value           | number         |
| Disabled            | disable the input          | boolean         |-       |
| Formatter | Specifies the format func of the value presented      | Func<TValue, string>        | -         |
| Format |  Specifies the format pattern of the value presented      | string        | -         |
| Max              | max value       | number        | -        |
| Min |  	min value                            | number        | -         |
| Parser |  Specifies the value extracted from formatter      | Func<string, string>           |
| Size | 	height of input box                           | `large` ,`middle`,`small`        | -        |
| Step | The number to which the current value is increased or decreased. It can be an integer or decimal.                           | double        | -         |
| Value            |	current value | TValue  | -         |
| ValueChanged |The callback triggered when the value is changed.                     | EventCallback<TValue>        | -        |
| MaxLength | The max length of the input.| int | - |
| Width | The width of the input. | string | - |
