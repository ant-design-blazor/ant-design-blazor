// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using Microsoft.AspNetCore.Components;

namespace AntDesign;

/// <summary>Data item used by <see cref="Anchor.Items"/>.</summary>
public sealed class AnchorItem
{
    /// <summary>Unique identifier for this item. Defaults to <see cref="Href"/>.</summary>
    public object Key { get; set; }

    /// <summary>Target hyperlink.</summary>
    public string Href { get; set; }

    /// <summary>Link title.</summary>
    public string Title { get; set; }

    /// <summary>Optional rich title content, corresponding to ReactNode titles.</summary>
    public RenderFragment TitleContent { get; set; }

    /// <summary>Where to display the linked URL.</summary>
    public string Target { get; set; }

    /// <summary>Whether to replace the current browser history entry.</summary>
    public bool Replace { get; set; }

    /// <summary>Per-link scroll offset, overriding the Anchor-level offset.</summary>
    public int? TargetOffset { get; set; }

    /// <summary>Nested links.</summary>
    public IReadOnlyList<AnchorItem> Children { get; set; }
}
