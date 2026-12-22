// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading.Tasks;
using AntDesign.Core.Helpers.MemberPath;
using AntDesign.Core.Documentation;
using AntDesign.Core.Reflection;
using AntDesign.Forms;
using AntDesign.Internal;
using AntDesign.Internal.Form.Validate;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using OneOf;
using static AntDesign.IconType;

namespace AntDesign
{
    public partial class FormItem : AntDomComponentBase, IFormItem
    {
        private static readonly Dictionary<string, object> _noneColAttributes = [];

        private readonly string _prefixCls = "ant-form-item";

        [CascadingParameter(Name = "Form")]
        private IForm Form { get; set; }

        [CascadingParameter(Name = "FormClassNames")]
        private IReadOnlyDictionary<string, string> FormClassNames { get; set; }

        [CascadingParameter(Name = "FormStyles")]
        private IReadOnlyDictionary<string, string> FormStyles { get; set; }

        [CascadingParameter(Name = "FormItem")]
        private IFormItem ParentFormItem { get; set; }

        /// <summary>
        /// Specific the name of the form item. It also can used as the Member Path for binding the property of the Model.
        /// </summary>
        [Parameter]
        public string Name
        {
            get => _name;
            set
            {
                if (string.Equals(_name, value, StringComparison.Ordinal))
                {
                    return;
                }

                _name = value;
                _nameChanged?.Invoke();
            }
        }

        /// <summary>Fields whose user changes should revalidate this item.</summary>
        [Parameter]
        [PublicApi("4.5.0")]
        public string[]? Dependencies { get; set; }

        string[]? IFormItem.Dependencies => Dependencies;

        /// <summary>
        /// Keep the field value when this form item is removed.
        /// </summary>
        [Parameter]
        [PublicApi("4.4.0")]
        public bool? Preserve { get; set; }

        private bool EffectivePreserve => Preserve ?? Form?.Preserve ?? true;

        /// <summary>Overrides Form feedback icons for this item.</summary>
        [Parameter]
        [PublicApi("5.9.0")]
        public FormFeedbackIconProvider FeedbackIcons { get; set; }

        [CascadingParameter]
        private EditContext CurrentEditContext { get; set; }

        /// <summary>
        /// Content for the form item. Typically will contain one of the input elements
        /// </summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        /// <summary>
        /// Custom label for the item. If neither <see cref="Label"/> or <see cref="LabelTemplate"/> are provided, the DisplayName attribute value or field name will be used (in that order).
        /// </summary>
        [Parameter]
        public string Label { get; set; }

        /// <summary>Custom variables used to format validation messages. The values override the default label variable.</summary>
        [Parameter]
        [PublicApi("4.7.0")]
        public Dictionary<string, string> MessageVariables { get; set; }

        /// <summary>Explicitly associates the label with an input element id. When omitted, the id is inferred from the child control.</summary>
        [Parameter]
        [PublicApi("6.7.3")]
        public string HtmlFor { get; set; }

        private bool _hasHtmlForParameter;
        private bool _hasInitialValueParameter;

        public override Task SetParametersAsync(ParameterView parameters)
        {
            _hasHtmlForParameter = parameters.TryGetValue<string>(nameof(HtmlFor), out _);
            _hasInitialValueParameter = parameters.TryGetValue<object>(nameof(InitialValue), out _);
            return base.SetParametersAsync(parameters);
        }

        /// <summary>Initial value for this field when its bound model value is unset. A value already present in the model takes precedence.</summary>
        [Parameter]
        [PublicApi("4.2.0")]
        public object InitialValue { get; set; }

        /// <summary>Whether to display a colon after this item's label.</summary>
        [Parameter]
        [PublicApi("4.18.0")]
        public bool? Colon { get; set; }

        /// <summary>
        /// Custom label content for the item. Takes priority over <see cref="Label"/>. If neither <see cref="Label"/> or <see cref="LabelTemplate"/> are provided, the DisplayName attribute value or field name will be used (in that order).
        /// </summary>
        [Parameter]
        public RenderFragment LabelTemplate { get; set; }

        /// <summary>
        /// Control the layout of the label. Commonly used to set widths for different screen sizes.
        /// </summary>
        [Parameter]
        public ColLayoutParam LabelCol { get; set; }

        /// <summary>
        /// Align the label to the left or right
        /// </summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public AntLabelAlignType? LabelAlign { get; set; }

        /// <summary>Overrides the layout inherited from the parent Form for this item.</summary>
        [Parameter]
        [PublicApi("5.18.0")]
        public FormItemLayout? Layout { get; set; }

        private FormLayout? EffectiveLayout => Layout switch
        {
            FormItemLayout.Horizontal => FormLayout.Horizontal,
            FormItemLayout.Vertical => FormLayout.Vertical,
            _ => Form?.Layout
        };

