using System;
using Microsoft.AspNetCore.Components;

namespace AntDesign;

/// <summary>
/// Context supplied when rendering a DatePicker cell.
/// </summary>
public sealed class DatePickerCellRenderContext
{
    public DatePickerCellRenderContext(
        DateTime current,
        DateTime today,
        string range,
        DatePickerType type,
        DatePickerLocale locale,
        string subType,
        RenderFragment originNode,
        string prefixCls = "ant-picker")
    {
        Current = current;
        Today = today;
        Range = range;
        Type = type;
        Locale = locale;
        SubType = subType;
        OriginNode = originNode;
        PrefixCls = prefixCls;
    }

    /// <summary>The date or time represented by the cell.</summary>
    public DateTime Current { get; }

    /// <summary>The current date used by the picker.</summary>
    public DateTime Today { get; }

    /// <summary>The active range endpoint, or null when the picker is not a RangePicker.</summary>
    public string Range { get; }

    /// <summary>The active picker panel type.</summary>
    public DatePickerType Type { get; }

    /// <summary>The locale used by the picker.</summary>
    public DatePickerLocale Locale { get; }

    /// <summary>The time column type: hour, minute, second, or meridiem; null for date cells.</summary>
    public string SubType { get; }

    /// <summary>The default cell content. Render this fragment to preserve the built-in cell.</summary>
    public RenderFragment OriginNode { get; }

    /// <summary>The CSS prefix used by the current picker panel.</summary>
    public string PrefixCls { get; }
}
