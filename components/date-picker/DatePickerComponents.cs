// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using AntDesign.Core.Documentation;
using Microsoft.AspNetCore.Components;

namespace AntDesign
{
    /// <summary>
    /// Provides custom render templates for DatePicker panels.
    /// </summary>
    public class DatePickerComponents
    {
        /// <summary>
        /// Custom template used when the active picker is a date panel.
        /// </summary>
        [PublicApi("5.14.0")]
        public RenderFragment<DatePickerPanelContext> Date { get; set; }
    }

    /// <summary>
    /// Context supplied to a custom DatePicker date panel.
    /// </summary>
    public class DatePickerPanelContext
    {
        /// <summary>The date currently shown by the picker.</summary>
        public DateTime Value { get; init; }

        /// <summary>Commits a selected date using the picker's normal selection behavior.</summary>
        public EventCallback<DateTime> OnSelect { get; init; }

        /// <summary>Moves the picker's visible date without committing a selection.</summary>
        public EventCallback<DateTime> OnHover { get; init; }
    }
}
