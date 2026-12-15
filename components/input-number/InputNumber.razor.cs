// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using AntDesign.Core.Helpers;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using OneOf;

namespace AntDesign
{
    /**
    <summary>
    <para>Enter a number within certain range with the mouse or keyboard.</para>

    <h2>When To Use</h2>

    <list type="bullet">
        <item>When a numeric value needs to be provided.</item>
    </list>

    <h3>Types Supported</h3>

    <para><c>sbyte</c>, <c>byte</c>, <c>short</c>, <c>ushort</c>, <c>int</c>, <c>uint</c>, <c>long</c>, <c>ulong</c>, <c>float</c>, <c>double</c>, <c>decimal</c></para>

    <para>Nullable types of the above types are also supported. For example, <c>ushort?</c>, <c>int?</c>, etc.</para>
    </summary>
    */
    [Documentation(DocumentationCategory.Components, DocumentationType.DataEntry, "https://gw.alipayobjects.com/zos/alicdn/XOS8qZ0kU/InputNumber.svg", Title = "InputNumber", SubTitle = "数字输入框")]
    public partial class InputNumber<TValue> : AntInputComponentBase<TValue>
    {
        /// <summary>Whether the input number is disabled.</summary>
        [Parameter]
        public override bool Disabled { get => base.Disabled; set => base.Disabled = value; }

        /// <summary>
        /// Number of decimal places to use for number and display
        /// </summary>
        /// <default value="0"/>
        [Parameter]
        public int Precision { get; set; } = 0;

        /// <summary>
        /// Formatter from number to string for displaying
        /// </summary>
        [Parameter]
        public Func<TValue, string> Formatter { get; set; }

        /// <summary>
        /// Parser to extract number from the formatter
        /// </summary>
        [Parameter]
        public string Format { get; set; }

        /// <summary>
        /// Specifies the value extracted from formatter
        /// </summary>
        [Parameter]
        public Func<string, string> Parser { get; set; }

        /// <summary>
        /// The number to which the current value is increased or decreased with the input arrows. It can be an integer or decimal.
        /// </summary>
        [Parameter]
        public TValue Step
        {
            get
            {
                return _step;
            }
            set
            {
                _step = value;
                NumberFormatInfo nfi = CultureInfo.NumberFormat;
                var stepValue = _step switch
                {
                    float floatStep => InputNumberMath.ToDecimal(floatStep),
                    double doubleStep => InputNumberMath.ToDecimal(doubleStep),
                    _ => Convert.ToDecimal(_step)
                };
                var stepStr = stepValue.ToString(nfi);
                if (stepStr.IndexOf(nfi.NumberDecimalSeparator) > 0)
                    _decimalPlaces = stepStr.Length - stepStr.IndexOf(nfi.NumberDecimalSeparator) - 1;
                else
                    _decimalPlaces = 0;
            }
        }

        /// <summary>
        /// Initial value
        /// </summary>
        [Parameter]
        public TValue DefaultValue
        {
            get => _defaultValue;
            set
            {
                _defaultValue = value;
                _hasDefaultValue = true;
            }
        }

        /// <summary>
        /// Max alloable number
        /// </summary>
        [Parameter]
        public TValue Max { get; set; }

        /// <summary>
        /// Min allowable number
        /// </summary>
        [Parameter]
        public TValue Min { get; set; }

        /// <summary>
        ///  Max length of input
        /// </summary>
        /// <default value="false"/>
        [Parameter]
        public int? MaxLength { get; set; }

        /// <summary>
        /// <summary>
        /// Validation status of the input.
        /// </summary>
        [Parameter]
        public FormValidateStatus Status { get; set; } = FormValidateStatus.Default;

        /// <summary>
        /// Visual variant of the input: outlined, filled, borderless, or underlined.
        /// </summary>
        [Parameter]
        public string Variant { get; set; }

        /// <summary>
        /// Whether to enable keyboard interaction for incrementing and decrementing the value.
        /// </summary>
        [Parameter]
        public bool Keyboard { get; set; } = true;

