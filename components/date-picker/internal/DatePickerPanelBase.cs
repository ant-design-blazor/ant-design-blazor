// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Globalization;
using AntDesign.Core.Documentation;
using AntDesign.Internal;
using Microsoft.AspNetCore.Components;

namespace AntDesign
{
    public class DatePickerPanelBase<TValue> : PickerPanelBase
    {
        [CascadingParameter]
        internal IDatePicker DatePicker { get; set; }

        [CascadingParameter]
        internal Calendar CalendarComponent { get; set; }

        [Parameter]
        public string PrefixCls { get; set; }

        [Parameter]
        public DatePickerType Picker { get; set; }

        [Parameter]
        public bool IsRange { get; set; } = false;

        [Parameter]
        public bool IsCalendar { get; set; } = false;

        [Parameter]
        public bool IsShowHeader { get; set; } = true;

        /// <summary>
        /// Used only by DatePickerWithTimePanel
        /// </summary>
        [Parameter]
        public bool IsShowTime { get; set; } = false;

        [Parameter]
        public DatePickerLocale Locale { get; set; }

        [Parameter]
        public CultureInfo CultureInfo { get; set; }

        [Parameter]
        [PublicApi("1.7.0")]
        public System.Globalization.Calendar DateCalendar { get; set; }

        protected System.Globalization.Calendar Calendar => DateCalendar ?? CultureInfo.Calendar;

        protected string FormatDate(DateTime date, string format) => CalendarFormatter.FormatDate(date, format, CultureInfo, Calendar);
        protected string FormatYear(DateTime date, string format) => CalendarFormatter.FormatYear(date, format, CultureInfo, Calendar);
        protected string FormatMonth(DateTime date, string format) => CalendarFormatter.FormatMonth(date, format, CultureInfo, Calendar);
        protected string FormatDay(DateTime date) => CalendarFormatter.FormatDay(date, Calendar, CultureInfo);

        [Parameter]
        public Action ClosePanel { get; set; }

        [Parameter]
        public Action<DateTime, int?> ChangePickerValue { get; set; } //nullable int as picker index is no longer needed here unless forced

        [Parameter]
        public Action<DateTime, int> ChangeValue { get; set; }

        [Parameter]
        public Action<DatePickerType, int> ChangePickerType { get; set; }

        [Parameter]
        public Func<int, DateTime> GetIndexPickerValue { get; set; }

        [Parameter]
        public Func<int, DateTime?> GetIndexValue { get; set; }

        [Parameter]
        public Func<DateTime, bool> DisabledDate { get; set; } = null;

        /// <summary>
        /// for Calendar.DateFullCellRender、DatePicker.DateRender
        /// </summary>
        [Parameter]
        public Func<DateTime, DateTime, RenderFragment> DateRender { get; set; }

        /// <summary>
        /// for Calendar.MonthFullCellRender、DatePicker.MonthCellRender
        /// </summary>
        [Parameter]
        public Func<DateTime, RenderFragment> MonthCellRender { get; set; }

        /// <summary>
        /// for Calendar.DateCellRender
        /// </summary>
        [Parameter]
        public Func<DateTime, RenderFragment> CalendarDateRender { get; set; }

        /// <summary>
        /// for Calendar.MonthCellRender
        /// </summary>
        [Parameter]
        public Func<DateTime, RenderFragment> CalendarMonthCellRender { get; set; }

        [Parameter]
        public RenderFragment RenderExtraFooter { get; set; }

        [Parameter]
        public RenderFragment<DatePickerButtonContext> NowButton { get; set; }

        [Parameter]
        public RenderFragment<DatePickerButtonContext> OkButton { get; set; }

        [Parameter]
        public bool Use12Hours { get; set; }

        [Parameter]
        public bool ShowWeek { get; set; }

        protected string CalendarSemanticClass(string slot)
            => IsCalendar ? CalendarComponent?.SemanticClass(slot) : null;

        protected string CalendarSemanticClass(string slot, string existing)
        {
            var semanticClass = CalendarSemanticClass(slot);
            if (string.IsNullOrWhiteSpace(existing)) return semanticClass;
            if (string.IsNullOrWhiteSpace(semanticClass)) return existing;
            return $"{existing} {semanticClass}";
        }

        protected string CalendarSemanticStyle(string slot, string existing = null)
            => IsCalendar ? CalendarComponent?.SemanticStyle(slot, existing) : existing;

        protected Dictionary<string, object> GetAttributes() => new Dictionary<string, object>()
            {
                { "PrefixCls", PrefixCls },
                { "Picker", Picker },
                { "Locale", Locale },
                { "CultureInfo", CultureInfo },
                { "DateCalendar", DateCalendar },
                { "ClosePanel", ClosePanel },
                { "ChangePickerValue", ChangePickerValue },
                { "ChangeValue", ChangeValue },
                { "ChangePickerType", ChangePickerType },
                { "GetIndexPickerValue", GetIndexPickerValue },
                { "GetIndexValue", GetIndexValue },
                { "DisabledDate", DisabledDate },
                { "DateRender", DateRender },
                { "MonthCellRender", MonthCellRender },
                { "CalendarDateRender", CalendarDateRender },
                { "CalendarMonthCellRender", CalendarMonthCellRender },
                { "RenderExtraFooter", RenderExtraFooter },
                { "IsRange", IsRange },
                { "PickerIndex", PickerIndex },
                { "IsCalendar", IsCalendar },
                { "IsShowHeader", IsShowHeader },
                { "IsShowTime", IsShowTime },
                { "ShowWeek", ShowWeek} 
            };

