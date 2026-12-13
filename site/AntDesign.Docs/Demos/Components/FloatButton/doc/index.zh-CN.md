---
category: Components
type: 通用
title: FloatButton
subtitle: 悬浮按钮
description: 悬浮于页面上方的按钮。
cover: https://mdn.alipayobjects.com/huamei_7uahnr/afts/img/A*tXAoQqyr-ioAAAAAAAAAAAAADrJ8AQ/original
coverDark: https://mdn.alipayobjects.com/huamei_7uahnr/afts/img/A*hSAwR7cnabwAAAAAAAAAAAAADrJ8AQ/original
cols: 2
---

## 何时使用 {#when-to-use}

- 用于网站上的全局功能；
- 无论浏览到何处都可以看见的按钮。

## 代码演示 {#examples}

<!-- prettier-ignore -->
<code src="./demo/Basic.razor" iframe="360">基本</code>
<code src="./demo/Type.razor" iframe="360">类型</code>
<code src="./demo/Shape.razor" iframe="360">形状</code>
<code src="./demo/Content.razor" iframe="360">描述</code>
<code src="./demo/Tooltip.razor" iframe="360">含有气泡卡片的悬浮按钮</code>
<code src="./demo/Group.razor" iframe="360">浮动按钮组</code>
<code src="./demo/GroupMenu.razor" iframe="360">菜单模式</code>
<code src="./demo/Controlled.razor" iframe="360">受控模式</code>
<code src="./demo/Placement.razor" iframe="380" version="5.21.0">弹出方向</code>
<code src="./demo/Draggable.razor" iframe="380">可拖拽</code>
<code src="./demo/BackTop.razor" iframe="360">回到顶部</code>
<code src="./demo/ProgressRing.razor" iframe="360" version="6.6.0">滚动进度</code>
<code src="./demo/Badge.razor" iframe="360">徽标数</code>
<code src="./demo/BadgeDebug.razor" iframe="360" debug>调试小圆点使用</code>
<code src="./demo/StyleClass.razor" iframe="360" version="6.0.0">自定义语义结构的样式和类</code>
<code src="./demo/RenderPanel.razor" debug>\_InternalPanelDoNotUseOrYouWillBeFired</code>

## API

### FloatButton

| 参数 | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| Icon | 图标名。未指定内容和图标时显示文档图标。 | `string` | - |
| IconTemplate | 自定义图标，优先于 Icon。 | `RenderFragment` | - |
| Content | 按钮文字，建议配合方形使用。 | `string` | - |
| ChildContent | 自定义内容，优先于 Content。 | `RenderFragment` | - |
| ~~Description~~ | 已弃用，请使用 Content。 | `string` | - |
| Tooltip | 提示文字。 | `string` | - |
| TooltipPlacement | 提示位置。 | `Placement` | Top |
| Type | 按钮类型。 | `FloatButtonType` | Default |
| Shape | 按钮形状。 | `FloatButtonShape` | Circle |
| RootClassName | 根节点附加类名。 | `string` | - |
| ClassNames | 为 root、icon、content 设置类名。 | `IDictionary<string, string>` | - |
| Styles | 为相同节点设置内联样式。 | `IDictionary<string, string>` | - |
| OnClick | 点击回调。 | `EventCallback<MouseEventArgs>` | - |
| Href | 设置后渲染为链接。 | `string` | - |
| Target | 链接打开位置。 | `string` | - |
| HtmlType | 原生 button 的 type 属性。 | `string` | button |
| Badge | 徽标配置，可设置 Count、Dot、Color 和 OverflowCount。 | `FloatButtonBadge` | - |
| Disabled | 禁用按钮及链接跳转。 | `bool` | false |
| AriaLabel | 图标按钮的无障碍名称。 | `string` | - |

### FloatButtonGroup

省略 `Open` 时由组件管理状态。点击模式下，点击组外会收起菜单，点击组内选项会保持展开。

| 参数 | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| ChildContent | 组内的悬浮按钮。 | `RenderFragment` | - |
| Trigger | 点击或悬停展开。None 表示始终显示列表。 | `FloatButtonGroupTrigger` | None |
| Open | 受控展开状态。可使用 `@bind-Open`。 | `bool` | false |
| OpenChanged | 双向绑定的状态变更回调。 | `EventCallback<bool>` | - |
| OnOpenChange | 请求展开或收起时触发。 | `EventCallback<bool>` | - |
| Placement | 列表相对触发按钮的位置。 | `FloatButtonGroupPlacement` | Top |
| Type | 触发按钮类型。 | `FloatButtonType` | Default |
| Shape | 圆形按钮分离显示，方形按钮紧凑排列。 | `FloatButtonShape` | Circle |
| Icon | 收起时的触发图标。 | `string` | file-text |
| CloseIcon | 展开时的触发图标。 | `string` | close |
| TriggerContent | 触发按钮的内容。 | `RenderFragment` | - |
| Disabled | 禁用触发按钮及悬停切换。 | `bool` | false |
| OnClick | 点击触发按钮时调用。 | `EventCallback<MouseEventArgs>` | - |
| AriaLabel | 图标按钮的无障碍名称。 | `string` | - |
| RootClassName | 根节点附加类名。 | `string` | - |
| ClassNames | 自定义组内语义节点的类名。 | `IDictionary<string, string>` | - |
| Styles | 组内节点样式。子按钮的同名样式优先。 | `IDictionary<string, string>` | - |

### FloatButtonBackTop

使用 `<FloatButtonBackTop />` 实现 React v6 `FloatButton.BackTop` 的行为。独立的 `<BackTop>` 已弃用，其文档和示例统一收录在 FloatButton 页面。

| 参数 | 说明 | 类型 | 默认值 | 版本 |
| --- | --- | --- | --- | --- |
| Duration | 回到顶部所需时间（ms）；开启减弱动态效果时不生效 | int | 450 |  |
| ShowProgress | 在按钮边缘展示当前滚动进度环 | bool | false | 6.6.0 |
| TargetSelector | 可滚动区域的 CSS 选择器 | string | `window` |  |
| VisibilityHeight | 滚动高度达到此值后显示按钮 | double | 400 |  |
| OnClick | 点击按钮时调用的回调 | EventCallback&lt;MouseEventArgs&gt; | - |  |
| Icon | 图标类型名称 | string | `vertical-align-top` |  |
| Tooltip | 提示文本 | string | - |  |
| Type | 按钮类型。 | `FloatButtonType` | Default |  |
| Shape | 按钮形状。 | `FloatButtonShape` | Circle |  |
| Disabled | 禁用回到顶部按钮。 | `bool` | false |  |

### 语义节点样式

### FloatButton

<code src="./demo/_semantic.razor" simplify="true"></code>

### FloatButton.Group

<code src="./demo/_semantic_group.razor" simplify="true"></code>

## 主题变量（Design Token）{#design-token}

<ComponentTokenTable component="FloatButton"></ComponentTokenTable>
