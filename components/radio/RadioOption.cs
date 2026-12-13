// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.AspNetCore.Components;

namespace AntDesign
{
    public class RadioOption<TValue>
    {
        public string Label { get; set; }

        public TValue Value { get; set; }

        public bool Disabled { get; set; }

        public string ClassName { get; set; }

        public string Style { get; set; }

        public string Title { get; set; }

        public string Id { get; set; }

        public bool Required { get; set; }

        /// <summary>Invoked with this option's value before the group change callback.</summary>
        public EventCallback<TValue> OnChange { get; set; }
    }
}
