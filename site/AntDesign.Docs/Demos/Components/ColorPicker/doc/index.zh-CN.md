---
category: Components
subtitle: 颜色选择器
type: 数据录入
title: ColorPicker
---

颜色选择器用于选择颜色，并支持受控的打开状态和值变化。

## 何时使用

当需要让用户选择颜色或预览主题色时使用。

## API

| 参数 | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| ClassNames | 设置 `root`、`body`、`content`、`description`、`popup.root`、`popup.container` 的 CSS 类名 | `IReadOnlyDictionary<string, string>` | — |
| Styles | 按 `ClassNames` 相同的键设置行内样式 | `IReadOnlyDictionary<string, string>` | — |
| Value | 当前颜色值 | string | `#1677ff` |
| ValueChanged | 颜色变化时触发；使用 `@bind-Value` 进行双向绑定 | `EventCallback<string>` | — |
| ChildContent | 可选的自定义触发器内容，替代默认色块 | `RenderFragment` | — |
| Size | 触发器尺寸：`small`、`middle` 或 `large` | string | `middle` |
| Open | 是否打开面板 | bool | false |
| OpenChanged | 面板打开状态变化时触发；对应 React `onOpenChange` | `EventCallback<bool>` | — |
| Placement | 弹层相对触发器的位置 | `Placement` | `BottomLeft` |
| Trigger | 打开弹层的触发事件 | `Trigger[]` | `[Click]` |
| Arrow | 是否显示弹层箭头 | bool | true |
| ArrowPointAtCenter | 是否使箭头指向触发器中心 | bool | false |
| GetPopupContainer | 根据触发器元素指定弹层容器 | `Func<ElementReference, ElementReference>` | body |
| AutoAdjustOverflow | 是否调整弹层位置以适应视口 | bool | true |
| DestroyOnHidden | 隐藏后是否销毁弹层内容 | bool | false |
| ShowText | 是否显示颜色文本；可用 `ShowTextFormatter` 根据当前颜色自定义文本 | bool | false |
| ShowTextFormatter | 将当前颜色格式化为触发器文本，对应 React `showText(color)`；返回文本而非任意 ReactNode | `Func<string, string>` | — |
| Disabled | 是否禁用 | bool | false |
| AllowClear | 是否允许清除已选颜色 | bool | false |
| Presets | 带标签的预设颜色组 | `IReadOnlyList<ColorPickerPreset>` | 空 |
| OnClear | 清除颜色时触发的回调 | `EventCallback` | — |
| Format | 颜色输入格式：`hex`、`rgb` 或 `hsb` | string | `hex` |
| FormatChanged | 输入格式变化时触发 | `EventCallback<string>` | — |
| DisabledAlpha | 隐藏透明度滑块 | bool | false |
| DisabledFormat | 隐藏格式选择器 | bool | false |
| AriaLabel | 颜色按钮的无障碍标签 | string | Choose color |

React `onChange` 提供 `AggregationColor` 和 `pickColor` 标记；Blazor 的
`ValueChanged` 返回格式化后的颜色字符串。受控值可使用 `@bind-Value`。
React `arrow.pointAtCenter` 对应 `ArrowPointAtCenter`。
