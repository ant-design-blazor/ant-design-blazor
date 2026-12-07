---
category: Components
group: Other
type: Other
title: App
description: Application wrapper for some global usages.
---

## When To Use

- Provide reset styles based on the `.ant-app` element.
- Make the message, notification, and modal services available to descendants through `AntDesignAppContext`.

## Examples

<code src="./demo/Basic.razor">Basic</code>
<code src="./demo/Config.razor">Hooks config</code>

## How to use

### Basic usage

`App` provides its services to descendants through a cascading context. Wrap the application subtree once, near the root, then read `AntDesignAppContext` in child components.

```razor
<App>
    <MyPage />
</App>
```

```razor
@code {
    [CascadingParameter] public AntDesignAppContext AppContext { get; set; } = default!;
}
```

### Sequence with ConfigProvider

Place `ConfigProvider` outside `App` so the app subtree receives the configured theme tokens and locale.

```razor
<ConfigProvider>
    <App>
        <MyPage />
    </App>
</ConfigProvider>
```

### Embedded usage scenarios (if not necessary, try not to do nesting)

Avoid nesting `App` when one root can provide the services to the whole subtree. Nest it only when a separate app boundary is required.

```razor
<App>
    <Space>
        <MyPage />
        <App>
            <EmbeddedPage />
        </App>
    </Space>
</App>
```

### Global scene (Redux scene)

Blazor applications can inject the services into a component that needs to call them. Use the root `App` to configure defaults and provide the cascading context to the rest of the subtree.

```razor
@inject IMessageService MessageService

<Button Type="ButtonType.Primary" OnClick="ShowMessage">Open message</Button>

@code {
    private void ShowMessage() => MessageService.Success("Success!");
}
```

## API

Common props ref: [Common props](/docs/react/common-props)

This component is available since `antd@5.1.0`.

### App

| Property | Description | Type | Default | Version | [Global Config](/components/config-provider#component-config) |
| --- | --- | --- | --- | --- | --- |
| component | Config render element, if false will not create DOM node | string \| false | `div` | 5.11.0 | × |
| message | Global config for Message | MessageGlobalConfig | - | 5.3.0 | × |
| notification | Global config for Notification | NotificationGlobalConfig | - | 5.3.0 | × |

`Message` and `Notification` configure the shared Blazor services. `AntDesignAppContext` exposes `Message`, `Notification`, and `Modal` to descendants.

<details class="docs-blazor-api"><summary>Blazor-specific API</summary>

| Parameter | Description | Type | Default |
| --- | --- | --- | --- |
| PrefixCls | CSS class prefix | string | `ant-app` |
| ClassName | Additional root class | string | - |
| RootClassName | Additional root class | string | - |
| Style | Inline style for the root element | string | - |
| ChildContent | App subtree | RenderFragment | - |
| AdditionalAttributes | Unmatched HTML attributes applied to the root element | IReadOnlyDictionary&lt;string, object&gt; | - |
</details>

## FAQ

### CSS variables and styles are not applied when `Component="@false"`

The `.ant-app` class and reset styles need a root DOM element. Setting `Component="@false"` removes that element, while the cascading `AntDesignAppContext` remains available. Keep the default `div` or choose another HTML tag when the root styles are needed.
