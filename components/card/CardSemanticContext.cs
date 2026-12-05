// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

namespace AntDesign
{
    /// <summary>Context passed to Card semantic class and style callbacks.</summary>
    public sealed class CardSemanticContext
    {
        internal CardSemanticContext(Card props)
        {
            Props = props;
        }

        /// <summary>The current Card component parameters.</summary>
        public Card Props { get; }
    }
}