        /// <summary>
        /// Whether to show the increase and decrease controls.
        /// </summary>
        [Parameter]
        public bool Controls { get; set; } = true;

        /// <summary>Use "spinner" to display decrement and increment controls on opposite sides.</summary>
        [Parameter] public string Mode { get; set; } = "input";
        [Parameter] public bool ReadOnly { get; set; }
        [Parameter] public bool ChangeOnBlur { get; set; } = true;
        [Parameter] public string DecimalSeparator { get; set; }
        [Parameter] public bool AllowClear { get; set; }
        [Parameter] public InputNumberAllowClearOptions AllowClearOptions { get; set; }
        [Parameter] public EventCallback OnClear { get; set; }
        [Parameter] public EventCallback<KeyboardEventArgs> OnPressEnter { get; set; }
        [Parameter] public EventCallback<InputNumberStepEventArgs<TValue>> OnStep { get; set; }
        [Parameter] public IReadOnlyDictionary<string, string> ClassNames { get; set; }
        [Parameter] public IReadOnlyDictionary<string, string> Styles { get; set; }

        private bool Editable => !Disabled && !ReadOnly;
        private string EffectiveVariant => string.IsNullOrWhiteSpace(Variant) ? (FormVariant ?? InputVariant.Outlined).ToString().ToLowerInvariant() : Variant.ToLowerInvariant();
        private bool ShowControls => Controls && Editable;
        private bool Spinner => Mode == "spinner";
        private bool ShowClear => AllowClearOptions != null ? !AllowClearOptions.Disabled : AllowClear;
        private bool HasSuffix => Suffix.Value != null || FormItem?.FeedbackIcon != null;
        private bool CanClear => Editable && !string.IsNullOrEmpty(DisplayValue);
        private bool _cleared;
        protected override void OnValueChange(TValue value)
        {
            if (!EqualityComparer<TValue>.Default.Equals(value, default)) _cleared = false;
            base.OnValueChange(value);
        }

        private string DisplayValue => _inputString ?? (_cleared && EqualityComparer<TValue>.Default.Equals(CurrentValue, default) ? "" : CurrentValueAsString);
        private string Slot(string name, string initial) => SemanticSlots.Class(ClassNames, name, initial);
        private string SlotStyle(string name, string initial = null) => SemanticSlots.Style(Styles, name, initial);
        private string ClearClass => Slot("clear", "ant-input-number-clear-icon"
            + (CanClear ? "" : " ant-input-number-clear-icon-hidden")
            + (HasSuffix ? " ant-input-number-clear-icon-has-suffix" : ""));

        /// <summary>
        /// Custom content for the increase control.
        /// </summary>
        [Parameter]
        public RenderFragment ControlsUpIcon { get; set; }

        /// <summary>
        /// Custom content for the decrease control.
        /// </summary>
        [Parameter]
        public RenderFragment ControlsDownIcon { get; set; }

        /// <summary>
        /// Whether the mouse wheel changes the value while the input is focused.
        /// </summary>
        [Parameter]
        public bool ChangeOnWheel { get; set; }

        /// <summary>
        /// Callback executed when the input value changes
        /// </summary>
        [Parameter]
        public EventCallback<TValue> OnChange { get; set; }

        /// <summary>
        /// Callback executed when the input gains focus
        /// </summary>
        [Parameter]
        public EventCallback<FocusEventArgs> OnFocus { get; set; }

        /// <summary>
        /// Placeholder value
        /// </summary>
        [Parameter]
        public string PlaceHolder { get; set; }

        /// <summary>
        /// Whether to show border
        /// </summary>
        [Parameter]
        public bool Bordered { get; set; } = true;

        /// <summary>
        /// Setting prefix content to the input
        /// </summary>
        [Parameter]
        public OneOf<string, RenderFragment> Prefix { get; set; }

