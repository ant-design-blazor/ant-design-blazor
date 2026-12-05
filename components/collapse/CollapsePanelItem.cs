using System.Collections.Generic;
using AntDesign.Core.Documentation;
using Microsoft.AspNetCore.Components;

namespace AntDesign
{
    /// <summary>Data definition for a panel rendered by <see cref="Collapse.Items"/>.</summary>
    public sealed class CollapsePanelItem
    {
        /// <summary>Unique key identifying this panel.</summary>
        [PublicApi("5.6.0")]
        public object Key { get; set; }

        /// <summary>Panel title content.</summary>
        [PublicApi("5.6.0")]
        public RenderFragment Label { get; set; }

        /// <summary>Panel body content.</summary>
        [PublicApi("5.6.0")]
        public RenderFragment Children { get; set; }

        /// <summary>Optional content displayed at the end of the panel header.</summary>
        [PublicApi("5.6.0")]
        public RenderFragment Extra { get; set; }

        /// <summary>Whether to display the expand arrow.</summary>
        [PublicApi("5.6.0")]
        public bool ShowArrow { get; set; } = true;

        /// <summary>Whether to render body content before the panel is first expanded.</summary>
        [PublicApi("5.6.0")]
        public bool ForceRender { get; set; }

        /// <summary>Panel-level trigger behavior.</summary>
        [PublicApi("5.6.0")]
        public CollapseCollapsible? Collapsible { get; set; }

        /// <summary>Classes for this panel's header and body semantic elements.</summary>
        [PublicApi("5.21.0")]
        public Dictionary<string, string> ClassNames { get; set; }

        /// <summary>Inline styles for this panel's header and body semantic elements.</summary>
        [PublicApi("5.21.0")]
        public Dictionary<string, Dictionary<string, string>> Styles { get; set; }
    }
}
