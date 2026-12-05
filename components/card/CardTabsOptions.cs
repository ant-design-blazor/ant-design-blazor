// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.AspNetCore.Components;

namespace AntDesign
{
    /// <summary>Supported Tabs configuration forwarded by <see cref="Card.TabProps"/>.</summary>
    public sealed class CardTabsOptions
    {
        /// <summary>Tabs style: line, card, or editable card.</summary>
        public TabType? Type { get; set; }

        /// <summary>Controlled active tab key when Card.ActiveTabKey is not supplied.</summary>
        public string ActiveKey { get; set; }

        /// <summary>Additional content before the tab items.</summary>
        public RenderFragment TabBarExtraContentLeft { get; set; }

        /// <summary>Whether tab transitions are animated.</summary>
        public bool? Animated { get; set; }

        /// <summary>Whether the tab bar is centered.</summary>
        public bool? Centered { get; set; }

        /// <summary>Tab bar size.</summary>
        public TabSize? Size { get; set; }

        /// <summary>Tab bar placement.</summary>
        public TabPlacement? TabPlacement { get; set; }

        /// <summary>Legacy tab bar position.</summary>
        public TabPosition? TabPosition { get; set; }

        /// <summary>Gap between tabs in pixels.</summary>
        public int? TabBarGutter { get; set; }

        /// <summary>Additional class name for the tab bar.</summary>
        public string TabBarClass { get; set; }

        /// <summary>Inline styles for the tab bar.</summary>
        public string TabBarStyle { get; set; }

        /// <summary>Custom indicator settings.</summary>
        public TabsIndicator Indicator { get; set; }
    }
}