        /// <summary>
        /// Setting suffix content to the input.
        /// </summary>
        [Parameter]
        public OneOf<string, RenderFragment> Suffix { get; set; }

        /// <summary>
        /// The width of the input
        /// </summary>
        [Parameter]
        public string Width { get; set; }

        private static readonly Type _surfaceType = typeof(TValue);

        private static readonly Type[] _smallIntegerType =
        [
            typeof(sbyte),
            typeof(byte),
            typeof(short),
            typeof(ushort),
        ];

        private static readonly Type[] _supportTypes = [
             typeof(sbyte),
             typeof(byte),

             typeof(short),
             typeof(ushort),

             typeof(int),
             typeof(uint),

             typeof(long),
             typeof(ulong),

             typeof(float),
             typeof(double),
             typeof(decimal)
        ];

        private static readonly Dictionary<Type, object> _defaultMaximum = new()
        {
            { typeof(sbyte), sbyte.MaxValue },
            { typeof(byte), byte.MaxValue },

            { typeof(short), short.MaxValue },
            { typeof(ushort), ushort.MaxValue },

            { typeof(int), int.MaxValue },
            { typeof(uint), uint.MaxValue },

            { typeof(long), long.MaxValue },
            { typeof(ulong), ulong.MaxValue },

            { typeof(float), float.PositiveInfinity },
            { typeof(double), double.PositiveInfinity },
            { typeof(decimal), decimal.MaxValue },
        };

        private static readonly Dictionary<Type, object> _defaultMinimum = new()
        {
            { typeof(sbyte), sbyte.MinValue },
            { typeof(byte), byte.MinValue },

            { typeof(short), short.MinValue },
            { typeof(ushort), ushort.MinValue },

            { typeof(int), int.MinValue },
            { typeof(uint), uint.MinValue },

            { typeof(long), long.MinValue },
            { typeof(ulong), ulong.MinValue },

            { typeof(float), float.NegativeInfinity},
            { typeof(double), double.NegativeInfinity },
            { typeof(decimal), decimal.MinValue },
        };

        private static readonly Type[] _floatTypes = [typeof(float), typeof(double), typeof(decimal)];

        private readonly bool _isNullable;
        private readonly int _interval = 200;

        private readonly Func<TValue, TValue, TValue> _increaseFunc;
        private readonly Func<TValue, TValue, TValue> _decreaseFunc;
        private readonly Func<TValue, TValue, bool> _greaterThanFunc;
        private readonly Func<TValue, TValue, bool> _equalToFunc;
        private readonly Func<TValue, int, TValue> _roundFunc;

        private CancellationTokenSource _stepSource;

        private Func<string, TValue, TValue> _parseFunc;
        private Func<TValue, string, string> _toStringFunc;

        private string _inputString;
        private bool _focused;
        private bool _hasDefaultValue;
        private int? _decimalPlaces;
        private TValue _step;
        private TValue _defaultValue;

        private const string PrefixCls = "ant-input-number";
        private readonly string _inputNumberMode = "numeric";

        private bool IsIncreaseDisabled => !(_isNullable && Value == null) && !_greaterThanFunc(Max, Value);
        private bool IsDecreaseDisabled => !(_isNullable && Value == null) && !_greaterThanFunc(Value, Min);

        private string WidthStyle => Width is { Length: > 0 } ? $"width:{(CssSizeLength)Width};" : "";

