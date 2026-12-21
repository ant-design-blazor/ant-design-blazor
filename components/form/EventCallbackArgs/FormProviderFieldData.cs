// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using AntDesign.Core.Documentation;

namespace AntDesign
{
    /// <summary>Describes a changed field reported by FormProvider.</summary>
    public sealed class FormProviderFieldData
    {
        /// <summary>The field name in the bound Blazor form model.</summary>
        [PublicApi("6.7.3")]
        public string Name { get; set; }

        /// <summary>The current field value.</summary>
        [PublicApi("6.7.3")]
        public object Value { get; set; }

        /// <summary>Current validation errors for the field.</summary>
        [PublicApi("6.7.3")]
        public IReadOnlyList<string> Errors { get; set; }

        /// <summary>Warnings reported for the field. Blazor validation currently exposes errors only.</summary>
        [PublicApi("6.7.3")]
        public IReadOnlyList<string> Warnings { get; set; }

        /// <summary>Whether the field has been modified in its EditContext.</summary>
        [PublicApi("6.7.3")]
        public bool Touched { get; set; }

        /// <summary>Whether asynchronous validation is currently pending for the field.</summary>
        [PublicApi("6.7.3")]
        public bool Validating { get; set; }
    }
}
