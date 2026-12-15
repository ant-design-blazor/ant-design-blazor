// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using AntDesign.JsInterop;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace AntDesign
{
    public enum SliderOrientation { Horizontal, Vertical }

    /**
    <summary>
    <para>A Slider component for displaying current value and intervals in range.</para>

    <h2>When To Use</h2>

    <para>To input a value in a range.</para>
    </summary>
    <seealso cref="SliderMark"/>
    */
    [Documentation(DocumentationCategory.Components, DocumentationType.DataEntry, "https://gw.alipayobjects.com/zos/alicdn/HZ3meFc6W/Silder.svg", Title = "Slider", SubTitle = "滑动输入条")]
    public partial class Slider<TValue> : AntInputComponentBase<TValue>
    {
        /// <summary>Whether the slider is disabled.</summary>
        [Parameter]
        public override bool Disabled { get => base.Disabled; set => base.Disabled = value; }

        private const string PreFixCls = "ant-slider";
        [Inject]
        private IDomEventListener DomEventListener { get; set; }


        /// <summary>
        /// The default value of slider. Use a double for a single handle, a tuple for two range handles, or a double array for multiple range handles.
        /// </summary>
        [Parameter]
        public TValue DefaultValue { get; set; }

        /// <summary>
        /// <summary>
        /// Whether the range track can be dragged as a whole while preserving its width.
        /// </summary>
        [Parameter]
        public bool DraggableTrack { get; set; }

        /// <summary>Allow adding range handles by clicking the slider and removing focused handles with Delete or Backspace, or by dragging them outside the slider.</summary>
        [Parameter]
        public bool Editable { get; set; }

        /// <summary>Minimum number of handles when <see cref="Editable"/> is enabled.</summary>
        [Parameter]
        public int MinCount { get; set; } = 0;

        /// <summary>Maximum number of handles when <see cref="Editable"/> is enabled; zero means unlimited.</summary>
        [Parameter]
        public int MaxCount { get; set; }

        /// <summary>Disable individual handles when using a range value.</summary>
        [Parameter]
        public bool[] DisabledHandles { get; set; }

        /// <summary>
        /// Display a dot at each step.
        /// </summary>
        [Parameter]
        public bool Dots { get; set; }

        /// <summary>
        /// Make effect when <see cref="Marks"/> not null, true means containment and false means coordinative
        /// </summary>
        /// <default value="true"/>
        [Parameter]
        public bool Included { get; set; } = true;

        /// <summary>
        /// Tick mark of Slider
        /// </summary>
        [Parameter]
        public SliderMark[] Marks { get; set; }

        /// <summary>
        /// The maximum value the slider can slide to
        /// </summary>
        /// <default value="100"/>
        [Parameter]
        public double Max { get; set; } = 100;

        /// <summary>
        /// The minimum value the slider can slide to
        /// </summary>
        /// <default value="0"/>
        [Parameter]
        public double Min { get; set; } = 0;

        private double MinMaxDelta => Max - Min;

        /// <summary>
        /// Range mode, supporting tuple values for two handles and double arrays for multiple handles.
        /// </summary>
        private bool? _range;

        /// <summary>
        /// If the slider is a range slider or not. Determined by type of <c>TValue</c>
        /// </summary>
        public bool Range
        {
            get
            {
                if (_range == null)
                {
                    Type type = typeof(TValue);
                    Type doubleType = typeof(double);
                    Type tupleDoubleType = typeof((double, double));
                    if (type == doubleType)
                    {
                        _range = false;
                    }
                    else if (type == tupleDoubleType)
                    {
                        _range = true;
                    }
                    else if (type == typeof(double[]))
                    {
                        _range = true;
                    }
                    else
                    {
                        throw new ArgumentOutOfRangeException($"Type argument of Slider should be one of {doubleType}, {tupleDoubleType}, or double[]");
                    }
                }
                return _range.Value;
            }
        }


        [Parameter] public bool Reverse { get; set; }
        [Parameter] public bool Keyboard { get; set; } = true;
        [Parameter] public double? StartPoint { get; set; }
        [Parameter] public SliderOrientation? Orientation { get; set; }
        [Parameter] public bool Vertical
        {
            get => Orientation.HasValue ? Orientation == SliderOrientation.Vertical : _vertical;
            set => _vertical = value;
        }

        /// <summary>Raised on pointer release or navigation key release.</summary>
        [Parameter] public EventCallback<TValue> OnChangeComplete { get; set; }

        private double? _step = 1;

        private int _precision;

        /// <summary>
        /// The granularity the slider can step through values. Must greater than 0, and be divided by (<see cref="Max"/> - <see cref="Min"/>). When <see cref="Marks"/> is not null, <see cref="Step"/> can be null.
        /// </summary>
        [Parameter]
        public double? Step
        {
            get { return _step; }
            set
            {
                _step = value;
                //no need to evaluate if no tooltip
                if (_step != null && _isTipFormatterDefault)
                {
                    char separator = CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator[0];
                    string[] number = _step.ToString().Split(separator);
                    if (number.Length > 1)
                    {
                        _precision = number[1].Length;
                        _tipFormatter = (d) => string.Format(CultureInfo.CurrentCulture, "{0:N02}", Math.Round(d, _precision));
                    }
                }
            }
        }

        /// <summary>
        /// Callback executed when the interaction completes.
        /// </summary>
        [Parameter]
        public EventCallback<TValue> OnAfterChange { get; set; }

        /// <summary>
        /// Callback executed when the user changes the slider's value.
        /// </summary>
        [Parameter]
        public EventCallback<TValue> OnChange { get; set; }

        /// <summary>
        /// Whether markers should have tooltips or not
        /// </summary>
        /// <default value="true"/>
        [Parameter]
        public bool HasTooltip { get; set; } = true;

        /// <summary>Customize class names for Slider semantic elements.</summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> ClassNames { get; set; }

        /// <summary>Customize inline styles for Slider semantic elements.</summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> Styles { get; set; }

        private bool _isTipFormatterDefault = true;

        private Func<double, string> _tipFormatter = (d) => d.ToString(LocaleProvider.CurrentLocale.CurrentCulture);

        /// <summary>
        /// Method to get display value for tooltip. Will pass slider value and get string for display back
        /// </summary>
        /// <default value="(value) => value.ToString()"/>
        [Parameter]
        public Func<double, string> TipFormatter
        {
            get { return _tipFormatter; }
            set
            {
                _tipFormatter = value;
                _isTipFormatterDefault = false;
            }
        }

        /// <summary>
        /// Set Tooltip display position. See <see cref="Tooltip"/> for more information
        /// </summary>
        /// <default value="Right for vertical. Top for horizontal"/>

        [Parameter] public Placement TooltipPlacement
        {
            get => _tooltipPlacement ?? (Vertical ? Placement.Right : Placement.Top);
            set => _tooltipPlacement = value;
        }

        [Parameter] public bool TooltipVisible { get; set; }
        /// <summary>Allow the tooltip to flip at the edge of the visible area.</summary>
        [Parameter] public bool TooltipAutoAdjustOverflow { get; set; } = true;
        /// <summary>Supply a Func&lt;ElementReference, ElementReference&gt; to resolve the tooltip container.</summary>
        [Parameter] public object GetTooltipPopupContainer { get; set; }

        internal string SemanticClass(string slot, string baseClass)
        {
            if (ClassNames == null || !ClassNames.TryGetValue(slot, out var customClass) || string.IsNullOrWhiteSpace(customClass))
                return baseClass;
            return string.IsNullOrWhiteSpace(baseClass) ? customClass : $"{baseClass} {customClass}";
        }

        internal string SemanticStyle(string slot, string baseStyle = null)
        {
            var customStyle = Styles != null && Styles.TryGetValue(slot, out var value) ? value : null;
            if (string.IsNullOrWhiteSpace(baseStyle)) return customStyle;
            if (string.IsNullOrWhiteSpace(customStyle)) return baseStyle;
            return $"{baseStyle.Trim().TrimEnd(';')}; {customStyle}";
        }

        private void ValidateParameter()
        {
            if (Step == null && Marks == null)
            {
                throw new ArgumentOutOfRangeException(nameof(Step), $"{nameof(Step)} can only be null when {nameof(Marks)} is not null.");
            }

            if (Step <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(Step), "Must greater than 0.");
            }

            var minMaxStepComparison = (Max - Min) / Step % 1;
            if (Step != null && (minMaxStepComparison < 0 || minMaxStepComparison >= 0.1))
            {
                throw new ArgumentOutOfRangeException(nameof(Step), $"Must be divided by ({Max} - {Min}).");
            }
        }

        private static readonly string[] NavigationKeys =
            { "ArrowLeft", "ArrowRight", "ArrowUp", "ArrowDown", "Home", "End", "PageUp", "PageDown" };

        private bool _hasValue;
        private bool _keyboardBound;
        private bool _initialized;
        private bool _vertical;
        private Placement? _tooltipPlacement;
        private double[] _values = Array.Empty<double>();
        private long? _pointer;
        private int _active;
        private double _startX, _startY;
        private HtmlElement _bounds;
        private Task _pointerStart = Task.CompletedTask;
        private Task<HtmlElement> _measurement;
        private readonly List<ForwardRef> _handles = new();
        private int _focusedIndex;
        private double[] _dragValues;
        private double _dragStart;
        private bool _delete;
        private bool MultiValue => typeof(TValue) == typeof(double[]);
        private bool Reversed => Reverse ^ (!Vertical && RTL);
        private string Edge => Vertical ? (Reversed ? "top" : "bottom") : (Reversed ? "right" : "left");
        private string Transform => Vertical ? (Reversed ? "translateY(-50%)" : "translateY(50%)")
            : (Reversed ? "translateX(50%)" : "translateX(-50%)");
        private bool IsHandleDisabled(int i) => Disabled || (DisabledHandles != null && i < DisabledHandles.Length && DisabledHandles[i]);
        private bool CanEdit => Editable && MultiValue && !DraggableTrack && DisabledHandles?.Any(x => x) != true;
        private bool CanRemove => CanEdit && _values.Length > MinCount;
        private int TrackCount => Range ? _values.Length - 1 : 1;
        private double TrackStart => Range ? _values[0] : Math.Min(StartPoint ?? Min, _values[0]);
        private double TrackEnd => Range ? _values[^1] : Math.Max(StartPoint ?? Min, _values[0]);
        private string Percent(double value) => (MinMaxDelta == 0 ? 0 : value / MinMaxDelta).ToString("0.######%", CultureInfo.InvariantCulture);
        private string TrackStyle(double start, double end) =>
            $"{Edge}: {Percent(start - Min)}; {(Vertical ? "height" : "width")}: {Percent(end - start)};";
        private string HandleClass(int i) => SemanticClass("handle", "ant-slider-handle"
            + (Range ? $" ant-slider-handle-{i + 1}" : "")
            + (IsHandleDisabled(i) && Range ? " ant-slider-handle-disabled" : "")
            + (_delete && i == _active ? " ant-slider-handle-dragging-delete" : ""));
        private bool IsActiveMark(double value) => Included && _values.Length > 0
            ? value >= TrackStart && value <= TrackEnd : _values.Contains(value);

        private IEnumerable<double> DotValues()
        {
            var dots = new SortedSet<double>(Marks?.Select(mark => mark.Key) ?? Enumerable.Empty<double>());
            if (Dots && Step is double step)
            {
                for (var i = 0; i <= Math.Round(MinMaxDelta / step); i++)
                    dots.Add(Math.Round(Min + i * step, 12));
            }
            return dots;
        }

        /// <summary>The active value. Range handles are ordered from minimum to maximum.</summary>
        [Parameter]
        public override sealed TValue Value
        {
            get => base.Value;
            set
            {
                if (value is double[] many && !many.SequenceEqual(many.OrderBy(x => x)))
                    value = (TValue)(object)many.OrderBy(x => x).ToArray();
                else if (value is ValueTuple<double, double> pair && pair.Item1 > pair.Item2)
                    value = (TValue)(object)(pair.Item2, pair.Item1);
                base.Value = value;
            }
        }

        public override Task SetParametersAsync(ParameterView parameters)
        {
            _hasValue = parameters.TryGetValue<TValue>(nameof(Value), out _);
            return base.SetParametersAsync(parameters);
        }

        protected override void OnParametersSet()
        {
            base.OnParametersSet();
            ValidateParameter();
            if (!_initialized && !_hasValue && string.IsNullOrEmpty(FormItem?.Name))
                Value = DefaultValue;

            _initialized = true;
            SyncValues(Value);
            if (Disabled && _pointer.HasValue) EndDrag();
            ClassMapper.Clear()
                .Add(PreFixCls)
                .If($"{PreFixCls}-disabled", () => Disabled)
                .If($"{PreFixCls}-horizontal", () => !Vertical)
                .If($"{PreFixCls}-vertical", () => Vertical)
                .If($"{PreFixCls}-with-marks", () => Marks != null)
                .If($"{PreFixCls}-rtl", () => RTL);
        }

        protected override void OnValueChange(TValue value)
        {
            base.OnValueChange(value);
            if (_initialized) SyncValues(value);
        }

        private void SyncValues(TValue value)
        {
            _values = value switch
            {
                double single => new[] { Snap(single) },
                ValueTuple<double, double> pair => new[] { Snap(pair.Item1), Snap(pair.Item2) },
                double[] many => many.Select(Snap).ToArray(),
                _ when MultiValue => new[] { Min, Min },
                _ => throw new ArgumentException("Slider requires double, (double, double), or double[].")
            };
            if (_handles.Count > _values.Length) _handles.RemoveRange(_values.Length, _handles.Count - _values.Length);
        }

        private ForwardRef HandleRef(int index, ForwardRef reference = null)
        {
            while (_handles.Count <= index) _handles.Add(new ForwardRef());
            if (reference != null) _handles[index] = reference;
            return _handles[index];
        }

        /// <summary>Focus the first enabled handle, or a specific handle by index.</summary>
        public Task Focus(int? index = null)
        {
            var target = index ?? 0;
            if (index == null)
                while (target >= 0 && target < _values.Length && IsHandleDisabled(target)) target++;
            return target >= 0 && target < _values.Length && target < _handles.Count && !IsHandleDisabled(target)
                ? FocusAsync(_handles[target].Current, preventScroll: true) : Task.CompletedTask;
        }

        /// <summary>Remove focus from the active handle.</summary>
        public Task Blur() => _focusedIndex < _handles.Count
            ? BlurAsync(_handles[_focusedIndex].Current) : Task.CompletedTask;

        private double Snap(double value)
        {
            value = Math.Max(Min, Math.Min(Max, value));
            double snapped = Min;
            if (Step is double step && step > 0)
            {
                var steps = Math.Round((value - Min) / step, MidpointRounding.AwayFromZero);
                snapped = Math.Round(Min + steps * step, 12);
            }
            if (Math.Abs(value - Max) < Math.Abs(value - snapped)) snapped = Max;
            if (Marks != null)
                foreach (var mark in Marks)
                    if (mark.Key >= Min && mark.Key <= Max && Math.Abs(value - mark.Key) <= Math.Abs(value - snapped))
                        snapped = mark.Key;
            return Math.Max(Min, Math.Min(Max, snapped));
        }

        private async Task UpdateAsync(double[] values)
        {
            Array.Sort(values);
            if (_values.SequenceEqual(values)) return;
            CurrentValue = MultiValue ? (TValue)(object)values : Range
                ? (TValue)(object)(values[0], values[1]) : (TValue)(object)values[0];
            await OnChange.InvokeAsync(CurrentValue);
            StateHasChanged();
        }

        private async Task SetHandleAsync(int index, double value)
        {
            if (index < 0 || index >= _values.Length || IsHandleDisabled(index)) return;
            var values = _values.ToArray();
            if (DisabledHandles?.Any(x => x) == true)
            {
                if (index > 0) value = Math.Max(value, values[index - 1]);
                if (index + 1 < values.Length) value = Math.Min(value, values[index + 1]);
            }
            values[index] = Snap(value);
            if (_pointer.HasValue && _active >= 0 && _active < values.Length)
            {
                while (_active > 0 && values[_active - 1] > values[index]) --_active;
                while (_active + 1 < values.Length && values[_active + 1] < values[index]) ++_active;
            }
            await UpdateAsync(values);
        }

        private async Task CompleteAsync()
        {
            await OnChangeComplete.InvokeAsync(CurrentValue);
            await OnAfterChange.InvokeAsync(CurrentValue);
        }

        private double NextStep(double value, int direction)
        {
            var next = direction > 0 ? Max : Min;
            if (Step is double step)
            {
                var units = Math.Round((value - Min) / step, 10);
                var index = direction > 0 ? Math.Floor(units) + 1 : Math.Ceiling(units) - 1;
                next = Snap(Math.Round(Min + index * step, 12));
            }
            if (Marks != null)
                foreach (var mark in Marks)
                    if ((mark.Key - value) * direction > 0 && (next - mark.Key) * direction > 0)
                        next = mark.Key;
            return next;
        }

        private async Task HandleKeyDown(KeyboardEventArgs e, int index)
        {
            if (!Keyboard || IsHandleDisabled(index) || index >= _values.Length) return;
            if (CanRemove && e.Key is "Backspace" or "Delete")
            {
                await UpdateAsync(_values.Where((_, i) => i != index).ToArray());
                await CompleteAsync();
                return;
            }
            var current = _values[index];
            var next = e.Key switch
            {
                "Home" => Min,
                "End" => Max,
                "ArrowLeft" => NextStep(current, Reversed ? 1 : -1),
                "ArrowRight" => NextStep(current, Reversed ? -1 : 1),
                "ArrowUp" => NextStep(current, Vertical && Reversed ? -1 : 1),
                "ArrowDown" => NextStep(current, Vertical && Reversed ? 1 : -1),
                "PageUp" => NextStep(NextStep(current, 1), 1),
                "PageDown" => NextStep(NextStep(current, -1), -1),
                _ => current
            };
            if (next != current) await SetHandleAsync(index, next);
        }

        private Task HandleKeyUp(KeyboardEventArgs e, int index) =>
            Keyboard && !IsHandleDisabled(index) && NavigationKeys.Contains(e.Key) ? CompleteAsync() : Task.CompletedTask;

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);
            if (firstRender)
            {
                DomEventListener.AddShared<JsonElement>("window", "pointermove", OnPointerMove);
                DomEventListener.AddShared<JsonElement>("window", "pointerup", OnPointerUp);
                DomEventListener.AddShared<JsonElement>("window", "pointercancel", OnPointerCancel);
            }
            if (_keyboardBound != (Keyboard && !Disabled))
            {
                _keyboardBound = Keyboard && !Disabled;
                if (_keyboardBound) await JsInvokeAsync(JSInteropConstants.AddPreventKeys, Ref, NavigationKeys);
                else await JsInvokeAsync(JSInteropConstants.RemovePreventKeys, Ref);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (_keyboardBound) _ = JsInvokeAsync(JSInteropConstants.RemovePreventKeys, Ref);
            DomEventListener?.Dispose();
            base.Dispose(disposing);
        }

        private double PointerValue(double pageX, double pageY)
        {
            var length = (double)(Vertical ? _bounds.ClientHeight : _bounds.ClientWidth);
            if (length <= 0) return Min;
            var position = Vertical ? pageY - (double)_bounds.AbsoluteTop : pageX - (double)_bounds.AbsoluteLeft;
            if (Reversed != Vertical) position = length - position;
            return Min + MinMaxDelta * position / length;
        }

        private Task BeginDrag(PointerEventArgs args, int? index = null, bool track = false)
        {
            if (Disabled || _pointer.HasValue || args.Button != 0 || (index.HasValue && IsHandleDisabled(index.Value)))
                return Task.CompletedTask;

            _pointer = args.PointerId;
            return _pointerStart = StartPointerAsync(args, index, track);
        }

        private async Task StartPointerAsync(PointerEventArgs args, int? index, bool track)
        {
            _startX = args.ClientX;
            _startY = args.ClientY;
            _perpendicularStart = Vertical ? _startX : _startY;
            if (index.HasValue)
            {
                _active = index.Value;
                return;
            }

            var measure = _measurement = JsInvokeAsync<HtmlElement>(JSInteropConstants.GetDomInfo, Ref);
            var bounds = await measure;
            if (_measurement != measure || _pointer != args.PointerId) return;
            _bounds = bounds;
            var position = PointerValue(args.PageX, args.PageY);
            if (track && DraggableTrack && Range && DisabledHandles?.Any(x => x) != true)
            {
                _dragStart = position;
                _dragValues = _values.ToArray();
                return;
            }
            if (CanEdit && (MaxCount <= 0 || _values.Length < MaxCount))
            {
                var value = Snap(position);
                _active = _values.Count(x => x <= value);
                await UpdateAsync(_values.Append(value).ToArray());
                return;
            }
            _active = Enumerable.Range(0, _values.Length).Where(i => !IsHandleDisabled(i))
                .OrderBy(i => Math.Abs(_values[i] - position)).DefaultIfEmpty(-1).First();
            if (_active < 0) EndDrag();
            else await SetHandleAsync(_active, position);
        }

        private bool Matches(JsonElement args) => _pointer.HasValue && args.GetProperty("pointerId").GetInt64() == _pointer;

        private async Task MoveAsync(JsonElement args)
        {
            // On Server a quick release can arrive before the rail measurement.
            // Wait for the initial click (and reuse one measurement for fast moves).
            var start = _pointerStart;
            await start;
            if (start != _pointerStart || !Matches(args)) return;
            var x = args.GetProperty("clientX").GetDouble();
            var y = args.GetProperty("clientY").GetDouble();
            if (x == _startX && y == _startY) return;
            if (_bounds == null)
            {
                var measure = _measurement ??= JsInvokeAsync<HtmlElement>(JSInteropConstants.GetDomInfo, Ref);
                var bounds = await measure;
                if (_measurement != measure || !Matches(args)) return;
                _bounds = bounds;
            }
            _startX = x;
            _startY = y;
            var position = PointerValue(args.GetProperty("pageX").GetDouble(), args.GetProperty("pageY").GetDouble());
            if (_dragValues != null)
            {
                var delta = Snap(_dragValues[0] + position - _dragStart) - _dragValues[0];
                delta = Math.Min(delta, Max - _dragValues[^1]);
                await UpdateAsync(_dragValues.Select(v => Math.Round(v + delta, 12)).ToArray());
            }
            else
            {
                if (CanRemove)
                {
                    var delete = Math.Abs((Vertical ? x : y) - _perpendicularStart) > 130;
                    if (_delete != delete)
                    {
                        _delete = delete;
                        StateHasChanged();
                    }
                    if (_delete) return;
                }
                await SetHandleAsync(_active, position);
            }
        }

        private double _perpendicularStart;
        private Task OnPointerMove(JsonElement args) => Matches(args) ? MoveAsync(args) : Task.CompletedTask;

        private async Task OnPointerUp(JsonElement args)
        {
            if (!Matches(args)) return;
            var start = _pointerStart;
            try
            {
                await MoveAsync(args);
                if (start != _pointerStart || !Matches(args)) return;
                if (_delete && CanRemove)
                    await UpdateAsync(_values.Where((_, i) => i != _active).ToArray());
                await CompleteAsync();
            }
            finally
            {
                if (start == _pointerStart && Matches(args)) EndDrag();
            }
        }

        private Task OnPointerCancel(JsonElement args)
        {
            if (Matches(args)) EndDrag();
            return Task.CompletedTask;
        }

        private void EndDrag()
        {
            _pointer = null;
            _delete = false;
            _dragValues = null;
            _measurement = null;
            _bounds = null;
            StateHasChanged();
        }
    }
}