        /// <summary>
        /// Gets/sets the <c>Span</c> property on <see cref="LabelCol"/>.
        /// </summary>
        [Parameter]
        public OneOf<string, int> LabelColSpan
        {
            get { return LabelCol?.Span ?? null; }
            set
            {
                if (LabelCol == null) LabelCol = new ColLayoutParam();
                LabelCol.Span = value;
            }
        }

        /// <summary>
        /// Gets/sets the <c>Offset</c> property on <see cref="LabelCol"/>.
        /// </summary>
        [Parameter]
        public OneOf<string, int> LabelColOffset
        {
            get { return LabelCol?.Offset ?? null; }
            set
            {
                if (LabelCol == null) LabelCol = new ColLayoutParam();
                LabelCol.Offset = value;
            }
        }

        /// <summary>
        /// Control the layout of the input element's wrapper. Commonly used to set widths for different screen sizes.
        /// </summary>
        [Parameter]
        public ColLayoutParam WrapperCol { get; set; }

        /// <summary>
        /// Gets/sets the <c>Span</c> property on <see cref="WrapperCol"/>.
        /// </summary>
        [Parameter]
        public OneOf<string, int> WrapperColSpan
        {
            get { return WrapperCol?.Span ?? null; }
            set
            {
                if (WrapperCol == null) WrapperCol = new ColLayoutParam();
                WrapperCol.Span = value;
            }
        }

        /// <summary>
        /// Gets/sets the <c>Offset</c> property on <see cref="WrapperColOffset"/>.
        /// </summary>
        [Parameter]
        public OneOf<string, int> WrapperColOffset
        {
            get { return WrapperCol?.Offset ?? null; }
            set
            {
                if (WrapperCol == null) WrapperCol = new ColLayoutParam();
                WrapperCol.Offset = value;
            }
        }

        /// <summary>
        /// No style when true, it is used as a pure field control
        /// </summary>
        [Parameter]
        public bool NoStyle { get; set; } = false;

        /// <summary>Hides the form item while keeping its field registered and participating in validation.</summary>
        [Parameter]
        [PublicApi("6.7.3")]
        public bool Hidden { get; set; }

        private bool _isRequiredByValidationRuleOrAttribute;

        private bool IsRequired => _isRequiredByValidationRuleOrAttribute || Required || ParentFormItem?.IsRequired == true;

        bool IFormItem.IsRequired => IsRequired;

        IForm IFormItem.Form => Form;

        /// <summary>
        /// Mark this item as required for validation purposes
        /// </summary>
        [Parameter]
        public bool Required { get; set; } = false;

        /// <summary>
        /// Style that will only be applied to label element.
        /// Will not be applied if LabelTemplate is set.
        /// </summary>
        [Parameter]
        public string LabelStyle { get; set; }

        /// <summary>
        /// Validation rules to apply to this item
        /// </summary>
        [Parameter]
        public FormValidationRule[] Rules { get; set; }

        /// <summary>Stops validation after the first failing rule. The <c>parallel</c> value evaluates all synchronous rules and returns only the first error.</summary>
        [Parameter]
        [PublicApi("4.5.0")]
        public OneOf<bool, string>? ValidateFirst { get; set; }

        /// <summary>Delays validation triggered by field changes by this many milliseconds.</summary>
        [Parameter]
        [PublicApi("5.9.0")]
        public int? ValidateDebounce { get; set; }

        /// <summary>Events that trigger validation for this item.</summary>
        [Parameter]
        [PublicApi("4.3.0")]
        public OneOf<string, string[]>? ValidateTrigger { get; set; }

        int IFormItem.ValidateDebounce => Math.Max(0, ValidateDebounce ?? 0);

        bool IFormItem.ShouldValidateOn(string trigger)
        {
            var configuredTriggers = ValidateTrigger ?? Form?.ValidateTrigger ?? (OneOf<string, string[]>)"onChange";

            return configuredTriggers.Match(
                single => string.Equals(single, trigger, StringComparison.OrdinalIgnoreCase),
                multiple => multiple?.Any(item => string.Equals(item, trigger, StringComparison.OrdinalIgnoreCase)) == true);
        }

        /// <summary>
        /// Used in conjunction with <see cref="ValidateStatus"/> to display the verification status icon. It is recommended to use it only with the Input component
        /// </summary>
        [Parameter]
        public bool HasFeedback { get; set; }

        /// <summary>
        /// Whether to show feedback icon on error. If set to false, it will not show the icon even if the field is in error state.
        /// </summary>
        [Parameter]
        public bool ShowFeedbackOnError { get; set; }

