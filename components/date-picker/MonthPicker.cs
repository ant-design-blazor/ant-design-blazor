// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

namespace AntDesign
{
#if NETCOREAPP3_1_OR_GREATER
    public class MonthPicker<[System.Diagnostics.CodeAnalysis.DynamicallyAccessedMembers(System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes.All)] TValue> : DatePicker<TValue>
#else
    public class MonthPicker<TValue> : DatePicker<TValue>
#endif
    {
        public MonthPicker()
        {
            Picker = DatePickerType.Month;
        }
    }
}
