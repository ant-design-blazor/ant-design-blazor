---
category: Components
subtitle: 空状态
type: 数据展示
title: Empty
cols: 1
cover: https://gw.alipayobjects.com/zos/alicdn/MNbKfLBVb/Empty.svg
---

空状态时的展示占位图。

## 何时使用

- 当目前没有数据时，用于显式的用户提示。
- 初始化场景时的引导创建流程。

## API

### Empty

| 参数 | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| Image | 插图地址，优先于 Simple。 | `string` | - |
| ImageTemplate | 自定义插图，优先于 Image。 | `RenderFragment` | - |
| ImageStyle | 插图容器的内联样式。 | `string` | - |
| Simple | 使用简洁插图。 | `bool` | false |
| Small | 使用小尺寸布局。 | `bool` | false |
| Description | 默认使用本地化文案，设为 false 可隐藏描述。 | `string or bool?` | - |
| DescriptionTemplate | 自定义描述，优先于 Description。 | `RenderFragment` | - |
| ChildContent | 描述下方的操作区域。 | `RenderFragment` | - |
| ClassNames | 设置 root、image、description 和 footer 的类名。 | `IReadOnlyDictionary<string, string>` | - |
| Styles | 设置相同语义节点的内联样式。 | `IReadOnlyDictionary<string, string>` | - |
