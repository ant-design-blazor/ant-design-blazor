---
category: Components
type: Data Entry
title: Radio
cover: https://gw.alipayobjects.com/zos/alicdn/8cYb5seNB/Radio.svg
---

Radio

## When To Use

-Used to select a single state from multiple options.
-The difference from Select is that Radio is visible to the user and can facilitate the comparison of choice, which means there shouldn't be too many of them.



## API

Radio/Radio.Button

| Property | Description | Type | Default Value |
| --- | --- | --- | --- |
| ClassNames | CSS classes for `root`, `icon`, `label` | `IReadOnlyDictionary<string, string>` | - |
| Styles | Inline styles for `root`, `icon`, `label` | `IReadOnlyDictionary<string, string>` | - |
| OnChange | Called with the selected option value before the group callback | `EventCallback<TValue>` | - |
| AutoFocus | Get focus when component mounted                               | boolean        | -         |
| Checked            | Specifies whether the radio is selected.           | boolean         |
| DefaultChecked            | Specifies the initial state: whether or not the radio is selected.        | boolean         |-       |
| Disabled |		Disable radio        | bool        | -         |
| RadioButton | Set to `true` to style the radio as button group. | bool | false |
| Value              | 	According to value for comparison, to determine whether the selected        | string        | -        |

RadioGroup

| Property | Description | Type | Default Value |
| --- | --- | --- | --- |
| ClassNames | CSS classes for `root`, `item`, `itemIcon`, `itemLabel` | `IReadOnlyDictionary<string, string>` | - |
| Styles | Inline styles for `root`, `item`, `itemIcon`, `itemLabel` | `IReadOnlyDictionary<string, string>` | - |
| Orientation | Horizontal or vertical layout. Overrides `Vertical`. | RadioOrientation | - |
| Vertical | Stack options vertically | bool | false |
| OptionType | Choose `Default` or `Button`. If omitted, setting `ButtonStyle` still renders options as buttons. | RadioOptionType | - |
| Block | Distribute options evenly across the group | bool | false |
| Options | Strings or `RadioOption<TValue>` entries. An option can supply its own `OnChange` callback. | `string[]` or `RadioOption<TValue>[]` | - |
| DefaultValue | Initial selection | TValue | - |
| ButtonStyle            | Style type of radio button          | RadioButtonStyle | - |
| Disabled | Disable all radio buttons      | bool        | -         |
| Value              | Used for setting the currently selected value.        | string        | -        |
| Name            | The name property of all `input[type="radio"]` children          | string         |-       |
| Size | Size for radio button style       | InputSize | `InputSize.Default` |
| OnChange              | The callback function that is triggered when the state changes.	     | EventCallback<TValue> | -        |
