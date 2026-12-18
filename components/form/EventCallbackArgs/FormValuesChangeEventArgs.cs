// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using AntDesign.Core.Documentation;

namespace AntDesign
{
    /// <summary>Describes a user-driven FormItem value change.</summary>
    /// <typeparam name="TModel">The model bound to the Form.</typeparam>
    public sealed class FormValuesChangeEventArgs<TModel>
    {
        internal FormValuesChangeEventArgs(IReadOnlyDictionary<string, object> changedValues, TModel values)
        {
            ChangedValues = changedValues;
            Values = values;
        }

        /// <summary>The changed field value, keyed by its FormItem name.</summary>
        [PublicApi("6.7.0")]
        public IReadOnlyDictionary<string, object> ChangedValues { get; }

        /// <summary>The current model after the field change.</summary>
        [PublicApi("6.7.0")]
        public TModel Values { get; }
    }
}
