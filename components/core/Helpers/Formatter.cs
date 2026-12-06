// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace AntDesign.Core.Helpers;

internal static class Formatter<T>
{
    // For run tests with another culture. Need to refactor this
#pragma warning disable IDE1006 // 命名样式
#if DEBUG
    private static readonly CultureInfo CurrentCulture = CultureInfo.InvariantCulture;
#else
    private static readonly CultureInfo CurrentCulture = CultureInfo.CurrentCulture;
#endif
#pragma warning restore IDE1006 // 命名样式

    public static string Format(T source, string format)
    {
        if (source is null)
        {
            return string.Empty;
        }

        if (source is TimeSpan)
        {
            format = FormatterRegexes.ParseSpanTimeFormatString(format);
        }

        if (source is IFormattable formattable)
        {
            return formattable.ToString(format, CurrentCulture);
        }

        return source.ToString();
    }
}

internal static partial class FormatterRegexes
{
#if NET7_0_OR_GREATER
    [GeneratedRegex("[^d|^h|^m|^s|^f|^F]+")]
    private static partial Regex ParseSpanTimeFormatStringRegex();
#else
    private static readonly Regex _parseSpanTimeFormatStringRegex = new("[^d|^h|^m|^s|^f|^F]+");
#endif

    /// <summary>
    /// Parse the non-format characters in a TimeSpan format string.
    /// </summary>
    internal static string ParseSpanTimeFormatString(string format)
    {
        if (string.IsNullOrWhiteSpace(format))
        {
            return format;
        }
#if NET7_0_OR_GREATER
        return ParseSpanTimeFormatStringRegex().Replace(format, "'$0'");
#else
        return _parseSpanTimeFormatStringRegex.Replace(format, "'$0'");
#endif
    }
}

internal static class Formatter
{
    /// <summary>
    /// under WASM mode, when format a double number to percentage, there will be a blank between number and %, '35.00 %'
    /// use this method instead to avoid the blank space
    /// </summary>
    /// <returns></returns>
    public static string ToPercentWithoutBlank(double num)
    {
        return num.ToString("p", CultureInfo.InvariantCulture).Replace(" ", string.Empty, StringComparison.Ordinal);
    }
}
