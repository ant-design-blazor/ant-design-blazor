// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Text.Json;

namespace AntDesign.Internal.Form.Validate;

internal sealed class OneOfAttribute(object[] values, string[] enumOptions = null) : ValidationAttribute
{
    internal object[] Values { get; set; } = values;

    internal string EnumOptions { get; set; } = enumOptions != null ? string.Join(',', enumOptions) : null;

    public override string FormatErrorMessage(string name)
    {
        var options = EnumOptions ?? string.Join(',', Values.Select(FormatOption));
        return string.Format(CultureInfo.CurrentCulture, ErrorMessageString, name, options);
    }

    private static string FormatOption(object value)
    {
        if (value == null) return "null";
        if (value is string text) return $"\"{JsonEncodedText.Encode(text)}\"";
        if (value is bool boolean) return boolean ? "true" : "false";
        if (value is IFormattable formattable) return formattable.ToString(null, CultureInfo.InvariantCulture);
        return value.ToString();
    }

    public override bool IsValid(object value)
    {
        if (value == null)
        {
            return true;
        }

        if (value is Array)
        {
            return false;
        }

        foreach (var v in Values)
        {
            if (v.Equals(value))
            {
                return true;
            }
        }

        return false;
    }
}
