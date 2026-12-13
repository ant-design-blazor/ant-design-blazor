---
category: Components
type: General
title: Typography
cols: 1
cover: https://gw.alipayobjects.com/zos/alicdn/GOM1KQ24O/Typography.svg
---

Basic text writing, including headings, body text, lists, and more.

## When To Use

- When you need to display titles, paragraphs, or lists in articles, blogs, or notes.
- When text needs copy, edit, or ellipsis actions.

## API

The tables below document the Blazor component parameters. React v6-only parameters that are not currently available in Blazor are tracked separately in the parity audit.

Text, Title and Paragraph accept ClassNames and Styles dictionaries. Use root for the container, actions for the group, action for each button and textarea for the input during editing. OnClick receives clicks on the text.

### Typography.Text

| Property | Description | Type | Default | Version | Global Config |
| --- | --- | --- | --- | --- | --- |
| Actions | Configure the placement of the copy/edit actions. | TypographyActionsConfig | End | 6.4.0 | × |
| Code | Apply code styling. | bool | false |  | × |
| Copyable | Show a copy action. | bool | false |  | × |
| CopyConfig | Configure copied text, icons, tooltips, and callback. | TypographyCopyableConfig | - |  | × |
| Delete | Apply deleted-line styling. | bool | false |  | × |
| Disabled | Apply disabled styling. | bool | false |  | × |
| Editable | Show an edit action. | bool | false |  | × |
| EditConfig | Configure edit text, edit state, size, length, and callbacks. | TypographyEditableConfig | - |  | × |
| Ellipsis | Truncate overflowing content. | bool | false |  | × |
| EllipsisConfig | Configure rows, suffix, expansion, and callbacks. | TypographyEllipsisConfig | - |  | × |
| Italic | Apply italic styling. | bool | false | 4.16.0 | × |
| Keyboard | Render content with keyboard styling. | bool | false | 4.3.0 | × |
| Mark | Highlight the content. | bool | false |  | × |
| OnChange | Called when edited text is submitted. | EventCallback&lt;string&gt; | - |  | × |
| Shimmer | Show a shimmer effect while text is being generated. | bool | false | 6.7.0 | × |
| ShimmerConfig | Customize shimmer animation timing. Setting a config also enables the effect. | TypographyShimmerConfig | - | 6.7.0 | × |
| Strong | Apply bold styling. | bool | false |  | × |
| Title | Set the native title attribute. | string | - |  | × |
| Type | Set the text type: secondary, success, warning, or danger. | TextElementType? | - | success: 4.6.0 | × |
| Underline | Apply underline styling. | bool | false |  | × |

### Typography.Title

Typography.Title supports the common text parameters above except `Keyboard`, and adds `Level`.

| Property | Description | Type | Default | Version | Global Config |
| --- | --- | --- | --- | --- | --- |
| Level | Select heading level `h1` through `h5`. | int | 1 | 5: 4.6.0 | × |

### Typography.Paragraph

Typography.Paragraph supports the common text parameters above except `Keyboard`.

### Typography.Link

Typography.Link supports the common text parameters above, plus:

| Property | Description | Type | Default | Version | Global Config |
| --- | --- | --- | --- | --- | --- |
| Href | Link destination. | string | - |  | × |
| Target | Link browsing context. | string | - |  | × |
| Keyboard | Render link content with keyboard styling. | bool | false | 4.3.0 | × |

### TypographyActionsConfig

| Property | Description | Type | Default | Version |
| --- | --- | --- | --- | --- |
| Placement | Place the action group before or after the text. | TypographyActionPlacement | End | 6.4.0 |

### TypographyShimmerConfig

| Property | Description | Type | Default |
| --- | --- | --- | --- |
| MotionTime | Duration in seconds for the moving shimmer gradient. | double | 1 |
| WaitTime | Duration in seconds to wait before the next shimmer pass. | double | 1 |

### TypographyCopyableConfig

| Property | Description | Type | Default | Version |
| --- | --- | --- | --- | --- |
| Text | Text copied instead of the rendered content. | string | Empty |  |
| TextProvider | Asynchronously provide the text to copy. | Func&lt;Task&lt;string&gt;&gt; | - |  |
| Icon / CopiedIcon | Set the copy and copied icons. | RenderFragment | Built-in icons |  |
| Tooltips | Set tooltip text for copy and copied states. | string[] | Copy / Copied | 4.4.0 |
| TooltipsEnabled | Show or hide copy tooltips. | bool | true | 4.4.0 |
| TabIndex | Set the copy action tab index. | int? | - | 5.17.0 |
| OnCopy | Called after text is copied. | Action | - |  |

### TypographyEditableConfig

| Property | Description | Type | Default | Version |
| --- | --- | --- | --- | --- |
| Text | Initial or controlled text value. | string | - | 4.24.0 |
| Icon | Custom edit action icon. | RenderFragment | Built-in edit icon | 4.6.0 |
| Tooltip | Edit action tooltip text. | string | Edit | 4.6.0 |
| TooltipEnabled | Show or hide the edit tooltip. | bool | true |  |
| TriggerType | Start editing from the action icon, the text, or both. | TypographyEditableTriggerType | Icon |  |
| Editing | Control whether the textarea is open. | bool? | Internal state |  |
| AutoSize | Automatically size the edit textarea. | bool | true | 4.4.0 |
| MinRows / MaxRows | Set the minimum and maximum auto-sized textarea rows. | uint? | - |  |
| EnterIcon | Custom confirmation icon in the edit field. | RenderFragment | Built-in enter icon | 4.17.0 |
| HideEnterIcon | Hide the confirmation icon. | bool | false |  |
| TabIndex | Set the edit action tab index. | int? | 0 | 5.17.0 |
| MaxLength | Limit the textarea length. | int | -1 (unlimited) | 4.4.0 |
| OnEditingChange | Called when controlled editing state changes. | Action&lt;bool&gt; | - |  |
| OnStart / OnCancel / OnEnd | Edit lifecycle callbacks. | Action | - |  |
| OnChange | Called with the submitted text. | Action&lt;string&gt; | - |  |

### TypographyEllipsisConfig

| Property | Description | Type | Default | Version |
| --- | --- | --- | --- | --- |
| Rows | Maximum displayed rows. | int | 1 |  |
| Expandable | Show an expand action. | bool | false |  |
| Collapsible | Allow expanded content to collapse. | bool | false | 5.16.0 |
| Suffix | Preserve a suffix after truncated content. | string | ... |  |
| Symbol / CollapseSymbol | Labels for expand and collapse actions. | string | more / less |  |
| DefaultExpanded / Expanded | Set initial or controlled expanded state. | bool / bool? | false / uncontrolled | 5.16.0 |
| OnExpand | Called when the content expands or collapses. | Action | - | 5.16.0 |
| OnExpandedChange | Called with the next expanded state. | EventCallback&lt;bool&gt; | - | 5.16.0 |

