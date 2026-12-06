---
category: Components
type: Data Display
cols: 1
title: Calendar
cover: https://gw.alipayobjects.com/zos/antfincdn/dPQmLq08DI/Calendar.svg
---

A container that displays data in calendar form.

## When To Use

When data is in the form of dates, such as schedules, timetables, price calendars, or lunar calendars. Calendar supports switching between month and year views.

## API

Calendar uses .NET `DateTime` and `CultureInfo`. Use `CultureInfo` to select the locale and `DateCalendar` to supply a specific calendar system. `DefaultValue` sets the initial date, while `Value` and `OnChange` provide controlled updates.

| Property | Description | Type | Default | Version |
| --- | --- | --- | --- | --- |
| ClassNames | Customize the `root`, `header`, `body`, `content`, `item`, and `itemContent` semantic classes with a map or callback. | `OneOf<Dictionary<string, string>, Func<CalendarSemanticContext, Dictionary<string, string>>>` | - | 6.0.0 |
| CultureInfo | Culture used for localized headers, formatting, and parsing. | `CultureInfo` | Current UI culture |  |
| DateCalendar | .NET calendar used for date selection and panel navigation. | `System.Globalization.Calendar` | `CultureInfo.Calendar` |  |
| DateCellRender | Append custom content to date cells. | `Func<DateTime, RenderFragment>` | - |  |
| DateFullCellRender | Customize the date value area. | `Func<DateTime, RenderFragment>` | - |  |
| DefaultValue | Initial date shown by the calendar. | `DateTime` | Current date |  |
| DisabledDate | Determine whether a date is unavailable. | `Func<DateTime, bool>` | - |  |
| FullScreen | Whether the calendar uses the full layout. | `bool` | `true` |  |
| HeaderRender | Render a custom calendar header. | `Func<CalendarHeaderRenderArgs, RenderFragment>` | - |  |
| Locale | Custom date picker locale data. | `DatePickerLocale` | Current locale |  |
| Mode | Display mode: month or year. | `CalendarMode` | `Month` |  |
| MonthCellRender | Append custom content to month cells. | `Func<DateTime, RenderFragment>` | - |  |
| MonthFullCellRender | Customize the month value area. | `Func<DateTime, RenderFragment>` | - |  |
| OnChange | Called when the selected date changes. | `EventCallback<DateTime>` | - |  |
| OnModeChange | Called when switching between month and year mode. | `EventCallback<CalendarMode>` | - | 5.6.0 |
| OnPanelChange | Called when the visible panel or mode changes. | `Action<DateTime, DatePickerType>` | - |  |
| OnSelect | Called when a date is selected (legacy callback). | `EventCallback<DateTime>` | - |  |
| OnSelectWithInfo | Called when a date is selected, including its `date`, `month`, `year`, or `customize` source. | `EventCallback<CalendarSelectInfo>` | - | 5.6.0 |
| ShowWeek | Display week numbers in month mode. | `bool` | `false` | 5.23.0 |
| Styles | Customize inline styles for the six semantic nodes with a map or callback. | `OneOf<Dictionary<string, Dictionary<string, string>>, Func<CalendarSemanticContext, Dictionary<string, Dictionary<string, string>>>>` | - | 6.0.0 |
| ValidRange | Restrict the calendar to a date range. | `DateTime[]` | - |  |
| Value | Currently selected date. | `DateTime` | Current date |  |

`DateFullCellRender`/`MonthFullCellRender` and the two append renderers are Blazor equivalents for the older React render hooks. React v6 also exposes `cellRender` and `fullCellRender` with a richer origin-node context; those callback shapes are not currently represented by these Blazor parameters.