        /// <summary>
        /// Validation status, if not set, it will be automatically generated according to validation rules
        /// </summary>
        [Parameter]
        public FormValidateStatus ValidateStatus
        {
            get => _validateStatus;
            set
            {
                _originalValidateStatus ??= value;

                if (_validateStatus != value)
                {
                    _validateStatus = value;
                    _vaildateStatusChanged?.Invoke();
                }
            }
        }

        /// <summary>
        /// Prompt information
        /// </summary>
        [Parameter]
        public string Help { get; set; }

        /// <summary>Additional content rendered below the form control.</summary>
        [Parameter]
        public RenderFragment Extra { get; set; }

        /// <summary>
        /// FormItem Help Tooltip information
        /// </summary>
        [Parameter]
        public string ToolTip { get; set; }

        /// <summary>Tooltip content and behavior for the form item label.</summary>
        [Parameter]
        [PublicApi("4.7.0")]
        public FormTooltipConfig TooltipConfig { get; set; }

        private static readonly Dictionary<FormValidateStatus, (IconThemeType theme, string type)> _iconMap = new()
    {
        { FormValidateStatus.Success, (IconThemeType.Fill, Outline.CheckCircle) },
        { FormValidateStatus.Warning, (IconThemeType.Fill, Outline.ExclamationCircle) },
        { FormValidateStatus.Error, (IconThemeType.Fill, Outline.CloseCircle) },
        { FormValidateStatus.Validating, (IconThemeType.Outline, Outline.Loading) }
    };

        private bool IsShowIcon => HasFeedback && _iconMap.ContainsKey(ValidateStatus);

        private bool IsShowFeedbackOnError => ShowFeedbackOnError && !_isValid;

        private EditContext EditContext => Form?.EditContext;

        private string[] _validationMessages = [];

        private string[] _warningMessages = [];

        IReadOnlyList<string> IFormItem.Warnings => _warningMessages;

        void IFormItem.ClearWarnings()
        {
            _warningMessages = [];
            SyncDisplayedValidationMessages(ValidationMessages);
            _validateStatus = _validationMessages.Length > 0 ? FormValidateStatus.Error : _originalValidateStatus ?? FormValidateStatus.Default;
            InvokeAsync(StateHasChanged);
        }

        private string[] _displayedValidationMessages = [];

        private bool _helpIsMounted;

        private bool _helpAnimationPending;

        private bool _helpAnimationEntering;

        private bool _helpAnimationUpdating;

        private bool _helpShouldUnmount;

        private long _helpAnimationVersion;

        private bool _isValid = true;

        private string _labelCls = string.Empty;

        private IControlValueAccessor _control;

        private PropertyReflector? _propertyReflector;

        private readonly ClassMapper _labelClassMapper = new();

        private AntLabelAlignType? FormLabelAlign => LabelAlign ?? Form?.LabelAlign;

        private FormTooltipConfig EffectiveTooltip => TooltipConfig ?? Form?.TooltipConfig ?? ConfigProvider?.Form?.Tooltip;

        private bool HasTooltip => EffectiveTooltip != null
            ? !EffectiveTooltip.Disabled && (EffectiveTooltip.TitleTemplate != null || EffectiveTooltip.Title != null || EffectiveTooltip.Icon != null)
            : !string.IsNullOrEmpty(ToolTip);

        private string DisplayName => Label ?? _propertyReflector?.DisplayName;

        private bool EffectiveColon => Colon ?? Form?.Colon ?? ConfigProvider?.Form?.Colon ?? true;

        private bool HasColon => EffectiveColon && EffectiveLayout != FormLayout.Vertical;

        private string DisplayLabel => HasColon && DisplayName is { } label
            ? System.Text.RegularExpressions.Regex.Replace(label, "[:：]\\s*$", string.Empty)
            : DisplayName;

        private string LabelFor => _hasHtmlForParameter
            ? HtmlFor
            : _control is not null && !string.IsNullOrWhiteSpace(_controlId)
                ? _controlId
                : null;

        private string _controlId;

        private ElementReference _formItemElement;

        private ElementReference _helpElement;

        private string HelpElementId => string.IsNullOrWhiteSpace(_controlId) ? null : $"{_controlId}_help";

        private string ExtraElementId => string.IsNullOrWhiteSpace(_controlId) ? null : $"{_controlId}_extra";

        private string[] ValidationMessages => _validationMessages.Length > 0 || _warningMessages.Length > 0
            ? [.. _validationMessages, .. _warningMessages]
            : string.IsNullOrEmpty(Help) ? [] : [Help];

        private FormValidateStatus GetHelpMessageStatus(string message)
        {
            if (_validationMessages.Contains(message))
            {
                return FormValidateStatus.Error;
            }

            return _warningMessages.Contains(message) ? FormValidateStatus.Warning : ValidateStatus;
        }

