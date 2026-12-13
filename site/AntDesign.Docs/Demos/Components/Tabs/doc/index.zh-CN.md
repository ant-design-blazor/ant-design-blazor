---
category: Components
subtitle: 标签页
type: 数据展示
title: Tabs
cols: 1
cover: https://gw.alipayobjects.com/zos/antfincdn/lkI2hNEDr2V/Tabs.svg
---

选项卡切换组件。

## 何时使用

提供平级的区域将大块内容进行收纳和展现，保持界面整洁。

Ant Design 依次提供了三级选项卡，分别用于不同的场景。

- 卡片式的页签，提供可关闭的样式，常用于容器顶部。
- 既可用于容器顶部，也可用于容器内部，是最通用的 Tabs。
- [RadioButton](/components/radio/#components-radio-demo-radiobutton) 可作为更次级的页签来使用。

## 支持键盘导航

当焦点在标签上时，可用键盘导航

- <kbd>左键</kbd>：导航到前一个选项卡
- <kbd>右键</kbd>：导航到后一个选项卡
- <kbd>上键</kbd>：导航到第一个选项卡
- <kbd>下键</kbd>：导航到最后一个选项卡
- <kbd>回车键</kbd>：导航到当前焦点选项卡

## API

### Tabs

| 参数 | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| ActiveKey | 当前激活 tab 面板的 key，可双向绑定 | string | 无 |
| Animated | 是否为页签内容切换添加动画，仅顶部或底部位置生效。React `animated.inkBar` 由独立的 `InkBarAnimated` 参数控制；React 的对象形式拆分为这两个参数。 | bool | false |
| DefaultActiveKey | 初始化选中的 TabPane key；未设置时默认激活第一个面板。 | string | 第一个面板 |
| HideAdd | 是否隐藏加号图标，在 `Type="TabType.EditableCard"` 时有效 | boolean | false |
| Centered | 是否居中显示标签。对应 React `centered`。 | bool | false |
| Size | 大小，提供 三种大小 | TabSize | `TabSize.Default` |
| TabBarExtraContent | tab bar 上的额外内容。React `{ left, right }` 对象可由此参数或专用的左右参数表示。 | RenderFragment | 无 |
| TabBarExtraContentLeft / TabBarExtraContentRight | tab bar 左侧或右侧的额外内容。 | RenderFragment | - |
| TabBarGutter | 页签之间的像素间距。 | int | 0 |
| TabBarStyle / TabBarClass | tab bar 的内联 CSS 字符串和 CSS class。React `tabBarStyle` 使用 CSSProperties 对象。 | string | - |
| TabPosition | 页签位置，可选值有 | TabPosition | `TabPosition.Top` |
| Type | 页签的基本样式，可选 类型 | TabType | `TabType.Line` |
| Indicator | 自定义 ink-bar 的尺寸和对齐方式。对应 React `indicator`。 | TabsIndicator | - |
| More | 配置溢出菜单的 `Icon`、`Trigger`、`Placement`、`Open`、`OnOpenChange` 和 `PopupRender`。 | TabsMore | - |
| AddIcon | 可编辑卡片的新增图标。 | RenderFragment | - |
| RemoveIcon | 可编辑卡片的默认关闭图标。 | RenderFragment | - |
| DestroyOnHidden | 销毁隐藏面板的内容，强制渲染时除外。 | bool | false |
| GetPopupContainer | 返回溢出菜单挂载容器。 | Func&lt;ElementReference, ElementReference&gt; | - |
| MorePopupRender | 自定义溢出页签弹出内容。 | RenderFragment&lt;TabsMoreContext&gt; | - |
| ClassNames / Styles | 自定义页签根节点、header、item、indicator、body、content、remove 按钮和溢出弹窗的 class 与内联样式。 | IReadOnlyDictionary&lt;string, string&gt; | - |
| OnChange / ActiveKeyChanged | 当前页签变化时触发；`ActiveKeyChanged` 可与 `@bind-ActiveKey` 绑定。对应 React `onChange(activeKey)`。 | EventCallback&lt;string&gt; | - |
| OnEdit | editable-card 模式下请求新增或删除页签；接收目标 key 和 `add` / `remove` 操作，返回 `false` 可取消。React `onEdit` 在删除时还会收到触发事件。 | Func&lt;string, string, Task&lt;bool&gt;&gt; | 允许 |
| OnClose | 页签删除后触发。Blazor 扩展；React 使用 `onEdit`。 | EventCallback&lt;string&gt; | - |
| OnAddClick | 点击 editable-card 加号按钮时触发。 | EventCallback | - |
| AfterTabCreated | 页签创建后触发。Blazor 扩展。 | EventCallback&lt;string&gt; | - |
| OnTabClick | 点击页签时接收 tab key。React 还会提供鼠标或键盘事件。 | EventCallback&lt;string&gt; | - |
| OnTabScroll | 页签导航滚动时触发。`TabsScrollInfo.Direction` 为 `left`、`right`、`top` 或 `bottom`，与 React `onTabScroll` 一致。 | EventCallback&lt;TabsScrollInfo&gt; | - |
| Draggable | 启用页签拖拽排序。Blazor 扩展。 | bool | false |
| EnableSwipe | 启用滑动手势切换页签。Blazor 扩展。 | bool | false |
| StandaloneInCard | 在父级 `Card` 外独立渲染 Tabs。Blazor 扩展。 | bool | false |

### Tabs.TabPane

| 参数        | 说明                      | 类型              | 默认值 |
| ----------- | ------------------------- | ----------------- | ------ |
| ForceRender | 被隐藏时是否渲染 DOM 结构 | boolean           | false  |
| Disabled | 禁用此页签。对应 React `disabled`。 | bool | false |
| Icon | 标题前的图标。 | RenderFragment | - |
| CloseIcon | 覆盖当前页签的关闭图标。 | RenderFragment | - |
| DestroyOnHidden | 覆盖当前面板的隐藏销毁策略。 | bool? | null |
| Closable | 在 `Tabs.Type` 为 `TabType.EditableCard` 时，页签是否可以关闭 | boolean | true |
| OnClosing | 页签关闭前触发的回调，可将 `CloseEventArgs.Cancel` 设置为 `true` 以阻止关闭 | `EventCallback<CloseEventArgs<MouseEventArgs>>` | 无 |
| Key         | 对应 ActiveKey            | string            | 无     |
| Tab         | 选项卡头显示文字          | string | 无     |
| TabTemplate | 页签标签模板；React `tab` 接收 React 节点。 | RenderFragment | 无 |
| ChildContent | 页签面板内容。对应 React `children`。 | RenderFragment | - |
| TabContextMenu | 自定义页签右键菜单模板。Blazor 扩展。 | RenderFragment&lt;TabPane&gt; | - |

React 的 `items` 使用 `Tabs` 和 `TabPane` 组合实现。使用 `Tab` 或 `TabTemplate` 设置标题，使用 `ClassNames["popup.root"]` 设置浮层类名。可通过 `TabBarExtraContent` 添加操作。目前不支持用 `renderTabBar` 替换整个标签栏。
