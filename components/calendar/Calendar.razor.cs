// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using AntDesign.Core.Documentation;
using Microsoft.AspNetCore.Components;

namespace AntDesign
{
    /**
    <summary>
    <para>Container for displaying data in calendar form.</para>

    <h2>When To Use</h2>

    <para>When data is in the form of dates, such as schedules, timetables, prices calendar, lunar calendar. This component also supports Year/Month switch.</para>
    </summary>
     */
    [Documentation(DocumentationCategory.Components, DocumentationType.DataDisplay, "https://gw.alipayobjects.com/zos/antfincdn/dPQmLq08DI/Calendar.svg", Columns = 1, Title = "Calendar", SubTitle = "日历")]
    public partial class Calendar : AntDomComponentBase, IDatePicker
    {
        DateTime IDatePicker.CurrentDate { get; set; } = DateTime.Now;
        DateTime? IDatePicker.HoverDateTime { get; set; }

        /// <summary>
        /// Selected value for calendar
        /// </summary>
        /// <default value="DateTime.Now"/>
        [Parameter]
        public DateTime Value { get; set; } = DateTime.Now;

        private DateTime _defaultValue;

        /// <summary>
        /// Default value for selected date. When set, will set <see cref="Value"/>
        /// </summary>
        [Parameter]
        public DateTime DefaultValue
        {
            get
            {
                return _defaultValue;
            }
            set
            {
                _defaultValue = value;
                Value = _defaultValue;
            }
        }

        /// <summary>
        /// Validate range of dates or selection
        /// </summary>
        [Parameter]
        public DateTime[] ValidRange { get; set; }

        /// <summary>
        /// Display mode. See <see cref="CalendarMode"/> for valid options
        /// </summary>
        /// <default value="CalendarMode.Month"/>
        [Parameter]
        public CalendarMode Mode { get; set; } = CalendarMode.Month;

        /// <summary>
        /// Whether the calendar should take up all available space or not
        /// </summary>
        /// <default value="true"/>
        [Parameter]
        public bool FullScreen { get; set; } = true;

        /// <summary>Whether to show the week number column.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public bool ShowWeek { get; set; }

        /// <summary>Callback when the calendar display mode changes.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public EventCallback<CalendarMode> OnModeChange { get; set; }

        /// <summary>
        /// Callback executed when a date is selected
        /// </summary>
        [Obsolete("Use OnChange instead")]
        [Parameter]
        public EventCallback<DateTime> OnSelect { get; set; }

        /// <summary>
        /// Callback executed when a date is selected
        /// </summary>
        [Parameter]
        public EventCallback<DateTime> OnChange { get; set; }

        /// <summary>
        /// Function to render a custom header
        /// </summary>
        [Parameter]
        public Func<CalendarHeaderRenderArgs, RenderFragment> HeaderRender { get; set; }

        /// <summary>
        /// Customize the display of the date cell, the returned content will be appended to the cell
        /// </summary>
        [Parameter]
        public Func<DateTime, RenderFragment> DateCellRender { get; set; }

        /// <summary>
        /// Customize the display of the date cell, the returned content will override the cell
        /// </summary>
        [Parameter]
        public Func<DateTime, RenderFragment> DateFullCellRender { get; set; }

        /// <summary>
        /// Customize the display of the month cell, the returned content will be appended to the cell
        /// </summary>
        [Parameter]
        public Func<DateTime, RenderFragment> MonthCellRender { get; set; }

        /// <summary>
        /// Customize the display of the month cell, the returned content will override the cell
        /// </summary>
        [Parameter]
        public Func<DateTime, RenderFragment> MonthFullCellRender { get; set; }

        /// <summary>Customize date and month cell content, replacing the legacy date/month cell render callbacks.</summary>
        [Parameter]
        [PublicApi("5.4.0")]
        public Func<DatePickerCellRenderContext, RenderFragment> CellRender { get; set; }

        /// <summary>Customize the complete date or month cell.</summary>
        [Parameter]
        [PublicApi("5.4.0")]
        public Func<DatePickerCellRenderContext, RenderFragment> FullCellRender { get; set; }

        /// <summary>
        /// Callback executed when the type of calendar being viewed changes
        /// </summary>
        [Parameter]
        public Action<DateTime, DatePickerType> OnPanelChange { get; set; }

        /// <summary>
        /// Function to determine if a specific date is disabled
        /// </summary>
        [Parameter]
        public Func<DateTime, bool> DisabledDate { get; set; } = null;

        /// <summary>
        /// Locale information for UI and date formatting
        /// </summary>
        [Parameter]
        public DatePickerLocale Locale { get; set; } = LocaleProvider.CurrentLocale.DatePicker;

        /// <summary>
        /// Culture information used for formatting
        /// </summary>
        [Parameter]
        public CultureInfo CultureInfo { get; set; } = LocaleProvider.CurrentLocale.CurrentCulture;

        /// <summary>
        /// .NET calendar used for date selection and panel navigation. When omitted, the calendar of <see cref="CultureInfo"/> is used.
        /// </summary>
        [Parameter]
        public System.Globalization.Calendar DateCalendar { get; set; }

        /// <summary>Additional class name applied to the calendar root.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public string RootClassName { get; set; }