        public InputNumber()
        {
            _isNullable = _surfaceType.IsGenericType && _surfaceType.GetGenericTypeDefinition() == typeof(Nullable<>);
            var underlyingType = _isNullable ? Nullable.GetUnderlyingType(_surfaceType) : _surfaceType;
            if (!_supportTypes.Contains(underlyingType))
            {
                throw new NotSupportedException("InputNumber supports only numeric types.");
            }

            //递增与递减 Increment and decrement
            ParameterExpression piValue = Expression.Parameter(_surfaceType, "value");
            ParameterExpression piStep = Expression.Parameter(_surfaceType, "step");
            Expression<Func<TValue, TValue, TValue>> fexpAdd;
            Expression<Func<TValue, TValue, TValue>> fexpSubtract;
            if (_smallIntegerType.Contains(underlyingType))
            {
                fexpAdd = Expression.Lambda<Func<TValue, TValue, TValue>>(Expression.ConvertChecked(Expression.AddChecked(Expression.Convert(piValue, typeof(int)), Expression.Convert(piStep, typeof(int))), _surfaceType), piValue, piStep);
                fexpSubtract = Expression.Lambda<Func<TValue, TValue, TValue>>(Expression.ConvertChecked(Expression.SubtractChecked(Expression.Convert(piValue, typeof(int)), Expression.Convert(piStep, typeof(int))), _surfaceType), piValue, piStep);
            }
            else
            {
                fexpAdd = Expression.Lambda<Func<TValue, TValue, TValue>>(Expression.AddChecked(piValue, piStep), piValue, piStep);
                fexpSubtract = Expression.Lambda<Func<TValue, TValue, TValue>>(Expression.SubtractChecked(piValue, piStep), piValue, piStep);
            }
            _increaseFunc = fexpAdd.Compile();
            _decreaseFunc = fexpSubtract.Compile();

            //数字比较 Digital comparison
            ParameterExpression piLeft = Expression.Parameter(_surfaceType, "left");
            ParameterExpression piRight = Expression.Parameter(_surfaceType, "right");
            var fexpGreaterThan = Expression.Lambda<Func<TValue, TValue, bool>>(Expression.GreaterThan(piLeft, piRight), piLeft, piRight);
            _greaterThanFunc = fexpGreaterThan.Compile();
            var fexpEqualTo = Expression.Lambda<Func<TValue, TValue, bool>>(Expression.Equal(piLeft, piRight), piLeft, piRight);
            _equalToFunc = fexpEqualTo.Compile();

            //四舍五入 rounding
            if (_floatTypes.Contains(underlyingType))
            {
                ParameterExpression num = Expression.Parameter(_surfaceType, "num");
                ParameterExpression decimalPlaces = Expression.Parameter(typeof(int), "decimalPlaces");
                MethodCallExpression expRound = Expression.Call(null, typeof(InputNumberMath).GetMethod(nameof(InputNumberMath.Round), [_surfaceType, typeof(int)]), num, decimalPlaces);
                var lambdaRound = Expression.Lambda<Func<TValue, int, TValue>>(expRound, num, decimalPlaces);
                _roundFunc = lambdaRound.Compile();
                _inputNumberMode = "decimal";
            }

            if (_defaultMaximum.TryGetValue(underlyingType, out var maxVal)) Max = (TValue)maxVal;
            if (_defaultMinimum.TryGetValue(underlyingType, out var minVal)) Min = (TValue)minVal;

            _step = (TValue)Convert.ChangeType(1, underlyingType);
        }

        protected override void OnInitialized()
        {
            base.OnInitialized();

            // 数字解析 Digital analysis
            ParameterExpression input = Expression.Parameter(typeof(string), "input");
            ParameterExpression defaultValue = Expression.Parameter(typeof(TValue), "defaultValue");
            MethodCallExpression inputParse = Expression.Call(null, typeof(InputNumberMath).GetMethod(nameof(InputNumberMath.Parse), [typeof(string), typeof(TValue), typeof(CultureInfo)]), input, defaultValue, Expression.Constant(CultureInfo));
            var lambdaParse = Expression.Lambda<Func<string, TValue, TValue>>(inputParse, input, defaultValue);
            _parseFunc = lambdaParse.Compile();

            //格式化 format
            ParameterExpression format = Expression.Parameter(typeof(string), "format");
            ParameterExpression value = Expression.Parameter(_surfaceType, "value");
            Expression expValue;
            if (_isNullable)
                expValue = Expression.Property(value, "Value");
            else
                expValue = value;
            MethodCallExpression expToString = Expression.Call(expValue, expValue.Type.GetMethod("ToString", [typeof(string), typeof(IFormatProvider)]), format, Expression.Constant(CultureInfo));
            var lambdaToString = Expression.Lambda<Func<TValue, string, string>>(expToString, value, format);
            _toStringFunc = lambdaToString.Compile();

            SetClass();

            if (_hasDefaultValue && EqualityComparer<TValue>.Default.Equals(Value, default))
            {
                CurrentValue = _defaultValue;
            }
        }

