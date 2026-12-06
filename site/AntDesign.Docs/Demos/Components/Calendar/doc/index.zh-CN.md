---
category: Components
type: 数据展示
subtitle: 日历
cols: 1
title: Calendar
cover: https://gw.alipayobjects.com/zos/antfincdn/dPQmLq08DI/Calendar.svg
---

按照日历形式展示数据的容器。

## 何时使用

适用于日程、课表、价格日历或农历等日期数据展示。Calendar 支持在月视图和年视图之间切换。

## API

Calendar 使用 .NET `DateTime` 和 `CultureInfo`。通过 `CultureInfo` 设置区域格式，通过 `DateCalendar` 指定日历系统。`DefaultValue` 设置初始日期，`Value` 和 `OnChange` 用于受控更新。

| 参数 | 说明 | 类型 | 默认值 | 版本 |
| --- | --- | --- | --- | --- |
| ClassNames | 通过字典或回调自定义 `root`、`header`、`body`、`content`、`item` 和 `itemContent` 语义类名。 | `OneOf<Dictionary<string, string>, Func<CalendarSemanticContext, Dictionary<string, string>>>` | - | 6.0.0 |
| CultureInfo | 用于本地化标题、格式化和解析的区域信息。 | `CultureInfo` | 当前 UI 区域 |  |
| DateCalendar | 日期选择和面板导航使用的 .NET 日历。 | `System.Globalization.Calendar` | `CultureInfo.Calendar` |  |
| DateCellRender | 在日期单元格中追加自定义内容。 | `Func<DateTime, RenderFragment>` | - |  |
| DateFullCellRender | 自定义日期值区域。 | `Func<DateTime, RenderFragment>` | - |  |
| DefaultValue | 日历初次显示的日期。 | `DateTime` | 当前日期 |  |
| DisabledDate | 判断日期是否不可用。 | `Func<DateTime, bool>` | - |  |
| FullScreen | 是否使用全尺寸布局。 | `bool` | `true` |  |
| HeaderRender | 自定义日历头部。 | `Func<CalendarHeaderRenderArgs, RenderFragment>` | - |  |
| Locale | 自定义日期组件区域语言数据。 | `DatePickerLocale` | 当前语言 |  |
| Mode | 显示模式：月或年。 | `CalendarMode` | `Month` |  |
| MonthCellRender | 在月份单元格中追加自定义内容。 | `Func<DateTime, RenderFragment>` | - |  |
| MonthFullCellRender | 自定义月份值区域。 | `Func<DateTime, RenderFragment>` | - |  |
| OnChange | 选中日期变化时触发。 | `EventCallback<DateTime>` | - |  |
| OnModeChange | 月视图和年视图切换时触发。 | `EventCallback<CalendarMode>` | - | 5.6.0 |
| OnPanelChange | 可见面板或模式变化时触发。 | `Action<DateTime, DatePickerType>` | - |  |
| OnSelect | 选中日期时触发（兼容旧回调）。 | `EventCallback<DateTime>` | - |  |
| OnSelectWithInfo | 选中日期时触发，并提供 `date`、`month`、`year` 或 `customize` 来源。 | `EventCallback<CalendarSelectInfo>` | - | 5.6.0 |
| ShowWeek | 在月视图中显示周数。 | `bool` | `false` | 5.23.0 |
| Styles | 通过字典或回调自定义六个语义节点的内联样式。 | `OneOf<Dictionary<string, Dictionary<string, string>>, Func<CalendarSemanticContext, Dictionary<string, Dictionary<string, string>>>>` | - | 6.0.0 |
| ValidRange | 限制日历可选日期范围。 | `DateTime[]` | - |  |
| Value | 当前选中的日期。 | `DateTime` | 当前日期 |  |

`DateFullCellRender`、`MonthFullCellRender` 及两个追加渲染参数是较早 React 渲染接口在 Blazor 中的对应能力。React v6 另提供带原始节点上下文的 `cellRender` 和 `fullCellRender`；Blazor 当前这些参数尚未映射该回调结构。
