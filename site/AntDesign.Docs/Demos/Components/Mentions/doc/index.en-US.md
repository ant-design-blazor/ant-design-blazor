---
category: Components
type: Data Entry
title: Mentions
cover: https://gw.alipayobjects.com/zos/alicdn/jPE-itMFM/Mentions.svg
---

Mention component.

## When To Use

When need to mention someone or something.

## API

### Mentions

| Property | Description | Type | Default |
| --- | --- | --- | --- |
| Value | Editor text. Use `@bind-Value` for two-way binding | `string` | `""` |
| ValueChanged | Notifies the bound editor value | `EventCallback<string>` | — |
| Prefix | Trigger prefixes separated by commas | `string` | `@` |
| Rows | Number of visible text rows | `uint` | 3 |
| Placeholder | Hint for an empty editor | `string` | — |
| Disabled | Disable editing. `Disable` remains supported | `bool` | false |
| Readonly | Make the text read-only | `bool` | false |
| AllowClear | Show a clear button for editable text | `bool` | false |
| AllowClearOptions | Configure the clear icon, accessible label, tab order, and disabled state (6.7.0). | `AllowClearConfig` | - |
| Placement | Preferred position of suggestions | `Placement` | BottomLeft |
| Open | Keep suggestions visible | `bool` | false |
| GetPopupContainer | Resolve the popup container from the editor element | `Func<ElementReference, ElementReference>` | — |
| Variant | Input appearance | `InputVariant?` | Outlined |
| Status | Validation state | `FormValidateStatus?` | — |
| LoadOptions | Load suggestions for the current search. A new request cancels the previous request | `Func<string, CancellationToken, Task<IEnumerable<MentionsDynamicOption>>>` | — |
| TextareaTemplate | Custom editor with the supplied reference and input handlers | `RenderFragment<MentionsTextareaTemplateOptions>` | — |
| OnChange | Text edited, selected or cleared | `EventCallback<string>` | — |
| OnClear | Clear button activated | `EventCallback` | — |
| OnSearch | Search text and the active prefix | `EventCallback<(string searchValue, string prefix)>` | — |
| OnSelect | Selected option and the active prefix | `EventCallback<(MentionsDynamicOption option, string prefix)>` | — |
| OnFocus | Default editor received focus | `EventCallback<FocusEventArgs>` | — |
| OnBlur | Default editor lost focus | `EventCallback<FocusEventArgs>` | — |
| ClassNames | CSS classes for `root`, `textarea`, `suffix`, `popup` | `IReadOnlyDictionary<string, string>` | — |
| Styles | Inline styles keyed by the same names as `ClassNames` | `IReadOnlyDictionary<string, string>` | — |

### MentionsOption

| Property | Description | Type | Default |
| --- | --- | --- | --- |
| Value | Text inserted after the prefix | `string` | — |
| ChildContent | Suggestion content | `RenderFragment` | — |

### GetMentionNames()

Returns each completed mention as a name and prefix pair. A whitespace character terminates the mention.
