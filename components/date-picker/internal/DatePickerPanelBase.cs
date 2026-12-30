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

        internal Calendar CalendarComponent => IsCalendar ? DatePicker as Calendar : null;

        // Calendar shares the grid but exposes its slots directly, without the popup prefix.
        internal string PanelClass(string slot, string baseClass) =>
            CalendarComponent?.SemanticClass(slot, baseClass)
            ?? (DatePicker as DatePickerBase<TValue>)?.SemanticClass("popup." + slot, baseClass)
            ?? baseClass;

        internal string PanelStyle(string slot) =>
            CalendarComponent?.SemanticStyle(slot)
            ?? (DatePicker as DatePickerBase<TValue>)?.SemanticStyle("popup." + slot);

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

        [Parameter]
        public Func<DatePickerCellRenderContext, RenderFragment> CellRender { get; set; }

        [Parameter]
        public Func<DatePickerCellRenderContext, RenderFragment> FullCellRender { get; set; }

        [Parameter] public RenderFragment PrevIcon { get; set; }
        [Parameter] public RenderFragment NextIcon { get; set; }
        [Parameter] public RenderFragment SuperPrevIcon { get; set; }
        [Parameter] public RenderFragment SuperNextIcon { get; set; }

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
        public bool Use12Hours { get; set; }

        [Parameter]
        public int HourStep { get; set; } = 1;

        [Parameter]
        public int MinuteStep { get; set; } = 1;

        [Parameter]
        public int SecondStep { get; set; } = 1;

        [Parameter]
        public bool ShowWeek { get; set; }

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
                { "CellRender", CellRender },
                { "FullCellRender", FullCellRender },
                { "PrevIcon", PrevIcon },
                { "NextIcon", NextIcon },
                { "SuperPrevIcon", SuperPrevIcon },
                { "SuperNextIcon", SuperNextIcon },
                { "MonthCellRender", MonthCellRender },
                { "CalendarDateRender", CalendarDateRender },
                { "CalendarMonthCellRender", CalendarMonthCellRender },
                { "RenderExtraFooter", RenderExtraFooter },
                { "IsRange", IsRange },
                { "PickerIndex", PickerIndex },
                { "IsCalendar", IsCalendar },
                { "IsShowHeader", IsShowHeader },
                { "IsShowTime", IsShowTime },
                { "HourStep", Math.Max(1, HourStep) },
                { "MinuteStep", Math.Max(1, MinuteStep) },
                { "SecondStep", Math.Max(1, SecondStep) },
                { "ShowWeek", ShowWeek} 
            };

        protected RenderFragment RenderPickerCell(DateTime current, RenderFragment originNode, string subType = null)
        {
            if (CellRender is not null)
            {
                return CellRender(new DatePickerCellRenderContext(
                    current,
                    DatePicker?.CurrentDate ?? DateTime.Today,
                    IsRange ? (PickerIndex == 0 ? "start" : "end") : null,
                    Picker,
                    Locale,
                    subType,
                    originNode,
                    PrefixCls)) ?? originNode;
            }

            if (!IsCalendar && subType is null && Picker == DatePickerType.Date && DateRender is not null)
            {
                return DateRender(current, DatePicker.CurrentDate);
            }

            if (!IsCalendar && subType is null && Picker == DatePickerType.Month && MonthCellRender is not null)
            {
                return MonthCellRender(current);
            }

            return originNode;
        }

        protected RenderFragment RenderCalendarFullCell(DateTime current, RenderFragment originNode)
        {
            if (FullCellRender is not null)
            {
                return FullCellRender(new DatePickerCellRenderContext(
                    current,
                    DatePicker?.CurrentDate ?? DateTime.Today,
                    null,
                    Picker,
                    Locale,
                    null,
                    originNode,
                    PrefixCls)) ?? originNode;
            }

            if (Picker == DatePickerType.Date && DateRender is not null)
            {
                return DateRender(current, DatePicker.CurrentDate);
            }

            if (Picker == DatePickerType.Month && MonthCellRender is not null)
            {
                return MonthCellRender(current);
            }

            return originNode;
        }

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

        protected void OnSelectDate(DateTime date) => OnSelect?.Invoke(CombineNewShowDate(year: date.Year, month: date.Month, day: date.Day), GetPickerIndex());

        protected void OnSelectYear(DateTime date) => OnSelect?.Invoke(CombineNewShowDate(year: date.Year), GetPickerIndex());

        protected void OnSelectQuarter(DateTime date) => OnSelect?.Invoke(CombineNewShowDate(month: date.Month), GetPickerIndex());

        protected void OnSelectMonth(DateTime date) => OnSelect?.Invoke(CombineNewShowDate(month: date.Month), GetPickerIndex());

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

        protected void OnSelectShowYear(DateTime date) => ChangePickerValue(CombineNewShowDate(year: date.Year), GetPickerIndex());

        protected void OnSelectShowMonth(DateTime date) => ChangePickerValue(CombineNewShowDate(month: date.Month), GetPickerIndex());

        protected void OnSelectShowDay(DateTime date) => ChangePickerValue(CombineNewShowDate(day: date.Day), GetPickerIndex());

        protected DateTime CombineNewShowDate(
            int? year = null,
            int? month = null,
            int? day = null,
            int? hour = null,
            int? minute = null,
            int? second = null) => DateHelper.CombineNewDate(
                PickerValue,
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
                    DatePickerType.Date => PickerValue.AddMonths(-1),
                    DatePickerType.Week => PickerValue.AddMonths(-1),
                    DatePickerType.Year => PickerValue.AddYears(-10),
                    _ => PickerValue.AddYears(-1)
                };
            }
            ChangePickerValue(DateHelper.AddYearsSafely(baseDate, interval), null);
        }

        protected void ChangePickerMonthValue(int interval)
        {
            DateTime baseDate;
            if (IsShowTime || PickerIndex == 0)
                baseDate = PickerValue;
            else
                baseDate = PickerValue.AddMonths(-1);
            ChangePickerValue(DateHelper.AddMonthsSafely(baseDate, interval), null);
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