        string IFormItem.AriaDescribedBy
        {
            get
            {
                if (string.IsNullOrWhiteSpace(_controlId)
                    || (_validationMessages.Length == 0 && _warningMessages.Length == 0 && string.IsNullOrEmpty(Help) && Extra == null))
                {
                    return null;
                }

                var ids = new List<string>();
                if (_validationMessages.Length > 0 || _warningMessages.Length > 0 || !string.IsNullOrEmpty(Help))
                {
                    ids.Add($"{_controlId}_help");
                }
                if (Extra != null)
                {
                    ids.Add($"{_controlId}_extra");
                }
                return string.Join(" ", ids);
            }
        }

        private string _name;
        private Action _nameChanged;

        private Type _valueUnderlyingType;

        private FieldIdentifier _fieldIdentifier;
        private Func<object, object> _fieldValueGetter;
        private FieldIdentifier _initialFieldIdentifier;
        private object _initialFieldValue;
        private bool _hasInitialFieldValue;

        private EventHandler<ValidationStateChangedEventArgs> _validationStateChangedHandler;
        private EventHandler<ValidationRequestedEventArgs> _validationRequestedHandler;
        private FormValidateStatus _validateStatus;
        private FormValidateStatus? _originalValidateStatus;
        private Action _vaildateStatusChanged;

        private Action<string[]> _onValidated = _ => { };

        private IEnumerable<FormValidationRule> _rules;

        RenderFragment IFormItem.FeedbackIcon => CreateFeedbackIcon();

        private RenderFragment CreateFeedbackIcon()
        {
            if (!IsShowIcon)
            {
                return null;
            }

            var context = new FormFeedbackContext
            {
                Status = _validateStatus,
                Errors = _validationMessages,
                Warnings = _warningMessages
            };
            var customIcons = (FeedbackIcons ?? Form?.FeedbackIcons)?.Invoke(context);
            FormFeedbackIcon customIcon = null;
            if (customIcons != null)
            {
                customIcons.TryGetValue(_validateStatus, out customIcon);
            }

            if (customIcon?.SuppressDefault == true)
            {
                return null;
            }

            return builder =>
            {
                builder.OpenElement(0, "span");
                builder.AddAttribute(1, "class", $"ant-form-item-feedback-icon ant-form-item-feedback-icon-{_validateStatus.ToString().ToLowerInvariant()}");
                if (customIcon?.Content != null)
                {
                    builder.AddContent(2, customIcon.Content);
                }
                else
                {
                    builder.OpenComponent<Icon>(3);
                    builder.AddAttribute(4, nameof(Icon.Type), _iconMap[_validateStatus].type);
                    builder.AddAttribute(5, nameof(Icon.Theme), _iconMap[_validateStatus].theme);
                    builder.CloseComponent();
                }
                builder.CloseElement();
            };
        }

        protected override void OnInitialized()
        {
            base.OnInitialized();

            Form ??= ParentFormItem?.Form;

            if (Form == null)
            {
                throw new InvalidOperationException("Form is null. FormItem should be childContent of Form.");
            }

            SetClass();

            Form.AddFormItem(this);

            if (ShowFeedbackOnError && ValidateStatus == FormValidateStatus.Default)
            {
                ValidateStatus = FormValidateStatus.Error;
            }

            SetInternalIsRequired();

            SetEventHandlers();
        }

        protected override void OnParametersSet()
        {
            base.OnParametersSet();
            SyncDisplayedValidationMessages(ValidationMessages);
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);

            if (!_helpAnimationPending)
            {
                return;
            }

            var entering = _helpAnimationEntering;
            var updating = _helpAnimationUpdating;
            var version = _helpAnimationVersion;
            _helpAnimationPending = false;

            try
            {
                await Js.InvokeVoidAsync(JSInteropConstants.FormComponentHelper.AnimateHelp, _helpElement, entering, updating);
            }
            catch (JSDisconnectedException)
            {
                // The component can be disposed while an interactive circuit is disconnecting.
            }
            catch (InvalidOperationException)
            {
                // Static prerendering has no browser JS runtime; keep the rendered state usable.
            }

            if (!entering && !updating && version == _helpAnimationVersion && _helpShouldUnmount)
            {
                _helpIsMounted = false;
                _helpShouldUnmount = false;
                _displayedValidationMessages = [];
                await InvokeAsync(StateHasChanged);
            }
        }

