// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Expressions;
using System.Net.Http;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;
using AntDesign.Form.Locale;
using AntDesign.Forms;
using AntDesign.Core.Documentation;
using AntDesign.Internal;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using OneOf;

namespace AntDesign
{
    /**
    <summary>
    <para>High performance Form component with data scope management. Including data collection, verification, and styles.</para>

    <h2>When To Use</h2>

    <list type="bullet">
        <item>When you need to create an instance or collect information.</item>
        <item>When you need to validate fields in certain rules.</item>
    </list>
    </summary>
    <seealso cref="FormValidateMode"/>
    <seealso cref="FormItem" />
    <seealso cref="FormValidationRule"/>
    <seealso cref="FormValidateErrorMessages"/>
    */
    [Documentation(DocumentationCategory.Components, DocumentationType.DataEntry, "https://gw.alipayobjects.com/zos/alicdn/ORmcdeaoO/Form.svg", Columns = 1, Title = "Form", SubTitle = "表单")]
#if NET6_0_OR_GREATER
    [CascadingTypeParameter(nameof(TModel))]
#endif
    public partial class Form<TModel> : AntDomComponentBase, IForm
    {
        private readonly string _prefixCls = "ant-form";
        private bool? _disabled;
        private bool _hasModelParameter;
        private bool _hasInitialValuesParameter;

        public override Task SetParametersAsync(ParameterView parameters)
        {
            _hasModelParameter = parameters.TryGetValue<TModel>(nameof(Model), out _);
            _hasInitialValuesParameter = parameters.TryGetValue<TModel>(nameof(InitialValues), out _);
            return base.SetParametersAsync(parameters);
        }

        /// <summary>Classes for the form root and its semantic form item elements.</summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> ClassNames { get; set; }

        /// <summary>Inline styles for the form root and its semantic form item elements.</summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> Styles { get; set; }

        /// <summary>Disables Ant Design controls inside this form.</summary>
        [Parameter]
        [PublicApi("4.21.0")]
        public bool Disabled
        {
            get => _disabled ?? FormDisabled;
            set => _disabled = value;
        }

        /// <summary>Visual variant applied to input controls inside the form.</summary>
        [Parameter]
        [PublicApi("5.13.0")]
        public InputVariant Variant { get; set; } = InputVariant.Outlined;

        private string SemanticClass(string slot, string initial = null)
            => SemanticSlots.Class(ClassNames, slot, initial);

        private string SemanticStyle(string slot, string initial = null)
            => SemanticSlots.Style(Styles, slot, initial);

        /// <summary>
        /// Change how required/optional field labels are displayed on the form.
        /// <list type="bullet">
        ///     <item>Required - Will mark required fields</item>
        ///     <item>Optional - Will mark optional fields</item>
        ///     <item>None - Will mark no fields, regardless of required/optional</item>
        /// </list>
        /// </summary>
        [Parameter]
        public FormRequiredMark RequiredMark { get; set; } = FormRequiredMark.Required;

        /// <summary>
        /// Layout of form items in the form
        /// </summary>
        /// <default value="FormLayout.Horizontal"/>
        [Parameter]
        public FormLayout Layout { get; set; } = FormLayout.Horizontal;

        /// <summary>
        /// Content of the form. Typically contains different form inputs and layout elements.
        /// </summary>
        [Parameter]
        public RenderFragment<TModel> ChildContent { get; set; }

        /// <summary>
        /// Control the layout of the label. Commonly used to set widths for different screen sizes.
        /// </summary>
        [Parameter]
        public ColLayoutParam LabelCol { get; set; } = new ColLayoutParam();

        /// <summary>
        /// Align the label to the left or right
        /// </summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public AntLabelAlignType? LabelAlign { get; set; }

        /// <summary>Whether to display a colon after form item labels by default.</summary>
        [Parameter]
        [PublicApi("4.18.0")]
        public bool? Colon { get; set; }

        /// <summary>Keep field values when their form items are removed.</summary>
        [Parameter]
        [PublicApi("4.4.0")]
        public bool Preserve { get; set; } = true;

