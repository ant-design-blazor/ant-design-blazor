// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using AntDesign.Core.Extensions;
using AntDesign.Core;
using AntDesign.Core.Documentation;
using AntDesign.Datepicker.Locale;
using AntDesign.Internal;
using AntDesign.JsInterop;
using AntDesign.Core.JsInterop.ObservableApi;
using AntDesign.Select;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using OneOf;

namespace AntDesign
{
    public abstract class DatePickerBase<TValue> : AntInputComponentBase<TValue>, IDatePicker
    {
        protected readonly IInputMaskConverter InputMaskConverter = new DateTimeInputMaskConverter();
        DateTime? IDatePicker.HoverDateTime { get; set; }
        private TValue _swpValue;

        internal const int START_PICKER_INDEX = 0;
        internal const int END_PICKER_INDEX = 0;

        //[CascadingParameter(Name = "PrefixCls")]
        internal string PrefixCls { get; set; } = "ant-picker";

        /// <summary>
        /// Saving the input value after blur
        /// </summary>
        [Parameter]
        public bool ChangeOnClose { get; set; } = true;

        protected DatePickerType _picker;
        protected bool _isSetPicker = false;
        protected bool _isInitialized;
        private bool _isNullableEvaluated;
        private bool _isNullable;

        /// <summary>
        /// Stores information if TValue is a nullable type.
        /// </summary>
        protected bool IsNullable
        {
            get
            {
                if (!_isNullableEvaluated)
                {
                    _isNullable = InternalConvert.IsNullable<TValue>();
                    _isNullableEvaluated = true;
                }
                return _isNullable;
            }
        }

        /// <summary>
        /// Set picker type
        /// </summary>
        [Parameter]
        public DatePickerType Picker
        {
            get => _picker;
            set
            {
                _isSetPicker = true;
                _picker = value;
                InitPicker(value);
            }
        }

        /// <summary>
        /// Selector for placing the container of the popup in
        /// </summary>
        [Parameter]
        public string PopupContainerSelector { get; set; }

        /// <summary>Resolve the popup container from the trigger element.</summary>
        [Parameter]
        public Func<ElementReference, ElementReference> GetPopupContainer { get; set; }

        /// <summary>
        /// Overlay adjustment strategy (when for example browser resize is happening)
        /// </summary>
        [Parameter]
        public TriggerBoundaryAdjustMode BoundaryAdjustMode { get; set; } = TriggerBoundaryAdjustMode.InView;

        /// <summary>
        /// Show a border or not
        /// </summary>
        /// <default value="true"/>
        [Parameter]
        public bool Bordered { get; set; } = true;

        /// <summary>
        /// Allow selecting multiple dates. The value type must be an array of supported date values.
        /// </summary>
        [Parameter]
        public bool Multiple { get; set; }

        /// <summary>Automatically sort selected dates when using multiple or range selection.</summary>
        [Parameter]
        [PublicApi("5.14.0")]
        public bool Order { get; set; } = true;

        private OneOf<int, ResponsiveTag> _maxTagCount = 0;

        /// <summary>
        /// Maximum number of selected date tags to display.
        /// </summary>
        [Parameter]
        public OneOf<int, ResponsiveTag> MaxTagCount
        {
            get => _maxTagCount;
            set => _maxTagCount = value;
        }

        protected bool IsResponsiveTagCount => _maxTagCount.IsT1 && _maxTagCount.AsT1 == ResponsiveTag.Responsive;

        protected int FixedMaxTagCount => _maxTagCount.IsT0 && _maxTagCount.AsT0 > 0 ? _maxTagCount.AsT0 : int.MaxValue;

        [Inject]
        private IDomEventListener DomEventListener { get; set; }

        protected ElementReference _selectionOverflow;
        protected ElementReference _aggregateTagMeasure;
        protected ElementReference[] _selectionTagRefs = Array.Empty<ElementReference>();
        protected int _responsiveTagCount = int.MaxValue;
        private bool _responsiveObserverAttached;
        private bool _responsiveCalculationRunning;

        /// <summary>Visual style of the picker input.</summary>
        [Parameter]
        public InputVariant? Variant { get; set; }

        /// <summary>Validation status displayed by the picker.</summary>
        [Parameter]
        public string Status { get; set; }

        protected bool IsInvalid => string.Equals(Status, "error", StringComparison.OrdinalIgnoreCase)
            || FormItem?.ValidateStatus == FormValidateStatus.Error;

        /// <summary>Semantic classes keyed by root, prefix, input, suffix and popup slots.</summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> ClassNames { get; set; }

        /// <summary>Semantic inline styles keyed by root, prefix, input, suffix and popup slots.</summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> Styles { get; set; }

        /// <summary>
        /// Autofocus on the input or not
        /// </summary>
        /// <default value="false"/>
        [Parameter]
        public bool AutoFocus { get; set; } = false;

        /// <summary>
        /// If the picker is open or not
        /// </summary>
        /// <default value="false" />
        [Parameter]
        public bool Open { get; set; }

        /// <summary>
        /// If the picker is read-only or not
        /// </summary>
        /// <default value="false"/>
        [Parameter]
        public bool InputReadOnly { get; set; } = false;

        /// <summary>Keep invalid text in the input after it loses focus.</summary>
        [Parameter]
        [PublicApi("5.14.0")]
        public bool PreserveInvalidOnBlur { get; set; }

        /// <summary>
        /// Whether to show the Today button which selects Today from any date
        /// </summary>
        /// <default value="true"/>
        [Parameter]
        public bool ShowToday { get; set; } = true;

        /// <summary>Show the quick action that selects the current date or time.</summary>
        [Parameter]
        [PublicApi("4.4.0")]
        public bool? ShowNow { get; set; }

        internal bool ResolvedShowNow => ShowNow ?? ShowToday;

        /// <summary>
        /// The earliest selectable date. Dates before this value are disabled and the calendar cannot navigate to periods entirely before it.
        /// </summary>
        [Parameter]
        [PublicApi("5.14.0")]
        public DateTime? MinDate { get; set; }

        /// <summary>
        /// The latest selectable date. Dates after this value are disabled and the calendar cannot navigate to periods entirely after it.
        /// </summary>
        [Parameter]
        [PublicApi("5.14.0")]
        public DateTime? MaxDate { get; set; }

        /// <summary>
        /// Whether to open the picker by default on its first render.
        /// </summary>
        [Parameter]
        public bool DefaultOpen { get; set; }

        /// <summary>
        /// Require an explicit confirmation before applying a selected date.
        /// </summary>
        [Parameter]
        public bool NeedConfirm { get; set; }

        /// <summary>
        /// Locale for localizing UI strings
        /// </summary>
        /// <default value="LocaleProvider.CurrentLocale.DatePicker" />
        [Parameter]
        public string Mask { get; set; }

        [Parameter]
        public DatePickerLocale Locale
        {
            get { return _locale; }
            set
            {
                _locale = value;
                _isLocaleSetOutside = true;
            }
        }

        /// <summary>
        /// CultureInfo to use for localization
        /// </summary>
        /// <default value="CultureInfo for Locale"/>
        [Parameter]
        public override CultureInfo CultureInfo
        {
            get
            {
                return _isCultureInfoOutside ? base.CultureInfo : _locale.GetCultureInfo();
            }
            set
            {
                _isCultureInfoOutside = true;
                if (!_isLocaleSetOutside &&
                    (
                    (base.CultureInfo != value && base.CultureInfo.Name != value.Name)
                    ||
                    LocaleProvider.CurrentLocale.LocaleName != value.Name
                    ))
                {
                    _locale = LocaleProvider.GetLocale(value).DatePicker;
                }
                base.CultureInfo = value;
            }
        }

