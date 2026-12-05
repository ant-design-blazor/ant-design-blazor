// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using Microsoft.AspNetCore.Components;

namespace AntDesign
{
    /// <summary>Blazor render-fragment overrides for DatePicker panels.</summary>
    public sealed class DatePickerComponents<TValue>
    {
        /// <summary>Panel render fragments keyed by picker mode.</summary>
        public IDictionary<DatePickerType, RenderFragment<DatePickerPanelContext<TValue>>> Panels { get; set; }
            = new Dictionary<DatePickerType, RenderFragment<DatePickerPanelContext<TValue>>>();

        /// <summary>Custom Today/Now button content.</summary>
        public RenderFragment<DatePickerButtonContext> NowButton { get; set; }

        /// <summary>Custom confirmation button content.</summary>
        public RenderFragment<DatePickerButtonContext> OkButton { get; set; }
    }

    /// <summary>State and event callback supplied to a custom picker footer button.</summary>
    public sealed class DatePickerButtonContext
    {
        internal DatePickerButtonContext(string label, string className, bool disabled, EventCallback onClick)
        {
            Label = label;
            ClassName = className;
            Disabled = disabled;
            OnClick = onClick;
        }

        /// <summary>Localized button label.</summary>
        public string Label { get; }

        /// <summary>Default semantic class name for the button.</summary>
        public string ClassName { get; }

        /// <summary>Whether the action is currently disabled.</summary>
        public bool Disabled { get; }

        /// <summary>Invoke the picker action.</summary>
        public EventCallback OnClick { get; }
    }

    /// <summary>State and callbacks supplied to a custom DatePicker panel.</summary>
    public sealed class DatePickerPanelContext<TValue>
    {
        internal DatePickerPanelContext(DatePickerBase<TValue> picker, int pickerIndex, System.Action<System.DateTime, int> onSelect)
        {
            Picker = picker;
            PickerIndex = pickerIndex;
            OnSelect = onSelect;
        }

        /// <summary>The owning DatePicker or RangePicker.</summary>
        public DatePickerBase<TValue> Picker { get; }

        /// <summary>The active panel mode.</summary>
        public DatePickerType PanelType => Picker.Picker;

        /// <summary>The panel index; RangePicker has two panels.</summary>
        public int PickerIndex { get; }

        /// <summary>The date currently shown by this panel.</summary>
        public System.DateTime PickerValue => Picker.GetIndexPickerValue(PickerIndex);

        /// <summary>Select a date in this panel.</summary>
        public System.Action<System.DateTime, int> OnSelect { get; }

        /// <summary>Change the date shown by this panel.</summary>
        public void ChangePickerValue(System.DateTime value) => Picker.ChangePickerValue(value, PickerIndex);

        /// <summary>Close the picker popup.</summary>
        public void Close() => Picker.Close();
    }
}
