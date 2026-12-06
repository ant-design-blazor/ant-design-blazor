---
category: Components
subtitle: 弹性布局
type: 布局
title: Flex
cols: 1
cover: https://mdn.alipayobjects.com/huamei_7uahnr/afts/img/A*SMzgSJZE_AwAAAAAAAAAAAAADrJ8AQ/original
coverDark: https://mdn.alipayobjects.com/huamei_7uahnr/afts/img/A*8yArQ43EGccAAAAAAAAAAAAADrJ8AQ/original
tag: New
---

弹性布局。自 `0.17.0` 版本开始提供该组件。

## 何时使用

- 适合设置元素之间的间距。
- 适合设置各种水平、垂直对齐方式。

### 与 Space 组件的区别

- Space 为内联元素提供间距，其本身会为每一个子元素添加包裹元素用于内联对齐。适用于行、列中多个子元素的等距排列。
- Flex 为块级元素提供间距，其本身不会添加包裹元素。适用于垂直或水平方向上的子元素布局，并提供了更多的灵活性和控制能力。

## 代码演示


## API

> 自 `0.17.0` 版本开始提供该组件。Flex 组件默认行为在水平模式下，为向上对齐，在垂直模式下，为拉伸对齐，你可以通过属性进行调整。

| 属性 | 说明 | 类型 | 默认值 | 版本 | 全局配置 |
| --- | --- | --- | --- | --- | --- |
| Vertical | flex 主轴方向是否垂直（flex-direction: column）。 | boolean | false | 5.10.0 | × |
| Wrap | 设置元素单行显示还是多行显示。 | nowrap \| wrap \| wrap-reverse \| boolean | nowrap | boolean：5.17.0 | × |
| Justify | 设置元素在主轴方向上的对齐方式（justify-content）。 | normal \| string | normal | - | × |
| Align | 设置元素在交叉轴方向上的对齐方式（align-items）。 | normal \| string | normal | - | × |
| FlexValue（React `flex`） | CSS flex 简写属性，与 React 一样支持字符串和数字。 | string \| number | normal | 6.0.0 | × |
| Gap | 设置子项之间的间距。 | small \| medium \| large \| string \| number | - | - | × |
| Component | 自定义根元素类型。 | string | div | - | × |
| Orientation | Flex 布局方向。 | horizontal \| vertical | horizontal | - | × |
| RootClassName | 为根元素添加类名。 | string | - | 6.0.0 | × |

### Blazor 兼容参数

| 属性 | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| Direction | 兼容旧版的方向参数；设置 Orientation 后以 Orientation 为准。 | FlexDirection | Horizontal |
| FlexCss | `FlexValue` 的旧版别名；两者同时设置时以 `FlexValue` 为准。 | string | normal |
