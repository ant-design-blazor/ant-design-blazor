// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

namespace AntDesign
{
    /// <summary>React-compatible Drawer mask configuration.</summary>
    public sealed class DrawerMaskOptions
    {
        /// <summary>Whether the mask is displayed. Defaults to true.</summary>
        [AntDesign.Core.Documentation.PublicApi("6.0.0")]
        public bool? Enabled { get; set; }

        /// <summary>Whether to blur the content behind the mask.</summary>
        [AntDesign.Core.Documentation.PublicApi("6.0.0")]
        public bool? Blur { get; set; }

        /// <summary>Whether clicking the mask closes the Drawer.</summary>
        [AntDesign.Core.Documentation.PublicApi("6.3.0")]
        public bool? Closable { get; set; }
    }
}
