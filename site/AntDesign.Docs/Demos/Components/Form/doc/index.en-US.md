---
category: Components
type: Data Entry
cols: 1
title: Form
cover: https://gw.alipayobjects.com/zos/alicdn/ORmcdeaoO/Form.svg
---

High performance Form component with data scope management. Including data collection, verification, and styles.

## When to use

- When you need to create an instance or collect information.
- When you need to validate fields in certain rules.

## API
### Form
| Name | Description | Type | Default Value |
| --- | --- | --- | --- |
| Autocomplete| Whether input elements can by default have their values automatically completed by the browser. | string | on \| off | off  |
| Layout | Form Layout | [FormLayout](https://github.com/ant-design-blazor/ant-design-blazor/blob/master/components/form/types/FormLayout.cs) | FormLayout.Horizontal |
| Disabled | Disable Ant Design controls inside the form (4.21.0). | `bool` | `false` |
| Variant | Visual variant cascaded to input controls inside the form (5.13.0). | `InputVariant` | `InputVariant.Outlined` |
| ValidateMessages | Validation message templates for this form; overrides `Locale` and `ConfigProvider.Form.ValidateMessages` (4.0.0). | `FormValidateErrorMessages` | - |
| LabelAlign | Logical alignment for form labels (6.7.0). `Left` and `Right` remain supported as aliases for `Start` and `End`. | `AntLabelAlignType.Start` \| `End` \| `Left` \| `Right` | End |
| Colon | Whether labels display a trailing colon by default (4.18.0). A FormItem value overrides this setting. | `bool?` | true |
| LabelWrap | Whether labels may wrap onto multiple lines (4.18.0). | `bool?` | false |
| ScrollToFirstError | Scroll to the first invalid field after submission (5.2.0). | `bool` | `false` |
| TooltipConfig | Default label tooltip settings inherited by FormItem; an item-level setting overrides it. | `FormTooltipConfig` | - |
| Preserve | Keep field values when their FormItems are removed (4.4.0). | `bool` | `true` |
| ClearOnDestroy | Clear registered field values when the Form is removed (5.18.0). | `bool` | `false` |
| FeedbackIcons | Return custom feedback icons keyed by `FormValidateStatus`; the provider receives the status and current errors/warnings (5.9.0). Return `FormFeedbackIcon.Hidden` to suppress the built-in icon. | `FormFeedbackIconProvider` | Built-in icons |
| LabelCol | label label layout, same as \<Col\> component, set span offset value | [ColLayoutParam](https://github.com/ant-design-blazor/ant-design-blazor/blob/master/components/form/ColLayoutParam.cs) |-|
| LabelColSpan | Same as LabelCol.Span | int |-|
| LabelColOffset | Same as LabelCol.Offset | int |-|
| WrapperCol | When you need to set the layout style for the input control, use this attribute. The usage is the same as labelCol | [ColLayoutParam](https://github.com/ant-design-blazor/ant-design-blazor/blob/master/components/form/ColLayoutParam.cs) |-|
| WrapperColSpan | Same as WrapperCol.Span | int |-|
| WrapperColOffset | Same as WrapperCol.Offset | int |-|
| Size | Set the size of the field component (antd component only) | small \| middle \| large | middle |
| Name | The name of the form, which will be used as the prefix of the form field id. In static render mode, also as `FromName` parameter of [EditForm](https://github.com/dotnet/aspnetcore/blob/main/src/Components/Web/src/Forms/EditForm.cs#L96), specifying the Form Handler. | string |-|
| Method | Http method used to submit form | string | get |
| Model | Generic Object of Operation | T |-|
| InitialValues | Initial model when `Model` is omitted; `Model` takes precedence if both are provided (4.0.0). | `TModel` | - |
| Loading | Is the form loading | bool | false |
| Locale | Localization object | FormLocale | - |
| OnFinish | Submit Event | EventCallback\<EditContext\> |-|
| OnFinishFailed | Submission failure (verification failure) callback event | EventCallback\<EditContext\> |-|
| OnValuesChange | Trigger when a FormItem value changes. `ChangedValues` is keyed by the field name and `Values` is the current model; reset and unchanged notifications are ignored. | EventCallback\<FormValuesChangeEventArgs\<TModel\>\> | - |
| ValidateOnChange | Whether to verify when changing | bool | false |
| ValidateTrigger | Default event that triggers FormItem validation. | `OneOf<string, string[]>` | `onChange` |
| RequiredMark | Change how required/optional field labels are displayed on the form. | FormRequiredMark | FormRequiredMark.Required |

### FormProvider

| Name | Description | Type | Default Value |
| --- | --- | --- | --- |
| OnFormChange | Triggered when a named form field value changes. The event includes the changed form, `ChangedFields`, current model, and registered forms. | `EventCallback<FormProviderChangeEventArgs>` | - |
| OnFormFinish | Triggered after a registered form passes validation and finishes. | `EventCallback<FormProviderFinishEventArgs>` | - |

`ChangedFields` contains `FormProviderFieldData` items with `Name`, `Value`, `Errors`, `Warnings`, `Touched`, and `Validating`. Blazor validation currently supplies errors; `Warnings` is empty.

### Asynchronous validation (.NET 11+)

When targeting `net11.0`, Form supports model validation with `AsyncValidationAttribute` and `IAsyncValidatableObject`. The default validation path automatically includes `DataAnnotationsValidator`, and form submission waits for asynchronous validation to finish. When validating or submitting a form from code, use `ValidateAsync()` or `SubmitAsync()`; the synchronous `Validate()` and `Submit()` methods don't support asynchronous validation.

The supplied `CancellationToken` is passed to async validators. Pass it through to cancellable I/O operations in your validator; canceling it signals the active validation pass to stop.

```csharp
using System;
using System.Threading;

using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
var isValid = await form.ValidateAsync(cts.Token);
// Or, when submitting: await form.SubmitAsync(cts.Token);
```

### Validation methods

| Name | Description | Return value |
| --- | --- | --- |
| ValidateAsync(CancellationToken) | Validate the form asynchronously; returns `true` when validation succeeds. | Task&lt;bool&gt; |
| SubmitAsync(CancellationToken) | Validate asynchronously, then invoke `OnFinish` or `OnFinishFailed`. | Task |

### FormItem
`TooltipConfig` uses `Title` or `TitleTemplate` for content, `Icon` for the label trigger, `Placement` (default `Top`), `Arrow` (default `true`), `ArrowPointAtCenter` (default `false`), `Color`, and `Disabled` (default `false`). Item configuration overrides Form configuration, which overrides `ConfigProvider.Form.Tooltip`.

| Name | Description | Type | Default Value |
| --- | --- | --- | --- |
| Label | **label** Label text | string | Display or DisplayName characteristics of the input component |
| InitialValue | Field value used when the bound model member is unset. A value already present in the model takes priority (4.2.0). | `object` | - |
| MessageVariables | Variables used to format rule validation messages such as `${label}`; custom values override the generated `label`. (4.7.0) | `Dictionary<string, string>` | Generated from Label or Name |
| HtmlFor | Explicit label target id. Overrides the id inferred from the child control; pass null explicitly to disable the association (6.7.3). | `string?` | Inferred from child control |
| Colon | Whether this label displays a trailing colon (4.18.0). Overrides Form.Colon. | `bool?` | Inherit from Form, otherwise true |
| LabelTemplate | **label** Template | RenderFragment |-|
| TooltipConfig | **label** Tooltip content, icon, placement, arrow and color settings. Overrides Form and ConfigProvider defaults. | `FormTooltipConfig` | Inherit |
| ToolTip | **label** Legacy text-only tooltip content. | string | - |
| LabelCol | **label** label layout, same as \<Col\> component, set span offset value | [ColLayoutParam](https://github.com/ant-design-blazor/ant-design-blazor/blob/master/components/form/ColLayoutParam.cs) |-|
| LabelAlign | **label** Label text alignment (6.7.0). `Left` and `Right` remain supported as aliases for `Start` and `End`. | `AntLabelAlignType.Start` \| `End` \| `Left` \| `Right` | Inherit from Form, otherwise End |
| Layout | Override the parent Form layout for this item (5.18.0). | `FormItemLayout.Horizontal` \| `Vertical` | Inherit from Form |
| LabelColSpan | Same as LabelCol.Span | int |-|
| LabelColOffset | Same as LabelCol.Offset | int |-|
| WrapperCol | When you need to set the layout style for the input control, use this attribute, the usage is the same as labelCol | [ColLayoutParam](https://github.com/ant-design-blazor/ant-design-blazor/blob/master/components/form/ColLayoutParam.cs) |-|
| WrapperColSpan | Same as WrapperCol.Span | int |-|
| WrapperColOffset | Same as WrapperCol.Offset | int |-|
| NoStyle | No style when true, it is used as a pure field control | bool | false |
| Hidden | Hides the item while keeping its field registered and validated | bool | false |
| Preserve | Keep this field's value when the FormItem is removed (4.4.0). When `false`, restore the value captured when the field mounted. Overrides Form.Preserve. | `bool?` | Inherit from Form, otherwise `true` |
| Dependencies | Revalidate this item when any listed field changes (4.5.0). Use field names from the form model. | `string[]` | - |
| FeedbackIcons | Override Form feedback icons for this item (5.9.0). Only used when `HasFeedback` is true. Return `FormFeedbackIcon.Hidden` to suppress the built-in icon. | `FormFeedbackIconProvider` | Inherit from Form |
| Required | Whether it is required or not, true will generate * sign after label | bool | Required feature of input binding attribute |
| LabelStyle | **Label** Label Style | string |-|
| Rules | Validation rules, set the validation logic of the field | [FormValidationRule[]](https://github.com/ant-design-blazor/ant-design-blazor/blob/master/components/form/Validate/Rule/FormValidationRule.cs) |-|
| ValidateDebounce | Delay field-change rule validation by this many milliseconds. Submit-time validation is not delayed (5.9.0). | `int?` | - |
| ValidateFirst | Stop after the first failed rule. `true` short-circuits; `"parallel"` evaluates all synchronous rules and displays only the first error (the React parallel mode was added in 4.5.0). | `OneOf<bool, string>?` | `false` |
| ValidateTrigger | Events that trigger validation for this item. Inherits Form.ValidateTrigger. | `OneOf<string, string[]>?` | Inherit from Form, otherwise `onChange` |
| HasFeedback | Used in conjunction with the **validateStatus** property to display the verification status icon. It is recommended to use it only with the Input component | bool | false |
| ValidateStatus | Validation status, if not set, it will be automatically generated according to validation rules | [FormValidateStatus](https://github.com/ant-design-blazor/ant-design-blazor/blob/master/components/form/FormValidateStatus.cs) | FormValidateStatus.Default |
| Help | Prompt information | string | Automatically generated according to verification rules |


### Rules
Rules supports a config FormValidationRule[]

| Name | Description | Type |
| --- | --- | --- |
| DefaultField | Validate rule for all array elements. (FormItem not support now) | [FormValidationRule](en-US/components/form#Rule) |
| OneOf | Whether the value is one of specified values. | object\[] |
| Enum | The type of enum value, validte the value is one of the enum values | object\[] |
| Fields | Validate rule for child elements, valid when `type` is `Array` or `Object`(FormItem not support now) | Dictionary&lt;object, [FormValidationRule](en-US/components/form#Rule)> |
| Len | Length of String, Number, Array | decimal |
| Max | max length of `String`, `Number`, `Array` | decimal |
| Message | Error message. Will auto generate by ValidateMessages(see below) if not provided | string |
| Min | min length of `String`, `Number`, `Array` | decimal |
| Pattern | Regex pattern | string |
| Required | Required field | bool |
| Transform | Transform value to the rule before validation | Func&lt;object,object> |
| Type | Normally `String` \|`Number` \|`Boolean` \|`Url` \| `Email`. | RuleFieldType |
| ValidateTrigger | Events that trigger this rule. Must be included in FormItem.ValidateTrigger. | `OneOf<string, string[]>?` |
| Validator |Customize validation rule. Accept ValidationResult as return see [example](en-US/components/form#components-form-demo-dynamic-rule) | Func&lt;FormValidationContext,ValidationResult> |


### FormValidateErrorMessages

For the Form component's multiple validation Settings, such as the DataAnnotations, Rules, and Requireed parameter, the error message template is obtained by default from the globalization file built into the component library. The following customizations are also supported:

1. The default value of the globalized language of the component can be modified by the Locale property of the Form
2. Implement the validation configuration using the DataAnnotations feature on the model, supporting the customization of ErrorMessage or ErrorMessageResourceName for modifying the feature.
3. The validation configuration is implemented using the FormItem setting Rules, which are customized via the Message attribute in the FormValidationRule.
4. Pass an error prompt template to a child component through the Form property in the ConfigProvider.


Example of custom message templates for DataAnnotations:

```csharp
public class Model
{
    [MaxLength(12,ErrorMessage ="A maximum of 12 characters can be entered")]
    [DisplayName("User Name")]
    public string Username { get; set; }

    [Required(ErrorMessageResourceName = nameof(Resources.App.PasswordValidation), ErrorMessageResourceType = typeof(Resources.App))]
    [Display(Name = nameof(Resources.App.Password), ResourceType = typeof(Resources.App))]
    [MaxLength(16)]
    public string Password { get; set; }
}
```

Example of modifying Locale:

```csharp
@using AntDesign.Form.Locale

<Form Locale="locale" />;

@code
{
    FormLocale locale = LocaleProvider.CurrentLocale.Form;

    protected override void OnInitialized()
    {
        locale.DefaultValidateMessages.Required = "❌ {0} is required.";
    }
}
```

Example of setting the ConfigProvider:

```csharp
//in App.Razor
var validateMessages = new FormValidateErrorMessages {
  Required = "'{0}' is Required!",
  // ...
};

var formConfig = new FormConfig {
    ValidateMessages = validateMessages
}

<ConfigProvider Form="formConfig">
  <Router AppAssembly="@typeof(Program).Assembly" PreferExactMatches="@true">
    <Found Context="routeData">
        <RouteView RouteData="@routeData" DefaultLayout="@typeof(MainLayout)" />
    </Found>
    <NotFound>
        <LayoutView Layout="@typeof(MainLayout)">
            <p>Sorry, there's nothing at this address.</p>
        </LayoutView>
    </NotFound>
  </Router>
</ConfigProvider>;
```

### GenerateFormItem
FormItem can be automatically generated by the 'TItem' type. currently supports automatic generation for string, DateTime, number, and enum type members, Support automatic generation of nested types. 
> **Notice:** This feature is in iteration, and incompatible changes may occur in subsequent releases.

| Name | Description                                                                                                                                                                                                                                 | Type                                      | Default Value |
| --- |---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|-------------------------------------------|------|
| ValidateRules | A generic delegate with one parameters, where the first parameter is of type PropertyInfo, and the return value is of type FormValidationRule[]?.                                                                                           | Func<PropertyInfo, FormValidationRule[]?> | null |
| Definitions | A generic delegate with two parameters, where the first parameter is of type PropertyInfo, the second parameter is of type TItem, and the return value is of type RenderFragment.                                                           | Func<PropertyInfo, TItem, RenderFragment>? | null |
| NotGenerate | A generic delegate with two parameters, where the first parameter is of type PropertyInfo, the second parameter is of type TItem, and the return value is of type bool. If the delegate returns true, automatic generation will be skipped. | Func<PropertyInfo, TItem, bool>?          | null |
| SubformStyle | Nested form style, default to Collapse style, optional Block style..                                                                                                                                                                        | string                                    | Collapse |

### Reference

IForm

| Name                                                         | Description                             | 
| ------------------------------------------------------------ | --------------------------------------- | 
| EditContext                                                 | Get the current EditContext from the Form. |
| IsModified                                                  |  Whether the form has been modified. |
| Model                                                       | The data object that the form is bound to. |
| Name                                                        | The name of the form. |
| Reset()                                                     | Reset the values and validation messages of all fields.  | 
| SetValidationMessages(string field, string[] errorMessages) | Set validation messages for a specific field. | 
| Submit()                                                    | Trigger `OnFinish` while all fields are valid, otherwise, trigger `OnFinishFailed`. |
| Validate()                                                  | Validate all fields.                             |


<style>
.code-box-demo .ant-form:not(.ant-form-inline):not(.ant-form-vertical) {
  max-width: 600px;
}
.markdown.api-container table td:nth-of-type(4) {
  white-space: nowrap;
  word-wrap: break-word;
}
</style>

<style>
  .site-form-item-icon {
    color: rgba(0, 0, 0, 0.25);
  }
  [data-theme="dark"] .site-form-item-icon {
    color: rgba(255,255,255,.3);
  }
</style>
