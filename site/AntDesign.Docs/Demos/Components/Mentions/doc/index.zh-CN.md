---
category: Components
subtitle: 提及
type: 数据录入
title: Mentions
cover: https://gw.alipayobjects.com/zos/alicdn/jPE-itMFM/Mentions.svg
---

提及组件。

## 何时使用

用于在输入中提及某人或某事，常用于发布、聊天或评论功能。

## API

### Mentions

| 参数 | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| Value | 文本内容，使用 `@bind-Value` 双向绑定 | `string` | `""` |
| ValueChanged | 同步编辑后的绑定值 | `EventCallback<string>` | — |
| Prefix | 触发符，多个值以英文逗号分隔 | `string` | `@` |
| Rows | 文本域可见行数 | `uint` | 3 |
| Placeholder | 空文本提示 | `string` | — |
| Disabled | 禁用编辑，兼容原有的 `Disable` | `bool` | false |
| Readonly | 只读模式 | `bool` | false |
| AllowClear | 允许清空可编辑的内容 | `bool` | false |
| AllowClearOptions | 配置清除图标、无障碍名称、Tab 顺序和禁用状态（6.7.0）。 | `AllowClearConfig` | - |
| Placement | 建议列表的优先弹出位置 | `Placement` | BottomLeft |
| Open | 保持建议列表展开 | `bool` | false |
| GetPopupContainer | 根据编辑元素指定建议列表的挂载容器 | `Func<ElementReference, ElementReference>` | — |
| Variant | 输入框外观 | `InputVariant?` | Outlined |
| Status | 校验状态 | `FormValidateStatus?` | — |
| LoadOptions | 按搜索词异步获取候选项。新请求会取消上一次请求 | `Func<string, CancellationToken, Task<IEnumerable<MentionsDynamicOption>>>` | — |
| TextareaTemplate | 使用提供的元素引用和输入事件自定义编辑器 | `RenderFragment<MentionsTextareaTemplateOptions>` | — |
| OnChange | 输入、选择或清空后触发 | `EventCallback<string>` | — |
| OnClear | 点击清除按钮后触发 | `EventCallback` | — |
| OnSearch | 搜索词与当前触发符 | `EventCallback<(string searchValue, string prefix)>` | — |
| OnSelect | 所选候选项与当前触发符 | `EventCallback<(MentionsDynamicOption option, string prefix)>` | — |
| OnFocus | 默认文本域获得焦点 | `EventCallback<FocusEventArgs>` | — |
| OnBlur | 默认文本域失去焦点 | `EventCallback<FocusEventArgs>` | — |
| ClassNames | 设置 `root`、`textarea`、`suffix`、`popup` 的 CSS 类名 | `IReadOnlyDictionary<string, string>` | — |
| Styles | 按 `ClassNames` 相同的键设置行内样式 | `IReadOnlyDictionary<string, string>` | — |

### MentionsOption

| 参数 | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| Value | 插入到触发符后的文本 | `string` | — |
| ChildContent | 候选项显示内容 | `RenderFragment` | — |

### GetMentionNames()

返回已输入并以空白字符结束的提及列表，每项包含名称和触发符。
