// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

namespace AntDesign
{
    public partial class WeekPicker<TValue> : DatePicker<TValue>
    {
        public WeekPicker()
        {
            Picker = DatePickerType.Week;
        }
    }
}
