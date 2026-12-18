---
category: Components
type: Data Display
title: Segmented
cover: https://gw.alipayobjects.com/zos/bmw-prod/a3ff040f-24ba-43e0-92e9-c845df1612ad.svg
---

Segmented Controls. This component is available since `v0.12.0`.

## When To Use

- When displaying multiple options and user can select a single option;
- When switching the selected option, the content of the associated area changes.

## API

> This component is available since `v0.12.0`

| Property | Description | Type | Default | Version |
| --- | --- | --- | --- | --- |
| Block | Option to fit width to its parent\'s width | boolean | false |  |
| ClassNames | Customize class names for root, item, label, and icon semantic nodes | IReadOnlyDictionary&lt;string, string&gt; | - | 6.0.0 |
| ClassNamesFunc | Create semantic class names from the current Segmented instance | Func&lt;Segmented&lt;TValue&gt;, IReadOnlyDictionary&lt;string, string&gt;&gt; | - | 6.0.0 |
| DefaultValue | Default selected value | TValue |  |  |
| Disabled | Disable all segments | boolean | false |  |
| Labels | Use a string array as both label and value | string[] |  |  |
| OnChange | The callback function that is triggered when the state changes | EventCallback<TValue> |  |  |
| Options | Set children optional | SegmentedOption[] | [] |  |
| Size | The size of the Segmented. | `large` \| `middle` \| `small` | - |  |
| Styles | Customize inline styles for root, item, label, and icon semantic nodes | IReadOnlyDictionary&lt;string, string&gt; | - | 6.0.0 |
| StylesFunc | Create semantic styles from the current Segmented instance | Func&lt;Segmented&lt;TValue&gt;, IReadOnlyDictionary&lt;string, string&gt;&gt; | - | 6.0.0 |
| Value | Currently selected value | TValue |  |  |

