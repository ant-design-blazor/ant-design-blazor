// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace AntDesign.TableModels;

/// <summary>
/// Context supplied to a custom table expand icon renderer.
/// </summary>
public sealed class TableExpandIconContext<TItem>
{
    /// <summary>The row record represented by the icon.</summary>
    public TItem Record { get; init; }

    /// <summary>Whether the row is currently expanded.</summary>
    public bool Expanded { get; init; }

    /// <summary>Toggles the row's expanded state and notifies the table.</summary>
    public EventCallback<MouseEventArgs> OnExpand { get; init; }
}
