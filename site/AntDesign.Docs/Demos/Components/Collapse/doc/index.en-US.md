---
category: Components
type: Data Display
title: Collapse
cols: 1
cover: https://gw.alipayobjects.com/zos/alicdn/IxH16B9RD/Collapse.svg
---

A content area which can be collapsed and expanded.

## When To Use

- Can be used to group or hide complex regions to keep the page clean.
- `Accordion` is a special kind of `Collapse`, which allows only one panel to be expanded at a time.

## API

### Collapse

| Property | Description | Type | Default | Version |
| --- | --- | --- | --- | --- |
| `Accordion` | Allow only one panel to stay open. | `bool` | `false` |  |
| `ActiveKeys` | Currently active panel keys. | `string[]` | - |  |
| `ActiveKeysChanged` | Two-way binding callback for `ActiveKeys`. | `EventCallback<string[]>` | - |  |
| `Animation` | Enable expand/collapse animation. | `bool` | `false` | Blazor-only |
| `Bordered` | Show the outer border. | `bool` | `true` |  |
| `ClassNames` | Customize the `root`, `header`, `icon`, `title`, and `body` semantic classes; accepts a dictionary or a callback. | `OneOf<Dictionary<string,string>, Func<CollapseSemanticContext, Dictionary<string,string>>>` | - | 6.0.0 |
| `Collapsible` | Choose whether the header, icon, or neither toggles a panel. | `CollapseCollapsible` (`Header` \| `Icon` \| `Disabled`) | `Header` | 4.9.0 |
| `DefaultActiveKey` | Initially active panel keys. | `string[]` | Empty array |  |
| `DestroyOnHidden` | Unmount inactive panel content after its close transition. | `bool` | `false` | 5.25.0 |
| `ExpandIcon` | Icon type used by the expand control. | `string` | `Right` |  |
| `ExpandIconPlacement` | Place the expand icon at the start or end of the header. | `CollapseExpandIconPlacement` (`Start` \| `End`) | `Start` | 6.0.0 |
| `ExpandIconPosition` | Legacy left/right placement. Prefer `ExpandIconPlacement`. | `CollapseExpandIconPosition` | `Left` | Blazor compatibility |
| `ExpandIconTemplate` | Custom expand icon template; receives the active state. | `RenderFragment<bool>` | - | Blazor-only |
| `Ghost` | Use a transparent surface without borders. | `bool` | `false` | 4.4.0 |
| `Items` | Build panels from data instead of child `Panel` components. | `IReadOnlyList<CollapsePanelItem>` | - | 5.6.0 |
| `OnChange` | Called when the active panel keys change. | `EventCallback<string[]>` | - |  |
| `Size` | Spacing size of the panel header and body. | `small \| medium \| large` | `medium` | 5.2.0 |
| `Styles` | Customize inline styles for the semantic elements; accepts a dictionary or a callback. | `OneOf<Dictionary<string,Dictionary<string,string>>, Func<CollapseSemanticContext, Dictionary<string,Dictionary<string,string>>>>` | - | 6.0.0 |
| `ChildContent` | Panel components rendered inside the Collapse. | `RenderFragment` | - | Blazor-only |

### CollapsePanelItem

| Property | Description | Type | Default | Version |
| --- | --- | --- | --- | --- |
| `Key` | Unique string or numeric key for the panel. | `object` | - | 5.6.0 |
| `Label` | Panel header content. | `RenderFragment` | - | 5.6.0 |
| `Children` | Panel body content. | `RenderFragment` | - | 5.6.0 |
| `Extra` | Content displayed at the end of the header. | `RenderFragment` | - | 5.6.0 |
| `ShowArrow` | Show the expand arrow. | `bool` | `true` | 5.6.0 |
| `ForceRender` | Render the body before the panel is first expanded. | `bool` | `false` | 5.6.0 |
| `Collapsible` | Override the Collapse trigger behavior for this panel. | `CollapseCollapsible?` | Inherit | 5.6.0 |
| `ClassNames` | Customize this panel's `header` and `body` classes. | `Dictionary<string,string>` | - | 5.21.0 |
| `Styles` | Customize this panel's `header` and `body` inline styles. | `Dictionary<string,Dictionary<string,string>>` | - | 5.21.0 |

### Panel

| Property | Description | Type | Default |
| --- | --- | --- | --- |
| `Active` | Whether this panel is expanded. | `bool` | `false` |
| `ChildContent` | Panel body content. | `RenderFragment` | - |
| `Disabled` | Prevent the user from changing this panel's state. | `bool` | `false` |
| `Collapsible` | Override the parent trigger behavior for this panel. | `CollapseCollapsible?` | Inherit |
| `Extra` | Text shown in the panel header's extra area. | `string` | - |
| `ExtraTemplate` | Template for the header's extra area. | `RenderFragment` | - |
| `Header` | Panel title text. | `string` | - |
| `HeaderTemplate` | Template for the panel title. | `RenderFragment` | - |
| `ForceRender` | Render the body before the panel is first expanded. | `bool` | `false` |
| `Key` | Unique key identifying the panel. | `string` | - |
| `OnActiveChange` | Called when the panel's active state changes. | `EventCallback<bool>` | - |
| `ShowArrow` | Show the expand arrow. | `bool` | `true` |

### Methods

| Name | Description |
| --- | --- |
| `Activate(params string[] activeKeys)` | Activate panels by key. |
| `Deactivate(params string[] inactiveKeys)` | Deactivate panels by key. |

## Design Token

| Token | Description | Type | Default |
| --- | --- | --- | --- |
| `borderlessContentBg` | Background of content in borderless style. | `string` | `transparent` |
| `borderlessContentPadding` | Padding of content in borderless style. | `Padding<string \| number>` | `4px 16px 16px` |
| `contentBg` | Background of content. | `string` | `#ffffff` |
| `contentPadding` | Padding of content. | `Padding<string \| number>` | `16px 16px` |
| `contentPaddingLG` | Padding of large content. | `Padding<string \| number>` | `24` |
| `contentPaddingSM` | Padding of small content. | `Padding<string \| number>` | `12` |
| `headerBg` | Background of header. | `string` | `rgba(0,0,0,0.02)` |
| `headerPadding` | Padding of header. | `Padding<string \| number>` | `12px 16px` |
| `headerPaddingLG` | Padding of large header. | `Padding<string \| number>` | `16px 24px 16px 16px` |
| `headerPaddingSM` | Padding of small header. | `Padding<string \| number>` | `8px 12px 8px 8px` |