        /// <summary>
        /// Always return true, if input string is invalid, result = default, if input string is null or empty, result = DefaultValue
        /// </summary>
        /// <param name="value"></param>
        /// <param name="result"></param>
        /// <param name="validationErrorMessage"></param>
        /// <returns></returns>
        protected override bool TryParseValueFromString(string value, out TValue result, out string validationErrorMessage)
        {
            validationErrorMessage = null;

            //if (Parser is null && !Regex.IsMatch(value, @"^[+-]?\d*[.,]?\d*$"))
            //{
            //    result = Value;
            //    return true;
            //}

            if (value == "-" || value == "+")
            {
                value = "0";
            }
            if (string.IsNullOrWhiteSpace(value))
            {
                result = default;
            }
            else
            {
                if (Parser is not null)
                    result = _parseFunc(Parser(value), Value);
                else if (!string.IsNullOrEmpty(DecimalSeparator))
                    result = _parseFunc(value.Replace(DecimalSeparator, CultureInfo.NumberFormat.NumberDecimalSeparator), Value);
                else
                    result = _parseFunc(value, Value);
            }
            return true;
        }

        private void SetClass()
        {
            ClassMapper
                .Add(PrefixCls)
                .If("ant-input-number-mode-input", () => !Spinner)
                .If("ant-input-number-mode-spinner", () => Spinner)
                .If("ant-input-number-readonly", () => ReadOnly)
                .Add("css-var-root")
                .Add("ant-input-number-css-var")
                .If("ant-input-number-outlined", () => Bordered && EffectiveVariant == "outlined")
                .If("ant-input-number-filled", () => Bordered && EffectiveVariant == "filled")
                .If("ant-input-number-underlined", () => Bordered && EffectiveVariant == "underlined")
                .If($"{PrefixCls}-lg", () => Size == InputSize.Large)
                .If($"{PrefixCls}-sm", () => Size == InputSize.Small)
                .If($"{PrefixCls}-focused", () => _focused)
                .If($"{PrefixCls}-disabled", () => this.Disabled)
                .If($"{PrefixCls}-borderless", () => !Bordered || EffectiveVariant == "borderless")
                .If($"{PrefixCls}-in-form-item", () => FormItem is not null)
                .GetIf(() => $"{PrefixCls}-status-{(Status != FormValidateStatus.Default ? Status : FormItem?.ValidateStatus ?? FormValidateStatus.Default).ToString().ToLowerInvariant()}", () => Status != FormValidateStatus.Default || FormItem is { ValidateStatus: not FormValidateStatus.Default })
                .If($"{PrefixCls}-rtl", () => RTL);
        }

        #region Value Increase and Decrease Methods

        /// <summary>
        /// Get initial value when current value is null.
        /// </summary>
        /// <param name="isIncrease">True when clicking up button, false when clicking down button</param>
        /// <returns>
        /// <para>When clicking up button (+): use Min if set, otherwise 0</para>
        /// <para>When clicking down button (-): use Max if set, otherwise 0</para>
        /// </returns>
        private TValue GetInitialValue(bool isIncrease)
        {
            var defaultType = Nullable.GetUnderlyingType(_surfaceType);
            var defaultMin = (TValue)_defaultMinimum[defaultType];
            var defaultMax = (TValue)_defaultMaximum[defaultType];

            if (isIncrease)
            {
                return !_equalToFunc(Min, defaultMin) && Min != null ? Min : (TValue)Convert.ChangeType(0, defaultType);
            }

            return !_equalToFunc(Max, defaultMax) && Max != null ? Max : (TValue)Convert.ChangeType(0, defaultType);
        }

