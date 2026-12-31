// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Text.Json;

namespace AntDesign.Internal.Form.Validate;

internal sealed class OneOfAttribute(object[] values, string[] enumOptions = null, bool isFlags = false) : ValidationAttribute
{
    internal object[] Values { get; set; } = values;

    internal string EnumOptions { get; set; } = enumOptions != null ? string.Join(',', enumOptions) : null;

    public override string FormatErrorMessage(string name)
    {
        var options = EnumOptions ?? JsonSerializer.Serialize(Values).Trim('[', ']');
        return string.Format(CultureInfo.CurrentCulture, ErrorMessageString, name, options);
    }

    public override bool IsValid(object value)
    {
        if (value == null)
        {
            return true;
        }

        foreach (var v in Values)
        {
            if (v.Equals(value))
            {
                return true;
            }
        }

        if (value is IEnumerable items and not string)
        {
            return items.Cast<object>().All(IsValid);
        }

        return isFlags && value is Enum && IsFlagsCombination(value);
    }

    // A value that cannot be built from the declared flags is printed as a number
    private static bool IsFlagsCombination(object value)
    {
        var text = value.ToString();
        return !char.IsDigit(text[0]) && text[0] != '-';
    }
}
