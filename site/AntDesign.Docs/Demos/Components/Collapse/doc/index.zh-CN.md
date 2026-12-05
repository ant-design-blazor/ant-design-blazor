---
category: Components
type: 数据展示
title: Collapse
subtitle: 折叠面板
cols: 1
cover: https://gw.alipayobjects.com/zos/alicdn/IxH16B9RD/Collapse.svg
---

可以折叠/展开的内容区域。

## 何时使用

- 对复杂区域进行分组和隐藏，保持页面的整洁。
- `手风琴` 是一种特殊的折叠面板，只允许单个内容区域展开。

## API

### Collapse

| 参数 | 说明 | 类型 | 默认值 | 版本 |
| --- | --- | --- | --- | --- |
| `Accordion` | 同一时间只允许展开一个面板。 | `bool` | `false` |  |
| `ActiveKeys` | 当前展开的面板 key。 | `string[]` | - |  |
| `ActiveKeysChanged` | `ActiveKeys` 双向绑定回调。 | `EventCallback<string[]>` | - |  |
| `Animation` | 是否启用展开/折叠动画。 | `bool` | `false` | Blazor 扩展 |
| `Bordered` | 是否显示外边框。 | `bool` | `true` |  |
| `ClassNames` | 自定义 `root`、`header`、`icon`、`title`、`body` 语义节点的 class，支持字典或回调。 | `OneOf<Dictionary<string,string>, Func<CollapseSemanticContext, Dictionary<string,string>>>` | - | 6.0.0 |
| `Collapsible` | 设置点击标题、图标或不触发折叠。 | `CollapseCollapsible`（`Header` \| `Icon` \| `Disabled`） | `Header` | 4.9.0 |
| `DefaultActiveKey` | 初始展开的面板 key。 | `string[]` | 空数组 |  |
| `DestroyOnHidden` | 面板关闭动画结束后卸载非活动面板内容。 | `bool` | `false` | 5.25.0 |
| `ExpandIcon` | 展开控件的图标类型。 | `string` | `Right` |  |
| `ExpandIconPlacement` | 将展开图标放在标题的起始侧或末尾侧。 | `CollapseExpandIconPlacement` (`Start` \| `End`) | `Start` | 6.0.0 |
| `ExpandIconPosition` | 兼容旧版的 left/right 位置参数，建议使用 `ExpandIconPlacement`。 | `CollapseExpandIconPosition` | `Left` | Blazor 兼容 |
| `ExpandIconTemplate` | 自定义展开图标模板，参数表示面板是否展开。 | `RenderFragment<bool>` | - | Blazor 扩展 |
| `Ghost` | 使用透明背景且不显示边框。 | `bool` | `false` | 4.4.0 |
| `Items` | 通过数据定义面板，而不是使用子 `Panel` 组件。 | `IReadOnlyList<CollapsePanelItem>` | - | 5.6.0 |
| `OnChange` | 展开面板变化时触发。 | `EventCallback<string[]>` | - |  |
| `Size` | 面板头部和主体的尺寸规格。 | `small \| medium \| large` | `medium` | 5.2.0 |
| `Styles` | 自定义语义节点的行内样式，支持字典或回调。 | `OneOf<Dictionary<string,Dictionary<string,string>>, Func<CollapseSemanticContext, Dictionary<string,Dictionary<string,string>>>>` | - | 6.0.0 |
| `ChildContent` | Collapse 中的 Panel 内容。 | `RenderFragment` | - | Blazor 扩展 |

### CollapsePanelItem

| 属性 | 说明 | 类型 | 默认值 | 版本 |
| --- | --- | --- | --- | --- |
| `Key` | 面板唯一标识，支持字符串或数字。 | `object` | - | 5.6.0 |
| `Label` | 面板标题内容。 | `RenderFragment` | - | 5.6.0 |
| `Children` | 面板内容。 | `RenderFragment` | - | 5.6.0 |
| `Extra` | 标题末尾显示的额外内容。 | `RenderFragment` | - | 5.6.0 |
| `ShowArrow` | 是否显示展开箭头。 | `bool` | `true` | 5.6.0 |
| `ForceRender` | 首次展开前也渲染面板内容。 | `bool` | `false` | 5.6.0 |
| `Collapsible` | 覆盖当前面板的触发方式。 | `CollapseCollapsible?` | 继承父级设置 | 5.6.0 |
| `ClassNames` | 自定义当前面板 `header` 和 `body` 的 class。 | `Dictionary<string,string>` | - | 5.21.0 |
| `Styles` | 自定义当前面板 `header` 和 `body` 的行内样式。 | `Dictionary<string,Dictionary<string,string>>` | - | 5.21.0 |

### Panel

| 参数 | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| `Active` | 面板是否展开。 | `bool` | `false` |
| `ChildContent` | 面板主体内容。 | `RenderFragment` | - |
| `Disabled` | 禁止用户改变面板状态。 | `bool` | `false` |
| `Collapsible` | 覆盖父级 Collapse 的触发方式。 | `CollapseCollapsible?` | 继承 |
| `Extra` | 面板头部额外区域的文本。 | `string` | - |
| `ExtraTemplate` | 面板头部额外区域模板。 | `RenderFragment` | - |
| `Header` | 面板标题文本。 | `string` | - |
| `HeaderTemplate` | 面板标题模板。 | `RenderFragment` | - |
| `ForceRender` | 首次展开前也渲染面板内容。 | `bool` | `false` |
| `Key` | 面板的唯一 key。 | `string` | - |
| `OnActiveChange` | 面板展开状态变化时触发。 | `EventCallback<bool>` | - |
| `ShowArrow` | 是否显示展开箭头。 | `bool` | `true` |

### 方法

| 名称 | 说明 |
| --- | --- |
| `Activate(params string[] activeKeys)` | 按 key 展开面板。 |
| `Deactivate(params string[] inactiveKeys)` | 按 key 关闭面板。 |

## 设计 Token

| Token | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| `borderlessContentBg` | 无边框模式内容区背景色。 | `string` | `transparent` |
| `borderlessContentPadding` | 无边框模式内容区内边距。 | `Padding<string \| number>` | `4px 16px 16px` |
| `contentBg` | 内容区背景色。 | `string` | `#ffffff` |
| `contentPadding` | 内容区内边距。 | `Padding<string \| number>` | `16px 16px` |
| `contentPaddingLG` | 大尺寸内容区内边距。 | `Padding<string \| number>` | `24` |
| `contentPaddingSM` | 小尺寸内容区内边距。 | `Padding<string \| number>` | `12` |
| `headerBg` | 头部背景色。 | `string` | `rgba(0,0,0,0.02)` |
| `headerPadding` | 头部内边距。 | `Padding<string \| number>` | `12px 16px` |
| `headerPaddingLG` | 大尺寸头部内边距。 | `Padding<string \| number>` | `16px 24px 16px 16px` |
| `headerPaddingSM` | 小尺寸头部内边距。 | `Padding<string \| number>` | `8px 12px 8px 8px` |
