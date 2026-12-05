---
category: Components
subtitle: 警告提示
type: 反馈
title: Alert
cover: https://gw.alipayobjects.com/zos/alicdn/8emPa3fjl/Alert.svg
---

警告提示，展现需要关注的信息。

## 何时使用

- 当某个页面需要向用户显示警告的信息时。
- 非浮层的静态展现形式，始终展现，不会自动消失，用户可以点击关闭。

## API

### Alert Props

| 参数             | 说明  | 类型          | 默认值    |
| --- | --- | --- | --- | --- |
| AfterClose | 关闭动画结束后触发的回调（React v6 对应 `closable.afterClose`） | EventCallback&lt;MouseEventArgs> | - |  |
| Action | 告警操作区内容 | RenderFragment | - |  |
| Banner | 是否用作顶部公告 | bool | false |  |
| Closable | 是否显示关闭按钮；React v6 还支持关闭配置对象 | bool | false |  |
| CloseDisabled | 是否禁用关闭按钮 | bool | false |  |
| CloseIcon | 自定义关闭图标 | RenderFragment | - |  |
| CloseText | 自定义关闭按钮 | string | - |  |
| Description | 警告提示的补充内容 | string | - |  |
| Icon | 自定义图标，`ShowIcon` 为 `true` 时有效 | RenderFragment | - |  |
| Message | 警告提示内容 | string | - |  |
| MessageTemplate | Message 的模板 | RenderFragment | - | |
| ShowIcon | 是否显示辅助图标 | bool | false |  |
| Title | 标题内容；设置后优先于旧参数 `Message` | string | - |  |
| Type | 指定警告提示的样式，有四种选择 `success` \| `info` \| `warning` \| `error` | string | warning |  |
| Variant | 警告提示的视觉变体 | AlertVariant（`Outlined` \| `Filled`） | Outlined | 6.4.0 |
| OnClose | 关闭时触发的回调（React v6 对应 `closable.onClose`） | EventCallback&lt;MouseEventArgs> | - |  |
| ChildContent | 附加内容 | RenderFragment | - |  |

| ClassNames | 按 `root`、`icon`、`section`、`title`、`description`、`actions` 和 `close` 设置语义类名 | IReadOnlyDictionary&lt;string, string&gt; | - |  |
| Styles | 按 `root`、`icon`、`section`、`title`、`description`、`actions` 和 `close` 设置语义内联样式 | IReadOnlyDictionary&lt;string, string&gt; | - |  |

### React API 映射

为保持源代码兼容，Blazor 的 `Closable` 仍是布尔值。React v6 还支持包含 `closeIcon`、`disabled`、`onClose` 和 `afterClose` 的 `closable` 对象；Blazor 分别用 `CloseIcon`、`CloseDisabled`、`OnClose` 和 `AfterClose` 提供对应能力。`CloseText` 与 `Message` 作为旧用法保留，新代码优先使用 `CloseIcon` 和 `Title`。

## Semantic DOM

| 插槽 | 选择器 |
| --- | --- |
| root | `.ant-alert` |
| icon | `.ant-alert-icon` |
| section | `.ant-alert-section` |
| title | `.ant-alert-title` |
| description | `.ant-alert-description` |
| actions | `.ant-alert-actions` |
| close | `.ant-alert-close-icon` |

## Design Token

可通过 `ConfigProvider` 的 `ThemeConfig.Components["Alert"]` 自定义 Alert 组件 Token。