        /// <summary>Clear registered field values when this form is removed.</summary>
        [Parameter]
        [PublicApi("5.18.0")]
        public bool ClearOnDestroy { get; set; }

        /// <summary>Provides custom status icons for FormItems with feedback enabled.</summary>
        [Parameter]
        [PublicApi("5.9.0")]
        public FormFeedbackIconProvider FeedbackIcons { get; set; }

        /// <summary>Whether form item labels may wrap onto multiple lines.</summary>
        [Parameter]
        [PublicApi("4.18.0")]
        public bool? LabelWrap { get; set; }

        /// <summary>Default tooltip settings for labels in this form.</summary>
        [Parameter]
        [PublicApi("6.3.0")]
        public FormTooltipConfig TooltipConfig { get; set; }

        /// <summary>
        /// Whether to scroll to the first invalid field after form submission.
        /// </summary>
        [Parameter]
        [PublicApi("5.2.0")]
        public bool ScrollToFirstError { get; set; }

        /// <summary>
        /// Gets/sets the <c>Span</c> property on <see cref="LabelCol"/>.
        /// </summary>
        [Parameter]
        public OneOf<string, int> LabelColSpan
        {
            get { return LabelCol.Span; }
            set { LabelCol.Span = value; }
        }

        /// <summary>
        /// Gets/sets the <c>Offset</c> property on <see cref="LabelCol"/>.
        /// </summary>
        [Parameter]
        public OneOf<string, int> LabelColOffset
        {
            get { return LabelCol.Offset; }
            set { LabelCol.Offset = value; }
        }

        /// <summary>
        /// Control the layout of the input element's wrapper. Commonly used to set widths for different screen sizes.
        /// </summary>
        [Parameter]
        public ColLayoutParam WrapperCol { get; set; } = new ColLayoutParam();

        /// <summary>
        /// Gets/sets the <c>Span</c> property on <see cref="WrapperCol"/>.
        /// </summary>
        [Parameter]
        public OneOf<string, int> WrapperColSpan
        {
            get { return WrapperCol.Span; }
            set { WrapperCol.Span = value; }
        }

        /// <summary>
        /// Gets/sets the <c>Offset</c> property on <see cref="WrapperColOffset"/>.
        /// </summary>
        [Parameter]
        public OneOf<string, int> WrapperColOffset
        {
            get { return WrapperCol.Offset; }
            set { WrapperCol.Offset = value; }
        }

        /// <summary>
        /// The size of the ant components inside the form
        /// </summary>
        [Parameter]
        public FormSize? Size { get; set; }

        /// <summary>
        /// Gets or sets the form handler name. This is required for posting it to a server-side endpoint.
        /// Or using for get the form instance from <see cref="AntDesign.FormProviderFinishEventArgs"/>.
        /// </summary>
        [Parameter]
        public string Name { get; set; }

        /// <summary>
        /// Http method used to submit form
        /// </summary>
        [Parameter]
        public HttpMethod Method { get; set; } = HttpMethod.Get;

        /// <summary>
        /// The model to bind the form inputs to
        /// </summary>
        [Parameter]
        public TModel Model
        {
            get { return _model; }
            set
            {
                //prevent building edit context in dead loop
                if (value is null && _isModelBuildFromNull)
                {
                    return;
                }

                if (!(_model?.Equals(value) ?? false))
                {
                    var wasNull = _model is null;
                    _model = value;
                    if (!wasNull)
                        BuildEditContext();
                }
            }
        }

        /// <summary>Initial model values used when <see cref="Model"/> is omitted. Model takes precedence when both are supplied.</summary>
        [Parameter]
        [PublicApi("4.0.0")]
        public TModel InitialValues { get; set; }

        /// <summary>
        /// If the form is loading or not
        /// </summary>
        /// <default value="false"/>
        [Parameter]
        public bool Loading { get; set; }

        /// <summary>
        /// Callback executed when the form is submitted and PASSES validation.
        /// </summary>
        [Parameter]
        public EventCallback<EditContext> OnFinish { get; set; }

