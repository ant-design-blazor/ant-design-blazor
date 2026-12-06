// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

namespace AntDesign
{
    /// <summary>Parameters passed to Alert semantic class and style callbacks.</summary>
    public sealed class AlertSemanticContext
    {
        internal AlertSemanticContext(Alert props)
        {
            Props = props;
        }

        /// <summary>The current Alert component parameters.</summary>
        public Alert Props { get; }
    }
}
