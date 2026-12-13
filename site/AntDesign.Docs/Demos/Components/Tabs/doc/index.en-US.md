---
category: Components
type: Data Display
title: Tabs
cols: 1
cover: https://gw.alipayobjects.com/zos/antfincdn/lkI2hNEDr2V/Tabs.svg
---

Tabs make it easy to switch between different views.

### When To Use

Ant Design has 3 types of Tabs for different situations.

- Card Tabs: for managing too many closeable views.
- Normal Tabs: for functional aspects of a page.
- [RadioButton](/components/radio/#components-radio-demo-radiobutton): for secondary tabs.


## Supports keyboard navigation

Keyboard navigation is available when the focus is on the tab.

- <kbd>ArrowLeft</kbd>: navigate to previous tab
- <kbd>ArrowRight</kbd>: navigate to next tab
- <kbd>ArrowUp</kbd>: navigate to first tab
- <kbd>ArrowDown</kbd>: navigate to last tab
- <kbd>Enter</kbd>: navigate to currently focused tab

## API

### Tabs

| Property | Description | Type | Default |
| --- | --- | --- | --- |
| ActiveKey | Current TabPane's key, supports two-way binding. | string | - |
| Animated | Whether to change tabs with animation. Only works while `TabPosition="TabPosition.Top"\|"TabPosition.Bottom"` | bool | false |
| DefaultActiveKey | Initial active TabPane's key, if `ActiveKey` is not set. | string | - |
| HideAdd | Hide plus icon or not. Only works while `Type="TabType.EditableCard"` | boolean | `false` |
| Centered | Center the tab labels. React equivalent: `centered`. | bool | false |
| Size | Preset tab bar size | TabSize | `TabSize.Default` |
| TabBarExtraContent | Extra content in the tab bar. React's `{ left, right }` shape is represented by this parameter or the dedicated left/right parameters. | RenderFragment | - |
| TabBarExtraContentLeft / TabBarExtraContentRight | Extra content on the left or right side of the tab bar. | RenderFragment | - |
| TabBarGutter | Gap between tabs in pixels. | int | 0 |
| TabBarStyle / TabBarClass | Inline CSS style string and CSS class for the tab bar. React `tabBarStyle` accepts a CSSProperties object. | string | - |
| TabPosition | Position of tabs | TabPosition | `TabPosition.Top` |
| Type | Basic style of tabs | TabType | `TabType.Line` |
| Indicator | Customize ink-bar size and alignment. React equivalent: `indicator`. | TabsIndicator | - |
| More | Configure overflow using `Icon`, `Trigger`, `Placement`, `Open`, `OnOpenChange` and `PopupRender`. | TabsMore | - |
| AddIcon | Add button icon for editable cards. | RenderFragment | - |
| RemoveIcon | Default close icon for editable cards. | RenderFragment | - |
| DestroyOnHidden | Dispose inactive content unless force rendered. | bool | false |
| GetPopupContainer | Return a container for the overflow popup. | Func&lt;ElementReference, ElementReference&gt; | - |
| MorePopupRender | Customize the overflow-tabs popup content. | RenderFragment&lt;TabsMoreContext&gt; | - |
| ClassNames / Styles | Customize semantic classes and inline styles for tab root, header, item, indicator, body, content, remove button, and overflow popup. | IReadOnlyDictionary&lt;string, string&gt; | - |
| OnChange / ActiveKeyChanged | Called when the active tab changes; `ActiveKeyChanged` supports `@bind-ActiveKey`. React equivalent: `onChange(activeKey)`. | EventCallback&lt;string&gt; | - |
| OnEdit | Request adding or removing a tab in editable-card mode. Receives the target key and action (`add` or `remove`); return `false` to cancel. React `onEdit` also receives the triggering event for remove actions. | Func&lt;string, string, Task&lt;bool&gt;&gt; | allow |
| OnClose | Called after a tab is removed. Blazor-specific extension; React uses `onEdit`. | EventCallback&lt;string&gt; | - |
| OnAddClick | Called when the editable-card add button is clicked. | EventCallback | - |
| AfterTabCreated | Called after a tab is created. Blazor-specific extension. | EventCallback&lt;string&gt; | - |
| OnTabClick | Called with the clicked tab key. React also provides the mouse/keyboard event. | EventCallback&lt;string&gt; | - |
| OnTabScroll | Called when the tab navigation scrolls. `TabsScrollInfo.Direction` is `left`, `right`, `top`, or `bottom`, matching React `onTabScroll`. | EventCallback&lt;TabsScrollInfo&gt; | - |
| Draggable | Enable drag sorting of tabs. Blazor-specific extension. | bool | false |
| EnableSwipe | Enable swipe gestures to change tabs. Blazor-specific extension. | bool | false |
| StandaloneInCard | Render Tabs standalone instead of integrating it with a parent `Card`. Blazor-specific extension. | bool | false |

### Tabs.TabPane

| Property | Description | Type | Default |
| --- | --- | --- | --- |
| ForceRender | Forced render of content in tabs, not lazy render after clicking on tabs | boolean | false |
| Disabled | Disable selection of this tab. React equivalent: `disabled`. | bool | false |
| Icon | Icon before the label. | RenderFragment | - |
| CloseIcon | Overrides the close icon for this tab. | RenderFragment | - |
| DestroyOnHidden | Override the parent setting for this pane. | bool? | null |
| Closable | Whether the tab can be closed when `Tabs.Type` is `TabType.EditableCard` | boolean | true |
| OnClosing | Callback executed before the tab is closed. Set `CloseEventArgs.Cancel` to `true` to prevent closing | `EventCallback<CloseEventArgs<MouseEventArgs>>` | - |
| Key | TabPane's key | string | - |
| Tab | Show text in TabPane's head | string | - |
| TabTemplate | Template for the tab label; React `tab` accepts a React node. | RenderFragment | - |
| ChildContent | Content rendered in the tab pane. React equivalent: `children`. | RenderFragment | - |
| TabContextMenu | Custom context-menu template for a tab. Blazor-specific extension. | RenderFragment&lt;TabPane&gt; | - |

Compose `Tabs` and `TabPane` for React’s `items`. Set the label with `Tab` or `TabTemplate` and the dropdown class with `ClassNames["popup.root"]`. Use `TabBarExtraContent` for additional actions. Replacing the entire bar with `renderTabBar` is unsupported.
