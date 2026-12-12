---
category: Components
type: 数据展示
title: Descriptions
subtitle: 描述列表
cols: 1
cover: https://gw.alipayobjects.com/zos/alicdn/MjtG9_FOI/Descriptions.svg
---

成组显示多个只读字段。

## 何时使用

常见于详情页的信息展示。

## API

### Descriptions

| 参数 | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| Title | 标题文本。 | `string` | - |
| TitleTemplate | 自定义标题，优先于 Title。 | `RenderFragment` | - |
| Extra | 标题栏末尾的操作区域。 | `RenderFragment` | - |
| Bordered | 是否显示单元格边框。 | `bool` | false |
| Column | 每行列数，可传入断点与列数的映射以适应不同宽度。 | `int or Dictionary<string, int>` | 3 |
| Layout | 设置标签在内容旁边或上方。 | `DescriptionsLayout` | Horizontal |
| Size | 描述项尺寸。 | `DescriptionsSize` | Default |
| Colon | 在无边框标签后显示冒号。 | `bool` | false |
| ClassNames | 设置 root、header、title、extra、label 和 content 的类名。 | `IReadOnlyDictionary<string, string>` | - |
| Styles | 设置相同节点的内联样式。单项样式优先。 | `IReadOnlyDictionary<string, string>` | - |
| ChildContent | 按展示顺序排列的 DescriptionsItem 子项。 | `RenderFragment` | - |

### DescriptionsItem

| 参数 | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| Title | 标签文字。 | `string` | - |
| TitleTemplate | 自定义标签内容。 | `RenderFragment` | - |
| Span | 该项占用的列数。 | `int` | 1 |
| LabelStyle | 当前标签的内联样式。 | `string` | - |
| ContentStyle | 当前内容的内联样式。 | `string` | - |
| ChildContent | 标签对应的内容。 | `RenderFragment` | - |
