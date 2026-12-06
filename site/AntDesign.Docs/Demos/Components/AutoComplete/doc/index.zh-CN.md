---
category: Components
type: 数据录入
title: AutoComplete
subtitle: 自动完成
cover: https://gw.alipayobjects.com/zos/alicdn/qtJm4yt45/AutoComplete.svg
---

输入框自动完成功能。

## 何时使用

- 需要一个输入框而不是选择器。
- 需要输入建议/辅助提示。

和 Select 的区别是：

- AutoComplete 是一个带提示的文本输入框，用户可以自由输入，关键词是辅助**输入**。
- Select 是在限定的可选项中进行选择，关键词是**选择**。

使用 `Status` 设置 `error` 或 `warning` 校验状态，使用 `Suffix` 添加输入框后缀，并通过 `AllowClear` 显示清除按钮。`AllowClearOptions` 可配置图标、禁用状态、无障碍名称和 Tab 顺序；也可以通过 `ConfigProvider.AutoComplete.AllowClear` 设置全局默认值。清除时会触发 `OnClear`。`Variant` 支持 `outlined`、`filled`、`borderless` 和 `underlined`。

### AllowClearOptions

| 属性 | 说明 | 类型 | 默认值 | 版本 | 全局配置 |
| --- | --- | --- | --- | --- | --- |
| ClearIcon | 自定义清除图标 | RenderFragment | - | 6.7.0 | 6.7.0 |
| Disabled | 隐藏清除按钮，但保留输入值 | bool? | false | 6.7.0 | 6.7.0 |
| Label | 清除按钮的无障碍名称 | string | 当前语言的清除文本 | 6.6.0 | 6.7.0 |
| TabIndex | 清除按钮的 Tab 顺序；设置为 -1 时不参与 Tab 导航 | int? | 0 | 6.7.0 | 6.7.0 |

使用 `ClassNames` 和 `Styles` 通过字典或回调自定义 `root`、`prefix`、`input`、`clear`、`popup.root`、`popup.list` 和 `popup.listItem` 语义节点。`prefix`、`clear` 仅在对应节点渲染时生效；单值输入没有独立的 `content` 和 `placeholder` 节点。
