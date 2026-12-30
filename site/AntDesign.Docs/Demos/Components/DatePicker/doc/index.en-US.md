---
category: Components
type: Data Entry
title: DatePicker
cover: https://gw.alipayobjects.com/zos/alicdn/RT_USzA48/DatePicker.svg
---

To select or input a date.

## When To Use

By clicking the input box, you can select a date from a popup calendar.

## API

There are six kinds of picker:

- DatePicker
- MonthPicker
- RangePicker
- WeekPicker
- YearPicker
- QuarterPicker

There are four types of values supported:

- DateTime
- DateTimeOffset
- DateOnly
- TimeOnly

### Common API

The following APIs are shared by DatePicker, YearPicker, MonthPicker, RangePicker, WeekPicker.

| Property | Description | Type | Default | Version |
| --- | --- | --- | --- | --- |
| allowClear（TODO） | Whether to show clear button | boolean | true |  |
| ChangeOnClose | Saving the input value after blur (when the mouse clicked outside the input)  | boolean | false                                                                                                       |  |
| Components | Replace the date picker panel with a custom `RenderFragment<DatePickerPanelContext>`. The context exposes the visible date and `OnHover`/`OnSelect` callbacks. Other picker panels and button/input overrides are not currently customizable. | `DatePickerComponents` | - | 5.14.0 |
| autoFocus | get focus when component mounted | boolean | false |  |
| BoundaryAdjustMode | `Dropdown` adjustment strategy (when for example browser resize is happening)         | TriggerBoundaryAdjustMode    | TriggerBoundaryAdjustMode.InView         |
| className | picker className | string | '' |  |
| DateCalendar | .NET `Calendar` instance used for panel calculations, selection, and navigation | Calendar | `CultureInfo.Calendar` |  |
| dateRender | custom rendering function for date cells | function(currentDate: moment, today: moment) => React.ReactNode | - |  |
| CellRender | Customize date, month, year, quarter, decade and time cells. Return `OriginNode` to preserve the default cell content. | `Func<DatePickerCellRenderContext, RenderFragment>` | - | 5.4.0 |
| PanelRender | Wrap the rendered date or time picker panel and footer while retaining the original panel fragment. | `RenderFragment<RenderFragment>` | - | 4.5.0 |
| PrevIcon / NextIcon | Customize the previous- and next-month header controls. | `RenderFragment` | Default chevrons | 4.17.0 |
| SuperPrevIcon / SuperNextIcon | Customize the previous- and next-year header controls. | `RenderFragment` | Default double chevrons | 4.17.0 |
| disabled | determine whether the DatePicker is disabled | boolean | false |  |
| disabledDate | specify the date that cannot be selected | (currentDate: moment) => boolean | - |  |
| MinDate | Earliest selectable date; whole picker periods before it are disabled. | `DateTime?` | - | 5.14.0 |
| MaxDate | Latest selectable date; whole picker periods after it are disabled. | `DateTime?` | - | 5.14.0 |
| DefaultOpen | Open the picker on its first render. | boolean | false |  |
| dropdownClassName | to customize the className of the popup calendar | string | - |  |
| GetPopupContainer | Choose the container for the panel from the trigger element. | `Func<ElementReference, ElementReference>` | - |  |
| locale | Localization configuration. Note: do not change the order of days in the ShortWeekDays array. The wrong order will result in the incorrect day headers. | object | [default](https://github.com/ant-design-blazor/ant-design-blazor/blob/master/components/locales/en-US.json) |  |
| mode（TODO） | picker panel mode（[Cannot select year or month anymore?](/docs/react/faq#When-set-mode-to-DatePicker/RangePicker,-cannot-select-year-or-month-anymore?) | `time` \| `date` \| `month` \| `year` \| `decade` | - |  |
| open | open state of picker | boolean | - |  |
| NeedConfirm | Require clicking OK to apply the selected date | boolean | false |  |
| ShowNow | Show the quick action for the current date/time; when omitted, the existing `ShowToday` default is preserved. | `bool?` | `ShowToday` | 4.4.0 |
| Order | Automatically sort selected values for multiple and range pickers (5.14.0). | `bool` | true | 5.14.0 |
| picker | Set picker type | `date` \| `week` \| `month` \| `quarter` (4.1.0) \| `year` | `date` |  |
| placeholder | placeholder of date input | string\|RangePicker\[] | - |  |
| Placement | The position where the selection box pops up | `bottomLeft` `bottomRight` `topLeft` `topRight` | bottomLeft |  |
| ClassNames / Styles | Set a class or inline style per semantic slot, including `popup.root`, `popup.container`, `popup.header`, `popup.body`, `popup.content`, `popup.item` and `popup.footer`. | `IReadOnlyDictionary<string, string>` | - |  |
| size | determine the size of the input box, the height of `large` and `small`, are 40px and 24px respectively, while default size is 32px | `large` \| `middle` \| `small` | - |  |
| bordered | whether has border style | Boolean | true |  |
| Prefix | Custom content displayed before the picker input | RenderFragment | - |  |
| SuffixIcon | The custom suffix icon | RenderFragment | - |  |
| style | to customize the style of the input box | CSSProperties | {} |  |
| onOpenChange | a callback function, can be executed whether the popup calendar is popped up or closed | function(open) | - |  |
| onPanelChange | callback when picker panel mode is changed | function(value, mode) | - |  |
| OnClearClick | callback when clear button is clicked | Action | - |  |
| inputReadOnly | Set the `readonly` attribute of the input tag (avoids virtual keyboard on touch devices) | boolean | false |  |
| PreserveInvalidOnBlur | Keep manually entered invalid text in the input after it loses focus. | boolean | false | 5.14.0 |
| mask | input value by mask     | string  | - | |

### Common Methods

| Name    | Description  | Version |
| ------- | ------------ | ------- |
| blur()  | remove focus |         |
| focus() | get focus    |         |

### DatePicker

| Property | Description | Type | Default | Version |
| --- | --- | --- | --- | --- |
| defaultValue | to set default date, if start time or end time is null or undefined, the date range will be an open interval | [moment](http://momentjs.com/) | - |  |
| defaultPickerValue | to set default picker date | [moment](http://momentjs.com/) | - |  |
| disabledTime | to specify the time that cannot be selected | function(date) | - |  |
| format | to set the date format, refer to [moment.js](http://momentjs.com/). When an array is provided, all values are used for parsing and first value is used for formatting. | string \| string[] | "YYYY-MM-DD" |  |
| renderExtraFooter | render extra footer in panel | (mode) => React.ReactNode | - |  |
| showTime | to provide an additional time selection | object\|boolean | [TimePicker Options](/components/time-picker/#API) |  |
| showTime.defaultValue（TODO） | to set default time of selected date, [demo](#components-date-picker-demo-disabled-date) | [moment](http://momentjs.com/) | moment() |  |
| showToday | whether to show "Today" button | boolean | true |  |
| value | to set date | [moment](http://momentjs.com/) | - |  |
| onChange | a callback function, can be executed when the selected time is changing | function(date: moment, dateString: string) | - |  |
| onOk | callback when click ok button | function() | - |  |
| onPanelChange | Callback function for panel changing | function(value, mode) | - |  |
| Locale | Set custom localization. | `DatePickerLocale` | Locale for current Culture |  |
| CultureInfo | Set's the `CultureInfo` used for generate localized headers, formatting and parsing. | `CultureInfo` | CultureInfo.DefaultThreadCurrentUICulture  |  |

### YearPicker

| Property | Description | Type | Default | Version |
| --- | --- | --- | --- | --- |
| defaultValue | to set default date | [moment](http://momentjs.com/) | - |  |
| defaultPickerValue | to set default picker date | [moment](http://momentjs.com/) | - |  |
| format | to set the date format, refer to [moment.js](http://momentjs.com/) | string | "YYYY" |  |
| renderExtraFooter | render extra footer in panel | () => React.ReactNode | - |  |
| value | to set date | [moment](http://momentjs.com/) | - |  |
| onChange | a callback function, can be executed when the selected time is changing | function(date: moment, dateString: string) | - |  |

### QuarterPicker

Added in `4.1.0`.

| Property | Description | Type | Default | Version |
| --- | --- | --- | --- | --- |
| defaultValue | to set default date | [moment](http://momentjs.com/) | - |  |
| defaultPickerValue | to set default picker date | [moment](http://momentjs.com/) | - |  |
| format | to set the date format, refer to [moment.js](http://momentjs.com/) | string | "YYYY-\QQ" |  |
| renderExtraFooter | render extra footer in panel | () => React.ReactNode | - |  |
| value | to set date | [moment](http://momentjs.com/) | - |  |
| onChange | a callback function, can be executed when the selected time is changing | function(date: moment, dateString: string) | - |  |

### MonthPicker

| Property | Description | Type | Default | Version |
| --- | --- | --- | --- | --- |
| defaultValue | to set default date | [moment](http://momentjs.com/) | - |  |
| defaultPickerValue | to set default picker date | [moment](http://momentjs.com/) | - |  |
| format | to set the date format, refer to [moment.js](http://momentjs.com/) | string | "YYYY-MM" |  |
| monthCellRender | Custom month cell content render method | function(date, locale): ReactNode | - |  |
| renderExtraFooter | render extra footer in panel | () => React.ReactNode | - |  |
| value | to set date | [moment](http://momentjs.com/) | - |  |
| onChange | a callback function, can be executed when the selected time is changing | function(date: moment, dateString: string) | - |  |

### WeekPicker

| Property | Description | Type | Default | Version |
| --- | --- | --- | --- | --- |
| defaultValue | to set default date | [moment](http://momentjs.com/) | - |  |
| defaultPickerValue | to set default picker date | [moment](http://momentjs.com/) | - |  |
| format | to set the date format, refer to [moment.js](http://momentjs.com/) | string | "YYYY-wo" |  |
| value | to set date | [moment](http://momentjs.com/) | - |  |
| onChange | a callback function, can be executed when the selected time is changing | function(date: moment, dateString: string) | - |  |
| renderExtraFooter | render extra footer in panel | (mode) => React.ReactNode | - |  |

### RangePicker

| Property | Description | Type | Default | Version |
| --- | --- | --- | --- | --- |
| AllowEmpty | Allow the start or end value to remain empty. A boolean applies to both endpoints. | `bool` \| `bool[]` | `[false, false]` | 6.7.3 |
| defaultValue | to set default date | \[[moment](http://momentjs.com/), [moment](http://momentjs.com/)] | - |  |
| defaultPickerValue | to set default picker date | \[[moment](http://momentjs.com/), [moment](http://momentjs.com/)\] | - |  |
| disabled | disable start or end | `[boolean, boolean]` | - |  |
| disabledTime | to specify the time that cannot be selected | function(dates: \[moment, moment], partial: `'start'|'end'`) | - |  |
| format | to set the date format, refer to [moment.js](http://momentjs.com/). When an array is provided, all values are used for parsing and first value is used for formatting. | string \| string[] | "YYYY-MM-DD HH:mm:ss" |  |
| ranges（TODO） | preseted ranges for quick selection | { \[range: string]: [moment](http://momentjs.com/)\[] } \| { \[range: string]: () => [moment](http://momentjs.com/)\[] } | - |  |
| renderExtraFooter | render extra footer in panel | () => React.ReactNode | - |  |
| separator（TODO） | set separator between inputs | string | '~' |  |
| showTime | to provide an additional time selection | object\|boolean | [TimePicker Options](/components/time-picker/#API) |  |
| showTime.defaultValue | to set default time of selected date, [demo](#components-date-picker-demo-disabled-date) | [moment](http://momentjs.com/)\[] | \[moment(), moment()] |  |
| value | to set date | \[[moment](http://momentjs.com/), [moment](http://momentjs.com/)] | - |  |
| OnCalendarChange | Callback invoked when either endpoint changes, including while the range is incomplete. The event includes the selected start/end dates, formatted strings, and the changed endpoint (`start` or `end`). | `EventCallback<DateRangeCalendarChangedEventArgs>` | - |  |
| onChange | a callback function, can be executed when the selected time is changing | function(dates: \[moment, moment], dateStrings: \[string, string]) | - |  |

<style>
.code-box-demo .ant-picker {
  margin: 0 8px 12px 0;
}
</style>

## FAQ

- [When set mode to DatePicker/RangePicker, cannot select year or month anymore?](/docs/react/faq#When-set-mode-to-DatePicker/RangePicker,-cannot-select-year-or-month-anymore?)

- [How to use DatePicker with customize date library like dayjs](/docs/react/replace-moment#DatePicker)