        /// <summary>
        /// Callback executed when the form is submitted and FAILS validation.
        /// </summary>
        [Parameter]
        public EventCallback<EditContext> OnFinishFailed { get; set; }

        /// <summary>
        /// Callback executed when a field inside the form changes
        /// </summary>
        [Parameter]
        public EventCallback<FieldChangedEventArgs> OnFieldChanged { get; set; }

        /// <summary>Triggered when a FormItem value changes. ChangedValues is keyed by the field name; Values is the current model.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public EventCallback<FormValuesChangeEventArgs<TModel>> OnValuesChange { get; set; }

        /// <summary>
        /// Callback executed when validation is requested
        /// </summary>
        [Parameter]
        public EventCallback<ValidationRequestedEventArgs> OnValidationRequested { get; set; }

        /// <summary>
        /// Callback executed when the validation changes
        /// </summary>
        [Parameter]
        public EventCallback<ValidationStateChangedEventArgs> OnValidationStateChanged { get; set; }

        /// <summary>
        /// Validator to use in the form. Used when <see cref="ValidateMode"/> is <c>FormValidateMode.Default</c> or <c>FormValidateMode.Complex</c>
        /// </summary>
        [Parameter]
        public RenderFragment Validator { get; set; }

        /// <summary>
        /// Enable validation when component values change
        /// </summary>
        [Parameter]
        public bool ValidateOnChange { get; set; }

        /// <summary>Default event that triggers FormItem rule validation.</summary>
        [Parameter]
        [PublicApi("4.3.0")]
        public OneOf<string, string[]> ValidateTrigger { get; set; } = "onChange";

        /// <summary>
        /// Which mode of validation the form should use
        /// </summary>
        /// <default value="FormValidateMode.Complex"/>
        [Parameter]
        [Obsolete("Will use both attributes and rules in the same time.")]
        public FormValidateMode ValidateMode { get; set; } = FormValidateMode.Complex;

        /// <summary>
        /// If enabled, form submission is performed without fully reloading the page. This is equivalent to adding data-enhance to the form.
        /// </summary>
        [Parameter]
        public bool Enhance { get; set; }

        /// <summary>
        /// Whether input elements can by default have their values automatically completed by the browser
        /// </summary>
        [Parameter]
        public string Autocomplete { get; set; } = "off";

        /// <summary>
        /// The localization options
        /// </summary>
        [Parameter]
        public FormLocale Locale { get; set; } = LocaleProvider.CurrentLocale.Form;

        /// <summary>Validation message templates for this form, overriding locale and global defaults.</summary>
        [Parameter]
        [PublicApi("4.0.0")]
        public FormValidateErrorMessages ValidateMessages { get; set; }

        [CascadingParameter(Name = "FormProvider")]
        private IFormProvider FormProvider { get; set; }

        /// <summary>
        /// A flag indicating if the form has been modified
        /// </summary>
        public bool IsModified => _editContext.IsModified();

        private EditContext _editContext;
#if !NET11_0_OR_GREATER
        private static readonly ConditionalWeakTable<EditContext, ValidateGuard> _validateGuards = new();
        private class ValidateGuard { public bool _inProgress; }
#else
        private CancellationTokenSource _validateOnChangeCancellationTokenSource;
#endif
        private readonly object _pendingRuleValidationLock = new();
        private readonly Dictionary<FieldIdentifier, CancellationTokenSource> _pendingRuleValidations = new();
        private IList<IFormItem> _formItems = new List<IFormItem>();
        private bool _previousValidateOnChange;
        private IList<IControlValueAccessor> _controls = new List<IControlValueAccessor>();
        private TModel _model;
        private FormRulesValidator _rulesValidator;
        private bool _isModelBuildFromNull;
        private bool _suppressValuesChange;
        private readonly Dictionary<FieldIdentifier, object> _lastFieldValues = new();

        ColLayoutParam IForm.WrapperCol => WrapperCol;

        ColLayoutParam IForm.LabelCol => LabelCol;

        EditContext IForm.EditContext => _editContext;

