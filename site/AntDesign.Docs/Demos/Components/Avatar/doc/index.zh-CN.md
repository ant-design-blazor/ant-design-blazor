---
category: Components
subtitle: 头像
type: 数据展示
title: Avatar
cover: https://gw.alipayobjects.com/zos/antfincdn/aBcnbw68hP/Avatar.svg
---

用来代表用户或事物，支持图片、图标或字符展示。

## API

### Avatar

| 参数 | 说明 | 类型 | 默认值 | 版本 | 全局配置 |
| --- | --- | --- | --- | --- | --- |
| Alt | 图像无法显示时的替代文本。 | `string` | - |  | × |
| ChildContent | 头像内部内容；图片加载失败时在 `Icon` 之后作为回退。 | `RenderFragment` | - |  | × |
| Gap | 字符与头像边缘之间的水平间距。 | `int` | `4` | 4.3.0 | × |
| Icon | 头像使用的自定义图标。 | `string` | - |  | × |
| OnError | 图片加载失败时触发的回调。 | `EventCallback<ErrorEventArgs>` | - |  | × |
| Shape | 头像形状。 | `AvatarShape?` | `Circle` |  | × |
| Size | 预设尺寸或 CSS 长度。当前未提供 React 的断点尺寸对象。 | `OneOf<AvatarSize, string>` | `Default` |  | × |
| Src | 图片地址。 | `string` | - |  | × |
| SrcSet | 响应式图片资源列表。 | `string` | - |  | × |
| Text | 头像中显示的文本。 | `string` | - |  | × |

### Avatar.Group

| 参数 | 说明 | 类型 | 默认值 | 版本 | 全局配置 |
| --- | --- | --- | --- | --- | --- |
| ChildContent | 要显示的头像。 | `RenderFragment` | - |  | × |
| MaxCount | 最多显示的头像数量。 | `int` | `0`（不限制） |  | × |
| MaxPopoverPlacement | 溢出头像气泡的位置。 | `Placement` | `Top` |  | × |
| MaxPopoverTrigger | 溢出头像气泡的触发方式。 | `Trigger[]` | `Hover` | 6.7.0 | × |
| MaxStyle | 溢出头像的行内样式。 | `string` | - |  | × |

Blazor 的 `OnError` 是 `EventCallback`，不支持 React `onError` 返回 false 的行为。当前 `Size` 参数也未提供 React 的响应式尺寸对象。
