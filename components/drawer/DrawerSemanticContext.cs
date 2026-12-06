// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

namespace AntDesign
{
    /// <summary>Parameters passed to Drawer semantic class and style callbacks.</summary>
    public sealed class DrawerSemanticContext
    {
        internal DrawerSemanticContext(Drawer props)
        {
            Props = props;
        }

        /// <summary>The current Drawer component parameters.</summary>
        public Drawer Props { get; }
    }
}
