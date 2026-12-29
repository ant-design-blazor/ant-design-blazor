// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AntDesign.Internal
{
    internal class DatePickerStatus
    {
        public DatePickerType? InitPicker { get; set; } = null;
        public bool IsValueSelected { get; set; }
        public DateTime? SelectedValue { get; set; }

        /// <summary>
        /// The user typed or picked <see cref="SelectedValue"/>, but it is not saved yet.
        /// When <see cref="SelectedValue"/> is null, the user emptied the field.
        /// </summary>
        public bool IsUnsaved { get; set; }

        public void Discard()
        {
            SelectedValue = null;
            IsUnsaved = false;
        }
    }
}
