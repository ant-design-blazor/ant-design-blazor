// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using AntDesign.Core.Documentation;

namespace AntDesign
{
    /// <summary>Describes a field value change reported by a form registered with FormProvider.</summary>
    public sealed class FormProviderChangeEventArgs
    {
        /// <summary>Forms currently registered with the provider, keyed by form name.</summary>
        [PublicApi("4.6.0")]
        public IReadOnlyDictionary<string, IForm> Forms { get; set; }

        /// <summary>The form whose field changed.</summary>
        [PublicApi("4.6.0")]
        public IForm ChangedForm { get; set; }

        /// <summary>The name of the changed form.</summary>
        [PublicApi("4.6.0")]
        public string FormName => ChangedForm?.Name;

        /// <summary>The changed field values, keyed by FormItem name.</summary>
        [PublicApi("4.6.0")]
        public IReadOnlyList<FormProviderFieldData> ChangedFields { get; set; }

        /// <summary>Convenience alias for <see cref="ChangedFields"/>.</summary>
        [PublicApi("4.6.0")]
        public IReadOnlyDictionary<string, object> ChangedValues { get; set; }

        /// <summary>The current model for the changed form.</summary>
        [PublicApi("4.6.0")]
        public object Values { get; set; }
    }
}