        protected static Dictionary<DatePickerType, string> PickerTypeMap = new()
        {
            [DatePickerType.Date] = "date",
            [DatePickerType.Decade] = "decade",
            [DatePickerType.Month] = "month",
            [DatePickerType.Quarter] = "quarter",
            [DatePickerType.Time] = "time",
            [DatePickerType.Week] = "week",
            [DatePickerType.Year] = "year"
        };

        protected void OnSelectTime(DateTime date) => OnSelect?.Invoke(date, GetPickerIndex());

        protected void OnSelectDate(DateTime date) => OnSelect?.Invoke(CombineNewShowDate(year: Calendar.GetYear(date), month: Calendar.GetMonth(date), day: Calendar.GetDayOfMonth(date)), GetPickerIndex());

        protected void OnSelectYear(DateTime date) => OnSelect?.Invoke(CombineNewShowDate(year: Calendar.GetYear(date)), GetPickerIndex());

        protected void OnSelectQuarter(DateTime date) => OnSelect?.Invoke(CombineNewShowDate(month: Calendar.GetMonth(date)), GetPickerIndex());

        protected void OnSelectMonth(DateTime date) => OnSelect?.Invoke(CombineNewShowDate(month: Calendar.GetMonth(date)), GetPickerIndex());

        protected void OnSelectDay(DateTime date) => OnSelect?.Invoke(CombineNewShowDate(day: date.Day), GetPickerIndex());

        protected void OnSelectHour(DateTime date) => OnSelect?.Invoke(CombineNewShowDate(hour: date.Hour), GetPickerIndex());

        protected void OnSelectMinute(DateTime date) => OnSelect?.Invoke(CombineNewShowDate(minute: date.Minute), GetPickerIndex());

        protected void OnSelectSecond(DateTime date) => OnSelect?.Invoke(CombineNewShowDate(second: date.Second), GetPickerIndex());

        protected void OnPreviewHour(DateTime date) => PreviewValue(CombineNewShowDate(hour: date.Hour));

        protected void OnPreviewMinute(DateTime date) => PreviewValue(CombineNewShowDate(minute: date.Minute));

        protected void OnPreviewSecond(DateTime date) => PreviewValue(CombineNewShowDate(second: date.Second));

        protected void ResetPreviewValue() => DatePicker.ResetPreviewValue(GetPickerIndex());

        private void PreviewValue(DateTime date)
        {
            var index = GetPickerIndex();
            DatePicker.ChangePreviewValue(DatePicker.GetFormatValue(date, index), index);
        }

        protected void OnSelectShowYear(DateTime date) => ChangePickerValue(CombineNewShowDate(year: Calendar.GetYear(date)), GetPickerIndex());

        protected void OnSelectShowMonth(DateTime date) => ChangePickerValue(CombineNewShowDate(month: Calendar.GetMonth(date)), GetPickerIndex());

        protected void OnSelectShowDay(DateTime date) => ChangePickerValue(CombineNewShowDate(day: Calendar.GetDayOfMonth(date)), GetPickerIndex());

        protected DateTime CombineNewShowDate(
            int? year = null,
            int? month = null,
            int? day = null,
            int? hour = null,
            int? minute = null,
            int? second = null) => DateHelper.CombineNewDate(
                PickerValue, Calendar,
                year,
                month,
                day,
                hour,
                minute,
                second
                );

        protected void ChangePickerYearValue(int interval)
        {
            DateTime baseDate;
            if (IsShowTime || PickerIndex == 0)
            {
                baseDate = PickerValue;
            }
            else
            {
                baseDate = Picker switch
                {
                    DatePickerType.Date => Calendar.AddMonths(PickerValue, -1),
                    DatePickerType.Week => Calendar.AddMonths(PickerValue, -1),
                    DatePickerType.Year => Calendar.AddYears(PickerValue, -10),
                    _ => Calendar.AddYears(PickerValue, -1)
                };
            }
            ChangePickerValue(Calendar.AddYears(baseDate, interval), null);
        }

        protected void ChangePickerMonthValue(int interval)
        {
            DateTime baseDate;
            if (IsShowTime || PickerIndex == 0)
                baseDate = PickerValue;
            else
                baseDate = Calendar.AddMonths(PickerValue, -1);
            ChangePickerValue(Calendar.AddMonths(baseDate, interval), null);
        }

        protected void Close() => ClosePanel?.Invoke();

        protected DateTime PickerValue { get => GetIndexPickerValue(PickerIndex); }

        protected DateTime? Value { get => GetIndexValue(GetPickerIndex()); }

        public void PopUpPicker(DatePickerType type) => ChangePickerType(type, PickerIndex);

        protected override void OnInitialized()
        {
            base.OnInitialized();

            ClassMapper.Add($"{PrefixCls}-panel")
                .If($"{PrefixCls}-panel-rtl", () => RTL);
        }

        protected int GetPickerIndex() => IsRange && !IsShowTime ? DatePicker.GetOnFocusPickerIndex() : PickerIndex;
    }
}
