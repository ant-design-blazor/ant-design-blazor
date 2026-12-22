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

当数据是日期或按照日期划分时，例如日程、课表、价格日历等，农历等。目前支持年/月切换。

## API

Calendar 使用当前 .NET Culture 生成本地化表头和日期格式。可通过 `CultureInfo` 或组件 `Locale` 自定义。

```razor
<Calendar
  cellRender={cellRender}
  onPanelChange={onPanelChange}
  onSelect={onSelect}
/>
```

| 参数 | 说明 | 类型 | 默认值 | 版本 |
| --- | --- | --- | --- | --- |
| cellRender | 自定义日期和月份单元格内容。优先于 `dateCellRender` 和 `monthCellRender`。 | `Func<DatePickerCellRenderContext, RenderFragment>` | 无 | 5.4.0 |
| dateCellRender | 自定义渲染日期单元格，返回内容会被追加到单元格 | Func(DateTime) => RenderFragment | 无 |  |
| dateFullCellRender | 自定义渲染日期单元格，返回内容覆盖单元格 | Func(DateTime) => RenderFragment | 无 |  |
| defaultValue | 默认展示的日期 | DateTime | 默认日期 |  |
| disabledDate | 不可选择的日期 | (DateTime) => boolean | 无 |  |
| fullscreen | 是否全屏显示 | boolean | true |  |
| fullCellRender | 自定义完整的日期或月份单元格。优先于旧版完整单元格渲染回调。 | `Func<DatePickerCellRenderContext, RenderFragment>` | 无 | 5.4.0 |
| locale | Calendar 国际化配置 | `DatePickerLocale` | 当前 locale |  |
| mode | 初始模式，`CalendarMode.Month/CalendarMode.Year` | `CalendarMode` | `CalendarMode.Month` |  |
| monthCellRender | 自定义渲染月单元格，返回内容会被追加到单元格 | Func(DateTime) => RenderFragment | 无 |  |
| monthFullCellRender | 自定义渲染月单元格，返回内容覆盖单元格 | Func(DateTime) => RenderFragment | 无 |  |
| validRange | 设置可以显示的日期 | [DateTime, DateTime] | 无 |  |
| value | 展示日期 | DateTime | 当前日期 |  |
| onPanelChange | 显示面板变化时的回调 | `Action<DateTime, DatePickerType>` | 无 |  |
| onSelect | 选择日期时的回调 | `EventCallback<DateTime>` | 无 |  |
| onChange | 选中日期变化时的回调 | `EventCallback<DateTime>` | 无 |  |
| headerRender | 自定义日历头部 | `Func<CalendarHeaderRenderArgs, RenderFragment>` | 无 |  |
| CultureInfo | 用于本地化表头和日期格式的 Culture | `CultureInfo` | 当前 UI Culture |  |
| DateCalendar | 日期选择与格式化使用的日历系统 | `System.Globalization.Calendar` | `CultureInfo.Calendar` |  |
| showWeek | 是否显示周数列 | `bool` | `false` | 6.7.0 |
| onModeChange | 日历显示模式变化时的回调 | `EventCallback<CalendarMode>` | 无 | 6.7.0 |
| RootClassName | Calendar 根节点的附加 class | `string` | 无 | 6.7.0 |
| ClassNames | 语义槽 class 字典 | `IReadOnlyDictionary<string, string>` | 无 | 6.7.0 |
| ClassNamesFunc | 根据当前 Calendar 实例计算语义 class | `Func<Calendar, IReadOnlyDictionary<string, string>>` | 无 | 6.7.0 |
| Styles | 语义槽内联样式字典 | `IReadOnlyDictionary<string, string>` | 无 | 6.7.0 |
| StylesFunc | 根据当前 Calendar 实例计算语义样式 | `Func<Calendar, IReadOnlyDictionary<string, string>>` | 无 | 6.7.0 |

### 语义节点样式

Calendar 提供根节点、头部、主体、表格、日期单元格和单元格自定义内容等语义槽。可通过 `ClassNames`、`Styles` 字典定制，也可使用 `ClassNamesFunc`、`StylesFunc` 根据组件参数动态生成。

| Slot | 说明 |
| --- | --- |
| root | 日历根元素 |
| header | 含年份/月选择器和模式切换的头部 |
| body | 日历主体容器 |
| content | 日历表格 |
| item | 日期或月份单元格 |
| itemContent | 每个单元格内的自定义内容区域 |
