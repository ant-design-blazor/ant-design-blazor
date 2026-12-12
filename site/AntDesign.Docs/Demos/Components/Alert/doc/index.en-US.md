---
category: Components
type: Feedback
title: Alert
cover: https://gw.alipayobjects.com/zos/alicdn/8emPa3fjl/Alert.svg
---

Alert component for feedback.

## When To Use

- When you need to show alert messages to users.
- When you need a persistent static container which is closable by user actions.

## API

### Alert Props

| Property | Description | Type | Default | Version |
| --- | --- | --- | --- | --- |
| Action | Content rendered in the alert actions area | RenderFragment | - |  |
| AfterClose | Called when close animation is finished (React v6 uses `closable.afterClose`) | EventCallback&lt;MouseEventArgs> | - |  |
| Banner | Whether to show as banner | bool | false |  |
| Closable | Whether Alert can be closed; React v6 also accepts a close configuration object | bool | false |  |
| CloseDisabled | Whether the close button is disabled | bool | false |  |
| CloseIcon | Custom close icon | RenderFragment | - |  |
| CloseText | Close text to show | string | - |  |
| Description | Additional content of Alert | string | - |  |
| Icon | Custom icon, effective when `ShowIcon` is `true` | RenderFragment | - |  |
| Message | Content of Alert | string | - |  |
| MessageTemplate | Template for message | RenderFragment | - | |
| ShowIcon | Whether to show icon | bool | false |  |
| Title | Preferred title content; takes precedence over the legacy `Message` parameter | string | - |  |
| Type | Type of Alert styles, options: `success` \| `info` \| `warning` \| `error` | string | warning |  |
| Variant | Visual variant of the alert | AlertVariant (`Outlined` \| `Filled`) | Outlined | 6.4.0 |
| OnClose | Callback when Alert is closed (React v6 uses `closable.onClose`) | EventCallback&lt;MouseEventArgs> | - |  |
| ChildContent | Additional Content shown like description| RenderFragment | - |  |

| ClassNames | Semantic class names keyed by `root`, `icon`, `section`, `title`, `description`, `actions`, and `close` | IReadOnlyDictionary&lt;string, string&gt; | - |  |
| Styles | Semantic inline CSS keyed by `root`, `icon`, `section`, `title`, `description`, `actions`, and `close` | IReadOnlyDictionary&lt;string, string&gt; | - |  |

### React API mapping

Blazor keeps `Closable` as a boolean for source compatibility. React v6 also accepts a `closable` object with `closeIcon`, `disabled`, `onClose`, and `afterClose`; Blazor exposes the close icon and disabled state as `CloseIcon` and `CloseDisabled`, while the callbacks remain `OnClose` and `AfterClose`. `CloseText` and `Message` are retained as legacy conveniences; prefer `CloseIcon` and `Title` for new code.

### Semantic styling

| Slot | Selector |
| --- | --- |
| root | `.ant-alert` |
| icon | `.ant-alert-icon` |
| section | `.ant-alert-section` |
| title | `.ant-alert-title` |
| description | `.ant-alert-description` |
| actions | `.ant-alert-actions` |
| close | `.ant-alert-close-icon` |

## Design Token

Alert component tokens can be customized through `ConfigProvider` `ThemeConfig.Components["Alert"]`.
