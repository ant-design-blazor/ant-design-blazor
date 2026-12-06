// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using AntDesign.Core.Documentation;
using Microsoft.AspNetCore.Components;
using OneOf;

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

        /// <summary>Whether to display the week number column in month mode.</summary>
        [Parameter]
        [PublicApi("5.23.0")]
        public bool ShowWeek { get; set; }

        /// <summary>Customize Calendar semantic classes.</summary>
        [Parameter]
        [PublicApi("6.0.0")]
        public OneOf<Dictionary<string, string>, Func<CalendarSemanticContext, Dictionary<string, string>>> ClassNames { get; set; }

        /// <summary>Customize Calendar semantic inline styles.</summary>
        [Parameter]
        [PublicApi("6.0.0")]
        public OneOf<Dictionary<string, Dictionary<string, string>>, Func<CalendarSemanticContext, Dictionary<string, Dictionary<string, string>>>> Styles { get; set; }

        /// <summary>
        /// Callback executed when a date is selected
        /// </summary>
        [Obsolete("Use OnChange instead")]
        [Parameter]
        public EventCallback<DateTime> OnSelect { get; set; }

        /// <summary>Called when a date is selected, including the selection source (`date`, `month`, `year`, or `customize`).</summary>
        [Parameter]
        [PublicApi("5.6.0")]
        public EventCallback<CalendarSelectInfo> OnSelectWithInfo { get; set; }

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

        /// <summary>
        /// Callback executed when the type of calendar being viewed changes
        /// </summary>
        [Parameter]
        public Action<DateTime, DatePickerType> OnPanelChange { get; set; }

        /// <summary>Called when the calendar switches between month and year mode.</summary>
        [Parameter]
        [PublicApi("5.6.0")]
        public EventCallback<CalendarMode> OnModeChange { get; set; }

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
            this.SetClass();

            base.OnParametersSet();
        }

        protected void SetClass()
        {
            this.ClassMapper.Clear()
                .Add(PrefixCls)
                .If($"{PrefixCls}-full", () => FullScreen)
                .If($"{PrefixCls}-rtl", () => RTL)
               ;
        }

        private Dictionary<string, string> ResolvedClassNames => ClassNames.Match(
            map => map,
            callback => callback?.Invoke(new CalendarSemanticContext(this)));

        private Dictionary<string, Dictionary<string, string>> ResolvedStyles => Styles.Match(
            map => map,
            callback => callback?.Invoke(new CalendarSemanticContext(this)));

        internal string SemanticClass(string slot)
            => ResolvedClassNames != null && ResolvedClassNames.TryGetValue(slot, out var value) ? value : null;

        internal string SemanticStyle(string slot, string existing = null)
        {
            var semanticStyle = ResolvedStyles != null && ResolvedStyles.TryGetValue(slot, out var value) ? FormatStyle(value) : null;
            if (string.IsNullOrWhiteSpace(existing)) return semanticStyle;
            if (string.IsNullOrWhiteSpace(semanticStyle)) return existing;
            return $"{existing.Trim().TrimEnd(';')}; {semanticStyle.Trim().TrimStart(';')}";
        }

        private string RootClass
        {
            get
            {
                var semanticClass = SemanticClass("root");
                return string.IsNullOrWhiteSpace(semanticClass) ? ClassMapper.Class : $"{ClassMapper.Class} {semanticClass}";
            }
        }

        private static string FormatStyle(Dictionary<string, string> declarations)
        {
            if (declarations == null || declarations.Count == 0) return null;

            var result = new StringBuilder();
            foreach (var declaration in declarations)
            {
                if (string.IsNullOrWhiteSpace(declaration.Value)) continue;
                if (result.Length > 0) result.Append(' ');
                result.Append(ToCssPropertyName(declaration.Key)).Append(": ").Append(declaration.Value.Trim().TrimEnd(';')).Append(';');
            }

            return result.Length == 0 ? null : result.ToString();
        }

        private static string ToCssPropertyName(string propertyName)
        {
            if (string.IsNullOrEmpty(propertyName) || propertyName.StartsWith("--", StringComparison.Ordinal)) return propertyName;
            var result = new StringBuilder(propertyName.Length + 4);
            foreach (var character in propertyName)
            {
                if (char.IsUpper(character)) result.Append('-').Append(char.ToLowerInvariant(character));
                else result.Append(character);
            }

            return result.ToString();
        }

        protected void OnSelectValue(DateTime date)
        {
            var source = _picker switch
            {
                DatePickerType.Month => CalendarSelectSource.Month,
                DatePickerType.Year => CalendarSelectSource.Year,
                _ => CalendarSelectSource.Date,
            };
            ApplySelection(date, source);
        }

        internal void ChangeValue(DateTime date)
        {
            ApplySelection(date, CalendarSelectSource.Customize);
        }

        private void ApplySelection(DateTime date, CalendarSelectSource source)
        {
            Value = date;
            _ = OnSelect.InvokeAsync(date);
            _ = OnSelectWithInfo.InvokeAsync(new CalendarSelectInfo(date, source));
            _ = OnChange.InvokeAsync(date);
            StateHasChanged();
        }

        internal void OnSelectValue(DateTime date, int index)
        {
            OnSelectValue(date);
        }

        internal void ChangeMode(CalendarMode mode)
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
            _ = OnModeChange.InvokeAsync(mode);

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

        void IDatePicker.Close()
        {

        }

        internal DatePickerType Picker { get { return _picker; } }
    }
}
