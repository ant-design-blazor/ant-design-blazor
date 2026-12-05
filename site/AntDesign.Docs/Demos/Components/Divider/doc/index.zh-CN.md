---
category: Components
type: 布局
title: Divider
subtitle: 分割线
cover: https://gw.alipayobjects.com/zos/alicdn/5swjECahe/Divider.svg
---

区隔内容的分割线。

## 何时使用

- 对不同章节的文本段落进行分割。
- 对行内文字/链接进行分割，例如表格的操作列。


## API

| 参数 | 说明 | 类型 | 默认值 | 版本 | 全局配置 |
| --- | --- | --- | --- | --- | --- |
| ChildContent | 分割线内显示的内容。 | RenderFragment | - | - | × |
| ClassNames | 自定义 `root`、`rail` 和 `content` 语义节点的类名。 | IReadOnlyDictionary&lt;string, string&gt; | - | 6.0.0 | × |
| Dashed | 使用虚线样式。 | bool | false | - | × |
| Orientation | 分割线方向：`Horizontal` 或 `Vertical`。兼容旧版 `Left`、`Right`、`Center` 标题对齐值。 | DividerOrientation | Center | - | × |
| OrientationMargin | 标题与最近边缘的距离；可传 0–1 比例，或 `32px`、`10%` 等 CSS 值。 | object | - | - | × |
| Plain | 标题使用普通正文样式。 | bool | false | 4.2.0 | × |
| Size | 水平分割线的间距：`small`、`middle` 或 `large`。 | string | - | 5.25.0 | × |
| Styles | 自定义 `root`、`rail` 和 `content` 语义节点的内联样式。 | IReadOnlyDictionary&lt;string, string&gt; | - | 6.0.0 | × |
| TitlePlacement | 标题位置：`start`、`end` 或 `center`。 | string | center | - | × |
| Type | 分割线方向：`horizontal` 或 `vertical`。 | DividerType | Horizontal | - | × |
| Variant | 线条样式：`solid`、`dashed` 或 `dotted`。 | string | solid | 5.20.0 | × |
| Vertical | 使用垂直分割线；优先于 `Type` 和 `Orientation`。 | bool | false | - | × |