        private void SyncDisplayedValidationMessages(string[] messages)
        {
            if (messages.Length > 0)
            {
                var messagesChanged = !_displayedValidationMessages.SequenceEqual(messages);
                var shouldEnter = !_helpIsMounted || _helpShouldUnmount
                    || _helpAnimationPending && !_helpAnimationEntering && !_helpAnimationUpdating;
                _displayedValidationMessages = messages;
                _helpIsMounted = true;
                _helpShouldUnmount = false;
                if (shouldEnter)
                {
                    _helpAnimationEntering = true;
                    _helpAnimationUpdating = false;
                    _helpAnimationPending = true;
                    _helpAnimationVersion++;
                }
                else if (messagesChanged)
                {
                    _helpAnimationEntering = false;
                    _helpAnimationUpdating = true;
                    _helpAnimationPending = true;
                    _helpAnimationVersion++;
                }
                return;
            }

            if (_helpIsMounted && _displayedValidationMessages.Length > 0)
            {
                _helpShouldUnmount = true;
                _helpAnimationEntering = false;
                _helpAnimationUpdating = false;
                _helpAnimationPending = true;
                _helpAnimationVersion++;
            }
        }

        private void SetClass()
        {
            ClassMapper
                .Add(_prefixCls)
                .Add("ant-form-css-var")
                .If($"{_prefixCls}-hidden", () => Hidden)
                .If($"{_prefixCls}-inline", () => EffectiveLayout == FormLayout.Inline)
                .If($"{_prefixCls}-{EffectiveLayout?.ToString().ToLowerInvariant()}", () => EffectiveLayout.HasValue && EffectiveLayout != FormLayout.Inline)
                .If($"{_prefixCls}-with-help", () => !_isValid)
                .If($"{_prefixCls}-rtl", () => RTL)
                .If($"{_prefixCls}-has-feedback", () => HasFeedback || IsShowFeedbackOnError)
                .If($"{_prefixCls}-is-validating", () => ValidateStatus == FormValidateStatus.Validating)
                .GetIf(() => $"{_prefixCls}-has-{ValidateStatus.ToString().ToLowerInvariant()}", () => ValidateStatus.IsIn(FormValidateStatus.Success, FormValidateStatus.Error, FormValidateStatus.Warning))
                .If($"{_prefixCls}-with-help", () => !string.IsNullOrEmpty(Help))
               ;

            _labelClassMapper
                .Add($"{_prefixCls}-label")
                .Add(SemanticSlots.Class(FormClassNames, "label"))
                .If($"{_prefixCls}-label-start", () => FormLabelAlign is AntLabelAlignType.Start or AntLabelAlignType.Left)
                .If($"{_prefixCls}-label-left", () => FormLabelAlign == AntLabelAlignType.Left)
                .If($"{_prefixCls}-label-wrap", () => Form?.LabelWrap ?? ConfigProvider?.Form?.LabelWrap ?? false)
                ;
        }

        private string SemanticClass(string slot, string initial = null)
            => SemanticSlots.Class(FormClassNames, slot, initial);

        private string SemanticStyle(string slot, string initial = null)
            => SemanticSlots.Style(FormStyles, slot, initial);

        private void SetRules()
        {
            if (Form == null)
            {
                return;
            }
            _rules = Form.ValidateMode switch
            {
                FormValidateMode.Default => GetRulesFromAttributes(),
                FormValidateMode.Rules => Rules ?? [],
                _ => [.. GetRulesFromAttributes(), .. Rules ?? []]
            };

            if (Required && !_rules.Any(rule => rule.Required == true || rule.ValidationAttribute is RequiredAttribute))
            {
                _rules = [.. _rules, new FormValidationRule { Required = true }];
            }
        }

        private void SetEventHandlers()
        {
            _validationRequestedHandler = (s, e) =>
            {
                InvokeAsync(UpdateValidateMessage);
            };
            _validationStateChangedHandler = (s, e) =>
            {
                InvokeAsync(UpdateValidateMessage);
            };
            CurrentEditContext.OnValidationRequested += _validationRequestedHandler;
            CurrentEditContext.OnValidationStateChanged += _validationStateChangedHandler;
        }

        private void SetInternalIsRequired()
        {
            if (Form is null)
            {
                return;
            }
            var isRequired = false;

            if (Form.ValidateMode.IsIn(FormValidateMode.Default, FormValidateMode.Complex)
                && _propertyReflector?.RequiredAttribute != null)
            {
                isRequired = true;
            }

            if (Form.ValidateMode.IsIn(FormValidateMode.Rules, FormValidateMode.Complex)
                 && Rules != null && Rules.Any(rule => rule.Required == true))
            {
                isRequired = true;
            }

            _isRequiredByValidationRuleOrAttribute = isRequired;
        }

        private Dictionary<string, object> GetLabelColAttributes()
        {
            if (NoStyle || ParentFormItem != null)
            {
                return _noneColAttributes;
            }

            ColLayoutParam labelColParameter;

            if (LabelCol != null)
            {
                labelColParameter = LabelCol;
            }
            else if (Form.LabelCol != null)
            {
                labelColParameter = Form.LabelCol;
            }
            else
            {
                labelColParameter = new ColLayoutParam();
            }

            return labelColParameter.ToAttributes();
        }