        AntLabelAlignType? IForm.LabelAlign => LabelAlign;
        bool IForm.Colon => Colon ?? ConfigProvider?.Form?.Colon ?? true;
        bool IForm.Preserve => Preserve;
        bool IForm.ClearOnDestroy => ClearOnDestroy;
        FormFeedbackIconProvider IForm.FeedbackIcons => FeedbackIcons;
        bool IForm.LabelWrap => LabelWrap ?? ConfigProvider?.Form?.LabelWrap ?? false;
        FormTooltipConfig IForm.TooltipConfig => TooltipConfig;
        FormSize IForm.Size => Size.GetValueOrDefault();
        string IForm.Name => Name;
        object IForm.Model => Model;
        bool IForm.ValidateOnChange => ValidateOnChange;
        OneOf<string, string[]> IForm.ValidateTrigger => ValidateTrigger;

        void IForm.ValidateFieldFromTrigger(IFormItem formItem, string trigger) => ValidateFieldFromTrigger(formItem, trigger);

        bool IForm.IsModified => _editContext.IsModified();

        FormValidateMode IForm.ValidateMode => ValidateMode;
        FormLocale IForm.Locale => Locale;
        FormValidateErrorMessages IForm.ValidateMessages => ValidateMessages;

        private event Action<IForm> OnFinishEvent;
        private event Func<IForm, FormProviderFieldData, object, Task> OnValuesChangeEvent;

        event Action<IForm> IForm.OnFinishEvent
        {
            add
            {
                OnFinishEvent += value;
            }

            remove
            {
                OnFinishEvent -= value;
            }
        }

        event Func<IForm, FormProviderFieldData, object, Task> IForm.OnValuesChangeEvent
        {
            add => OnValuesChangeEvent += value;
            remove => OnValuesChangeEvent -= value;
        }

        protected override void OnInitialized()
        {
            base.OnInitialized();

            if ((!_hasModelParameter || Model is null) && _hasInitialValuesParameter)
            {
                Model = InitialValues;
            }

            Model ??= (TModel)Expression.New(typeof(TModel)).Constructor.Invoke(new object[] { });

            _editContext = new EditContext(Model);

            FormProvider?.AddForm(this);

            _editContext.OnFieldChanged += OnFieldChangedHandler;
            if (OnValidationRequested.HasDelegate)
                _editContext.OnValidationRequested += OnValidationRequestedHandler;
            if (OnValidationStateChanged.HasDelegate)
                _editContext.OnValidationStateChanged += OnValidationStateChangedHandler;

            if (UseRulesValidator)
            {
                _editContext.OnFieldChanged += RulesModeOnFieldChanged;
                _editContext.OnValidationRequested += RulesModeOnValidationRequested;
            }

            // If configured, perform validation centrally on any field change (ValidateOnChange)
            if (ValidateOnChange)
            {
                _editContext.OnFieldChanged += ValidateOnChangeOnFieldChanged;
            }

            _previousValidateOnChange = ValidateOnChange;
        }

        private void OnFieldChangedHandler(object sender, FieldChangedEventArgs e)
        {
            _ = InvokeAsync(async () =>
            {
                if (OnFieldChanged.HasDelegate)
                {
                    await OnFieldChanged.InvokeAsync(e);
                }

                if (_suppressValuesChange || (!OnValuesChange.HasDelegate && OnValuesChangeEvent == null))
                {
                    return;
                }

                var item = _formItems.FirstOrDefault(formItem => formItem.GetFieldIdentifier().Equals(e.FieldIdentifier));
                if (item == null || string.IsNullOrWhiteSpace(item.Name))
                {
                    return;
                }

                var currentValue = item.GetFieldValue();
                object previousValue;
                if (!_lastFieldValues.TryGetValue(e.FieldIdentifier, out previousValue))
                {
                    previousValue = item.HasInitialFieldValue ? item.GetInitialFieldValue() : null;
                }
                _lastFieldValues[e.FieldIdentifier] = currentValue;

                if (Equals(previousValue, currentValue))
                {
                    return;
                }

                var changedValues = new Dictionary<string, object> { [item.Name] = currentValue };
                if (OnValuesChangeEvent != null)
                {
                    var changedField = new FormProviderFieldData
                    {
                        Name = item.Name,
                        Value = currentValue,
                        Errors = _editContext.GetValidationMessages(e.FieldIdentifier).ToArray(),
                        Warnings = item.Warnings,
                        Touched = _editContext.IsModified(e.FieldIdentifier),
                        Validating = item.ValidateStatus == FormValidateStatus.Validating
                    };
                    await OnValuesChangeEvent.Invoke(this, changedField, Model);
                }
                if (OnValuesChange.HasDelegate)
                {
                    await OnValuesChange.InvokeAsync(new FormValuesChangeEventArgs<TModel>(changedValues, Model));
                }
            });
        }