        /// <summary>
        /// .NET calendar used for date selection and panel navigation. When omitted, the calendar of <see cref="CultureInfo"/> is used.
        /// </summary>
        [Parameter]
        public System.Globalization.Calendar DateCalendar { get; set; }

        private System.Globalization.Calendar EffectiveCalendar => DateCalendar ?? CultureInfo.Calendar;

        /// <summary>
        /// If time should be shown or not. Contains the boolean decision made from setting <see cref="ShowTime" />
        /// </summary>
        internal bool IsShowTime { get; set; }

        /// <summary>
        /// Time format when showing time. Contains the string format from setting <see cref="ShowTime" /> with a string
        /// </summary>
        internal string ShowTimeFormat { get; set; }

        protected OneOf<bool, string> _showTime = null;

        private bool _timeFormatProvided;

        /// <summary>
        /// Show time or not. 
        /// <para>When boolean, it sets ShowTime to the boolean.</para>
        /// <para>When string, it sets ShowTime to true and uses the string value as the time format.</para>
        /// </summary>
        [Parameter]
        public OneOf<bool, string> ShowTime
        {
            get => _showTime;
            set
            {
                _showTime = value;

                value.Switch(booleanValue =>
                {
                    IsShowTime = booleanValue;
                }, strValue =>
                {
                    IsShowTime = true;
                    _timeFormatProvided = true;
                    ShowTimeFormat = strValue;
                });
            }
        }

        private TimeSpan? _defaultTime;

        /// <summary>
        /// Time of day used to fill the time portion when the user types only a date
        /// (e.g. <c>01.01.2024</c>) into a picker whose format includes time
        /// (e.g. <c>dd.MM.yyyy HH:mm</c>). Defaults to <see cref="TimeSpan.Zero"/>
        /// (00:00:00) when <c>null</c>.
        /// </summary>
        /// <default value="null"/>
        [Parameter]
        public TimeSpan? DefaultTime
        {
            get => _defaultTime;
            set => _defaultTime = value;
        }

        /// <summary>
        /// Allow clearing the selected value or not
        /// </summary>
        /// <default value="true"/>
        [Parameter]
        public bool AllowClear { get; set; } = true;

        protected string[] _placeholders = new string[] { "", "" };
        protected OneOf<string, string[]> _placeholder;

        /// <summary>
        /// Placeholder for input
        /// </summary>
        [Parameter]
        public OneOf<string, string[]> Placeholder
        {
            get => _placeholder;
            set
            {
                _placeholder = value;
                value.Switch(single =>
                {
                    _placeholders[0] = single;
                }, arr =>
                {
                    _placeholders[0] = arr.Length > 0 ? arr[0] : _placeholders[0];
                    _placeholders[1] = arr.Length > 1 ? arr[1] : _placeholders[1];
                });
            }
        }

        /// <summary>
        /// Style applied to popup
        /// </summary>
        [Parameter]
        public string PopupStyle { get; set; }

        /// <summary>
        /// Picker class name
        /// </summary>
        [Parameter]
        public string ClassName { get; set; }

        /// <summary>
        /// Class name for popover dropdown
        /// </summary>
        [Parameter]
        public string DropdownClassName { get; set; }

        /// <summary>
        /// Format for the DateTime display
        /// </summary>
        [Parameter]
        public string Format { get; set; }

        private TValue _defaultValue;

        /// <summary>
        /// Default value
        /// </summary>
        [Parameter]
        public TValue DefaultValue
        {
            get => _defaultValue;
            set => _defaultValue = value;
        }

        protected bool[] UseDefaultPickerValue { get; } = new bool[2];
        private TValue _defaultPickerValue;

        /// <summary>
        /// Default value of the picker
        /// </summary>
        [Parameter]
        public TValue DefaultPickerValue
        {
            get => _defaultPickerValue;
            set => _defaultPickerValue = value;
        }

        /// <summary>
        /// Custom content displayed before the picker input.
        /// </summary>
        [Parameter]
        public RenderFragment Prefix { get; set; }

        /// <summary>
        /// Custom suffix icon
        /// </summary>
        [Parameter]
        public RenderFragment SuffixIcon { get; set; }

        /// <summary>Custom content for the previous-month panel control.</summary>
        [Parameter]
        [PublicApi("4.17.0")]
        public RenderFragment PrevIcon { get; set; }

        /// <summary>Custom content for the next-month panel control.</summary>
        [Parameter]
        [PublicApi("4.17.0")]
        public RenderFragment NextIcon { get; set; }

        /// <summary>Custom content for the previous-year panel control.</summary>
        [Parameter]
        [PublicApi("4.17.0")]
        public RenderFragment SuperPrevIcon { get; set; }

        /// <summary>Custom content for the next-year panel control.</summary>
        [Parameter]
        [PublicApi("4.17.0")]
        public RenderFragment SuperNextIcon { get; set; }

        /// <summary>
        /// Range selection presets to allow the user to select a range with one button click
        /// </summary>
        [Parameter]
        public Dictionary<string, DateTime?[]> Ranges { get; set; } = new Dictionary<string, DateTime?[]>();

        /// <summary>
        /// Extra content to display in picker footer
        /// </summary>
        [Parameter]
        public RenderFragment RenderExtraFooter { get; set; }

        /// <summary>Wrap the rendered date or time picker panel and its footer.</summary>
        [Parameter]
        [PublicApi("4.5.0")]
        public RenderFragment<RenderFragment> PanelRender { get; set; }

        protected RenderFragment RenderPanel(RenderFragment originPanel) => PanelRender?.Invoke(originPanel) ?? originPanel;

        /// <summary>
        /// Callback executed when clear is clicked
        /// </summary>
        [Obsolete("Use OnClear instead")]
        [Parameter]
        public EventCallback OnClearClick { get; set; }

        /// <summary>
        /// Called when clear button clicked.
        /// </summary>
        [Parameter]
        public EventCallback OnClear { get; set; }

        /// <summary>
        /// Callback executed when ok is clicked
        /// </summary>
        [Parameter]
        public EventCallback OnOk { get; set; }

        /// <summary>
        /// Callback executed when popover calendar is opened or closed
        /// </summary>
        [Parameter]
        public EventCallback<bool> OnOpenChange { get; set; }

        /// <summary>
        /// Callback executed when the type of panel displayed changes
        /// </summary>
        [Parameter]
        public EventCallback<DateTimeChangedEventArgs<TValue>> OnPanelChange { get; set; }

        /// <summary>
        /// Function to determine if a provided date should be disabled
        /// </summary>
        [Parameter]
        public virtual Func<DateTime, bool> DisabledDate { get; set; } = null;

        /// <summary>
        /// Function to determine if a hours in a date should be disabled
        /// </summary>
        [Parameter]
        public Func<DateTime, int[]> DisabledHours { get; set; } = null;

        /// <summary>
        /// Function to determine if a minutes in a date should be disabled
        /// </summary>
        [Parameter]
        public Func<DateTime, int[]> DisabledMinutes { get; set; } = null;

        /// <summary>
        /// Function to determine if a seconds in a date should be disabled
        /// </summary>
        [Parameter]
        public Func<DateTime, int[]> DisabledSeconds { get; set; } = null;

        /// <summary>
        /// Function to determine what pieces of time should be disabled in a date
        /// </summary>
        [Parameter]
        public Func<DateTime, DatePickerDisabledTime> DisabledTime { get; set; } = null;

        /// <summary>
        /// Custom rendering for date cells
        /// </summary>
        [Parameter]
        public Func<DateTime, DateTime, RenderFragment> DateRender { get; set; }

