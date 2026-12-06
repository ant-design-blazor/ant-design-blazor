// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using AntDesign.Core.Documentation;

namespace AntDesign
{
    /// <summary>Maximum display configuration for an <see cref="AvatarGroup"/>.</summary>
    public sealed class AvatarGroupMaxConfig
    {
        /// <summary>Maximum number of visible avatars.</summary>
        public int? Count { get; set; }

        /// <summary>Style applied to the overflow avatar.</summary>
        public string Style { get; set; }

        /// <summary>Popover configuration for the overflow avatar.</summary>
        public AvatarGroupPopoverConfig Popover { get; set; }
    }

    /// <summary>Popover configuration for an <see cref="AvatarGroup"/> overflow avatar.</summary>
    public sealed class AvatarGroupPopoverConfig
    {
        /// <summary>Placement of the overflow popover.</summary>
        public Placement? Placement { get; set; }

        /// <summary>Trigger actions for the overflow popover.</summary>
        public Trigger[] Trigger { get; set; }
    }
}