        private void OnValidationRequestedHandler(object sender, ValidationRequestedEventArgs e) => InvokeAsync(() => OnValidationRequested.InvokeAsync(e));

        private void OnValidationStateChangedHandler(object sender, ValidationStateChangedEventArgs e) => InvokeAsync(() => OnValidationStateChanged.InvokeAsync(e));

        protected override void Dispose(bool disposing)
        {
#if NET11_0_OR_GREATER
            Interlocked.Exchange(ref _validateOnChangeCancellationTokenSource, null)?.Cancel();
#endif
            lock (_pendingRuleValidationLock)
            {
                foreach (var pending in _pendingRuleValidations.Values)
                {
                    pending.Cancel();
                }
                _pendingRuleValidations.Clear();
            }

            if (_editContext != null)
            {
                _editContext.OnFieldChanged -= OnFieldChangedHandler;
                if (OnValidationRequested.HasDelegate)
                    _editContext.OnValidationRequested -= OnValidationRequestedHandler;
                if (OnValidationStateChanged.HasDelegate)
                    _editContext.OnValidationStateChanged -= OnValidationStateChangedHandler;

                if (UseRulesValidator)
                {
                    _editContext.OnFieldChanged -= RulesModeOnFieldChanged;
                    _editContext.OnValidationRequested -= RulesModeOnValidationRequested;
                }

                if (ValidateOnChange)
                {
                    _editContext.OnFieldChanged -= ValidateOnChangeOnFieldChanged;
                }
            }

            FormProvider?.RemoveForm(this);

            base.Dispose(disposing);
        }

        protected override void OnParametersSet()
        {
            base.OnParametersSet();

            SetClass();

            // Dynamically subscribe/unsubscribe to EditContext.OnFieldChanged when ValidateOnChange toggles at runtime
            if (_editContext != null && ValidateOnChange != _previousValidateOnChange)
            {
                if (ValidateOnChange)
                    _editContext.OnFieldChanged += ValidateOnChangeOnFieldChanged;
                else
                    _editContext.OnFieldChanged -= ValidateOnChangeOnFieldChanged;

                _previousValidateOnChange = ValidateOnChange;
            }
        }

        protected void SetClass()
        {
            this.ClassMapper.Clear()
                .Add(_prefixCls)
                .Get(() => $"{_prefixCls}-{Layout.ToString().ToLowerInvariant()}")
                .Add($"{_prefixCls}-css-var")
                .If($"{_prefixCls}-rtl", () => RTL)
               ;
        }

        private async Task OnValidSubmit(EditContext editContext)
        {
            await OnFinish.InvokeAsync(editContext);

            OnFinishEvent?.Invoke(this);
        }

        private async Task OnInvalidSubmit(EditContext editContext)
        {
            await OnFinishFailed.InvokeAsync(editContext);

            if (!ScrollToFirstError)
            {
                return;
            }

            var firstInvalidItem = _formItems.FirstOrDefault(item =>
                editContext.GetValidationMessages(item.GetFieldIdentifier()).Any());
            if (firstInvalidItem != null)
            {
                await firstInvalidItem.ScrollIntoViewAsync();
            }
        }

