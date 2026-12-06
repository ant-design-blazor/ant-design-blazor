// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

namespace AntDesign
{
    /// <summary>Props supplied to Select semantic class and style callbacks.</summary>
    public sealed class SelectSemanticContext<TItemValue, TItem>
    {
        internal SelectSemanticContext(Select<TItemValue, TItem> component) => Props = component;

        /// <summary>The current Select component parameters.</summary>
        public Select<TItemValue, TItem> Props { get; }
    }
}
