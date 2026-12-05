// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.AspNetCore.Components;

namespace AntDesign
{
    /// <summary>A tab item rendered in a Card header.</summary>
    public sealed class CardTabListItem
    {
        /// <summary>Unique key used to identify the tab.</summary>
        public string Key { get; set; }

        /// <summary>Tab content. Prefer <see cref="Label"/> for new code.</summary>
        public RenderFragment Tab { get; set; }

        /// <summary>Tab label.</summary>
        public RenderFragment Label { get; set; }

        /// <summary>Whether the tab is disabled.</summary>
        public bool Disabled { get; set; }

        /// <summary>Whether the tab can be closed in editable-card mode.</summary>
        public bool Closable { get; set; } = true;
    }
}
