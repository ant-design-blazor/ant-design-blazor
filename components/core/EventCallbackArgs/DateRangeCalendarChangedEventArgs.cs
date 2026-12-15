// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

namespace AntDesign
{
    /// <summary>Arguments raised as either endpoint of a date range changes.</summary>
    public sealed class DateRangeCalendarChangedEventArgs
    {
        /// <summary>The currently selected start and end dates.</summary>
        public System.DateTime?[] Dates { get; set; }

        /// <summary>The formatted start and end date strings.</summary>
        public string[] DateStrings { get; set; }

        /// <summary>The endpoint being selected: <c>start</c> or <c>end</c>.</summary>
        public string Range { get; set; }
    }
}