        private Dictionary<string, object> GetWrapperColAttributes()
        {
            if (NoStyle || ParentFormItem != null)
            {
                return _noneColAttributes;
            }

            ColLayoutParam wrapperColParameter;

            if (WrapperCol != null)
            {
                wrapperColParameter = WrapperCol;
            }
            else if (Form.WrapperCol != null)
            {
                wrapperColParameter = Form.WrapperCol;
            }
            else
            {
                wrapperColParameter = new ColLayoutParam();
            }

            return wrapperColParameter.ToAttributes();
        }

        private string GetLabelClass()
        {
            var classes = new List<string>();
            if (IsRequired && Form?.RequiredMark == FormRequiredMark.Required)
            {
                classes.Add($"{_prefixCls}-required");
            }
            else if (!string.IsNullOrWhiteSpace(_labelCls))
            {
                classes.Add(_labelCls);
            }

            if (!EffectiveColon)
            {
                classes.Add($"{_prefixCls}-no-colon");
            }

            return string.Join(" ", classes);
        }

        protected override void Dispose(bool disposing)
        {
            if (CurrentEditContext != null)
            {
                if (_validationStateChangedHandler != null)
                {
                    CurrentEditContext.OnValidationStateChanged -= _validationStateChangedHandler;
                }
                if (_validationRequestedHandler != null)
                {
                    CurrentEditContext.OnValidationRequested -= _validationRequestedHandler;
                }
            }

            Form?.RemoveFormItem(this);

            if (!EffectivePreserve || Form?.ClearOnDestroy == true)
            {
                ClearFieldValue(clearOnDestroy: Form?.ClearOnDestroy == true);
            }

            base.Dispose(disposing);
        }

        private void ClearFieldValue(bool clearOnDestroy)
        {
            var model = _fieldIdentifier.Model;
            var fieldName = _fieldIdentifier.FieldName;
            if (model == null || string.IsNullOrWhiteSpace(fieldName))
            {
                return;
            }

            object value;
            if (!clearOnDestroy && _hasInitialFieldValue)
            {
                value = _initialFieldValue;
            }
            else
            {
                var fieldType = _propertyReflector?.PropertyInfo?.PropertyType;
                if (fieldType == null)
                {
                    try
                    {
                        fieldType = _fieldValueGetter?.Invoke(model)?.GetType();
                    }
                    catch
                    {
                        // A field without a readable property cannot be safely reset.
                        return;
                    }
                }

                if (fieldType == null)
                {
                    return;
                }

                value = fieldType.IsValueType ? Activator.CreateInstance(fieldType) : null;
            }

            PathHelper.SetDelegate(fieldName, model.GetType()).DynamicInvoke(model, value);
            CurrentEditContext?.NotifyFieldChanged(_fieldIdentifier);
        }

        private void UpdateValidateMessage()
        {
            if (_fieldIdentifier.Model == null)
            {
                return;
            }
            _validationMessages = [.. CurrentEditContext.GetValidationMessages(_fieldIdentifier).Distinct()];
            SyncDisplayedValidationMessages(ValidationMessages);
            _isValid = _validationMessages.Length == 0;

#if NET11_0_OR_GREATER
            if (CurrentEditContext.IsValidationPending(_fieldIdentifier))
            {
                _validateStatus = FormValidateStatus.Validating;
            }
            else if (CurrentEditContext.IsValidationFaulted(_fieldIdentifier))
            {
                _validateStatus = FormValidateStatus.Error;
            }
            else
#endif
            _validateStatus = _isValid
                ? _warningMessages.Length > 0 ? FormValidateStatus.Warning : _originalValidateStatus ?? FormValidateStatus.Default
                : FormValidateStatus.Error;

            _onValidated(_validationMessages);

            _vaildateStatusChanged?.Invoke();
            InvokeAsync(StateHasChanged);
        }

        void IFormItem.AddControl<TValue>(AntInputComponentBase<TValue> control)
        {
            if (_control != null) return;

            if (!string.IsNullOrWhiteSpace(Name))
            {
                _controlId = string.IsNullOrWhiteSpace(Form?.Id)
                    ? Name.ToLowerInvariant()
                    : $"{Form.Id}_{Name.ToLowerInvariant()}";
                control.Id = _controlId;
            }

            _vaildateStatusChanged = control.UpdateStyles;
            _nameChanged = control.OnNameChanged;
            _onValidated = control.OnValidated;
            _valueUnderlyingType = control.ValueUnderlyingType;

            if (control.FieldIdentifier.Model == null)
            {
                return;
                //throw new InvalidOperationException($"Please use @bind-Value (or @bind-Values for selected components) in the control with generic type `{typeof(TValue)}`.");
            }

            _fieldIdentifier = control.FieldIdentifier;
            _control = control;

            if (control.PopertyReflector is not null)
            {
                _propertyReflector = control.PopertyReflector;
            }
            else if (control.ValueExpression is not null)
            {
                _propertyReflector = PropertyReflector.Create(control.ValueExpression);
            }
            else if (control.ValuesExpression is not null)
            {
                _propertyReflector = PropertyReflector.Create(control.ValuesExpression);
            }

            _fieldValueGetter = _propertyReflector?.GetValueDelegate;
            if (ApplyInitialValue(typeof(TValue)))
            {
                control.Value = InitialValue is null ? default : (TValue)InitialValue;
            }
            CaptureInitialFieldValue();

            SetInternalIsRequired();
            SetRules();

            StateHasChanged();
        }

