// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.AspNetCore.Components;

namespace AntDesign
{
    /// <summary>
    /// Tooltip settings used by Form and FormItem labels.
    /// </summary>
    public class FormTooltipConfig
    {
        /// <summary>The tooltip content.</summary>
        public string Title { get; set; }

        /// <summary>Template for rich tooltip content.</summary>
        public RenderFragment TitleTemplate { get; set; }

        /// <summary>Custom icon rendered next to the label.</summary>
        public RenderFragment Icon { get; set; }

        /// <summary>Tooltip placement.</summary>
        public Placement Placement { get; set; } = Placement.Top;

        /// <summary>Whether to show the tooltip arrow.</summary>
        public bool Arrow { get; set; } = true;

        /// <summary>Whether the tooltip arrow points to the center of the trigger.</summary>
        public bool ArrowPointAtCenter { get; set; }

        /// <summary>Preset color name or custom CSS color.</summary>
        public string Color { get; set; }

        /// <summary>Whether to disable the tooltip.</summary>
        public bool Disabled { get; set; }
    }
}
