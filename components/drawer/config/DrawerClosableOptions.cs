// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.AspNetCore.Components;
using AntDesign.Core.Documentation;

namespace AntDesign
{
    /// <summary>React-compatible Drawer close button configuration.</summary>
    public sealed class DrawerClosableOptions
    {
        /// <summary>Custom close icon.</summary>
        [PublicApi("6.0.0")]
        public RenderFragment CloseIcon { get; set; }

        /// <summary>Whether the close button is disabled.</summary>
        [PublicApi("6.0.0")]
        public bool Disabled { get; set; }

        /// <summary>Close button position in the header: start or end.</summary>
        [PublicApi("6.1.1")]
        public string Placement { get; set; } = "start";
    }
}