        private void BuildPropertyWithName()
        {
            var type = Form.Model.GetType();
            var dataIndex = Name;
            if (typeof(IDictionary).IsAssignableFrom(type))
            {
                dataIndex = $"['{dataIndex}']";
            }

            LambdaExpression exp = PathHelper.GetLambda<object>(dataIndex, type);

            if (exp.Body is UnaryExpression unary)
            {
                if (unary.Operand is MemberExpression member)
                {
                    var perpertyInfo = member.Member as PropertyInfo;
                    _propertyReflector = new PropertyReflector(perpertyInfo);
                }
            }
            else if (exp.Body is MemberExpression member)
            {
                var perpertyInfo = member.Member as PropertyInfo;
                _propertyReflector = new PropertyReflector(perpertyInfo);
            }
            else
            {
                var getValueDelegate = PathHelper.GetDelegate<object>(dataIndex, type);
                _propertyReflector = new PropertyReflector
                {
                    GetValueDelegate = getValueDelegate.Invoke,
                    PropertyName = Name,
                    DisplayName = Name,
                    ValidationAttributes = []
                };
            }
            _fieldValueGetter = _propertyReflector?.GetValueDelegate;
            _valueUnderlyingType = THelper.GetUnderlyingType(_propertyReflector.PropertyInfo.PropertyType);
            _fieldIdentifier = new FieldIdentifier(Form.Model, Name);
            ApplyInitialValue(_propertyReflector.PropertyInfo?.PropertyType ?? InitialValue?.GetType());
            CaptureInitialFieldValue();
            SetRules();
        }

        private bool ApplyInitialValue(Type targetType)
        {
            if (!_hasInitialValueParameter || _fieldValueGetter == null || _fieldIdentifier.Model == null
                || (_hasInitialFieldValue && _initialFieldIdentifier.Equals(_fieldIdentifier)))
            {
                return false;
            }

            var model = _fieldIdentifier.Model;
            var currentValue = _fieldValueGetter(model);
            targetType ??= currentValue?.GetType();

            if (!IsUnsetValue(currentValue, targetType))
            {
                return false;
            }

            if (InitialValue == null)
            {
                if (targetType?.IsValueType == true && Nullable.GetUnderlyingType(targetType) == null)
                {
                    throw new InvalidOperationException($"FormItem InitialValue cannot be null for non-nullable field '{_fieldIdentifier.FieldName}'.");
                }
            }
            else if (targetType != null
                && !targetType.IsInstanceOfType(InitialValue)
                && !(Nullable.GetUnderlyingType(targetType)?.IsInstanceOfType(InitialValue) ?? false))
            {
                throw new InvalidOperationException($"FormItem InitialValue type '{InitialValue.GetType()}' is incompatible with field '{_fieldIdentifier.FieldName}' of type '{targetType}'.");
            }

            PathHelper.SetDelegate(_fieldIdentifier.FieldName, model.GetType()).Invoke(model, InitialValue);
            return true;
        }

        private static bool IsUnsetValue(object value, Type targetType)
        {
            if (value == null)
            {
                return true;
            }

            if (value is string text)
            {
                return text.Length == 0;
            }

            var valueType = targetType ?? value.GetType();
            var underlyingType = Nullable.GetUnderlyingType(valueType) ?? valueType;
            return underlyingType.IsValueType && Equals(value, Activator.CreateInstance(underlyingType));
        }

        private void CaptureInitialFieldValue()
        {
            if (_fieldValueGetter == null || _fieldIdentifier.Model == null
                || (_hasInitialFieldValue && _initialFieldIdentifier.Equals(_fieldIdentifier)))
            {
                return;
            }

            _initialFieldValue = _fieldValueGetter(_fieldIdentifier.Model);
            _initialFieldIdentifier = _fieldIdentifier;
            _hasInitialFieldValue = true;
        }

