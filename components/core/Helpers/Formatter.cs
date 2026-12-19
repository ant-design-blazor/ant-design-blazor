// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Globalization;
using System.Reflection;
using System.Runtime.ExceptionServices;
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

        return FormatUsingLegacyOverload(source, format);
    }

#if NET6_0_OR_GREATER
    [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "The legacy custom ToString(string) fallback preserves existing formatting behavior. Applications using that fallback in trimmed builds must preserve the method; IFormattable values use the statically analyzable path.")]
    [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("Trimming", "IL2075", Justification = "The generic source type is caller-defined. The legacy custom ToString(string) fallback preserves existing formatting behavior; IFormattable values use the statically analyzable path.")]
#endif
    private static string FormatUsingLegacyOverload(T source, string format)
    {
        var sourceType = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);
        var formatMethod = sourceType.GetMethod(nameof(ToString), new[] { typeof(string) });
        if (formatMethod == null)
        {
            return source.ToString();
        }

        try
        {
            return (string)formatMethod.Invoke(source, new object[] { format });
        }
        catch (TargetInvocationException exception) when (exception.InnerException != null)
        {
            ExceptionDispatchInfo.Capture(exception.InnerException).Throw();
            throw;
        }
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
