// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

namespace AntDesign
{
    /// <summary>Props supplied to AutoComplete semantic class and style callbacks.</summary>
    public sealed class AutoCompleteSemanticContext<TOption>
    {
        internal AutoCompleteSemanticContext(AutoComplete<TOption> component) => Component = component;

        /// <summary>The AutoComplete component whose semantic nodes are being rendered.</summary>
        public AutoComplete<TOption> Component { get; }
    }
}
