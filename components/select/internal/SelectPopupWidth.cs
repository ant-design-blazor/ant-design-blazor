// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Globalization;
using OneOf;

namespace AntDesign.Select.Internal
{
    internal static class SelectPopupWidth
    {
        internal static string Mode(OneOf<bool, double, string> width) => width.IsT0
            ? (width.AsT0 ? "match-trigger" : "content")
            : width.IsT1 ? "min-width" : "custom";

        internal static string Value(OneOf<bool, double, string> width) => width.IsT1
            ? $"{width.AsT1.ToString("0.###", CultureInfo.InvariantCulture)}px"
            : width.IsT2 ? width.AsT2 : string.Empty;
    }
}