        /// <summary>Semantic classes keyed by root, header, body, content, item, and itemContent.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public IReadOnlyDictionary<string, string> ClassNames { get; set; }

        /// <summary>Computes semantic classes from the current calendar parameters.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public Func<Calendar, IReadOnlyDictionary<string, string>> ClassNamesFunc { get; set; }

        /// <summary>Semantic inline styles keyed by root, header, body, content, item, and itemContent.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public IReadOnlyDictionary<string, string> Styles { get; set; }

        /// <summary>Computes semantic inline styles from the current calendar parameters.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public Func<Calendar, IReadOnlyDictionary<string, string>> StylesFunc { get; set; }

        private IReadOnlyDictionary<string, string> _resolvedClassNames;
        private IReadOnlyDictionary<string, string> _resolvedStyles;

        internal string SemanticClass(string slot, string baseClass)
        {
            if (_resolvedClassNames == null || !_resolvedClassNames.TryGetValue(slot, out var customClass) || string.IsNullOrWhiteSpace(customClass))
                return baseClass;
            return string.IsNullOrWhiteSpace(baseClass) ? customClass : $"{baseClass} {customClass}";
        }

        internal string SemanticStyle(string slot, string baseStyle = null)
        {
            var semanticStyle = _resolvedStyles != null && _resolvedStyles.TryGetValue(slot, out var value) ? value : null;
            if (string.IsNullOrWhiteSpace(baseStyle)) return semanticStyle;
            if (string.IsNullOrWhiteSpace(semanticStyle)) return baseStyle;
            return $"{baseStyle.Trim().TrimEnd(';')}; {semanticStyle}";
        }

        protected DatePickerType _picker;
        protected readonly DateTime[] PickerValues = new DateTime[] { DateTime.Now, DateTime.Now };
        protected Stack<DatePickerType> _prePickerStack = new Stack<DatePickerType>();

        internal readonly string PrefixCls = "ant-picker-calendar";

        event EventHandler<bool> IDatePicker.OverlayVisibleChanged
        {
            add
            {
                throw new NotImplementedException();
            }

            remove
            {
                throw new NotImplementedException();
            }
        }

        protected override void OnInitialized()
        {
            base.OnInitialized();

            _picker = Mode switch
            {
                CalendarMode.Month => DatePickerType.Date,
                CalendarMode.Year => DatePickerType.Month,
                _ => DatePickerType.Date
            };

            if (ValidRange != null)
            {
                if (Value < ValidRange[0])
                {
                    Value = ValidRange[0];
                }
                else if (Value > ValidRange[1])
                {
                    Value = ValidRange[1];
                }
            }
        }

        protected override void OnParametersSet()
        {
            _resolvedClassNames = ClassNamesFunc?.Invoke(this) ?? ClassNames;
            _resolvedStyles = StylesFunc?.Invoke(this) ?? Styles;
            this.SetClass();

            base.OnParametersSet();
        }

        protected void SetClass()
        {
            this.ClassMapper.Clear()
                .Add(PrefixCls)
                .If($"{PrefixCls}-full", () => FullScreen)
                .If($"{PrefixCls}-rtl", () => RTL)
                .Add("css-var-root")
                .Add(Class)
                .Add(RootClassName)
               ;
        }

        protected void OnSelectValue(DateTime date)
        {
            Value = date;

            OnSelect.InvokeAsync(date);
            OnChange.InvokeAsync(date);
            StateHasChanged();
        }

        internal void ChangeValue(DateTime date)
        {
            OnSelectValue(date);
        }

        internal void OnSelectValue(DateTime date, int index)
        {
            OnSelectValue(date);
        }

        internal async Task ChangeMode(CalendarMode mode)
        {
            Mode = mode;

            DatePickerType picker = Mode switch
            {
                CalendarMode.Month => DatePickerType.Date,
                CalendarMode.Year => DatePickerType.Month,
                _ => DatePickerType.Date
            };

            _prePickerStack.Push(_picker);
            _picker = picker;

            OnPanelChange?.Invoke(PickerValues[0], _picker);
            await OnModeChange.InvokeAsync(mode);

            StateHasChanged();
        }

        public void ChangePickerType(DatePickerType type, int index)
        {
        }

        public void ChangePickerType(DatePickerType type)
        {
        }

        string IDatePicker.GetFormatValue(DateTime value, int index)
        {
            return CalendarFormatter.FormatDate(value, CultureInfo.DateTimeFormat.ShortDatePattern, CultureInfo, DateCalendar ?? CultureInfo.Calendar);
        }

        void IDatePicker.ChangePlaceholder(string placeholder, int index)
        {
        }

        void IDatePicker.ChangePreviewValue(string value, int index)
        {
        }

        int IDatePicker.GetOnFocusPickerIndex()
        {
            return 0;
        }

        void IDatePicker.ResetPlaceholder(int index)
        {

        }

        void IDatePicker.ResetPreviewValue(int index)
        {
        }

        bool IDatePicker.IsDateSelected(DateTime date)
        {
            return false;
        }

        void IDatePicker.Close()
        {

        }

        internal DatePickerType Picker { get { return _picker; } }
    }
}
