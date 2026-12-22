---
category: Components
type: Data Display
cols: 1
title: Calendar
cover: https://gw.alipayobjects.com/zos/antfincdn/dPQmLq08DI/Calendar.svg
---

Container for displaying data in calendar form.

## When To Use

When data is in the form of dates, such as schedules, timetables, prices calendar, lunar calendar. This component also supports Year/Month switch.

## API

Calendar uses the current .NET culture for localized headers and date formatting. Set `CultureInfo` or the component `Locale` to customize it.

```razor
<Calendar
  cellRender={cellRender}
  onPanelChange={onPanelChange}
  onSelect={onSelect}
/>
```

| Property | Description | Type | Default | Version |
| --- | --- | --- | --- | --- |
| cellRender | Customize date and month cell content. This takes precedence over `dateCellRender` and `monthCellRender`. | `Func<DatePickerCellRenderContext, RenderFragment>` | - | 5.4.0 |
| dateCellRender | Customize the display of the date cell, the returned content will be appended to the cell | Func(DateTime) => RenderFragment | - |  |
| dateFullCellRender | Customize the display of the date cell, the returned content will override the cell | Func(DateTime) => RenderFragment | - |  |
| defaultValue | The date selected by default | DateTime | default date |  |
| disabledDate | Function that specifies the dates that cannot be selected | (DateTime) => boolean | - |  |
| fullscreen | Whether to display in full-screen | boolean | `true` |  |
| fullCellRender | Customize the complete date or month cell. This takes precedence over the legacy full cell render callbacks. | `Func<DatePickerCellRenderContext, RenderFragment>` | - | 5.4.0 |
| locale | Calendar locale configuration | `DatePickerLocale` | Current locale |  |
| mode | The display mode of the calendar | `CalendarMode.Month` \| `CalendarMode.Year` | `CalendarMode.Month` |  |
| monthCellRender | Customize the display of the month cell, the returned content will be appended to the cell | Func(DateTime) => RenderFragment | - |  |
| monthFullCellRender | Customize the display of the month cell, the returned content will override the cell | Func(DateTime) => RenderFragment | - |  |
| validRange | to set valid range | [DateTime, DateTime] | - |  |
| value | The current selected date | DateTime | current date |  |
| onPanelChange | Callback when the displayed panel changes | `Action<DateTime, DatePickerType>` | - |  |
| onSelect | Callback when a date is selected | `EventCallback<DateTime>` | - |  |
| onChange | Callback when the selected date changes | `EventCallback<DateTime>` | - |  |
| headerRender | Render a custom calendar header | `Func<CalendarHeaderRenderArgs, RenderFragment>` | - |  |
| Locale | Set custom localization. | `DatePickerLocale` | Locale for current culture |  |
| CultureInfo | Culture used for localized headers and formatting | `CultureInfo` | Current UI culture |  |
| DateCalendar | Calendar system used by date selection and formatting | `System.Globalization.Calendar` | `CultureInfo.Calendar` |  |
| showWeek | Whether to display week numbers | `bool` | `false` | 6.7.0 |
| onModeChange | Callback when the display mode changes | `EventCallback<CalendarMode>` | - | 6.7.0 |
| RootClassName | Additional class name for the calendar root | `string` | - | 6.7.0 |
| ClassNames | Class names for semantic slots | `IReadOnlyDictionary<string, string>` | - | 6.7.0 |
| ClassNamesFunc | Computes semantic classes from the current Calendar instance | `Func<Calendar, IReadOnlyDictionary<string, string>>` | - | 6.7.0 |
| Styles | Inline styles for semantic slots | `IReadOnlyDictionary<string, string>` | - | 6.7.0 |
| StylesFunc | Computes semantic styles from the current Calendar instance | `Func<Calendar, IReadOnlyDictionary<string, string>>` | - | 6.7.0 |

### Semantic styling

Calendar exposes semantic slots for the root, header, body, table content, each date item, and the custom item content. Use `ClassNames` and `Styles` dictionaries to customize these slots; `ClassNamesFunc` and `StylesFunc` provide parameter-aware customization.

| Slot | Description |
| --- | --- |
| root | Calendar root element |
| header | Calendar header with year/month selectors and mode switch |
| body | Calendar body wrapper |
| content | Calendar table |
| item | Date or month cell |
| itemContent | Custom content area inside each calendar cell |
