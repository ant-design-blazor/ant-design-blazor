// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

namespace AntDesign
{
    /// <summary>Context passed to Listy semantic class and style callbacks.</summary>
    public sealed class ListySemanticContext<TItem>
    {
        internal ListySemanticContext(Listy<TItem> props) => Props = props;

        /// <summary>The current Listy component parameters.</summary>
        public Listy<TItem> Props { get; }
    }
}
