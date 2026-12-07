---
category: Components
group: Other
type: Other
title: App
subtitle: 应用根容器
description: 用于部分全局场景的应用容器。
---

## 何时使用

- 基于 `.ant-app` 元素提供重置样式。
- 通过 `AntDesignAppContext` 向后代组件提供 message、notification 和 modal 服务。

## 示例

<code src="./demo/Basic.razor">基础用法</code>
<code src="./demo/Config.razor">配置</code>

## 如何使用

### 基础用法

`App` 通过级联上下文向后代提供服务。建议在应用根部包裹一次，然后在子组件中读取 `AntDesignAppContext`。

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

### ConfigProvider 的顺序

将 `ConfigProvider` 放在 `App` 外层，使应用子树接收已配置的主题 Token 和语言。

```razor
<ConfigProvider>
    <App>
        <MyPage />
    </App>
</ConfigProvider>
```

### 嵌套使用场景（非必要时尽量避免嵌套）

一个根 `App` 能覆盖整个子树时，请避免嵌套。只有需要单独的应用边界时再嵌套使用。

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

### 全局场景（Redux 场景）

Blazor 可在需要调用服务的组件中通过依赖注入获取服务。使用根 `App` 配置默认值，并向子树提供级联上下文。

```razor
@inject IMessageService MessageService

<Button Type="ButtonType.Primary" OnClick="ShowMessage">打开消息</Button>

@code {
    private void ShowMessage() => MessageService.Success("Success!");
}
```

## API

通用属性参考：[Common props](/docs/react/common-props)

该组件从 `antd@5.1.0` 开始提供。

### App

| 参数 | 说明 | 类型 | 默认值 | 版本 | [全局配置](/components/config-provider#component-config) |
| --- | --- | --- | --- | --- | --- |
| component | 配置渲染元素；设为 false 时不创建 DOM 节点 | string \| false | `div` | 5.11.0 | × |
| message | Message 的全局配置 | MessageGlobalConfig | - | 5.3.0 | × |
| notification | Notification 的全局配置 | NotificationGlobalConfig | - | 5.3.0 | × |

`Message` 和 `Notification` 用于配置共享的 Blazor 服务。`AntDesignAppContext` 会向后代提供 `Message`、`Notification` 和 `Modal` 服务。

<details class="docs-blazor-api"><summary>Blazor 专属 API</summary>

| 参数 | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| PrefixCls | CSS 类名前缀 | string | `ant-app` |
| ClassName | 根节点附加类名 | string | - |
| RootClassName | 根节点附加类名 | string | - |
| Style | 根节点内联样式 | string | - |
| ChildContent | App 子树 | RenderFragment | - |
| AdditionalAttributes | 应用到根节点的未匹配 HTML 属性 | IReadOnlyDictionary&lt;string, object&gt; | - |
</details>

## 常见问题

### `Component="@false"` 时没有应用 CSS 变量和样式

`.ant-app` 类和重置样式需要一个根 DOM 元素。设置 `Component="@false"` 后根元素会被省略，但 `AntDesignAppContext` 仍会级联给后代。需要根样式时，请保留默认的 `div` 或指定其他 HTML 标签。
