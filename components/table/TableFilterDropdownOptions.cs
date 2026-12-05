// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using AntDesign.Core.Documentation;
using Microsoft.AspNetCore.Components;

namespace AntDesign;

/// <summary>
/// Overlay options for a table column's filter dropdown, corresponding to
/// React Table's <c>filterDropdownProps</c>.
/// </summary>
public sealed class TableFilterDropdownOptions
{
    /// <summary>Popup placement. Defaults to the table filter's bottom-right placement.</summary>
    [PublicApi("6.0.0")]
    public Placement? Placement { get; set; }

    /// <summary>Whether to show an arrow pointing to the filter trigger.</summary>
    [PublicApi("6.0.0")]
    public bool? Arrow { get; set; }

    /// <summary>Whether the arrow should point at the center of the trigger.</summary>
    [PublicApi("6.0.0")]
    public bool? ArrowPointAtCenter { get; set; }

    /// <summary>Whether to adjust placement to keep the popup in the viewport.</summary>
    [PublicApi("6.0.0")]
    public bool? AutoAdjustOverflow { get; set; }

    /// <summary>Additional class applied to the popup root.</summary>
    [PublicApi("6.0.0")]
    public string RootClassName { get; set; }

    /// <summary>Custom popup container. Defaults to the table's configured popup container.</summary>
    [PublicApi("6.0.0")]
    public Func<ElementReference, ElementReference> GetPopupContainer { get; set; }

    /// <summary>Wrap or replace the filter dropdown content.</summary>
    [PublicApi("6.0.0")]
    public RenderFragment<RenderFragment> PopupRender { get; set; }
}
