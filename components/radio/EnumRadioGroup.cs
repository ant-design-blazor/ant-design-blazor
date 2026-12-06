// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Linq;

namespace AntDesign
{
#if NETCOREAPP3_1_OR_GREATER
    public class EnumRadioGroup<[System.Diagnostics.CodeAnalysis.DynamicallyAccessedMembers(System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes.All)] TEnum> : RadioGroup<TEnum>
#else
    public class EnumRadioGroup<TEnum> : RadioGroup<TEnum>
#endif
    {
        public EnumRadioGroup()
        {
            Options = EnumHelper<TEnum>.GetValueLabelList()
                .Select(x => new RadioOption<TEnum> { Value = x.Value, Label = x.Label })
                .ToArray();
        }
    }
}
