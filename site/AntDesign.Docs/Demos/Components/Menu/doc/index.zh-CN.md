---
category: Components
cols: 1
type: 导航
title: Menu
subtitle: 导航菜单
cover: https://gw.alipayobjects.com/zos/alicdn/3XZcjGpvK/Menu.svg
---

为页面和功能提供导航的菜单列表。

## 何时使用

导航菜单是一个网站的灵魂，用户依赖导航在各个页面中进行跳转。一般分为顶部导航和侧边导航，顶部导航提供全局性的类目和功能，侧边导航提供多级结构来收纳和排列网站架构。

更多布局和导航的使用可以参考：[通用布局](/components/layout)。

## API

```html
<Menu>
  <Menu.Item>菜单项</Menu.Item>
  <SubMenu Title="子菜单">
    <Menu.Item>子菜单项</Menu.Item>
  </SubMenu>
</Menu>
```

### Menu

| 参数 | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| ShowCollapsedTooltip | 是否显示折叠根菜单项的提示 | bool | true |
| CollapsedTooltipPlacement | 折叠菜单项提示的位置 | Placement | Right |
| PopupRender | 自定义子菜单弹层，上下文包含 Item、Keys 和 Content | RenderFragment&lt;MenuPopupContext&gt; | - |

| 参数 | 说明 | 类型 | 默认值 | 版本 |
| --- | --- | --- | --- | --- |
| Animation | 内联子菜单展开和收起时播放动画 | boolean | true |  |
| Accordion | SubMenu 手风琴模式 | boolean | false |
| ClassNames | 按 Semantic DOM 路径自定义菜单节点 class，例如 `root`、`item`、`popup.root` 和 `subMenu.item` | `IReadOnlyDictionary<string, string>` | - | 6.0.0 |
| DefaultOpenKeys | 初始展开的 SubMenu 菜单项 key 数组 | string\[] |  |  |
| DefaultSelectedKeys | 初始选中的菜单项 key 数组 | string\[] |  |  |
| ForceSubMenuRender | 在子菜单展示之前就渲染进 DOM | boolean | false |  |
| InlineCollapsed | inline 时菜单是否收起状态 | boolean | - |  |
| InlineIndent | inline 模式的菜单缩进宽度 | number | 24 |  |
| ExpandIcon | 自定义内嵌和垂直子菜单的展开图标。 | RenderFragment&lt;SubMenu&gt; | - |  |
| GetPopupContainer | 根据触发元素返回弹层挂载容器。 | Func&lt;ElementReference, ElementReference&gt; | - |  |
| Mode | 菜单类型，现在支持垂直、水平、和内嵌模式三种 | `vertical` \| `horizontal` \| `inline` | `vertical` |  |
| Multiple | 是否允许多选 | boolean | false |  |
| OpenKeys | 当前展开的 SubMenu 菜单项 key 数组 | string\[] |  |  |
| Selectable | 是否允许选中,当等于 `false` 时，会在触发 `OnClick` 之后不被选中 | boolean | true |  |
| SelectedKeys | 当前选中的菜单项 key 数组 | string\[] |  |  |
| Style | 根节点样式 | object |  |  |
| SubMenuCloseDelay | 用户鼠标离开子菜单后关闭延时，单位：秒 | number | 0.1 |  |
| SubMenuOpenDelay | 用户鼠标进入子菜单后开启延时，单位：秒 | number | 0 |  |
| Theme | 主题颜色 | `light` \| `dark` | `light` |  |
| TriggerSubMenuAction | SubMenu 展开/关闭的触发行为 | `hover` \| `click` | `hover` |  |
| Styles | 按 Semantic DOM 路径自定义菜单节点内联样式 | `IReadOnlyDictionary<string, string>` | - | 6.0.0 |
| OnClick | 点击可用菜单项时触发。 | EventCallback&lt;MenuSelectionEventArgs&gt; | - |  |
| OnDeselect | 多选时取消选中。 | EventCallback&lt;MenuSelectionEventArgs&gt; | - |  |
| OnOpenChange | 展开的子菜单键变化时触发，支持 @bind-OpenKeys。 | EventCallback&lt;string[]&gt; | - |  |
| OnSelect | 选中新的菜单项。 | EventCallback&lt;MenuSelectionEventArgs&gt; | - |  |
| DisabledOverflow | 禁用横向菜单按可用宽度自动收纳 | boolean | false | 6.0.0 |
| OverflowedIndicator | 自定义横向菜单收纳入口内容 | RenderFragment | 省略号图标 | 6.0.0 |
| OverflowedIndicatorPopupClassName | 收纳子菜单弹层的 CSS 类名 | string | - | 6.0.0 |

