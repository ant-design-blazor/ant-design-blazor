---
category: Components
type: 布局
subtitle: 间距
title: Space
cols: 1
cover: https://mdn.alipayobjects.com/huamei_7uahnr/afts/img/A*ZiJ3SbOH9SUAAAAAAAAAAAAADrJ8AQ/original
coverDark: https://mdn.alipayobjects.com/huamei_7uahnr/afts/img/A*37T2R6O9oi0AAAAAAAAAAAAADrJ8AQ/original
---

设置组件之间的间距。

## 何时使用

- 避免组件紧贴在一起，为相邻内容设置统一间距。
- 相邻表单控件需要共享边框时，使用 `SpaceCompact`。

### 与 Flex 的区别

- `Space` 会为每个子项添加包裹元素，适合行内内容的均匀排列。
- `Flex` 不会添加子项包裹元素，适合按行或列排列块级内容。

## API

### Space

| 参数 | 说明 | 类型 | 默认值 | 版本 |
| --- | --- | --- | --- | --- |
| Align | 子项对齐方式 | `SpaceAlign`（`Start` \| `End` \| `Center` \| `Baseline` \| `Stretch`） | 水平布局时为 `Center` | 4.2.0 |
| ClassNames | 自定义 `root`、`item`、`separator` 语义槽的类名 | `IReadOnlyDictionary<string, string>` | - | 5.6.0 |
| Direction | 旧版方向参数，建议使用 `Orientation` | `SpaceDirection` | `Horizontal` | 4.1.0 |
| Orientation | 首选的布局方向参数 | `SpaceDirection` | - | - |
| Vertical | 垂直布局别名；设置 `Orientation` 时以其为准 | `bool` | false | - |
| Size | 预设尺寸、CSS 间距值，或 `(水平, 垂直)` 间距值 | `SpaceSize` \| `string` \| `(string, string)` | `Small` | 4.1.0；数组形式：4.9.0 |
| Separator | 子项之间显示的内容，优先于 `Split` | `RenderFragment` | - | - |
| Split | 旧版分隔内容参数，建议使用 `Separator` | `RenderFragment` | - | 4.7.0 |
| Styles | 自定义 `root`、`item`、`separator` 语义槽的内联样式 | `IReadOnlyDictionary<string, string>` | - | 5.6.0 |
| Wrap | 允许水平子项换行 | `bool` | false | 4.9.0 |
| ChildContent | Space 子项；每个子项使用 `SpaceItem` 包裹 | `RenderFragment` | - | - |

`SpaceSize` 支持 `Small`、`Middle` 和 `Large`。统一自定义间距可传 CSS 尺寸字符串；需要分别设置水平和垂直间距时传入 `(水平, 垂直)` 元组。`Styles` 使用 CSS 字符串；React 版还支持 `CSSProperties` 对象及类名/样式解析函数。

### SpaceCompact

使用 `SpaceCompact` 紧凑排列支持的控件。每个子项需要用 `SpaceCompactItem` 包裹，并设置 `Position`，以便正确处理边缘圆角。Blazor 版需要显式提供位置包裹项，React 版会自动处理。

| 参数 | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| Block | 填满父容器宽度 | `bool` | false |
| Direction | 旧版方向参数 | `SpaceDirection?` | - |
| Orientation | 首选方向；优先于 `Vertical` 和 `Direction` | `SpaceDirection?` | - |
| Vertical | 使用垂直紧凑布局 | `bool` | false |
| Size | 传递给支持控件的尺寸 | `InputSize?` | 继承 |
| ChildContent | 紧凑控件，每项用 `SpaceCompactItem` 包裹 | `RenderFragment` | - |

### SpaceCompactItem

| 参数 | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| Position | 用于设置紧凑子项边角样式的位置 | `Only` \| `First` \| `Middle` \| `Last` | `Only` |
| ChildContent | 控件或 addon 内容 | `RenderFragment` | - |

### SpaceAddon

`SpaceAddon` 是 Blazor 版对应 React `Space.Addon` 的紧凑布局单元（React 从 5.29.0 开始提供）。支持 `ChildContent`、`Variant`、`Status`、`Size`、`Disabled`，并会透传未匹配的 HTML 属性。

## Semantic DOM

语义预览展示 `root`、`item` 和 `separator` 槽位；`ClassNames` 和 `Styles` 使用这些键。
