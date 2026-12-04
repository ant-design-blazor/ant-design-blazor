// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace AntDesign.Internal.Form.Validate;

internal sealed class EnumerableLengthAttribute(int length, bool isMinimum) : ValidationAttribute
{
    internal int Length { get; } = length;

    public override string FormatErrorMessage(string name)
    {
        return string.Format(CultureInfo.CurrentCulture, ErrorMessageString, name, Length);
    }

    public override bool IsValid(object value)
    {
        if (value == null)
        {
            return true;
        }

        var actualLength = value switch
        {
            string text => text.Length,
            Array array => array.Length,
            ICollection collection => collection.Count,
            IEnumerable enumerable => Count(enumerable),
            _ => -1
        };

        return actualLength >= 0 && (isMinimum ? actualLength >= Length : actualLength <= Length);
    }

    private static int Count(IEnumerable values)
    {
        var count = 0;
        var enumerator = values.GetEnumerator();
        try
        {
            while (enumerator.MoveNext())
            {
                count++;
            }
        }
        finally
        {
            (enumerator as System.IDisposable)?.Dispose();
        }

        return count;
    }
}