> More options in [rc-menu](https://github.com/react-component/menu#api)

`MenuSelectionEventArgs` 提供 `Item`、`Key`、`DomEvent`、从当前项向上排列的 `KeyPath` 和操作后的 `SelectedKeys`。使用 `@bind-SelectedKeys` 接收完整的选中项键数组。

### MenuItem

| 参数          | 说明                                                       | 类型                              | 默认值   | 版本 |
|--------------|----------------------------------------------------------|---------------------------------|-------|----|
| Disabled     | 是否禁用                                                     | boolean                         | false |    |
| Key          | item 的唯一标志                                               | string                          |       |    |
| OnClick      | 当鼠标点击菜单项时触发                                              | EventCallback&lt;MouseEventArgs> | -     |    |
| RouterLink   | 路由链接，当需要让菜单自动匹配路由进行高亮时使用                                 | string                          | -     |    |
| RouterMatch  | 修改自 `NavLink`,用于选择匹配模式                                   | NavLinkMatch                    | -     |    |
| Style        | 额外的 CSS 样式                                               | string                          | -     |    |
| Target       |                                                          | MenuTarget?                     | -     |    |
| Title        | 设置收缩时展示的悬浮标题                                             | string                          |       |    |
| Icon         | 图标的类型                                                    | string                          | -     |    |
| IconTemplate | 自定义Icon模板，当`Icon`和`IconTemplate`同时设置时，优先使用`IconTemplate` | RenderFragment                  | -     |    |

### SubMenu

| 参数 | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| Theme | 子菜单独立主题，未设置时继承父级 | MenuTheme? | - |
| PopupRender | 自定义当前弹层，优先于 Menu.PopupRender | RenderFragment&lt;MenuPopupContext&gt; | - |

| 参数           | 说明           | 类型                        | 默认值 | 版本 |
| -------------- | -------------- | --------------------------- | ------ | ---- |
| ChildContent   | 放置子菜单的菜单项列表 | RenderFragment |        |      |
| Icon           | 显示在子菜单标题前的图标 | string | - |      |
| IconTemplate   | 显示在子菜单标题前的自定义图标内容 | RenderFragment | - |      |
| Disabled       | 是否禁用       | boolean                     | false  |      |
| IsOpen         | 表示展开状态 | bool | false |  |
| Key            | 唯一标志       | string                      |        |      |
| OnTitleClick | 当标题被点击时触发的回调 | EventCallback&lt;MouseEventArgs> |  |  |
| PopupClassName | 子菜单样式     | string                      |        |      |
| PopupOffset | 弹出层水平和垂直偏移，单位为像素。内嵌模式下无效。 | (int X, int Y) | (0, 0) |  |
| Title          | 子菜单标题     | string          |        |      |
| TitleTemplate  | 子菜单标题模板  | RenderFragment          |        |      |

### MenuItemGroup

| 参数     | 说明         | 类型              | 默认值 | 版本 |
| -------- | ------------ | ----------------- | ------ | ---- |
| ChildContent | 分组的菜单项 | MenuItem\[]       |        |      |
| Style    | 额外的 CSS 样式  | string |     -          |         |
| Title    | 分组标题     | string\|ReactNode |        |      |
| TitleTemplate  | 分组标题模板  | RenderFragment          |        |      |

### Menu.Divider

菜单项分割线，只用在弹出菜单内。

### 语义节点样式

可通过 `ClassNames` 和 `Styles` 自定义以下路径：

| Semantic DOM | 说明 |
| --- | --- |
| `root` | 菜单列表根节点 |
| `item` | 菜单项 |
| `itemContent` | 菜单项内容 |
| `itemIcon` | 菜单项图标 |
| `itemTitle` | 菜单分组标题 |
| `list` | 菜单分组列表 |
| `popup.root` | 弹出菜单根节点 |
| `subMenu.item` | 子菜单项 |
| `subMenu.itemTitle` | 子菜单标题 |
| `subMenu.list` | 子菜单列表 |
| `subMenu.itemContent` | 子菜单项内容 |
| `subMenu.itemIcon` | 子菜单项图标 |

参见[自定义 Semantic DOM 样式](#components-menu-demo-semantic-style)交互示例。
