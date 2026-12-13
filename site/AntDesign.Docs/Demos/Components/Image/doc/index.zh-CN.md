---
category: Components
subtitle: 图片
type: 数据展示
title: Image
cols: 2
cover: https://gw.alipayobjects.com/zos/antfincdn/D1dXz9PZqa/image.svg
---

可预览的图片。

## 何时使用

- 需要展示图片时使用。
- 加载大图时显示 loading 或加载失败时容错处理。

## API

### Image

| 参数 | 说明 | 类型 | 默认值 | 版本 |
| --- | --- | --- | --- | --- |
| Alt | 图像描述 | string | - | 0.6.0 |
| Fallback | 加载失败时容错图片的地址 | string | - | 0.6.0 |
| Height | 图像高度 | string | - | 4.6.0 |
| Locale | 语言对象 | ImageLocale | - |- |
| Placeholder | 加载占位 | RenderFragment | - | 0.6.0 |
| ProgressPercent | 显示确定进度的加载占位符；数值会四舍五入并限制在 0–100 | `double?` | - | 6.0.0 |
| ProgressRender | 自定义确定进度的占位符；上下文提供规范化百分比和默认进度 UI | `RenderFragment<ImageProgressRenderContext>` | 内置进度样式 | 6.0.0 |
| Preview | 设置是否启用预览功能 | bool | true | 0.6.0 |
| PreviewSettings | 配置预览缩放、滚轮、拖动、遮罩关闭、关闭内容和回调 | `ImagePreviewOptions` | 内置默认值 | 6.0.0 |
| ActionsRender | 自定义预览工具栏操作区；上下文包含变换状态和操作回调 | `RenderFragment<ImagePreviewActionsRenderContext>` | 默认操作 | 6.0.0 |
| ImageRender | 自定义预览图片内容；上下文包含默认图片节点和变换/图片信息 | `RenderFragment<ImagePreviewImageRenderContext>` | 默认图片 | 6.0.0 |
| PreviewMaskVisible | 是否显示预览弹层遮罩 | bool | true |  |
| PreviewMaskBlur | 是否模糊预览弹层遮罩后方的内容 | bool | false |  |
| PreviewCover | 鼠标悬停在缩略图上时显示的自定义内容 | RenderFragment | 内置预览图标 |  |
| PreviewCoverPlacement | 自定义缩略图遮罩内容的位置：`Center`、`Top` 或 `Bottom` | ImageCoverPlacement | Center |  |
| ClassNames | 设置 `root`、`image`、`cover`、`popup.*` 以及进度占位符 `placeholder.progress.*`（`root`、`content`、`rail`、`indicator`）槽位的类名 | `IReadOnlyDictionary<string, string>` | - | 6.0.0 |
| Styles | 设置 `root`、`image`、`cover`、`popup.*` 以及进度占位符 `placeholder.progress.*`（`root`、`content`、`rail`、`indicator`）槽位的内联样式 | `IReadOnlyDictionary<string, string>` | - | 6.0.0 |
| PreviewSrc | 加载完成前预览图的地址 | string | 与 `Src` 一样 | 0.6.0 |
| PreviewVisible | 设置是否在点击预览按钮时打开预览框。 | bool | true | 0.10.0 |
| Src | 图片地址 | string | - | 0.6.0 |
| Width | 图像宽度 | string | - | 0.6.0 |
| OnClick | 在点击图片时触发 | `EventCallback<MouseEventArgs>` | - | 0.10.0 |
| OnError | 图片加载失败并应用 `Fallback` 后触发 | `EventCallback<ErrorEventArgs>` | - | 6.0.0 |

### ImagePreviewOptions

可在 `Image` 或 `ImagePreviewGroup` 上设置 `PreviewSettings`。分组设置会应用于组内每张图片。

| 参数 | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| MinScale | 最小缩放倍数 | `double` | 1 |
| MaxScale | 最大缩放倍数 | `double` | 50 |
| ScaleStep | 工具栏每次缩放时乘以 `1 + ScaleStep` | `double` | 0.5 |
| Wheel | 启用鼠标滚轮缩放 | `bool` | true |
| Movable | 启用预览图片拖动 | `bool` | true |
| FocusTrap | 预览打开时将键盘焦点限制在预览内 | `bool` | true |
| GetContainer | 指定 CSS 选择器或 `ElementReference` 作为挂载容器，也可通过触发元素解析容器；设为 `false` 时保留在当前位置 | `object` | `"body"` |
| RootClassName | 同时应用于缩略图与预览根节点的类名 | `string` | - |
| Mask | 支持布尔值或配置 Enabled、Blur 和 Closable。未设置 Mask 时沿用原有遮罩参数 | `ImagePreviewMask` | - |
| MaskClosable | 点击遮罩时关闭预览 | `bool` | true |
| CloseIcon | 自定义关闭按钮内容 | `RenderFragment` | 关闭图标 |
| OnOpenChange | 预览打开或关闭时触发 | `EventCallback<bool>` | - |
| OnTransform | 缩放、旋转、翻转或重置后触发 | `EventCallback<ImagePreviewTransformEventArgs>` | - |
| OnChange | 分组中的当前图片变更时触发 | `EventCallback<ImagePreviewChangeEventArgs>` | - |
| CountRender | 自定义分组预览的当前项/总数显示 | `RenderFragment<ImagePreviewCountRenderContext>` | `当前项 / 总数` |


### ImagePreviewGroup

| 参数 | 说明 | 类型 | 默认值 | 版本 |
| --- | --- | --- | --- | --- |
| PreviewVisible | 控制预览的打开状态，支持首次渲染时打开和双向绑定 | bool | false | 0.10.0 |
| Items | 有序的预览图片源，可直接使用，无需额外渲染隐藏的子图片 | `IReadOnlyList<ImagePreviewItem>` | 子图片 | 6.0.0 |
| ClassNames | 设置 popup.root、popup.mask、popup.body、popup.footer、popup.actions 和 popup.close 的类名 | `IReadOnlyDictionary<string, string>` | - | 6.0.0 |
| Styles | 设置相同预览节点的内联样式。将 GetContainer 设为 false 可在分组所在位置渲染 | `IReadOnlyDictionary<string, string>` | - | 6.0.0 |
| Fallback | 预览图片加载失败时的备用地址 | string | - | 6.0.0 |
| Current | 当前预览图片的受控零基索引 | `int?` | - | 6.0.0 |
| CurrentChanged | 当前预览索引变化时触发 | `EventCallback<int>` | - | 6.0.0 |
| PreviewSettings | 此分组共享的预览选项 | `ImagePreviewOptions` | 内置默认值 | 6.0.0 |
| ActionsRender | 自定义分组预览的工具栏，无需提供缩略图 | `RenderFragment<ImagePreviewActionsRenderContext>` | - | 6.0.0 |
| ImageRender | 使用默认图片片段和变换状态自定义当前预览图片 | `RenderFragment<ImagePreviewImageRenderContext>` | - | 6.0.0 |