        IEnumerable<ValidationResult> IFormItem.ValidateFieldWithRules(string trigger)
        {
            _warningMessages = [];
            if (_propertyReflector is null)
            {
                if (!string.IsNullOrWhiteSpace(Name))
                {
                    BuildPropertyWithName();
                }
            }

            if (_propertyReflector is null)
            {
                return [];
            }

            if (_rules?.Any() != true)
            {
                return [];
            }

            if (_fieldValueGetter == null)
            {
                return [];
            }

            List<ValidationResult> results = [];
            List<string> warnings = [];

            var stopOnFirstError = ValidateFirst?.Match(stop => stop, mode => false) == true;
            var parallelMode = ValidateFirst?.Match(_ => false, mode => string.Equals(mode, "parallel", StringComparison.OrdinalIgnoreCase)) == true;

            var propertyValue = _fieldValueGetter.Invoke(_fieldIdentifier.Model);

            var validateMessages = Form?.ValidateMessages ?? Form?.Locale.DefaultValidateMessages ?? ConfigProvider?.Form?.ValidateMessages ?? new FormValidateErrorMessages();

            foreach (var rule in _rules)
            {
                if (!RuleShouldValidateOn(rule, trigger))
                {
                    continue;
                }

#if NET11_0_OR_GREATER
                if (rule.ValidationAttribute is AsyncValidationAttribute)
                {
                    continue;
                }
#endif

                if (rule.Required == true && !IsRequired)
                {
                    continue;
                }

                var messageVariables = GetMessageVariables();
                var validationContext = new FormValidationContext()
                {
                    Rule = rule,
                    Value = propertyValue,
                    FieldName = _fieldIdentifier.FieldName,
                    DisplayName = messageVariables["label"],
                    MessageVariables = messageVariables,
                    FieldType = _valueUnderlyingType,
                    ValidateMessages = validateMessages,
                    Model = Form.Model
                };

                var result = FormValidateHelper.GetValidationResult(validationContext);

                if (result != null)
                {
                    if (rule.WarningOnly)
                    {
                        warnings.Add(result.ErrorMessage);
                    }
                    else
                    {
                        results.Add(result);
                        if (stopOnFirstError)
                        {
                            break;
                        }
                    }
                }
            }

            _warningMessages = warnings.ToArray();

            // FormValidationRule validators are synchronous; in parallel mode all are evaluated,
            // then the first error in declaration order is the only one displayed.
            if (parallelMode && results.Count > 1)
            {
                results.RemoveRange(1, results.Count - 1);
            }

            return results;
        }

        private IReadOnlyDictionary<string, string> GetMessageVariables()
        {
            var variables = new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["label"] = Label ?? Name ?? _propertyReflector?.DisplayName ?? _propertyReflector?.PropertyName ?? string.Empty
            };

            if (MessageVariables != null)
            {
                foreach (var (key, value) in MessageVariables)
                {
                    variables[key] = value;
                }
            }

            return variables;
        }

        private bool RuleShouldValidateOn(FormValidationRule rule, string trigger)
        {
            if (string.IsNullOrWhiteSpace(trigger) || rule.ValidateTrigger == null)
            {
                return true;
            }

            return rule.ValidateTrigger.Value.Match(
                single => string.Equals(single, trigger, StringComparison.OrdinalIgnoreCase),
                multiple => multiple?.Any(item => string.Equals(item, trigger, StringComparison.OrdinalIgnoreCase)) == true);
        }

        FieldIdentifier IFormItem.GetFieldIdentifier() => _fieldIdentifier;

        object IFormItem.GetFieldValue() => _fieldValueGetter?.Invoke(_fieldIdentifier.Model);

        object IFormItem.GetInitialFieldValue() => _initialFieldValue;

        bool IFormItem.HasInitialFieldValue => _hasInitialFieldValue;

        void IFormItem.SetValidationMessage(string[] errorMessages)
        {
            _validationMessages = errorMessages;
            SyncDisplayedValidationMessages(ValidationMessages);
            _isValid = errorMessages.Length == 0;
            _validateStatus = _isValid
                ? _warningMessages.Length > 0 ? FormValidateStatus.Warning : FormValidateStatus.Default
                : FormValidateStatus.Error;

            _onValidated(_validationMessages);

            _vaildateStatusChanged?.Invoke();
            InvokeAsync(StateHasChanged);
        }

        async System.Threading.Tasks.Task IFormItem.ScrollIntoViewAsync()
        {
            await Js.InvokeVoidAsync(JSInteropConstants.ScrollIntoView, _formItemElement, "nearest");
        }

        /// <summary>
        /// tansform attributes to FormValidationRule for using locale validation message templates
        /// </summary>
        /// <returns></returns>
        private IEnumerable<FormValidationRule> GetRulesFromAttributes()
        {
            if (_propertyReflector?.ValidationAttributes is null)
            {
                yield break;
            }

            foreach (var attribute in _propertyReflector.ValidationAttributes)
            {
                yield return new FormValidationRule { ValidationAttribute = attribute, Enum = _valueUnderlyingType.IsEnum ? _valueUnderlyingType : null };
            }
        }
    }
}
