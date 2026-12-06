// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.AspNetCore.Components;
using AntDesign.Core.Documentation;

namespace AntDesign
{
    /// <summary>Configuration for the AutoComplete clear control.</summary>
    public sealed class AutoCompleteAllowClearConfig
    {
        /// <summary>Custom icon rendered by the clear control.</summary>
        [PublicApi("6.7.0")]
        public RenderFragment ClearIcon { get; set; }

        /// <summary>When true, hides the clear control while preserving the input value.</summary>
        [PublicApi("6.7.0")]
        public bool? Disabled { get; set; }

        /// <summary>Accessible name of the clear control. Defaults to the current locale's clear text.</summary>
        [PublicApi("6.6.0")]
        public string Label { get; set; }

        /// <summary>Tab order of the clear control. Defaults to 0.</summary>
        [PublicApi("6.7.0")]
        public int? TabIndex { get; set; }
    }

    /// <summary>Global AutoComplete component configuration.</summary>
    public sealed class AutoCompleteConfig
    {
        /// <summary>Default clear-control configuration inherited by AutoComplete instances.</summary>
        [PublicApi("6.7.0")]
        public AutoCompleteAllowClearConfig AllowClear { get; set; }
    }
}