        private async Task StepAsync(bool up, string emitter, bool accelerated)
        {
            if (!Editable || (up ? IsIncreaseDisabled : IsDecreaseDisabled)) return;
            _inputString = null;
            _cleared = false;
            var offset = _step;
            TValue next;
            try
            {
                if (accelerated)
                {
                    for (int i = 1; i < 10; i++) offset = _increaseFunc(offset, _step);
                }
                next = _isNullable && Value == null ? GetInitialValue(up)
                    : up ? _increaseFunc(Value, offset) : _decreaseFunc(Value, offset);
            }
            catch (OverflowException)
            {
                next = up ? Max : Min;
            }
            await ChangeValueAsync(next);
            if (OnStep.HasDelegate)
            {
                await OnStep.InvokeAsync(new InputNumberStepEventArgs<TValue>
                {
                    Value = CurrentValue,
                    Offset = offset,
                    Type = up ? "up" : "down",
                    Emitter = emitter
                });
            }
        }

        private async Task BeginStep(bool up, MouseEventArgs args)
        {
            if (!ShowControls || (up ? IsIncreaseDisabled : IsDecreaseDisabled)) return;
            StopStep();
            _stepSource = new CancellationTokenSource();
            var token = _stepSource.Token;
            await SetFocus();
            await StepAsync(up, "handler", args.ShiftKey);
            if (!token.IsCancellationRequested) _ = RepeatStep(up, args.ShiftKey, token);
        }

        private async Task RepeatStep(bool up, bool accelerated, CancellationToken token)
        {
            try
            {
                await Task.Delay(600, token);
                while (!token.IsCancellationRequested && ShowControls && !(up ? IsIncreaseDisabled : IsDecreaseDisabled))
                {
                    await StepAsync(up, "handler", accelerated);
                    if (token.IsCancellationRequested) return;
                    StateHasChanged();
                    await Task.Delay(_interval, token);
                }
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        }

        private void StopStep()
        {
            _stepSource?.Cancel();
            _stepSource?.Dispose();
            _stepSource = null;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) StopStep();
            base.Dispose(disposing);
        }

        private async Task OnKeyDown(KeyboardEventArgs e)
        {
            if (!Editable) return;
            if (e.Key == "Enter")
            {
                if (_inputString != null) await CommitInput(_inputString, true);
                await OnPressEnter.InvokeAsync(e);
            }
            else if (Keyboard && (e.Key == "ArrowUp" || e.Key == "ArrowDown"))
            {
                await StepAsync(e.Key == "ArrowUp", "keydown", e.ShiftKey);
            }
        }

        private Task OnWheel(WheelEventArgs e) => ChangeOnWheel && _focused && e.DeltaY != 0
            ? StepAsync(e.DeltaY < 0, "wheel", e.ShiftKey) : Task.CompletedTask;

        #endregion Value Increase and Decrease Methods

        private async Task SetFocus()
        {
            _focused = true;
            await FocusAsync(Ref);
        }

        /// <summary>
        /// Focuses the input and optionally positions or selects its text cursor.
        /// </summary>
        /// <param name="behavior">Cursor behavior when the input receives focus.</param>
        /// <param name="preventScroll">Whether to prevent the page from scrolling to the input.</param>
        public async Task Focus(FocusBehavior behavior = FocusBehavior.FocusAtLast, bool preventScroll = false)
        {
            if (Disabled)
            {
                return;
            }

            if (behavior == FocusBehavior.FocusAndClear && Editable)
            {
                await ChangeValueAsync(default);
                _inputString = null;
                behavior = FocusBehavior.FocusAtLast;
            }

            _focused = true;
            await FocusAsync(Ref, behavior, preventScroll);
            StateHasChanged();
        }

        /// <summary>
        /// Removes focus from the input.
        /// </summary>
        public async Task Blur()
        {
            await BlurAsync(Ref);
            _focused = false;
            StateHasChanged();
        }

