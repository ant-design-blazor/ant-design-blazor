---
category: Components
subtitle: 气泡卡片
type: 数据展示
title: Popover
cover: https://gw.alipayobjects.com/zos/alicdn/1PNL1p_cO/Popover.svg
---

点击/鼠标移入元素，弹出气泡式的卡片浮层。

## 何时使用

当目标元素有进一步的描述和相关操作时，可以收纳到卡片中，根据用户的操作行为进行展现。

和 `Tooltip` 的区别是，用户可以对浮层上的元素进行操作，因此它可以承载更复杂的内容，比如链接或按钮等。

## API

| 参数    | 说明     | 类型                               | 默认值 | 版本 |
| ------- | -------- | ---------------------------------- | ------ | ---- |
| Content | 卡片正文 | `string` | — | |
| ContentTemplate | 自定义正文，优先于 Content | `RenderFragment` | — | |
| Title | 卡片标题 | `string` | — | |
| TitleTemplate | 自定义标题，优先于 Title | `RenderFragment` | — | |
| ClassNames | 设置 `root`、`arrow`、`container`、`title`、`content` 的 CSS 类名 | `IReadOnlyDictionary<string, string>` | — | |
| Styles | 按 `ClassNames` 相同的键设置行内样式 | `IReadOnlyDictionary<string, string>` | — | |
| Arrow   | 是否显示弹层箭头 | bool | true |      |

更多属性请参考 [Tooltip](/components/tooltip/#API)。

## 注意

请确保 `Popover` 的子元素能接受 `onMouseEnter`、`onMouseLeave`、`onFocus`、`onClick` 事件。