        private void RulesModeOnFieldChanged(object sender, FieldChangedEventArgs args)
        {
            var formItem = _formItems
                .FirstOrDefault(t => t.GetFieldIdentifier().Equals(args.FieldIdentifier));

            if (formItem == null)
            {
                return;
            }

            ValidateFieldFromTrigger(formItem, "onChange");

            if (string.IsNullOrEmpty(formItem.Name))
            {
                return;
            }

            foreach (var dependentItem in _formItems.Where(item =>
                         !ReferenceEquals(item, formItem)
                         && item.Dependencies?.Contains(formItem.Name, StringComparer.Ordinal) == true))
            {
                ValidateFieldFromTrigger(dependentItem, null, force: true);
            }
        }

        private void ValidateFieldFromTrigger(IFormItem formItem, string trigger, bool force = false)
        {
            if (_rulesValidator == null || (!force && formItem?.ShouldValidateOn(trigger) != true))
            {
                return;
            }

            var fieldIdentifier = formItem.GetFieldIdentifier();
            _rulesValidator.ClearError(fieldIdentifier);

            if (formItem.ValidateDebounce > 0)
            {
                var cancellationTokenSource = new CancellationTokenSource();
                lock (_pendingRuleValidationLock)
                {
                    if (_pendingRuleValidations.TryGetValue(fieldIdentifier, out var previous))
                    {
                        previous.Cancel();
                    }
                    _pendingRuleValidations[fieldIdentifier] = cancellationTokenSource;
                }

                _ = ValidateFieldWithRulesDebouncedAsync(formItem, fieldIdentifier, trigger, cancellationTokenSource);
                return;
            }

            ValidateFieldWithRules(formItem, fieldIdentifier, trigger);
        }

        private void ValidateFieldWithRules(IFormItem formItem, FieldIdentifier fieldIdentifier, string trigger = null)
        {
            _rulesValidator.ClearError(fieldIdentifier);

            var result = formItem.ValidateFieldWithRules(trigger);

            if (result.Any())
            {
                var errors = new Dictionary<FieldIdentifier, List<string>>
                {
                    [fieldIdentifier] = [.. result.Select(r => r.ErrorMessage)]
                };

                _rulesValidator.DisplayErrors(errors);
            }

            // invoke StateHasChanged to update the form state like error message and IsModified
            InvokeAsync(StateHasChanged);
        }

        private async Task ValidateFieldWithRulesDebouncedAsync(IFormItem formItem, FieldIdentifier fieldIdentifier, string trigger, CancellationTokenSource cancellationTokenSource)
        {
            try
            {
                await Task.Delay(formItem.ValidateDebounce, cancellationTokenSource.Token);
                await InvokeAsync(() =>
                {
                    if (!cancellationTokenSource.IsCancellationRequested && _editContext != null && _formItems.Contains(formItem))
                    {
                        ValidateFieldWithRules(formItem, fieldIdentifier, trigger);
                    }
                });
            }
            catch (OperationCanceledException)
            {
                // A newer field change or component disposal superseded this validation.
            }
            catch (ObjectDisposedException)
            {
                // The form was disposed while the debounce delay was pending.
            }
            finally
            {
                lock (_pendingRuleValidationLock)
                {
                    if (_pendingRuleValidations.TryGetValue(fieldIdentifier, out var pending)
                        && ReferenceEquals(pending, cancellationTokenSource))
                    {
                        _pendingRuleValidations.Remove(fieldIdentifier);
                    }
                }
                cancellationTokenSource.Dispose();
            }
        }

        private void RulesModeOnValidationRequested(object sender, ValidationRequestedEventArgs args)
        {
            _rulesValidator.ClearErrors();

            var errors = new Dictionary<FieldIdentifier, List<string>>();

            foreach (var formItem in _formItems)
            {
                var result = formItem.ValidateFieldWithRules(null);
                if (result.Any())
                {
                    errors[formItem.GetFieldIdentifier()] = [.. result.Select(r => r.ErrorMessage)];
                }
            }

            _rulesValidator.DisplayErrors(errors);
        }

