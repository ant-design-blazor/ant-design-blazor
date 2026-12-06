// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading.Tasks;
using AntDesign.Core.Documentation;

namespace AntDesign
{
    /// <summary>Callbacks for a resizable Drawer.</summary>
    public sealed class DrawerResizableOptions
    {
        /// <summary>Called with the starting size when dragging begins.</summary>
        [PublicApi("6.0.0")]
        public Func<double, Task> OnResizeStart { get; set; }

        /// <summary>Called with the new size while dragging.</summary>
        [PublicApi("6.0.0")]
        public Func<double, Task> OnResize { get; set; }

        /// <summary>Called with the final size when dragging ends.</summary>
        [PublicApi("6.0.0")]
        public Func<double, Task> OnResizeEnd { get; set; }
    }
}
