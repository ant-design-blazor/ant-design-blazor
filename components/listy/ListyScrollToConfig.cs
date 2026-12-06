// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

namespace AntDesign
{
    /// <summary>Scroll destination accepted by <see cref="Listy{TItem}.ScrollToAsync"/>.</summary>
    public sealed class ListyScrollToConfig
    {
        /// <summary>Absolute vertical pixel position.</summary>
        public double? Top { get; set; }

        /// <summary>Absolute horizontal pixel position.</summary>
        public double? Left { get; set; }

        /// <summary>Item key to bring into view.</summary>
        public object Key { get; set; }

        /// <summary>Group key whose heading should be brought into view.</summary>
        public object GroupKey { get; set; }

        /// <summary>Alignment for keyed destinations: top, bottom, or auto.</summary>
        public string Align { get; set; } = "auto";

        /// <summary>Additional pixel offset after alignment.</summary>
        public double Offset { get; set; }
    }
}