        /// <summary>Custom rendering for date, calendar, and time picker cells.</summary>
        [Parameter]
        [PublicApi("5.4.0")]
        public Func<DatePickerCellRenderContext, RenderFragment> CellRender { get; set; }

        /// <summary>
        /// Provides custom panel templates.
        /// </summary>
        [Parameter]
        [PublicApi("5.14.0")]
        public DatePickerComponents Components { get; set; }

        /// <summary>
        /// Custom rendering for month cells
        /// </summary>
        // TODO: need locale
        [Parameter]
        public Func<DateTime, RenderFragment> MonthCellRender { get; set; }

        /// <summary>
        /// The position where the selection box pops up
        /// </summary>
        [Parameter] public Placement Placement { get; set; } = Placement.BottomLeft;

        /// <summary>
        /// When true, will use 12 hour time. When false will use 24 hour time
        /// </summary>
        /// <default value="false" />
        [Parameter]
        public bool Use12Hours { get; set; }

        /// <summary>Interval between hours in the time panel.</summary>
        [Parameter]
        public int HourStep { get; set; } = 1;

        /// <summary>Interval between minutes in the time panel.</summary>
        [Parameter]
        public int MinuteStep { get; set; } = 1;

        /// <summary>Interval between seconds in the time panel.</summary>
        [Parameter]
        public int SecondStep { get; set; } = 1;

        /// <summary>
        /// When true, will show week column in date panel
        /// </summary>
        /// <default value="false" />
        [Parameter]
        public bool ShowWeek { get; set; }

        /// <summary>
        /// Date used for "Today"
        /// </summary>
        DateTime IDatePicker.CurrentDate { get; set; } = DateTime.Today;

        protected DateTime[] PickerValues { get; } = { DateTime.Today, DateTime.Today };

        /// <summary>
        /// If picker is a range picker or not
        /// </summary>
        internal bool IsRange { get; set; }

        protected DatePickerInput _inputStart;
        protected DatePickerInput _inputEnd;
        protected OverlayTrigger _dropDown;
        protected string[] _previewValues = new string[2];
        protected readonly string[] _manualInputValues = new string[2];
        protected readonly string[] _preservedInvalidInputValues = new string[2];
        protected readonly bool[] _manualInputIsValid = new bool[2];

        protected string _activeBarStyle = "";
        protected string _rangeArrowStyle = "";

        internal DatePickerStatus[] _pickerStatus = new DatePickerStatus[] { new DatePickerStatus(), new DatePickerStatus() };

        protected Stack<DatePickerType> _prePickerStack = new Stack<DatePickerType>();
        protected bool _isClose = true;
        protected bool _needRefresh;
        protected bool _duringManualInput;
        private bool _isLocaleSetOutside;
        private bool _isCultureInfoOutside;
        private DatePickerLocale _locale = LocaleProvider.CurrentLocale.DatePicker;
        protected bool _openingOverlay;

        protected ClassMapper _panelClassMapper = new ClassMapper();

        private static readonly int[] _hours = Enumerable.Range(0, 24).ToArray();
        private static readonly int[] _minutesSeconds = Enumerable.Range(0, 60).ToArray();

        internal event EventHandler<bool> OverlayVisibleChanged;

        private readonly object _eventLock = new();

        protected bool HasTimeInput => IsShowTime || Picker == DatePickerType.Time;

        event EventHandler<bool> IDatePicker.OverlayVisibleChanged
        {
            add
            {
                lock (_eventLock)
                {
                    OverlayVisibleChanged += value;
                }
            }

            remove
            {
                lock (_eventLock)
                {
                    OverlayVisibleChanged -= value;
                }
            }
        }

        protected override void OnInitialized()
        {
            Open |= DefaultOpen;

            // set default picker type
            if (_isSetPicker == false)
            {
                Picker = DatePickerType.Date;
            }

            if (_placeholder.Value is null)
            {
                _placeholder = IsRange ? Array.Empty<string>() : string.Empty;
            }

            if (Multiple && !typeof(TValue).IsArray)
            {
                throw new InvalidOperationException($"{nameof(DatePicker<TValue>)} with {nameof(Multiple)} requires an array TValue.");
            }

            base.OnInitialized();

            _isInitialized = true;
        }

        protected override void OnParametersSet()
        {
            // The docs router can establish the circuit culture after the first
            // render. Refresh the implicit locale on subsequent parameter sets so
            // the picker follows the active circuit language without overriding
            // an explicitly supplied Locale or CultureInfo.
            if (!_isLocaleSetOutside && !_isCultureInfoOutside)
            {
                _locale = LocaleProvider.CurrentLocale.DatePicker;
            }

            SetClass();
            base.OnParametersSet();
        }

        protected bool _shouldRender = true;

        protected override bool ShouldRender()
        {
            if (!_shouldRender)
            {
                _shouldRender = true;
                return false;
            }
            return base.ShouldRender();
        }

        public override Task SetParametersAsync(ParameterView parameters)
        {
            _needRefresh = true;

            if (!_timeFormatProvided || string.IsNullOrEmpty(ShowTimeFormat))
            {
                ShowTimeFormat = Use12Hours ? Locale.Lang.TimeFormat12Hour : Locale.Lang.TimeFormat;
            }

            return base.SetParametersAsync(parameters);
        }

        protected void SetClass()
        {
            var effectiveVariant = Variant ?? (Bordered ? FormVariant ?? InputVariant.Outlined : InputVariant.Borderless);
            this.ClassMapper.Clear()
                .Add(PrefixCls)
                .Add($"{PrefixCls}-css-var")
                .If($"{PrefixCls}-outlined", () => effectiveVariant == InputVariant.Outlined)
                .If($"{PrefixCls}-filled", () => effectiveVariant == InputVariant.Filled)
                .If($"{PrefixCls}-borderless", () => effectiveVariant == InputVariant.Borderless)
                .If($"{PrefixCls}-underlined", () => effectiveVariant == InputVariant.Underlined)
                .If($"{PrefixCls}-large", () => Size == InputSize.Large)
                .If($"{PrefixCls}-small", () => Size == InputSize.Small)
                .If($"{PrefixCls}-rtl", () => RTL)
                .If($"{PrefixCls}-disabled", () => IsDisabled() == true)
                .If($"{ClassName}", () => !string.IsNullOrEmpty(ClassName))
                .If($"{PrefixCls}-range", () => IsRange == true)
                .If($"{PrefixCls}-multiple", () => Multiple)
                .If($"{PrefixCls}-focused", () => AutoFocus == true)
                .If($"{PrefixCls}-has-feedback", () => FormItem?.HasFeedback == true)
                .GetIf(() => $"{PrefixCls}-status-{(Status ?? FormItem?.ValidateStatus.ToString())?.ToLowerInvariant()}", () => !string.IsNullOrWhiteSpace(Status) || FormItem is { ValidateStatus: not FormValidateStatus.Default })
               ;

            _panelClassMapper
                .Add($"{PrefixCls}-panel")
                .If($"{PrefixCls}-panel-rtl", () => RTL);
        }

        internal string SemanticClass(string slot, string baseClass = null)
        {
            var customClass = ClassNames != null && ClassNames.TryGetValue(slot, out var value) ? value : null;
            return string.IsNullOrWhiteSpace(customClass) ? baseClass : $"{baseClass} {customClass}".Trim();
        }

        internal string SemanticStyle(string slot, string baseStyle = null)
        {
            var customStyle = Styles != null && Styles.TryGetValue(slot, out var value) ? value : null;
            if (string.IsNullOrWhiteSpace(customStyle)) return baseStyle;
            if (string.IsNullOrWhiteSpace(baseStyle)) return customStyle;
            return $"{baseStyle.Trim().TrimEnd(';')}; {customStyle}";
        }