        // When ValidateOnChange is enabled, centralize validation: call EditContext.Validate() on any field change.
        private void ValidateOnChangeOnFieldChanged(object sender, FieldChangedEventArgs args)
        {
            if (!ValidateOnChange || _editContext == null)
                return;

            var formItem = _formItems.FirstOrDefault(item => item.GetFieldIdentifier().Equals(args.FieldIdentifier));
            if (formItem?.ValidateDebounce > 0)
            {
                // RulesModeOnFieldChanged schedules this field's debounced validation.
                // Avoid running EditContext.Validate() here, which would bypass the
                // per-item delay and validate all fields immediately.
                return;
            }

            var ctx = _editContext;
#if NET11_0_OR_GREATER
            var cancellationTokenSource = new CancellationTokenSource();
            Interlocked.Exchange(ref _validateOnChangeCancellationTokenSource, cancellationTokenSource)?.Cancel();
            _ = InvokeAsync(() => ValidateOnChangeAsync(ctx, cancellationTokenSource));
#else
            var guard = _validateGuards.GetOrCreateValue(ctx);

            if (guard._inProgress)
                return;

            try
            {
                guard._inProgress = true;
                ctx.Validate();
            }
            finally
            {
                guard._inProgress = false;
            }
#endif
        }

#if NET11_0_OR_GREATER
        private async Task ValidateOnChangeAsync(EditContext context, CancellationTokenSource cancellationTokenSource)
        {
            try
            {
                if (ValidateOnChange && ReferenceEquals(context, _editContext))
                {
                    await context.ValidateAsync(cancellationTokenSource.Token);
                }
            }
            catch (OperationCanceledException) when (cancellationTokenSource.IsCancellationRequested)
            {
            }
            finally
            {
                Interlocked.CompareExchange(ref _validateOnChangeCancellationTokenSource, null, cancellationTokenSource);
                cancellationTokenSource.Dispose();
            }
        }
#endif

        /// <summary>
        /// Reset all the values in the form
        /// </summary>
        public void Reset()
        {
            _suppressValuesChange = true;
            try
            {
                _formItems.ForEach(item => item.ClearWarnings());
                _controls.ForEach(item => item.Reset());
                BuildEditContext();
            }
            finally
            {
                _suppressValuesChange = false;
            }
        }

        void IForm.AddFormItem(IFormItem formItem)
        {
            _formItems.Add(formItem);
        }

        void IForm.RemoveFormItem(IFormItem formItem)
        {
            _formItems.Remove(formItem);
            var fieldIdentifier = formItem.GetFieldIdentifier();
            lock (_pendingRuleValidationLock)
            {
                if (_pendingRuleValidations.Remove(fieldIdentifier, out var pending))
                {
                    pending.Cancel();
                }
            }
        }

        void IForm.AddControl(IControlValueAccessor valueAccessor)
        {
            this._controls.Add(valueAccessor);
        }

        void IForm.RemoveControl(IControlValueAccessor valueAccessor)
        {
            if (_controls.Contains(valueAccessor))
            {
                this._controls.Remove(valueAccessor);
            }
        }

        /// <summary>
        /// Submit the form. Will trigger validation and either <see cref="OnFinish"/> or <see cref="OnFinishFailed"/>.
        /// </summary>
        /// <remarks>Use <see cref="SubmitAsync(CancellationToken)"/> when asynchronous validation is configured.</remarks>
        public void Submit()
        {
            var isValid = Validate();

            if (isValid)
            {
                if (OnFinish.HasDelegate)
                {
                    OnFinish.InvokeAsync(_editContext);
                }

                OnFinishEvent?.Invoke(this);
            }
            else
            {
                _ = OnInvalidSubmit(_editContext);
            }
        }

        /// <summary>
        /// Submit the form after asynchronous validation. Use this method when the model contains .NET 11 async validation attributes.
        /// </summary>
        /// <param name="cancellationToken">A token used to cancel asynchronous validation.</param>
        public async Task SubmitAsync(CancellationToken cancellationToken = default)
        {
            if (await ValidateAsync(cancellationToken))
            {
                await OnValidSubmit(_editContext);
            }
            else
            {
                await OnInvalidSubmit(_editContext);
            }
        }

