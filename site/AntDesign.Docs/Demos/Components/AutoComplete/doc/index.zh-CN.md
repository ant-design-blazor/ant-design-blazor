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

## API

### AutoComplete

| 参数 | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| Value | 输入框当前文本，支持双向绑定。 | `string` | - |
| Options | 建议数据，默认使用 ToString() 作为标签。 | `IEnumerable<TOption>` | - |
| OptionDataItems | 分别提供选项的值与标签。 | `IEnumerable<AutoCompleteDataItem<TOption>>` | - |
| OptionTemplate | 自定义选项内容。 | `RenderFragment<AutoCompleteDataItem<TOption>>` | - |
| Prefix | 内置输入框前的内容。 | `RenderFragment` | - |
| Placeholder | 输入框为空时的提示。 | `string` | - |
| Disabled | 禁用输入。 | `bool` | false |
| AllowClear | 显示清除按钮。 | `bool` | false |
| AllowClearOptions | 配置清除图标、无障碍名称、Tab 顺序和禁用状态（6.7.0）。 | `AllowClearConfig` | - |
| ClearIconTemplate | 自定义清除图标。 | `RenderFragment` | - |
| Open | 控制下拉面板的显示，默认面板没有选项时保持关闭。 | `bool?` | null |
| DefaultActiveFirstOption | 默认高亮第一个选项。 | `bool` | true |
| Backfill | 键盘选择时回填输入框。 | `bool` | false |
| DebounceMilliseconds | 输入防抖延迟，单位为毫秒。 | `int` | 250 |
| AllowFilter | 根据输入筛选可用选项。 | `bool` | false |
| FilterExpression | 判断选项是否匹配输入文本。 | `Func<AutoCompleteDataItem<TOption>, string, bool>` | - |
| GetPopupContainer | 根据触发元素指定下拉面板挂载容器。 | `Func<ElementReference, ElementReference>` | - |
| PopupMatchSelectWidth | 默认与输入框同宽，false 按内容自适应，数字为最小像素宽度，也可直接指定 CSS 宽度。 | `OneOf<bool, double, string>` | true |
| PopupContainerSelector | 弹层容器的 CSS 选择器。 | `string` | body |
| Variant | 输入框变体。 | `string` | outlined |
| Status | 校验状态。 | `FormValidateStatus` | Default |
| ClassNames | 按语义节点设置类名。 | `IReadOnlyDictionary<string, string>` | - |
| Styles | 按语义节点设置内联样式。 | `IReadOnlyDictionary<string, string>` | - |
| OnOpenChange | 建议面板打开或关闭时触发。 | `EventCallback<bool>` | - |
| OnInput | 输入内容变更时触发。 | `EventCallback<ChangeEventArgs>` | - |
| OnFocus | 输入框获取焦点时触发。 | `EventCallback<FocusEventArgs>` | - |
| OnBlur | 输入框失去焦点时触发。 | `EventCallback<FocusEventArgs>` | - |
| OnInputKeyDown | 输入框按键按下时触发。 | `EventCallback<KeyboardEventArgs>` | - |
| OnSearch | 输入或清空时返回搜索词，选择选项时不触发。 | `EventCallback<string>` | - |
| OnClear | 点击清除按钮时触发。 | `EventCallback` | - |
| OnSelectionChange | 选中选项时触发。 | `EventCallback<AutoCompleteOption>` | - |
| OnActiveChange | 高亮选项变更时触发。 | `EventCallback<AutoCompleteOption>` | - |

### 语义节点样式

`ClassNames` 和 `Styles` 支持 `root`、`prefix`、`content`、`placeholder`、`input`、`clear`、`popup`/`popup.root`、
`popup.list` 和 `popup.listItem` 槽位，可分别定制下拉弹层、选项列表和列表项。

### API 名称对齐

`OnOpenChange` 与 React 的回调名称对应，用于监听弹层开合；旧参数
`OnPanelVisibleChange` 仍可继续使用。