        internal string SemanticPopupClass(string slot, string baseClass = null) =>
            SemanticClass(slot, SemanticClass("popup", baseClass));

        internal string SemanticPopupStyle(string slot, string baseStyle = null) =>
            SemanticStyle(slot, SemanticStyle("popup", baseStyle));

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);

            if (Multiple && IsResponsiveTagCount)
            {
                if (!_responsiveObserverAttached)
                {
                    await DomEventListener.AddResizeObserver(_selectionOverflow, OnSelectionOverflowResize);
                    _responsiveObserverAttached = true;
                }

                await CalculateResponsiveTagCount();
            }

            if (firstRender && _inputStart != null)
            {
                await Js.InvokeVoidAsync(JSInteropConstants.AddPreventKeys, _inputStart.Ref, new[] { "ArrowUp", "ArrowDown" });
            }

            if (_needRefresh && IsRange)
            {
                if (_inputStart.IsOnFocused)
                {
                    HtmlElement element = await JsInvokeAsync<HtmlElement>(JSInteropConstants.GetDomInfo, _inputStart.Ref);
                    _activeBarStyle = FormattableString.Invariant($"width: {element.ClientWidth - 10}px; position: absolute; transform: translate3d(0px, 0px, 0px);");
                    _rangeArrowStyle = $"left: 12px";
                }
                else if (_inputEnd.IsOnFocused)
                {
                    HtmlElement element = await JsInvokeAsync<HtmlElement>(JSInteropConstants.GetDomInfo, _inputEnd.Ref);
                    decimal translateDistance = element.ClientWidth + 16;

                    if (RTL)
                    {
                        translateDistance = -translateDistance;
                    }

                    _activeBarStyle = FormattableString.Invariant($"width: {element.ClientWidth - 10}px; position: absolute; transform: translate3d({translateDistance}px, 0px, 0px);");
                    _rangeArrowStyle = FormattableString.Invariant($"left: {element.ClientWidth + 30}px");
                }
                else
                {
                    _activeBarStyle = "display: none";
                }

                RefreshComponentState();
            }