        /// <summary>
        /// Execute validation   
        /// </summary>
        /// <remarks>Use <see cref="ValidateAsync(CancellationToken)"/> when asynchronous validation is configured.</remarks>
        /// <returns> return <c>true</c> if all fields are valid </returns>
        public bool Validate()
        {
#if NET11_0_OR_GREATER
#pragma warning disable CS0618
#endif
            var result = _editContext.Validate();
#if NET11_0_OR_GREATER
#pragma warning restore CS0618
#endif

            return result;
        }

        /// <summary>
        /// Execute validation asynchronously. On .NET 11 and later, this awaits async data annotation validation.
        /// </summary>
        /// <param name="cancellationToken">A token used to cancel asynchronous validation.</param>
        /// <returns><c>true</c> if all fields are valid; otherwise, <c>false</c>.</returns>
        public async Task<bool> ValidateAsync(CancellationToken cancellationToken = default)
        {
#if NET11_0_OR_GREATER
            return await _editContext.ValidateAsync(cancellationToken);
#else
            return Validate();
#endif
        }


        /// <summary>
        /// Reset validation
        /// </summary>
        public void ValidationReset() => BuildEditContext();

        /// <summary>
        /// Get the <see cref="EditContext"/> instance inner the form
        /// </summary>
        public EditContext EditContext => _editContext;

        private bool UseLocaleValidateMessage => Locale.DefaultValidateMessages != null;

        bool IForm.UseLocaleValidateMessage => UseLocaleValidateMessage;

        private bool UseRulesValidator => UseLocaleValidateMessage && Validator == null;

        private void BuildEditContext()
        {
            if (_editContext == null)
                return;

            _isModelBuildFromNull = false;

            if (Model == null)
            {
                _model = (TModel)Expression.New(typeof(TModel)).Constructor.Invoke([]);
                _isModelBuildFromNull = true;
            }

            var newContext = new EditContext(Model);
            _lastFieldValues.Clear();
            foreach (var kv in GetEventInfos())
            {
                FieldInfo fieldInfo = kv.Value.fi;
                EventInfo eventInfo = kv.Value.ei;
                if (fieldInfo.GetValue(_editContext) is Delegate mdel)
                {
                    foreach (Delegate del in mdel.GetInvocationList())
                    {
                        eventInfo.RemoveEventHandler(_editContext, del);
                        eventInfo.AddEventHandler(newContext, del);
                    }
                }
            }
            _editContext = newContext;

            // because EditForm's editcontext CascadingValue is fixed,so there need invoke StateHasChanged,
            // otherwise, the child component's(FormItem) EditContext will not update.
            InvokeAsync(StateHasChanged);
        }

        private static BindingFlags AllBindings
        {
            get { return BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance; }
        }

        private static Dictionary<string, (FieldInfo fi, EventInfo ei)> _eventInfos;

        private static Dictionary<string, (FieldInfo fi, EventInfo ei)> GetEventInfos()
        {
            if (_eventInfos is null)
            {
                _eventInfos = [];
                Type contextType = typeof(EditContext);
                foreach (EventInfo eventInfo in contextType.GetEvents(AllBindings))
                {
                    Type declaringType = eventInfo.DeclaringType;
                    FieldInfo fieldInfo = declaringType.GetField(eventInfo.Name, AllBindings);
                    if (fieldInfo is not null)
                    {
                        _eventInfos.Add(eventInfo.Name, (fieldInfo, eventInfo));
                    }
                }
            }
            return _eventInfos;
        }

        /// <summary>
        /// Set validation messages to a specific field.
        /// </summary>
        /// <param name="field">The field name</param>
        /// <param name="errorMessages">The error messages</param>
        public void SetValidationMessages(string field, string[] errorMessages)
        {
            var fieldIdentifier = _editContext.Field(field);
            var formItem = _formItems
              .FirstOrDefault(t => t.GetFieldIdentifier().Equals(fieldIdentifier));

            formItem?.SetValidationMessage(errorMessages);
        }
    }
}
