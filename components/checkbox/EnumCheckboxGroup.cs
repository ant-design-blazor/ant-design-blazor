// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Linq;

namespace AntDesign
{
    public partial class EnumCheckboxGroup<TEnum> : CheckboxGroup<TEnum>
    {
        public EnumCheckboxGroup()
        {
            Options = EnumHelper<TEnum>.GetValueLabelList()
                .Select(x => new CheckboxOption<TEnum> { Value = x.Value, Label = x.Label })
                .ToArray();
        }
    }
}