            _needRefresh = false;
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            _ = InvokeAsync(async () =>
            {
                if (_responsiveObserverAttached)
                {
                    await DomEventListener.DisposeResizeObserver(_selectionOverflow);
                    _responsiveObserverAttached = false;
                }

                if (_inputStart != null)
                {
                    await Js.InvokeVoidAsync(JSInteropConstants.RemovePreventKeys, _inputStart.Ref);
                }
            });
        }

        protected void EnsureSelectionTagReferences(int count)
        {
            if (_selectionTagRefs.Length != count)
            {
                _selectionTagRefs = new ElementReference[count];
            }
        }

        protected string GetSelectionTagStyle(int index, int visibleCount)
        {
            return index < visibleCount
                ? $"opacity: 1; order: {index};"
                : $"opacity: 0; height: 0px; overflow-y: hidden; order: {index}; pointer-events: none; position: absolute;";
        }

        protected string GetAggregateTagStyle(int visibleCount, int itemCount, bool hasOverflow)
        {
            return hasOverflow
                ? $"opacity: 1; order: {Math.Max(0, visibleCount - 1)};"
                : $"position: absolute; visibility: hidden; pointer-events: none; order: {itemCount};";
        }

        private async Task OnSelectionOverflowResize(List<ResizeObserverEntry> entries)
        {
            var width = entries?.FirstOrDefault()?.ContentRect?.Width;
            await CalculateResponsiveTagCount(width);
        }

        private async Task CalculateResponsiveTagCount(decimal? observedWidth = null)
        {
            if (_responsiveCalculationRunning || !Multiple || !IsResponsiveTagCount)
            {
                return;
            }

            _responsiveCalculationRunning = true;
            try
            {
                var selectedDates = GetSelectedDates();
                if (selectedDates.Count == 0)
                {
                    if (_responsiveTagCount != 0)
                    {
                        _responsiveTagCount = 0;
                        await InvokeAsync(StateHasChanged);
                    }
                    return;
                }

                var availableWidth = observedWidth ?? (await Js.InvokeAsync<DomRect>(JSInteropConstants.GetBoundingClientRect, _selectionOverflow)).Width;
                if (availableWidth <= 0)
                {
                    return;
                }

                var aggregateWidth = (await Js.InvokeAsync<DomRect>(JSInteropConstants.GetBoundingClientRect, _aggregateTagMeasure)).Width;
                var visibleCount = 0;
                decimal accumulatedWidth = 0;

                for (var index = 0; index < selectedDates.Count; index++)
                {
                    var itemWidth = (await Js.InvokeAsync<DomRect>(JSInteropConstants.GetBoundingClientRect, _selectionTagRefs[index])).Width;
                    var nextWidth = accumulatedWidth + itemWidth + (index > 0 ? 4 : 0);
                    var reserveAggregate = index < selectedDates.Count - 1 ? aggregateWidth + 4 : 0;
                    if (nextWidth + reserveAggregate > availableWidth)
                    {
                        break;
                    }

                    visibleCount = index + 1;
                    accumulatedWidth = nextWidth;
                }

                if (visibleCount != _responsiveTagCount)
                {
                    _responsiveTagCount = visibleCount;
                    await InvokeAsync(StateHasChanged);
                }
            }
            finally
            {
                _responsiveCalculationRunning = false;
            }
        }

        protected string GetInputValue(int index = 0)
        {
            if (Multiple)
            {
                return string.Join(",", GetSelectedDates().Select(date => GetFormatValue(date, 0)));
            }

            var inputValue = index == 0 ? _inputStart?.Value : _inputEnd?.Value;

            if (_duringManualInput && (!string.IsNullOrEmpty(Mask) || PreserveInvalidOnBlur))
            {
                return !string.IsNullOrEmpty(Mask) ? inputValue : _manualInputValues[index];
            }

            if (PreserveInvalidOnBlur && _preservedInvalidInputValues[index] is string invalidInput)
            {
                return invalidInput;
            }

            var tryGetValue = GetIndexValue(index);

            if (tryGetValue is null)
            {
                return string.Empty;
            }

            return GetFormatValue(tryGetValue.Value, index);
        }

        protected void ChangeFocusTarget(bool inputStartFocus, bool inputEndFocus)
        {
            if (!IsRange)
            {
                return;
            }
            _duringManualInput = false;
            _needRefresh = true;
            _inputStart.IsOnFocused = inputStartFocus;
            _inputEnd.IsOnFocused = inputEndFocus;

            SetDisabledTime();
        }

        protected virtual Task PickerClicked()
        {
            AutoFocus = true;
            return Task.CompletedTask;
        }

        protected virtual void OnInput(ChangeEventArgs args, int index = 0)
        {
            if (args == null)
            {
                return;
            }

            if (!_duringManualInput)
            {
                _duringManualInput = true;
            }

            var newValue = args.Value.ToString();
            _preservedInvalidInputValues[index] = null;
            _manualInputValues[index] = newValue;
            _manualInputIsValid[index] = false;
            var hasMask = !string.IsNullOrEmpty(Mask);

            if (hasMask)
            {
                newValue = InputMaskConverter.Convert(newValue, Mask);

                if (index == 0)
                {
                    _inputStart.Value = newValue;
                }
                else
                {
                    _inputEnd.Value = newValue;
                }
            }

            if (FormatAnalyzer.TryPickerStringConvert(newValue, out DateTime parsedValue, Mask))
            {
                _manualInputIsValid[index] = true;
                if (IsDisabledDate(parsedValue))
                {
                    return;
                }

                _pickerStatus[index].SelectedValue = InternalConvert.SetKind<TValue>(parsedValue);
                ChangePickerValue(parsedValue, index);

                if (hasMask)
                {
                    ChangeValue(parsedValue, index);
                }
            }
            else if (hasMask && TryParseDateWithDefaultTime(newValue, Mask, out DateTime dateWithDefaultTime))
            {
                _manualInputIsValid[index] = true;
                // The user typed a value that matches only the date portion of the mask
                // (e.g. "01.01.2024" against "dd.MM.yyyy HH:mm"). Fill the time with
                // DefaultTime (00:00:00 by default) and treat the input as a full pick.
                if (IsDisabledDate(dateWithDefaultTime))
                {
                    return;
                }

                _pickerStatus[index].SelectedValue = InternalConvert.SetKind<TValue>(dateWithDefaultTime);
                ChangePickerValue(dateWithDefaultTime, index);
                ChangeValue(dateWithDefaultTime, index);
            }
            else
            {
                _pickerStatus[index].SelectedValue = null;
            }
        }

        /// <summary>
        /// Attempts to parse <paramref name="value"/> using only the date portion of
        /// <paramref name="mask"/> and combine it with <see cref="DefaultTime"/>.
        /// Used as a fallback when the full mask does not match but the user typed a
        /// complete date (e.g. <c>01.01.2024</c> against mask <c>dd.MM.yyyy HH:mm</c>).
        /// </summary>
        private bool TryParseDateWithDefaultTime(string value, string mask, out DateTime result)
        {
            result = default;

            if (string.IsNullOrEmpty(mask) || string.IsNullOrEmpty(value))
            {
                return false;
            }

            var dateOnlyFormat = FormatAnalyzer.GetDateOnlyFormat(mask);
            if (string.IsNullOrEmpty(dateOnlyFormat))
            {
                return false;
            }

            // Only accept inputs whose length exactly matches the date portion
            // (plus, optionally, a single trailing separator that belongs to the mask
            // boundary between date and time, like the space in "dd.MM.yyyy HH:mm").
            // This avoids mis-firing on partial time inputs like "01.01.2024 1".
            var maskDateLength = dateOnlyFormat.Length;
            var accepted = value.Length == maskDateLength
                || (value.Length == maskDateLength + 1 && mask.Length > maskDateLength && mask[maskDateLength] == value[maskDateLength]);
            if (!accepted)
            {
                return false;
            }

            // Trim the boundary separator before passing to the date-only analyzer
            // so it does not bleed into the year partial ("2024 " has length 5
            // which violates the yyyy max width).
            var valueForDateParse = value.Length > maskDateLength ? value.Substring(0, maskDateLength) : value;

            var dateAnalyzer = new FormatAnalyzer(dateOnlyFormat, Picker, Locale, CultureInfo);
            if (!dateAnalyzer.TryPickerStringConvert(valueForDateParse, out DateTime parsedDate))
            {
                return false;
            }

            var time = _defaultTime ?? TimeSpan.Zero;
            result = new DateTime(
                parsedDate.Year,
                parsedDate.Month,
                parsedDate.Day,
                time.Hours,
                time.Minutes,
                time.Seconds,
                parsedDate.Millisecond,
                parsedDate.Kind);
            return true;
        }

        protected virtual void GetIfNotNull(TValue value, int index, Action<DateTime> notNullAction)
        {
            var indexValue = value is Array array ? array.GetValue(index) : value;

            if (indexValue is not null)
            {
                var dateTime = InternalConvert.ToDateTime(indexValue);

                if (dateTime != DateTime.MinValue)
                {
                    notNullAction?.Invoke(dateTime.Value);
                }
            }
        }

        protected virtual async Task OnSelect(DateTime date, int index)
        {
            _duringManualInput = false;
            _manualInputValues[index] = null;
            _preservedInvalidInputValues[index] = null;
            _manualInputIsValid[index] = false;

            var isInitialPickerType = _picker == _pickerStatus[index].InitPicker;

            if (isInitialPickerType)
            {
                _pickerStatus[index].SelectedValue = date;

                if (Multiple)
                {
                    if (!HasTimeInput && Picker != DatePickerType.Time)
                    {
                        ChangeValue(date, index, false);
                    }
                }
                else if (IsRange)
                {
                    if (!HasTimeInput && !NeedConfirm)
                    {
                        if (IsValidRange(date, index))
                        {
                            ChangeValue(date, index, false);

                            var otherIndex = Math.Abs(index - 1);
                            if (_pickerStatus[otherIndex].SelectedValue is not null)
                            {
                                ChangeValue(_pickerStatus[otherIndex].SelectedValue.Value, otherIndex, true);
                            }
                        }
                    }
                }
                else if (!HasTimeInput && !NeedConfirm)
                {
                    ChangeValue(date, index, true);
                }

                // auto focus the other input
                if (IsRange && !HasTimeInput)
                {
                    await SwitchFocus(index);
                    if (NeedConfirm)
                        RefreshComponentState();
                }
                else if (!Multiple)
                {
                    await Focus(index);
                }
            }
            else
            {
                _picker = _prePickerStack.Pop();
            }

            if (!isInitialPickerType || !IsRange || IsShowTime)
            {
                ChangePickerValue(date, index);
            }

            SetDisabledTime();
        }

        internal async Task OnOkClick()
        {
            var index = GetOnFocusPickerIndex();

            if (IsRange)
            {
                var otherIndex = Math.Abs(index - 1);
                var otherValue = GetIndexValue(otherIndex);

                if (_pickerStatus[index].SelectedValue is not null && otherValue is not null
                    && IsValidRange(_pickerStatus[index].SelectedValue.Value, index))
                {
                    if (_pickerStatus[otherIndex].SelectedValue is not null)
                    {
                        ChangeValue(_pickerStatus[otherIndex].SelectedValue.Value, otherIndex);
                    }

                    ChangeValue(_pickerStatus[index].SelectedValue.Value, index);
                }

                if (!(await SwitchFocus(index)))
                {
                    Close();
                }
            }
            else
            {
                if ((HasTimeInput || NeedConfirm) && _pickerStatus[index].SelectedValue is not null)
                {
                    ChangeValue(_pickerStatus[index].SelectedValue.Value, index);
                }

                Close();
            }

            await OnOk.InvokeAsync(null);
        }

        internal void OnRangeItemOver(DateTime?[] range)
        {
            _swpValue = Value;
            _pickerStatus[0].SelectedValue = range[0];
            _pickerStatus[1].SelectedValue = range[1];
        }

        internal void OnRangeItemOut(DateTime?[] range)
        {
            var orginalValue = DataConversionExtensions.Convert<TValue, DateTime?[]>(_swpValue);
            _pickerStatus[0].SelectedValue = orginalValue[0];
            _pickerStatus[1].SelectedValue = orginalValue[1];
        }

        internal void OnRangeItemClicked(DateTime?[] range)
        {
            CurrentValue = DataConversionExtensions.Convert<DateTime?[], TValue>(range);
            InvokeOnChange();
            Close();
        }

        protected IReadOnlyList<DateTime> GetSelectedDates()
        {
            if (!Multiple)
            {
                var single = GetIndexValue(0);
                return single.HasValue ? new[] { single.Value } : Array.Empty<DateTime>();
            }

            var source = Value as Array ?? DefaultValue as Array;
            if (source == null)
            {
                return Array.Empty<DateTime>();
            }

            var values = new List<DateTime>(source.Length);
            foreach (var item in source)
            {
                if (item == null) continue;
                var converted = InternalConvert.ToDateTime(item);
                if (converted.HasValue) values.Add(converted.Value);
            }

            if (Order)
            {
                values.Sort();
            }

            return values;
        }

        internal bool IsDateSelected(DateTime date)
        {
            if (!Multiple) return false;
            var value = DateHelper.FormatDateByPicker(date, Picker);
            return GetSelectedDates().Any(selected => DateHelper.FormatDateByPicker(selected, Picker) == value);
        }

        protected Array CreateMultipleValue(IEnumerable<DateTime> dates)
        {
            var source = Value as Array ?? DefaultValue as Array ?? DefaultPickerValue as Array;
            var elementType = source?.GetType().GetElementType() ?? typeof(TValue).GetElementType();
            if (elementType == null)
            {
                throw new InvalidOperationException($"{nameof(Multiple)} requires an array TValue.");
            }

            var underlyingType = Nullable.GetUnderlyingType(elementType) ?? elementType;
            var values = dates.ToArray();
            var result = Array.CreateInstance(elementType, values.Length);
            for (var i = 0; i < values.Length; i++)
            {
                object value = underlyingType == typeof(DateTime) ? values[i]
                    : underlyingType == typeof(DateTimeOffset) ? new DateTimeOffset(values[i])
#if NET6_0_OR_GREATER
                    : underlyingType == typeof(DateOnly) ? DateOnly.FromDateTime(values[i])
#endif
                    : throw new InvalidOperationException($"DatePicker multiple does not support array values of type {elementType}.");
                result.SetValue(value, i);
            }

            return result;
        }

        protected void RemoveSelectedDate(int index)
        {
            var selected = GetSelectedDates().ToList();
            if (index < 0 || index >= selected.Count) return;
            selected.RemoveAt(index);
            CurrentValue = DataConversionExtensions.Convert<Array, TValue>(CreateMultipleValue(selected));
            _pickerStatus[0].SelectedValue = selected.LastOrDefault();
            _pickerStatus[0].IsValueSelected = selected.Count > 0;
            InvokeOnChange();
            RefreshComponentState();
        }

        protected async Task<bool> SwitchFocus(int index)
        {
            if (index == 0 && (_pickerStatus[1].SelectedValue is null || Open) && !_inputEnd.IsOnFocused && !IsDisabled(1))
            {
                await Blur(0);
                await Focus(1);
            }
            else if (index == 1 && (_pickerStatus[0].SelectedValue is null || Open) && !_inputStart.IsOnFocused && !IsDisabled(0))
            {
                await Blur(1);
                await Focus(0);
            }
            else
            {
                return false;
            }

            SetDisabledTime();

            return true;
        }

        protected virtual async Task OnBlur(int index)
        {
            if (ChangeOnClose && _duringManualInput)
            {
                if (_pickerStatus[index].SelectedValue is not null)
                {
                    ChangeValue(_pickerStatus[index].SelectedValue.Value);
                }
            }

            CompleteManualInput(index);
        }

        protected void CompleteManualInput(int index)
        {
            _preservedInvalidInputValues[index] = PreserveInvalidOnBlur && !_manualInputIsValid[index]
                ? _manualInputValues[index]
                : null;
            _manualInputValues[index] = null;
            _manualInputIsValid[index] = false;
        }

        protected void InitPicker(DatePickerType picker)
        {
            if (_pickerStatus[0].InitPicker == null)
            {
                _pickerStatus[0].InitPicker = picker;
            }
            if (_pickerStatus[1].InitPicker == null)
            {
                _pickerStatus[1].InitPicker = picker;
            }
            ResetPlaceholder();
        }

        protected abstract bool IsDisabled(int? index = null);

        /// <summary>
        /// Close the popover
        /// </summary>
        [PublicApi("1.0.0")]
        public void Close()
        {
            _duringManualInput = false;
            _dropDown?.Hide();
            AutoFocus = false;
        }

        /// <summary>
        /// Add focus to picker
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        protected async Task Focus(int index = 0)
        {
            DatePickerInput input = null;

            if (index == 0)
            {
                input = _inputStart;
            }
            else if (index == 1 && IsRange)
            {
                input = _inputEnd;
            }

            if (input != null)
            {
                input.IsOnFocused = true;
                await FocusAsync(input.Ref);
                _needRefresh = true;
            }
        }

        /// <summary>
        /// Remove focus from picker
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        protected async Task Blur(int index = 0)
        {
            DatePickerInput input = null;
            _duringManualInput = false;
            if (index == 0)
            {
                input = _inputStart;
            }
            else if (index == 1 && IsRange)
            {
                input = _inputEnd;
            }

            if (input != null)
            {
                input.IsOnFocused = false;
                await BlurAsync(input.Ref);
                _needRefresh = true;
            }
        }

        /// <summary>
        /// Get index of picker which is currently focused
        /// </summary>
        /// <returns>Index of picker. 0 can also mean neither is focused.</returns>
        internal int GetOnFocusPickerIndex()
        {
            if (_inputStart != null && _inputStart.IsOnFocused)
            {
                return 0;
            }

            if (_inputEnd != null && _inputEnd.IsOnFocused)
            {
                return 1;
            }

            return 0;
        }

        protected virtual void InvokeOnChange()
        {
        }

        /// <summary>
        /// Refresh the state of the component
        /// </summary>
        /// <remarks>
        /// Call to StateHasChanged() for the overlay
        /// </remarks>
        protected void RefreshComponentState()
        {
#if NET10_0_OR_GREATER
            if (_dropDown != null) _dropDown.GetOverlayComponent()?.RefreshComponentState();
            else StateHasChanged();
#endif
        }

        /// <summary>
        /// Get pickerValue by picker index. Note that index refers to a picker panel
        /// and not to input text. For RangePicker 2 inputs generate 2 panels.
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        internal DateTime GetIndexPickerValue(int index)
        {
            int tempIndex = GetOnFocusPickerIndex();

            var pickerValue = PickerValues[tempIndex];

            if (index == 0 || HasTimeInput)
            {
                return pickerValue;
            }
            else
            {
                //First picker panel will show the value, second panel shows next
                //expected value that depends on Picker type
                return GetClosingDate(pickerValue);
            }
        }

        internal DateTime GetClosingDate(DateTime pickerValue, int offset = 1)
        {
            return Picker switch
            {
                DatePickerType.Year => EffectiveCalendar.AddYears(pickerValue, offset * 10),
                DatePickerType.Quarter or DatePickerType.Decade or DatePickerType.Month => EffectiveCalendar.AddYears(pickerValue, offset),
                _ => EffectiveCalendar.AddMonths(pickerValue, offset)
            };
        }

        protected void ChangePlaceholder(string placeholder, int index = 0)
        {
            _placeholders[index] = placeholder;

            RefreshComponentState();
        }

        protected void ResetPlaceholder(int rangePickerIndex = -1)
        {
            _placeholder.Switch(single =>
            {
                var placeholder = string.IsNullOrEmpty(single) ? DatePickerPlaceholder.GetPlaceholderByType(Picker, Locale) : single;
                _placeholders[0] = placeholder;
                _placeholders[1] = placeholder;
            }, arr =>
            {
                var (startPlaceholder, endPlaceholder) = DatePickerPlaceholder.GetRangePlaceHolderByType(Picker, Locale);

                if (rangePickerIndex >= 0)
                {
                    var placeholder = arr.Length > rangePickerIndex ? arr[rangePickerIndex] : null;
                    placeholder ??= rangePickerIndex == 0 ? startPlaceholder : endPlaceholder;
                    _placeholders[rangePickerIndex] = placeholder;
                }
                else
                {
                    _placeholders[0] = arr.Length > 0 ? arr[0] : startPlaceholder;
                    _placeholders[1] = arr.Length > 1 ? arr[1] : endPlaceholder;
                }
            });
        }

        protected void ChangePreviewValue(string value, int index = 0)
        {
            _previewValues[index] = value;
            RefreshComponentState();
        }

        protected void ResetPreviewValue(int index = -1)
        {
            if (index < 0)
            {
                _previewValues[0] = null;
                _previewValues[1] = null;
            }
            else
            {
                _previewValues[index] = null;
            }

            RefreshComponentState();
        }

        private int _htmlInputSize;

        protected int HtmlInputSize
        {
            get
            {
                if (_htmlInputSize == 0)
                {
                    _htmlInputSize = InternalFormat.Length + (int)(InternalFormat.Count(ch => ch > 127) * 1.34) + 2;
                    _htmlInputSize = Math.Max(_htmlInputSize, Picker == DatePickerType.Time ? 10 : 12);
                }
                return _htmlInputSize;
            }
        }

        private string _internalFormat;

        private string InternalFormat
        {
            get
            {
                if (string.IsNullOrEmpty(_internalFormat))
                {
                    if (!string.IsNullOrEmpty(Format))
                        _internalFormat = Format;
                    else
                        _internalFormat = _pickerStatus[0].InitPicker.Value switch
                        {
                            DatePickerType.Date => GetTimeFormat(),
                            DatePickerType.Month => Locale.Lang.YearMonthFormat,
                            DatePickerType.Year => Locale.Lang.YearFormat,
                            DatePickerType.Time when Use12Hours => Locale.Lang.TimeFormat12Hour,
                            DatePickerType.Time => Locale.Lang.TimeFormat,
                            DatePickerType.Week => $"{Locale.Lang.YearFormat}-0{Locale.Lang.Week}",
                            DatePickerType.Quarter => $"{Locale.Lang.YearFormat}-Q0",
                            _ => Locale.Lang.DateFormat,
                        };
                }
                return _internalFormat;
            }
        }

        private string GetTimeFormat()
        {
            if (IsShowTime)
            {
                if (_timeFormatProvided)
                {
                    return $"{Locale.Lang.DateFormat} {ShowTimeFormat}";
                }
                return Use12Hours ? Locale.Lang.DateTimeFormat12Hour : Locale.Lang.DateTimeFormat;
            }
            return Locale.Lang.DateFormat;
        }

        private FormatAnalyzer _formatAnalyzer;
        protected FormatAnalyzer FormatAnalyzer => _formatAnalyzer ??= new(InternalFormat, Picker, Locale, CultureInfo);

        protected string GetFormatValue(DateTime value, int index)
        {
            string format;
            if (string.IsNullOrEmpty(Format))
                format = _pickerStatus[index].InitPicker.Value switch
                {
                    DatePickerType.Week => $"{Locale.Lang.YearFormat}-{CultureInfo.Calendar.GetWeekOfYear(value, CultureInfo.DateTimeFormat.CalendarWeekRule, Locale.FirstDayOfWeek)}'{Locale.Lang.Week}'",
                    DatePickerType.Quarter => $"{Locale.Lang.YearFormat}-{DateHelper.GetDayOfQuarter(value)}",
                    _ => InternalFormat,
                };
            else
                format = Format;

            return CalendarFormatter.FormatDate(value, format, CultureInfo, EffectiveCalendar);
        }

        /// <summary>
        /// Changes what date(s) will be visible on the picker.
        /// </summary>
        /// <param name="date">New date to be saved.</param>
        /// <param name="index">Index of the input box, where 0 = inputStart and 1 = inputEnd (only RangePicker)</param>
        internal void ChangePickerValue(DateTime date, int? index = null)
        {
            if (index == null)
                index = GetOnFocusPickerIndex();

            PickerValues[index.Value] = date;

            if (IsRange)
            {
                if (!UseDefaultPickerValue[1] && !_pickerStatus[1].IsValueSelected && index == 0)
                {
                    PickerValues[1] = date;
                }
                else if (!UseDefaultPickerValue[0] && !_pickerStatus[0].IsValueSelected && index == 1)
                {
                    PickerValues[0] = date;
                }
            }

            InvokeOnPanelChange(date);

            RefreshComponentState();
        }

        internal void ChangePickerType(DatePickerType type)
        {
            ChangePickerType(type, 0);
        }

        internal virtual void ChangePickerType(DatePickerType type, int index)
        {
            _prePickerStack.Push(_picker);
            _picker = type;

            InvokeOnPanelChange(PickerValues[index]);

            RefreshComponentState();
        }

        /// <summary>
        /// Change the value of the given picker panel
        /// </summary>
        /// <param name="value">Value to change to</param>
        /// <param name="index">Index of the picker panel to change</param>
        /// <param name="closeDropdown">Close the panel when set or not</param>
        internal abstract void ChangeValue(DateTime value, int index = 0, bool closeDropdown = true);

        /// <summary>
        /// Clear the value for the given picker panel index
        /// </summary>
        /// <param name="index">Index of the picker panel to clear</param>
        /// <param name="closeDropdown">Close the panel when cleared or not</param>
        internal abstract void ClearValue(int index = 0, bool closeDropdown = true);

        /// <summary>
        /// Get value of picker panel at index
        /// </summary>
        /// <param name="index">Index of picker panel to get value of</param>
        /// <returns>DateTime value of panel</returns>
        internal abstract DateTime? GetIndexValue(int index);

        protected TValue SortValue(TValue value)
        {
            if (value == null)
            {
                return value;
            }

            if (!Order || (!IsRange && !Multiple))
            {
                return value;
            }

            if (value is not Array valueArray)
            {
                return value;
            }

            // A partially selected range has semantic start/end positions. Sorting
            // null into the first slot would swap those endpoints (for example,
            // AllowEmpty=[false,true] would turn a selected start into an empty start).
            if (IsRange && valueArray.Length == 2 && (valueArray.GetValue(0) is null || valueArray.GetValue(1) is null))
            {
                return value;
            }

            Array.Sort(valueArray);

            return value;
        }

        protected void InvokeInternalOverlayVisibleChanged(bool visible)
        {
            var index = GetOnFocusPickerIndex();

            if (!visible && ChangeOnClose && !HasTimeInput && !NeedConfirm)
            {
                if (_pickerStatus[index].SelectedValue is not null)
                {
                    ChangeValue(_pickerStatus[index].SelectedValue.Value, index);
                }
                else
                {
                    ClearValue(index);
                }

                _duringManualInput = false;
            }
            else if (!visible && (HasTimeInput || NeedConfirm))
            {
                // Closing without confirmation must not leave a pending value
                // in either input when the panel is opened again.
                _pickerStatus[index].SelectedValue = null;
                if (IsRange)
                    _pickerStatus[1 - index].SelectedValue = null;
            }
            else
            {
                _pickerStatus[index].SelectedValue = GetIndexValue(index);
            }

            if (IsRange)
            {
                // don't reset the other one on close
                //_pickerStatus[Math.Abs(index - 1)].SelectedValue = null;

                if (!visible)
                {
                    ResetPlaceholder();
                }
                else
                {
                    _pickerStatus[index].SelectedValue = GetIndexValue(index);
                }
            }

            OverlayVisibleChanged?.Invoke(this, visible);
        }

        protected void SetDisabledTime()
        {
            if (!IsRange || !IsShowTime)
            {
                return;
            }

            var endValue = GetIndexValue(1);
            var startValue = GetIndexValue(0);
            var isSameDate = startValue?.Date == endValue?.Date;

            if (_inputStart.IsOnFocused)
            {
                DisabledHours = dateTime => isSameDate ?
                   _hours.Where(h => h > endValue?.Hour).ToArray() : Array.Empty<int>();
                DisabledMinutes = dateTime => isSameDate && startValue?.Hour == endValue?.Hour ?
                   _minutesSeconds.Where(m => m > endValue?.Minute).ToArray() : Array.Empty<int>();
                DisabledSeconds = dateTime => isSameDate && startValue?.Hour == endValue?.Hour && startValue?.Minute == endValue?.Minute ?
                   _minutesSeconds.Where(s => s > endValue?.Second).ToArray() : Array.Empty<int>();
            }
            else if (_inputEnd.IsOnFocused)
            {
                DisabledHours = dateTime => isSameDate ?
                   _hours.Where(h => h < startValue?.Hour).ToArray() : Array.Empty<int>();
                DisabledMinutes = dateTime => isSameDate && startValue?.Hour == endValue?.Hour ?
                   _minutesSeconds.Where(m => m < startValue?.Minute).ToArray() : Array.Empty<int>();
                DisabledSeconds = dateTime => isSameDate && startValue?.Hour == endValue?.Hour && startValue?.Minute == endValue?.Minute ?
                   _minutesSeconds.Where(s => s < startValue?.Second).ToArray() : Array.Empty<int>();
            }
        }

        protected bool IsValidRange(DateTime newValue, int newValueIndex)
        {
            var otherValue = GetIndexValue(Math.Abs(newValueIndex - 1));

            if (otherValue is null)
            {
                return false;
            }

            return newValueIndex switch
            {
                0 when newValue > otherValue => false,
                1 when newValue < otherValue => false,
                _ => true
            };
        }

        internal void OnNowClick()
        {
            ChangeValue(DateTime.Now, GetOnFocusPickerIndex());
            Close();
        }

        internal bool IsDisabledDate(DateTime input)
        {
            GetPickerPeriod(input, out var periodStart, out var periodEnd);
            if ((MinDate is DateTime minDate && periodEnd < minDate.Date)
                || (MaxDate is DateTime maxDate && periodStart > maxDate.Date))
            {
                return true;
            }

            var disabledCurrentDate = DisabledDate is not null && DisabledDate(input);
            if (!disabledCurrentDate)
            {
                return false;
            }

            var isInitialPickerType = Picker == _pickerStatus[0].InitPicker;

            if (isInitialPickerType)
            {
                return disabledCurrentDate;
            }

            var currentPeriodStartDate = DateHelper.FormatDateByPicker(input, Picker);
            var currentPeriodEndDate = DateHelper.GetNextStartDateOfPeriod(input, Picker).AddDays(-1);

            // This loop can be optimized so that if it is already available in the lower period, the current period is also available.
            for (var curr = currentPeriodStartDate; curr < currentPeriodEndDate; curr = curr.AddDays(1))
            {
                if (!DisabledDate(curr))
                {
                    return false;
                }
            }

            return disabledCurrentDate;
        }

        private void GetPickerPeriod(DateTime input, out DateTime start, out DateTime end)
        {
            start = Picker switch
            {
                DatePickerType.Week => DayOfWeekHelper.GetWeekStartDate(input, Locale.FirstDayOfWeek, out _).Date,
                DatePickerType.Month => new DateTime(input.Year, input.Month, 1),
                DatePickerType.Quarter => new DateTime(input.Year, ((input.Month - 1) / 3 * 3) + 1, 1),
                DatePickerType.Year => new DateTime(input.Year, 1, 1),
                DatePickerType.Decade => new DateTime(Math.Max(1, input.Year / 10 * 10), 1, 1),
                _ => input.Date
            };

            end = Picker switch
            {
                DatePickerType.Week => AddToPeriodEnd(start, days: 6),
                DatePickerType.Month => AddToPeriodEnd(start, months: 1, days: -1),
                DatePickerType.Quarter => AddToPeriodEnd(start, months: 3, days: -1),
                DatePickerType.Year => AddToPeriodEnd(start, years: 1, days: -1),
                DatePickerType.Decade => AddToPeriodEnd(start, years: 10, days: -1),
                _ => start
            };
        }

        private static DateTime AddToPeriodEnd(DateTime start, int years = 0, int months = 0, int days = 0)
        {
            try
            {
                return start.AddYears(years).AddMonths(months).AddDays(days).Date;
            }
            catch (ArgumentOutOfRangeException)
            {
                return DateTime.MaxValue.Date;
            }
        }

        protected void ToDateTimeOffset(DateTime value, out DateTimeOffset? currentValue, out DateTimeOffset newValue)
        {
            var defaultValue = InternalConvert.ToDateTimeOffset(DefaultValue);

            currentValue = InternalConvert.ToDateTimeOffset(CurrentValue);

            var offset = TimeSpan.Zero;

            if (InternalConvert.IsDateTimeOffsetType<TValue>())
            {
                offset = defaultValue?.Offset ?? currentValue?.Offset ?? TimeSpan.Zero;
            }

            newValue = new DateTimeOffset(DateTime.SpecifyKind(value, DateTimeKind.Unspecified), offset);
        }

        private void InvokeOnPanelChange(DateTime date)
        {
            if (!OnPanelChange.HasDelegate)
            {
                return;
            }

            ToDateTimeOffset(date, out _, out DateTimeOffset newValue);

            OnPanelChange.InvokeAsync(new DateTimeChangedEventArgs<TValue>
            {
                Date = InternalConvert.FromDateTimeOffset<TValue>(newValue),
                DateString = _picker.ToString().ToLowerInvariant()
            });
        }

        protected DateTime FormatDateTime(DateTime dateTime)
        {
            switch (Picker)
            {
                case DatePickerType.Time:
                    return dateTime.AddMilliseconds(-dateTime.Millisecond);

                case DatePickerType.Year:
                    return DateHelper.CreateDate(EffectiveCalendar, EffectiveCalendar.GetYear(dateTime), 1, 1, dateTime);

                case DatePickerType.Month:
                case DatePickerType.Quarter:
                    return DateHelper.CreateDate(EffectiveCalendar, EffectiveCalendar.GetYear(dateTime), EffectiveCalendar.GetMonth(dateTime), 1, dateTime);
            }

            if (ShowTime.Value != null)
            {
                if (ShowTime.IsT0 && ShowTime.AsT0)
                {
                    return dateTime.AddMilliseconds(-dateTime.Millisecond);
                }

                if (ShowTime.IsT1 && !string.IsNullOrEmpty(ShowTime.AsT1))
                {
                    var date = dateTime.Date;
                    var splits = ShowTime.AsT1.Split(':');
                    foreach (var item in splits)
                    {
                        switch (item.ToLowerInvariant())
                        {
                            case "hh": date = date.AddHours(dateTime.Hour); break;
                            case "mm": date = date.AddMinutes(dateTime.Minute); break;
                            case "ss": date = date.AddSeconds(dateTime.Second); break;
                        }
                    }

                    return date;
                }
            }

            return dateTime.Date;
        }

        int IDatePicker.GetOnFocusPickerIndex()
        {
            return GetOnFocusPickerIndex();
        }

        void IDatePicker.ChangePlaceholder(string placeholder, int index)
        {
            ChangePlaceholder(placeholder, index);
        }

        void IDatePicker.ResetPlaceholder(int index)
        {
            ResetPlaceholder(index);
        }

        void IDatePicker.ChangePreviewValue(string value, int index)
        {
            ChangePreviewValue(value, index);
        }

        void IDatePicker.ResetPreviewValue(int index)
        {
            ResetPreviewValue(index);
        }

        bool IDatePicker.IsDateSelected(DateTime date)
        {
            return IsDateSelected(date);
        }

        string IDatePicker.GetFormatValue(DateTime value, int index)
        {
            return GetFormatValue(value, index);
        }

        void IDatePicker.ChangePickerType(DatePickerType type)
        {
            ChangePickerType(type);
        }

        void IDatePicker.ChangePickerType(DatePickerType type, int index)
        {
            ChangePickerType(type, index);
        }

        void IDatePicker.Close()
        {
            Close();
        }
    }
}
