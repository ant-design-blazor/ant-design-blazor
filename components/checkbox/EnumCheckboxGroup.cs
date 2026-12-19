// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Linq;

namespace AntDesign
{
#if NETCOREAPP3_1_OR_GREATER
    public class EnumCheckboxGroup<[System.Diagnostics.CodeAnalysis.DynamicallyAccessedMembers(System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes.PublicFields)] TEnum> : CheckboxGroup<TEnum>
#else
    public class EnumCheckboxGroup<TEnum> : CheckboxGroup<TEnum>
#endif
    {
        public EnumCheckboxGroup()
        {
            Options = EnumHelper<TEnum>.GetValueLabelList()
                .Select(x => new CheckboxOption<TEnum> { Value = x.Value, Label = x.Label })
                .ToArray();
        }
    }
}
