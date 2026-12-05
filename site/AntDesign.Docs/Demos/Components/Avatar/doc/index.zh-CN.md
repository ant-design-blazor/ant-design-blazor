---
category: Components
subtitle: 头像
type: 数据展示
title: Avatar
cover: https://gw.alipayobjects.com/zos/antfincdn/aBcnbw68hP/Avatar.svg
---

用来代表用户或事物，支持图片、图标或字符展示。

## API

### Avatar Props

| 参数 | 说明 | 类型 | 默认值 | 版本 |
| --- | --- | --- | --- | --- |
| Alt | 图像无法显示时的替代文本 | string | - |  |
| Gap | 头像文字与左右边缘的距离，单位为像素 | int | 4 | 6.7.0 |
| Icon | 设置头像的自定义图标 | string | - |  |
| OnError | 图片加载失败的事件 | EventCallback&lt;ErrorEventArgs> | - |  |
| Shape | 指定头像的形状 | string | - |  |
| Size | 设置头像的大小 `default` \| `small` \| `large` | string | `default` |  |
| ResponsiveSize | 使用 `xs`、`sm`、`md`、`lg`、`xl`、`xxl` 断点设置响应式头像尺寸 | `Dictionary<string, int>` | - |  |
| Src | 图片类头像的资源地址或者图片元素 | string | - |  |
| SrcSet |设置图片类头像响应式资源地址 | string | - |  |

> Tip：你可以设置 `Icon` 或 `ChildContent` 作为图片加载失败的默认 fallback 行为，优先级为 `Icon` > `ChildContent`

### AvatarGroup Props

| 参数 | 说明 | 类型 | 默认值 | 版本 |
| --- | --- | --- | --- | --- |
| MaxCount | 显示的最大头像个数 | int | - |  |
| MaxPopoverPlacement | 多余头像气泡弹出位置 | `top` \| `bottom` | `top` |  |
| MaxPopoverTrigger | 多余头像气泡的触发方式 | `hover` \| `focus` \| `click` | `hover` | 6.7.0 |
| MaxStyle | 多余头像样式 | string | - |  |

### React API 映射

| React API | Blazor API | 说明 |
| --- | --- | --- |
| `gap` | `Gap` | 设置头像文字左右内边距，单位为像素，默认 `4`。 |
| `max.count` | `MaxCount` | React `max` 对象拆分为现有的数量、样式、位置和触发方式参数。 |
| `max.style` | `MaxStyle` | 设置溢出头像的样式。 |
| `max.popover` | `MaxPopoverPlacement`、`MaxPopoverTrigger` | 位置和触发方式分别设置；其余 Popover 配置暂未支持。 |
| `maxPopoverTrigger` | `MaxPopoverTrigger` | React v6 已弃用该字段，推荐使用 `max.popover.trigger`。 |