        private async Task OnInput(ChangeEventArgs args)
        {
            if (!Editable) return;
            _inputString = args.Value?.ToString();
            if (_inputString is "-" or "+") return;
            TryParseValueFromString(_inputString, out var parsed, out _);
            // Keep intermediate text (e.g. "1.") and defer range clamping until a commit.
            if (!_greaterThanFunc(parsed, Max) && !_greaterThanFunc(Min, parsed))
                await ChangeValueAsync(parsed);
        }

        private async Task ClearInput()
        {
            if (!CanClear) return;
            StopStep();
            _inputString = null;
            _cleared = true;
            await SetFocus();
            var previous = CurrentValue;
            CurrentValue = default;
            if (!EqualityComparer<TValue>.Default.Equals(previous, CurrentValue))
                await OnChange.InvokeAsync(CurrentValue);
            await OnClear.InvokeAsync();
        }

        private async Task OnFocusAsync(FocusEventArgs args)
        {
            _focused = true;
            CurrentValue = Value;

            if (OnFocus.HasDelegate)
            {
                await OnFocus.InvokeAsync(args);
            }
        }

        private async Task OnBlurAsync()
        {
            _focused = false;
            if (_inputString != null) await CommitInput(_inputString);
        }

        private Task CommitInput(string text) => CommitInput(text, ChangeOnBlur);

        private Task CommitInput(string text, bool flush)
        {
            _inputString = null;
            if (!Editable || !flush) return Task.CompletedTask;
            TryParseValueFromString(text, out var parsed, out _);
            return ChangeValueAsync(parsed);
        }

        private async Task ChangeValueAsync(TValue value)
        {
            var previous = CurrentValue;
            _cleared = false;
            if (_greaterThanFunc(value, Max))
                value = Max;
            else if (_greaterThanFunc(Min, value))
                value = Min;
            if (_roundFunc == null)
            {
                CurrentValue = value;
            }
            else
            {
                if (Precision > 0 || _decimalPlaces > 0)
                {
                    var round = Precision > 0 ? Precision : _decimalPlaces.Value;
                    CurrentValue = _roundFunc(value, round);
                }
                else
                {
                    CurrentValue = value;
                }
            }
            if (OnChange.HasDelegate && !EqualityComparer<TValue>.Default.Equals(previous, CurrentValue))
            {
                await OnChange.InvokeAsync(CurrentValue);
            }
        }

        private string GetIconClass(string direction)
        {
            string cls;
            if (direction == "up")
            {
                cls = $"ant-input-number-action ant-input-number-action-up " + (IsIncreaseDisabled ? "ant-input-number-action-up-disabled" : string.Empty);
            }
            else
            {
                cls = $"ant-input-number-action ant-input-number-action-down " + (IsDecreaseDisabled ? "ant-input-number-action-down-disabled" : string.Empty);
            }

            return cls;
        }

        protected override string FormatValueAsString(TValue value)
        {
            if (Formatter != null)
            {
                return Formatter(value);
            }
            else if (Format is { Length: > 0 })
            {
                return Formatter<TValue>.Format(value, Format);
            }

            if (EqualityComparer<TValue>.Default.Equals(value, default))
            {
                return default(TValue)?.ToString();
            }

            if (Precision > 0 || _decimalPlaces > 0)
            {
                var nN = "n" + (Precision > 0 ? Precision : _decimalPlaces.Value);
                if (!string.IsNullOrEmpty(DecimalSeparator))
                    return FormatDecimal(value, "F" + nN.Substring(1));
                return _toStringFunc(value, nN);
            }

            return FormatDecimal(value, null);
        }

        private string FormatDecimal(TValue value, string format)
        {
            var text = _toStringFunc(value, format);
            return string.IsNullOrEmpty(DecimalSeparator) ? text
                : text.Replace(CultureInfo.NumberFormat.NumberDecimalSeparator, DecimalSeparator);
        }
    }
}
