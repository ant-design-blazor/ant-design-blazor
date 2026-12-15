---
category: Components
type: Data Entry
title: AutoComplete
cover: https://gw.alipayobjects.com/zos/alicdn/qtJm4yt45/AutoComplete.svg
---

Autocomplete function of input field.

## When To Use

- When you need an input box instead of a selector.
- When you need input suggestions or helping text.

The differences with Select are:

- AutoComplete is an input box with text hints, and users can type freely. The keyword is aiding **input**.
- Select is selecting among given choices. The keyword is **select**.

## API

### AutoComplete

| Parameter | Description | Type | Default |
| --- | --- | --- | --- |
| Value | Current input text. Supports two-way binding. | `string` | - |
| Options | Suggestion data. Text labels default to ToString(). | `IEnumerable<TOption>` | - |
| OptionDataItems | Supply separate values and labels. | `IEnumerable<AutoCompleteDataItem<TOption>>` | - |
| OptionTemplate | Customize each suggestion. | `RenderFragment<AutoCompleteDataItem<TOption>>` | - |
| Prefix | Content before the built-in input. | `RenderFragment` | - |
| Placeholder | Hint when the field is empty. | `string` | - |
| Disabled | Disable input. | `bool` | false |
| AllowClear | Show the clear button. | `bool` | false |
| AllowClearOptions | Configure the clear icon, accessible label, tab order, and disabled state (6.7.0). | `AllowClearConfig` | - |
| ClearIconTemplate | Custom clear icon. | `RenderFragment` | - |
| Open | Control panel visibility. Empty suggestions keep the default panel closed. | `bool?` | null |
| DefaultActiveFirstOption | Highlight the first option initially. | `bool` | true |
| Backfill | Fill the input while navigating with the keyboard. | `bool` | false |
| DebounceMilliseconds | Input debounce delay in milliseconds. | `int` | 250 |
| AllowFilter | Filter the available options by input. | `bool` | false |
| FilterExpression | Test an option against the input text. | `Func<AutoCompleteDataItem<TOption>, string, bool>` | - |
| GetPopupContainer | Choose a popup container from the trigger element. | `Func<ElementReference, ElementReference>` | - |
| PopupMatchSelectWidth | Match input width, fit options (false), set a minimum in pixels, or supply a CSS width. | `OneOf<bool, double, string>` | true |
| PopupContainerSelector | CSS selector for the popup host. | `string` | body |
| Variant | Input appearance. | `string` | outlined |
| Status | Validation state. | `FormValidateStatus` | Default |
| ClassNames | CSS classes by semantic node. | `IReadOnlyDictionary<string, string>` | - |
| Styles | Inline styles by semantic node. | `IReadOnlyDictionary<string, string>` | - |
| OnOpenChange | Called when the suggestion panel opens or closes. | `EventCallback<bool>` | - |
| OnInput | Called when the input text changes. | `EventCallback<ChangeEventArgs>` | - |
| OnFocus | The input gained focus. | `EventCallback<FocusEventArgs>` | - |
| OnBlur | The input lost focus. | `EventCallback<FocusEventArgs>` | - |
| OnInputKeyDown | A key was pressed in the input. | `EventCallback<KeyboardEventArgs>` | - |
| OnSearch | Search text changed through typing or clearing. Selecting an option does not trigger a search. | `EventCallback<string>` | - |
| OnClear | The clear button was clicked. | `EventCallback` | - |
| OnSelectionChange | Called when an option is selected. | `EventCallback<AutoCompleteOption>` | - |
| OnActiveChange | Called when the highlighted option changes. | `EventCallback<AutoCompleteOption>` | - |

### Semantic styling

`ClassNames` and `Styles` support the `root`, `prefix`, `content`, `placeholder`, `input`, `clear`, `popup`/`popup.root`,
`popup.list`, and `popup.listItem` slots. The popup list and each option can be
customized independently.

### API name alignment

`OnOpenChange` is the React-compatible callback name for popup visibility
changes. The previous `OnPanelVisibleChange` parameter remains available.
