---
category: Components
type: General
title: FloatButton
description: A button that floats at the top of the page.
cover: https://mdn.alipayobjects.com/huamei_7uahnr/afts/img/A*tXAoQqyr-ioAAAAAAAAAAAAADrJ8AQ/original
coverDark: https://mdn.alipayobjects.com/huamei_7uahnr/afts/img/A*hSAwR7cnabwAAAAAAAAAAAAADrJ8AQ/original
cols: 2
---

## When To Use

- For global functionality on the site.
- Buttons that can be seen wherever you browse.

## Examples

<!-- prettier-ignore -->
<code src="./demo/Basic.razor" iframe="360">Basic</code>
<code src="./demo/Type.razor" iframe="360">Type</code>
<code src="./demo/Shape.razor" iframe="360">Shape</code>
<code src="./demo/Content.razor" iframe="360">Content</code>
<code src="./demo/Tooltip.razor" iframe="360">FloatButton with tooltip</code>
<code src="./demo/Group.razor" iframe="360">FloatButton Group</code>
<code src="./demo/GroupMenu.razor" iframe="360">Menu mode</code>
<code src="./demo/Controlled.razor" iframe="360">Controlled mode</code>
<code src="./demo/Placement.razor" iframe="380" version="5.21.0">placement</code>
<code src="./demo/Draggable.razor" iframe="380">draggable</code>
<code src="./demo/BackTop.razor" iframe="360">BackTop</code>
<code src="./demo/ProgressRing.razor" iframe="360" version="6.6.0">Progress ring</code>
<code src="./demo/Badge.razor" iframe="360">badge</code>
<code src="./demo/BadgeDebug.razor" iframe="360" debug>debug dot</code>
<code src="./demo/StyleClass.razor" iframe="360" version="6.0.0">Custom semantic dom styling</code>
<code src="./demo/RenderPanel.razor" debug>\_InternalPanelDoNotUseOrYouWillBeFired</code>

## API

### FloatButton

| Property | Description | Type | Default |
| --- | --- | --- | --- |
| Icon | Icon name. An empty button defaults to the file icon. | `string` | - |
| IconTemplate | Custom icon that takes precedence over Icon. | `RenderFragment` | - |
| Content | Short text, best used with a square button. | `string` | - |
| ChildContent | Custom content that takes precedence over Content. | `RenderFragment` | - |
| ~~Description~~ | Deprecated. Use Content. | `string` | - |
| Tooltip | Tooltip text. | `string` | - |
| TooltipPlacement | Tooltip position. | `Placement` | Top |
| Type | Button type. | `FloatButtonType` | Default |
| Shape | Button shape. | `FloatButtonShape` | Circle |
| RootClassName | Additional class on the root element. | `string` | - |
| ClassNames | Classes for root, icon and content. | `IDictionary<string, string>` | - |
| Styles | Inline styles for the same slots. | `IDictionary<string, string>` | - |
| OnClick | Called when the button is clicked. | `EventCallback<MouseEventArgs>` | - |
| Href | Render as a link to this URL. | `string` | - |
| Target | Link target. | `string` | - |
| HtmlType | Native button type. | `string` | button |
| Badge | Badge options include Count, Dot, Color and OverflowCount. | `FloatButtonBadge` | - |
| Disabled | Disable clicks and link navigation. | `bool` | false |
| AriaLabel | Accessible name for the button. | `string` | - |

### FloatButtonGroup

Omit `Open` to let the group manage visibility. In click mode, clicking outside closes the menu. Selecting an item keeps it open.

| Property | Description | Type | Default |
| --- | --- | --- | --- |
| ChildContent | Buttons in the group. | `RenderFragment` | - |
| Trigger | Click or Hover opens a menu. None keeps the list visible. | `FloatButtonGroupTrigger` | None |
| Open | Controlled visibility. Supports `@bind-Open`. | `bool` | false |
| OpenChanged | Visibility request for two-way binding. | `EventCallback<bool>` | - |
| OnOpenChange | Called when opening or closing is requested. | `EventCallback<bool>` | - |
| Placement | Menu position relative to the trigger. | `FloatButtonGroupPlacement` | Top |
| Type | Trigger button type. | `FloatButtonType` | Default |
| Shape | Circle separates buttons. Square joins them into a compact group. | `FloatButtonShape` | Circle |
| Icon | Icon when collapsed. | `string` | file-text |
| CloseIcon | Icon when expanded. | `string` | close |
| TriggerContent | Content of the trigger button. | `RenderFragment` | - |
| Disabled | Disable the trigger and hover toggling. | `bool` | false |
| OnClick | Called on a trigger click. | `EventCallback<MouseEventArgs>` | - |
| AriaLabel | Accessible name for the button. | `string` | - |
| RootClassName | Additional class on the root element. | `string` | - |
| ClassNames | Classes for group slots. | `IDictionary<string, string>` | - |
| Styles | Group styles apply before the individual button styles. | `IDictionary<string, string>` | - |

### FloatButtonBackTop

Use `<FloatButtonBackTop />` for the BackTop behavior exposed as `FloatButton.BackTop` in React v6. The standalone `<BackTop>` component is deprecated.

| Property | Description | Type | Default | Version |
| --- | --- | --- | --- | --- |
| Duration | Time to return to top (ms); ignored when reduced motion is enabled | int | 450 |  |
| ShowProgress | Show the current scroll progress ring around the button edge | bool | false | 6.6.0 |
| TargetSelector | CSS selector for the scrollable area | string | `window` |  |
| VisibilityHeight | Show the button after scroll reaches this value | double | 400 |  |
| OnClick | Callback invoked when the button is clicked | EventCallback&lt;MouseEventArgs&gt; | - |  |
| Icon | Icon type name | string | `vertical-align-top` |  |
| Tooltip | Tooltip text | string | - |  |
| Type | Button type. | `FloatButtonType` | Default |  |
| Shape | Button shape. | `FloatButtonShape` | Circle |  |
| Disabled | Disable the back-to-top button. | `bool` | false |  |

### Semantic styling

### FloatButton

<code src="./demo/_semantic.razor" simplify="true"></code>

### FloatButton.Group

<code src="./demo/_semantic_group.razor" simplify="true"></code>

## Design Token

<ComponentTokenTable component="FloatButton"></ComponentTokenTable>
