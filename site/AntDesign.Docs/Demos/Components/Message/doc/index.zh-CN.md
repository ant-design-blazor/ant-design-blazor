---
category: Components
subtitle: 全局提示
type: 反馈
title: Message
cover: https://gw.alipayobjects.com/zos/alicdn/hAkKTIW0K/Message.svg
---

全局展示操作反馈信息。

## 何时使用

- 可提供成功、警告和错误等反馈信息。
- 顶部居中显示并自动消失，是一种不打断用户操作的轻量级提示方式。

## API

> 请确认已经在 `App.Razor` 中添加了 `<AntContainer />` 组件。

该组件提供了一些方法，用法和参数如下：

- `IMessageService.Success(content, [duration], onClose)`
- `IMessageService.Error(content, [duration], onClose)`
- `IMessageService.Info(content, [duration], onClose)`
- `IMessageService.Warning(content, [duration], onClose)`
- `IMessageService.Warn(content, [duration], onClose)` // alias of warning
- `IMessageService.Loading(content, [duration], onClose)`

| 参数     | 说明                                          | 类型                      | 默认值 |
| -------- | --------------------------------------------- | ------------------------- | ------ |
| content  | 提示内容                                      | string\|RenderFragment\|MessageConfig | -      |
| duration | 自动关闭的延时，单位秒。设为 0 或者 null 时不自动关闭。 | double?                    | 3      |
| onClose  | 关闭时触发的回调函数                          | Action                  | -      |

组件同时提供 ContinueWith 接口。

- `IMessageService.[level](content, [duration]).ContinueWith(afterClose)`
- `IMessageService.[level](content, [duration], onClose).ContinueWith(afterClose)`

其中 `[level]` 是组件已经提供的方法。 `ContinueWith` 接口的返回值为Task。

也可以对象的形式传递参数：

- `IMessageService.Open(config:MessageConfig)`
- `IMessageService.Success(config:MessageConfig)`
- `IMessageService.Error(config:MessageConfig)`
- `IMessageService.Info(config:MessageConfig)`
- `IMessageService.Warning(config:MessageConfig)`
- `IMessageService.Warn(config:MessageConfig)` // alias of warning
- `IMessageService.Loading(config:MessageConfig)`

`config` 对象属性如下：

| 参数     | 说明                                          | 类型           | 默认值 |
| -------- | --------------------------------------------- | -------------- | ------ |
| Content  | 提示内容                                      | string\|RenderFragment      | -      |
| Duration | 自动关闭的延时，单位秒。设为 0 或者 null 时不自动关闭。 | double?         | 3      |
| OnClose  | 关闭时触发的回调函数                          | event Action       | -      |
| Icon     | 自定义图标                                    | RenderFragment      | -      |
| Key      | 当前提示的唯一标志                            | string | -      |
| PauseOnHover | 鼠标悬停时是否暂停自动关闭；null 时继承全局设置 | bool? | null |
| ClassName | 应用到消息根节点的 CSS 类 | string | - |
| Style | 应用到消息根节点的内联样式 | string | - |
| ClassNames | 按语义 DOM 节点设置 CSS 类 | Dictionary&lt;string, string&gt; | - |
| ClassNamesFunc | 根据当前消息参数动态生成语义 DOM 类 | Func&lt;MessageConfig, IReadOnlyDictionary&lt;string, string&gt;&gt; | - |
| Styles | 按语义 DOM 节点设置内联样式 | Dictionary&lt;string, string&gt; | - |
| StylesFunc | 根据当前消息参数动态生成语义 DOM 样式 | Func&lt;MessageConfig, IReadOnlyDictionary&lt;string, string&gt;&gt; | - |
| OnClick | 点击消息时触发的回调 | Action&lt;MouseEventArgs&gt; | - |

### 全局方法

还提供了全局配置和全局销毁方法：

- `IMessageService.Config(options:MessageGlobalConfig)`
- `IMessageService.Destroy()`

#### IMessageService.Config

```c#
@inject IMessageService MessageService;

MessageService.Config(new MessageGlobalConfig{
  Top: 100,
  Duration: 2,
  MaxCount: 3,
  Rtl: true,
  PauseOnHover: true,
});
```

| 参数 | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| Duration | 默认自动关闭延时，单位秒 | double | 3 |
| MaxCount | 最大显示数, 超过限制时，最早的消息会被自动关闭 | int | 0 |
| Top | 消息距离顶部的位置 | double | 24 |
| Rtl | 是否开启 RTL 模式 | bool | `false` |
| PauseOnHover | 鼠标悬停时是否暂停关闭计时器 | bool | `true` |
| ClassNames | 按语义 DOM 节点设置 CSS 类 | Dictionary&lt;string, string&gt; | - |
| ClassNamesFunc | 根据当前消息参数动态生成语义 DOM 类 | Func&lt;MessageConfig, IReadOnlyDictionary&lt;string, string&gt;&gt; | - |
| Styles | 按语义 DOM 节点设置内联样式 | Dictionary&lt;string, string&gt; | - |
| StylesFunc | 根据当前消息参数动态生成语义 DOM 样式 | Func&lt;MessageConfig, IReadOnlyDictionary&lt;string, string&gt;&gt; | - |

### 扩展方法

`MessageExtensions` 类提供了一些扩展方法，用于在异步操作执行期间显示加载提示：

#### LoadingWhen<T>

在执行异步操作时显示加载提示，并返回操作结果。

| 参数 | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| asyncFunc | 要执行的异步操作 | Func<Task<T>> | - |
| content | 加载过程中显示的提示内容 | string\|RenderFragment\|MessageConfig | - |
| onClose | 提示关闭时触发的回调函数 | Action | null |

#### LoadingWhen (无返回值版本)

在执行异步操作时显示加载提示，适用于无返回值的异步操作。

| 参数 | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| asyncFunc | 要执行的异步操作 | Func<Task> | - |
| content | 加载过程中显示的提示内容 | string\|RenderFragment\|MessageConfig | - |
| onClose | 提示关闭时触发的回调函数 | Action | null |
