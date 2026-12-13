---
category: Components
type: 通用
title: Typography
subtitle: 排版
cols: 1
cover: https://gw.alipayobjects.com/zos/alicdn/GOM1KQ24O/Typography.svg
---

文本的基本格式，包括标题、正文、列表等。

## 何时使用

- 需要在文章、博客、日志中展示标题、段落或列表时。
- 需要为文本添加复制、编辑或省略操作时。

## API

下表记录 Blazor 组件参数。React v6 中存在、但 Blazor 尚未提供的参数会单独记录在对齐进度中。

Text、Title 和 Paragraph 共用 ClassNames 和 Styles 字典。root 对应容器，actions 对应按钮组，action 对应每个操作按钮，textarea 对应编辑时的文本框。OnClick 接收正文点击事件。

### Typography.Text

| 参数 | 说明 | 类型 | 默认值 | 版本 | 全局配置 |
| --- | --- | --- | --- | --- | --- |
| Actions | 配置复制和编辑操作组的位置。 | TypographyActionsConfig | End | 6.4.0 | × |
| Code | 添加代码样式。 | bool | false |  | × |
| Copyable | 显示复制操作。 | bool | false |  | × |
| CopyConfig | 配置复制文本、图标、提示和回调。 | TypographyCopyableConfig | - |  | × |
| Delete | 添加删除线样式。 | bool | false |  | × |
| Disabled | 添加禁用样式。 | bool | false |  | × |
| Editable | 显示编辑操作。 | bool | false |  | × |
| EditConfig | 配置编辑文本、编辑状态、尺寸、长度和回调。 | TypographyEditableConfig | - |  | × |
| Ellipsis | 溢出时截断内容。 | bool | false |  | × |
| EllipsisConfig | 配置行数、后缀、展开状态和回调。 | TypographyEllipsisConfig | - |  | × |
| Italic | 添加斜体样式。 | bool | false | 4.16.0 | × |
| Keyboard | 添加键盘样式。 | bool | false | 4.3.0 | × |
| Mark | 添加标记样式。 | bool | false |  | × |
| OnChange | 提交编辑文本时触发。 | EventCallback&lt;string&gt; | - |  | × |
| Shimmer | 文本生成时显示闪烁效果。 | bool | false | 6.7.0 | × |
| ShimmerConfig | 配置闪烁动画时间；设置该配置也会启用效果。 | TypographyShimmerConfig | - | 6.7.0 | × |
| Strong | 添加加粗样式。 | bool | false |  | × |
| Title | 设置原生 title 属性。 | string | - |  | × |
| Type | 设置文本类型：secondary、success、warning 或 danger。 | TextElementType? | - | success：4.6.0 | × |
| Underline | 添加下划线样式。 | bool | false |  | × |

### Typography.Title

Typography.Title 支持上述通用文本参数，但不支持 `Keyboard`，并增加 `Level`。

| 参数 | 说明 | 类型 | 默认值 | 版本 | 全局配置 |
| --- | --- | --- | --- | --- | --- |
| Level | 设置标题级别 `h1` 至 `h5`。 | int | 1 | 5：4.6.0 | × |

### Typography.Paragraph

Typography.Paragraph 支持上述通用文本参数，但不支持 `Keyboard`。

### Typography.Link

Typography.Link 支持上述通用文本参数，并增加：

| 参数 | 说明 | 类型 | 默认值 | 版本 | 全局配置 |
| --- | --- | --- | --- | --- | --- |
| Href | 链接目标地址。 | string | - |  | × |
| Target | 链接打开的浏览上下文。 | string | - |  | × |
| Keyboard | 为链接内容添加键盘样式。 | bool | false | 4.3.0 | × |

### TypographyActionsConfig

| 参数 | 说明 | 类型 | 默认值 | 版本 |
| --- | --- | --- | --- | --- |
| Placement | 将操作组放在文本前或后。 | TypographyActionPlacement | End | 6.4.0 |

### TypographyShimmerConfig

| 参数 | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| MotionTime | 闪烁渐变移动的持续秒数。 | double | 1 |
| WaitTime | 两次闪烁之间的等待秒数。 | double | 1 |

### TypographyCopyableConfig

| 参数 | 说明 | 类型 | 默认值 | 版本 |
| --- | --- | --- | --- | --- |
| Text | 用于替代渲染内容的复制文本。 | string | 空字符串 |  |
| TextProvider | 异步提供要复制的文本。 | Func&lt;Task&lt;string&gt;&gt; | - |  |
| Icon / CopiedIcon | 设置复制和已复制图标。 | RenderFragment | 内置图标 |  |
| Tooltips | 设置复制和已复制状态的提示文本。 | string[] | Copy / Copied | 4.4.0 |
| TooltipsEnabled | 显示或隐藏复制提示。 | bool | true | 4.4.0 |
| TabIndex | 设置复制操作的 tabIndex。 | int? | - | 5.17.0 |
| OnCopy | 复制完成后触发。 | Action | - |  |

### TypographyEditableConfig

| 参数 | 说明 | 类型 | 默认值 | 版本 |
| --- | --- | --- | --- | --- |
| Text | 初始或受控文本。 | string | - | 4.24.0 |
| Icon | 自定义编辑操作图标。 | RenderFragment | 默认编辑图标 | 4.6.0 |
| Tooltip | 编辑操作的提示文本。 | string | Edit | 4.6.0 |
| TooltipEnabled | 显示或隐藏编辑提示。 | bool | true |  |
| TriggerType | 通过图标、文本或两者触发编辑。 | TypographyEditableTriggerType | Icon |  |
| Editing | 控制文本域是否打开。 | bool? | 内部状态 |  |
| AutoSize | 自动调整编辑文本域大小。 | bool | true | 4.4.0 |
| MinRows / MaxRows | 设置自动调整文本域的最小和最大行数。 | uint? | - |  |
| EnterIcon | 自定义编辑文本域中的确认图标。 | RenderFragment | 默认确认图标 | 4.17.0 |
| HideEnterIcon | 隐藏确认图标。 | bool | false |  |
| TabIndex | 设置编辑操作的 tabIndex。 | int? | 0 | 5.17.0 |
| MaxLength | 限制文本域长度。 | int | -1（不限） | 4.4.0 |
| OnEditingChange | 受控编辑状态变化时触发。 | Action&lt;bool&gt; | - |  |
| OnStart / OnCancel / OnEnd | 编辑生命周期回调。 | Action | - |  |
| OnChange | 提交编辑文本时触发。 | Action&lt;string&gt; | - |  |

### TypographyEllipsisConfig

| 参数 | 说明 | 类型 | 默认值 | 版本 |
| --- | --- | --- | --- | --- |
| Rows | 最多显示的行数。 | int | 1 |  |
| Expandable | 显示展开操作。 | bool | false |  |
| Collapsible | 允许收起已展开的内容。 | bool | false | 5.16.0 |
| Suffix | 截断内容后保留的后缀。 | string | ... |  |
| Symbol / CollapseSymbol | 展开和收起操作文本。 | string | more / less |  |
| DefaultExpanded / Expanded | 设置初始或受控展开状态。 | bool / bool? | false / 非受控 | 5.16.0 |
| OnExpand | 展开或收起内容时触发。 | Action | - | 5.16.0 |
| OnExpandedChange | 使用新展开状态触发。 | EventCallback&lt;bool&gt; | - | 5.16.0 |
