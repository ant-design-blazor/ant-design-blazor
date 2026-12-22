---
category: Components
subtitle: 表单
type: 数据录入
cols: 1
title: Form
cover: https://gw.alipayobjects.com/zos/alicdn/ORmcdeaoO/Form.svg
---

高性能表单控件，自带数据域管理。包含数据录入、校验以及对应样式。

## 何时使用

- 用于创建一个实体或收集信息。
- 需要对输入的数据类型进行校验时。

## API
### Form
| 名称 | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| Autocomplete | 默认情况下，浏览器是否可以自动完成输入元素的值 | string | on \| off | off |
| Layout | 表单布局 | [FormLayout](https://github.com/ant-design-blazor/ant-design-blazor/blob/master/components/form/types/FormLayout.cs) | FormLayout.Horizontal |
| Disabled | 禁用表单内的 Ant Design 控件（4.21.0）。 | `bool` | `false` |
| Variant | 设置表单内输入控件的视觉变体，并向子控件级联（5.13.0）。 | `InputVariant` | `InputVariant.Outlined` |
| ValidateMessages | 当前表单的校验消息模板，优先于 `Locale` 和 `ConfigProvider.Form.ValidateMessages`（4.0.0）。 | `FormValidateErrorMessages` | - |
| LabelAlign | 表单标签的逻辑对齐方式（6.7.0）。`Left`、`Right` 作为 `Start`、`End` 的兼容别名保留。 | `AntLabelAlignType.Start` \| `End` \| `Left` \| `Right` | End |
| Colon | 是否默认在标签后显示冒号（4.18.0）；FormItem 可覆盖此设置。 | `bool?` | true |
| LabelWrap | 标签是否允许换行（4.18.0）。 | `bool?` | false |
| ScrollToFirstError | 提交失败后滚动到第一个校验错误字段（5.2.0）。 | `bool` | `false` |
| TooltipConfig | 表单标签的默认提示设置，FormItem 可继承并覆盖。 | `FormTooltipConfig` | - |
| Preserve | FormItem 卸载后是否保留字段值（4.4.0）。 | `bool` | `true` |
| ClearOnDestroy | Form 卸载时清空已注册字段值（5.18.0）。 | `bool` | `false` |
| FeedbackIcons | 按 `FormValidateStatus` 返回自定义反馈图标；回调可读取当前状态、错误和警告（5.9.0）。使用 `FormFeedbackIcon.Hidden` 可隐藏内置图标。 | `FormFeedbackIconProvider` | 内置图标 |
| LabelCol | label 标签布局，同 \<Col\> 组件，设置 span offset 值 | [ColLayoutParam](https://github.com/ant-design-blazor/ant-design-blazor/blob/master/components/form/ColLayoutParam.cs) | - |
| LabelColSpan | 等同于LabelCol.Span | int | - |
| LabelColOffset | 等同于LabelCol.Offset | int | - |
| WrapperCol | 需要为输入控件设置布局样式时，使用该属性，用法同 labelCol | [ColLayoutParam](https://github.com/ant-design-blazor/ant-design-blazor/blob/master/components/form/ColLayoutParam.cs) | - |
| WrapperColSpan | 等同于WrapperCol.Span | int | - |
| WrapperColOffset | 等同于WrapperCol.Offset | int | - |
| Size | 设置字段组件的尺寸（仅限 antd 组件）|  small \| middle \| large | middle |
| Name | 表单名称，会作为表单字段 id 前缀使用。在静态渲染模式中，还作为 [EditForm](https://github.com/dotnet/aspnetcore/blob/main/src/Components/Web/src/Forms/EditForm.cs#L96) 的 `FromName` 属性，指定 Form Handler。 | string | - |
| Model | 操作的泛型对象 | T | - |
| InitialValues | 未提供 `Model` 时使用的初始模型；两者同时提供时以 `Model` 为准（4.0.0）。 | `TModel` | - |
| Method | 提交表单的 Http 方法 | string | get |
| Loading | 表单是否处于加载中 | bool | false |
| Locale | 语言设置 | FormLocale | - |
| OnFinish | 提交事件 | EventCallback\<EditContext\> | - |
| OnFinishFailed | 提交失败(校验失败)回调事件 | EventCallback\<EditContext\> | - |
| OnValuesChange | FormItem 字段值变化时触发。`ChangedValues` 以字段名为键，`Values` 为当前模型；重置和未实际改变的通知不会触发。 | EventCallback\<FormValuesChangeEventArgs\<TModel\>\> | - |
| ValidateOnChange | 是否在更改时校验 | bool | false |
| ValidateTrigger | FormItem 的默认校验触发事件，支持单个事件名或事件名数组。 | `OneOf<string, string[]>` | `onChange` |
| RequiredMark | 更改必填/可选字段标签在表单上的显示方式。 | FormRequiredMark | FormRequiredMark.Required |

### FormProvider

| Name | Description | Type | Default Value |
| --- | --- | --- | --- |
| OnFormChange | 命名表单中的字段值变化时触发，事件包含变更表单、`ChangedFields`、当前模型和已注册表单。 | `EventCallback<FormProviderChangeEventArgs>` | - |
| OnFormFinish | 已注册表单通过校验并完成提交后触发。 | `EventCallback<FormProviderFinishEventArgs>` | - |

`ChangedFields` 包含 `FormProviderFieldData`，提供 `Name`、`Value`、`Errors`、`Warnings`、`Touched` 和 `Validating`。Blazor 校验当前提供错误信息，`Warnings` 为空。


### 异步校验（.NET 11+）

在 `net11.0` 目标框架下，Form 支持模型上的 `AsyncValidationAttribute` 和 `IAsyncValidatableObject`。使用默认表单校验时会自动接入 `DataAnnotationsValidator`，提交表单会等待异步校验完成。通过代码触发表单校验或提交时，请使用 `ValidateAsync()` 或 `SubmitAsync()`；同步的 `Validate()` 和 `Submit()` 不支持异步校验。

传入的 `CancellationToken` 会传递给异步校验器。校验器应将它继续传给可取消的 I/O 操作；取消令牌后，当前校验流程会收到取消信号。

```csharp
using System;
using System.Threading;

using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
var isValid = await form.ValidateAsync(cts.Token);
// 或在需要提交时：await form.SubmitAsync(cts.Token);
```

### 校验方法

| 名称 | 说明 | 返回值 |
| --- | --- | --- |
| ValidateAsync(CancellationToken) | 异步校验表单；校验通过返回 `true`。 | Task&lt;bool&gt; |
| SubmitAsync(CancellationToken) | 异步校验表单，并根据结果触发 `OnFinish` 或 `OnFinishFailed`。 | Task |

### FormItem
`TooltipConfig` 支持通过 `Title` 或 `TitleTemplate` 设置内容、通过 `Icon` 设置标签触发图标，并可设置 `Placement`（默认 `Top`）、`Arrow`（默认 `true`）、`ArrowPointAtCenter`（默认 `false`）、`Color` 和 `Disabled`（默认 `false`）。优先级为 FormItem 配置、Form 配置、`ConfigProvider.Form.Tooltip`。

| 名称 | 说明 | 类型 | 默认值 |
| --- | --- | --- | --- |
| Label | **label** 标签的文本 | string | input组件的Display或者DisplayName特性 |
| InitialValue | 绑定模型字段未设置时采用的初始值；模型中已有值时优先保留模型值（4.2.0）。 | `object` | - |
| MessageVariables | 校验消息模板变量，例如 `${label}`；自定义值会覆盖自动生成的 `label`（4.7.0）。 | `Dictionary<string, string>` | 根据 Label 或 Name 生成 |
| HtmlFor | 显式指定标签关联的控件 id，并覆盖从子控件推导出的 id；显式传 null 可取消关联（6.7.3）。 | `string?` | 从子控件推导 |
| Colon | 是否在此标签后显示冒号（4.18.0），优先级高于 Form.Colon。 | `bool?` | 继承 Form，否则为 true |
| LabelTemplate | **label**模板 | RenderFragment  | - |
| TooltipConfig | **label** 提示内容、图标、方向、箭头和颜色设置；FormItem 优先，其次继承 Form 或 ConfigProvider。 | `FormTooltipConfig` | 继承 |
| ToolTip | **label** 旧版纯文本提示内容。 | string | - |
| LabelCol | **label** 标签布局，同 \<Col\> 组件，设置 span offset 值 | [ColLayoutParam](https://github.com/ant-design-blazor/ant-design-blazor/blob/master/components/form/ColLayoutParam.cs) | - |
| LabelAlign | **label** 标签文本的逻辑对齐方式（6.7.0）。`Left`、`Right` 作为 `Start`、`End` 的兼容别名保留。 | `AntLabelAlignType.Start` \| `End` \| `Left` \| `Right` | 继承 Form，否则 End |
| Layout | 覆盖当前 FormItem 继承的布局（5.18.0）。 | `FormItemLayout.Horizontal` \| `Vertical` | 继承 Form |
| LabelColSpan | 同LabelCol.Span | int | - |
| LabelColOffset | 同LabelCol.Offset | int | - |
| WrapperCol |需要为输入控件设置布局样式时，使用该属性，用法同 labelCol | [ColLayoutParam](https://github.com/ant-design-blazor/ant-design-blazor/blob/master/components/form/ColLayoutParam.cs) | - |
| WrapperColSpan | 同WrapperCol.Span | int | - |
| WrapperColOffset | 同WrapperCol.Offset | int | - |
| NoStyle | 为 true 时不带样式，作为纯字段控件使用 | bool | false |
| Hidden | 隐藏表单项，但字段仍保留并参与校验 | bool | false |
| Preserve | FormItem 卸载后是否保留此字段值（4.4.0）。设为 `false` 时恢复字段挂载时的值；优先级高于 Form.Preserve。 | `bool?` | 继承 Form，否则为 `true` |
| Dependencies | 任一依赖字段变化时重新校验此项（4.5.0）。填写表单模型中的字段名。 | `string[]` | - |
| FeedbackIcons | 为此项覆盖 Form 反馈图标（5.9.0），仅在 `HasFeedback` 启用时使用。使用 `FormFeedbackIcon.Hidden` 可隐藏内置图标。 | `FormFeedbackIconProvider` | 继承 Form |
| Required | 是否为必填项,true会在label后面生成 * 号 | bool | input绑定属性的Required特性 |
| LabelStyle | **Label**标签的Style | string | - |
| Rules | 校验规则,设置字段的校验逻辑 | [FormValidationRule[]](https://github.com/ant-design-blazor/ant-design-blazor/blob/master/components/form/Validate/Rule/FormValidationRule.cs) | - |
| ValidateDebounce | 输入变化触发字段规则校验前等待的毫秒数；提交时校验不会延迟（5.9.0）。 | `int?` | - |
| ValidateFirst | 首条规则失败后停止校验。`true` 会短路；`"parallel"` 会执行所有同步规则，但只显示首条错误（React 的 parallel 模式自 4.5.0 提供）。 | `OneOf<bool, string>?` | `false` |
| ValidateTrigger | 触发当前表单项校验的事件，默认继承 Form.ValidateTrigger。 | `OneOf<string, string[]>?` | 继承 Form，否则为 `onChange` |
| HasFeedback | 配合 **validateStatus** 属性使用，展示校验状态图标，建议只配合 Input 组件使用 | bool | false |
| ValidateStatus | 校验状态，如不设置，则会根据校验规则自动生成 | [FormValidateStatus](https://github.com/ant-design-blazor/ant-design-blazor/blob/master/components/form/FormValidateStatus.cs) | FormValidateStatus.Default |
| Help | 提示信息 | string | 根据校验规则自动生成 |
  
### Rules

Rules 支持接收 FormValidationRule[] 进行配置

| 名称 | 说明 | 类型 |
| --- | --- | --- |
| DefaultField | 仅在 `Type` 为 `Array` 类型时有效，用于指定数组元素的校验规则（FormItem暂不支持） | [FormValidationRule](zh-CN/components/form#Rules) |
| OneOf | 验证值是否包含在指定的多个值中的一个 | object\[] |
| Enum | 与 OneOf 一样，验证值是否包含在指定枚举类型的多个枚举值中的一个 | Type |
| Fields | 仅在 `Type` 为 `Array` 或 `Object` 类型时有效，用于指定子元素的校验规则（FormItem暂不支持） | Dictionary&lt;object, [FormValidationRule](zh-CN/components/form#Rules)> |
| Len | 绑定值类型是 string 时为字符串长度；数值类型时为确定数字； Array 类型时为数组长度 | decimal |
| Max | 绑定值类型是 String 时为字符串最大长度；数值类型时为最大值；Array 类型时为数组最大长度 | decimal |
| Message | 错误信息，不设置时会通过 ValidateMessages(查看下方)自动生成 | string |
| Min | 绑定值类型是 String 时为字符串最小长度；数值类型类型时为最小值；Array 类型时为数组最小长度 | decimal |
| Pattern | 正则表达式匹配 | string |
| Required | 是否为必选字段 | bool |
| Transform | 将字段值转换成目标值后进行校验 | Func&lt;object,object> |
| Type | 验证值类型，常见有 `String` \|`Number` \|`Boolean` \|`Url` \| `Email`。 | RuleFieldType |
| ValidateTrigger | 触发此校验规则的事件，必须属于 FormItem 的 ValidateTrigger。 | `OneOf<string, string[]>?` |
| Validator | 自定义校验，接收 ValidationResult 作为返回值。[示例](zh-CN/components/form#components-form-demo-dynamic-rule)参考 | Func&lt;FormValidationContext,ValidationResult> |

### FormValidateErrorMessages

对于 Form 组件多种验证设置，如 DataAnnotations、Rules、Requireed 属性，默认都会从组件库内置的全球化文件中获取错误提示模板。也支持以下方式自定义：

1. 可通过 Form 的 Locale 属性修改该组件的全球化语言的默认值。
2. 利用模型上 DataAnnotations 特性实现验证配置的，支持修改特性的 ErrorMessage 或 ErrorMessageResourceName 来自定义。
3. 利用在 FormItem 设置 Rules 实现验证配置的，通过 FormValidationRule 中的 Message 属性来自定义。
4. 通过 ConfigProvider 中的 Form 属性来给子组件传递错误提示模板。

DataAnnotations 自定义消息模板示例：

```csharp
public class Model
{
    [MaxLength(12,ErrorMessage ="最多只能输入12字符")]
    [DisplayName("User Name")]
    public string Username { get; set; }

    [Required(ErrorMessageResourceName = nameof(Resources.App.PasswordValidation), ErrorMessageResourceType = typeof(Resources.App))]
    [Display(Name = nameof(Resources.App.Password), ResourceType = typeof(Resources.App))]
    [MaxLength(16)]
    public string Password { get; set; }
}
```

修改 Locale 示例：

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

设置 ConfigProvider 示例：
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
可通过 `TItem` 类型自动生成表单元素。当前支持string、DateTime、number、enum类型成员自动生成，支持嵌套类型自动生成。
> **注意:** 此功能正在迭代中，后续本版可能会存在不兼容的变更。

| 名称 | 说明                                                                | 类型                                        | 默认值 |
| --- |-------------------------------------------------------------------|-------------------------------------------|--|
| ValidateRules | 一个单参数范型委托，第一个参数是熟悉PropertyInfo，返回值为FormValidationRule[]?          | Func<PropertyInfo, FormValidationRule[]?> | null |
| Definitions | 一个两参数范型委托，第一个参数是熟悉PropertyInfo，第二个参数是TItem, 返回值为RenderFragment    | Func<PropertyInfo, TItem, RenderFragment>? | null |
| NotGenerate | 一个两参数范型委托，第一个参数是熟悉PropertyInfo，第二个参数是TItem, 返回值为bool，返回true则不自动生成 | Func<PropertyInfo, TItem, bool>?          | null |
| SubformStyle | 嵌套表单风格，默认为Collapse风格，可选Block风格                                    | string                                    | Collapse |


### 引用实例

IForm

| Name                                                        | Description                             | 
| ----------------------------------------------------------- | --------------------------------------- | 
| EditContext                                                 | 获取 Form 当前的 EditContext |
| IsModified                                                  | 表单值是否被修改过 |
| Model                                                       | Form 绑定的数据对象 |
| Name                                                        | 表单名称 |
| Reset()                                                     | 重置表单值和验证信息 |
| SetValidationMessages(string field, string[] errorMessages) | 给指定的字段设置验证信息 | 
| Submit()                                                    | 当验证通过会触发 OnFinish，验证不通过则触发 OnFinishFailed  |
| Validate()                                                  | 验证所有字段                            |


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
