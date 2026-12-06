// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

namespace AntDesign
{
    /// <summary>Scroll metrics reported by <see cref="Listy{TItem}.OnScroll"/>.</summary>
    public sealed class ListyScrollEventArgs
    {
        /// <summary>Vertical scroll position in pixels.</summary>
        public double ScrollTop { get; set; }

        /// <summary>Horizontal scroll position in pixels.</summary>
        public double ScrollLeft { get; set; }

        /// <summary>Visible content height in pixels.</summary>
        public double ClientHeight { get; set; }

        /// <summary>Total scrollable content height in pixels.</summary>
        public double ScrollHeight { get; set; }

        /// <summary>Visible content width in pixels.</summary>
        public double ClientWidth { get; set; }

        /// <summary>Total scrollable content width in pixels.</summary>
        public double ScrollWidth { get; set; }
    }
}
