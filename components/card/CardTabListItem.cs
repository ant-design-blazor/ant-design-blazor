// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.AspNetCore.Components;

namespace AntDesign
{
    /// <summary>Describes a tab header displayed by <see cref="Card"/>.</summary>
    public sealed class CardTabListItem
    {
        /// <summary>Unique key of the tab.</summary>
        public string Key { get; set; }

        /// <summary>Text label of the tab. Use <see cref="Label"/> for templated content.</summary>
        public string Title { get; set; }

        /// <summary>Templated label of the tab.</summary>
        public RenderFragment Label { get; set; }

        /// <summary>Whether the tab is disabled.</summary>
        public bool Disabled { get; set; }

        /// <summary>Whether the tab can be closed.</summary>
        public bool Closable { get; set; } = true;

        /// <summary>Whether to render the associated pane before it becomes active.</summary>
        public bool ForceRender { get; set; }
    }
}
