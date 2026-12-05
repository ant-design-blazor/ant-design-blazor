// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AntDesign;

/// <summary>A custom action in a Table selection menu.</summary>
public sealed class TableSelectionMenuItem
{
    /// <summary>Unique menu item key.</summary>
    public string Key { get; set; }

    /// <summary>Visible menu item text.</summary>
    public string Text { get; set; }

    /// <summary>Invoked with the keys of selectable rows on the current page.</summary>
    public Func<IReadOnlyList<string>, Task> OnSelect { get; set; }
}
