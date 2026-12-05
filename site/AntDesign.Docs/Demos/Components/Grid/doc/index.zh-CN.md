---
category: Components
subtitle: 栅格
type: 布局
title: Grid
cols: 1
cover: https://gw.alipayobjects.com/zos/alicdn/5rWLU27so/Grid.svg
---

24 栅格系统。


## 设计理念 
在多数业务情况下，Ant Design 需要在设计区域内解决大量信息收纳的问题，因此在 12 栅格系统的基础上，我们将整个设计建议区域按照 24 等分的原则进行划分。

划分之后的信息区块我们称之为『盒子』。建议横向排列的盒子数量最多四个，最少一个。『盒子』在整个屏幕上占比见上图。设计部分基于盒子的单位定制盒子内部的排版规则，以保证视觉层面的舒适感。


## 概述 

布局的栅格化系统，我们是基于行（row）和列（col）来定义信息区块的外部框架，以保证页面的每个区域能够稳健地排布起来。下面简单介绍一下它的工作原理：
- 通过 row 在水平方向建立一组 column（简写 col）
- 你的内容应当放置于 col 内，并且，只有 col 可以作为 row 的直接元素
- 栅格系统中的列是指 1 到 24 的值来表示其跨越的范围。例如，三个等宽的列可以使用 <Col span={8} /> 来创建
- 如果一个 row 中的 col 总和超过 24，那么多余的 col 会作为一个整体另起一行排列
我们的栅格化系统基于 Flex 布局，允许子元素在父节点内的水平对齐方式 - 居左、居中、居右、等宽排列、分散排列。子元素与子元素之间，支持顶部对齐、垂直居中对齐、底部对齐的方式。同时，支持使用 order 来定义元素的排列顺序。

布局是基于 24 栅格来定义每一个『盒子』的宽度，但不拘泥于栅格。

## API

GridRow

| 参数 | 说明 | 类型 | 默认值 | 版本 | 全局配置 |
| --- | --- | --- | --- | --- | --- |
| align | flex 布局下的垂直对齐方式：`top`、`middle`、`bottom`。支持单个值或断点字典，例如 `{ xs: RowAlign.Top, md: RowAlign.Middle }`。 | `RowAlign`、`Dictionary<string, RowAlign>` | `top` | - | - |
| gutter | 栅格间隔。支持数字、断点响应式字典、水平/垂直间隔元组或 CSS 长度字符串。 | `number`、`string`、`object`、`tuple` | `0` | - | - |
| justify | flex 布局下的水平排列方式：`start`、`end`、`center`、`space-around`、`space-between`、`space-evenly`。支持单个值或断点字典，例如 `{ xs: RowJustify.Start, md: RowJustify.Center }`。 | `RowJustify`、`Dictionary<string, RowJustify>` | `start` | - | - |
| wrap | 是否允许列换行。 | `bool` | `true` | - | - |

使用断点字典时，组件会按当前视口断点选择最接近且不高于当前断点的配置。`GridRow.Type` 为兼容旧代码而保留，不属于 React v6 API。

GridCol

| 参数 | 说明 | 类型 | 默认值 | 版本 | 全局配置 |
| --- | --- | --- | --- | --- | --- |
| flex | 列的 flex 布局值。 | `string`、`number` | - | - | - |
| offset | 栅格左侧的偏移格数。 | `int` | `0` | - | - |
| order | flex 布局下的列顺序。 | `int` | `0` | - | - |
| pull | 栅格向左移动的格数。 | `int` | `0` | - | - |
| push | 栅格向右移动的格数。 | `int` | `0` | - | - |
| span | 占据的栅格数；设为 `0` 时隐藏该列。 | `int` | - | - | - |
| xs | 小于 `576px` 时的响应式设置。 | `int`、`object` | - | - | - |
| sm | 大于等于 `576px` 时的响应式设置。 | `int`、`object` | - | - | - |
| md | 大于等于 `768px` 时的响应式设置。 | `int`、`object` | - | - | - |
| lg | 大于等于 `992px` 时的响应式设置。 | `int`、`object` | - | - | - |
| xl | 大于等于 `1200px` 时的响应式设置。 | `int`、`object` | - | - | - |
| xxl | 大于等于 `1600px` 时的响应式设置。 | `int`、`object` | - | - | - |
| xxxl | 大于等于 `1920px` 时的响应式设置。 | `int`、`object` | - | `6.3.0` | - |

响应式栅格的断点扩展自 Bootstrap 4 的媒体查询规则。


