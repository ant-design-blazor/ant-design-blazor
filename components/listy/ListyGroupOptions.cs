// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Components;

namespace AntDesign
{
    /// <summary>Grouping configuration for <see cref="Listy{TItem}"/>.</summary>
    public sealed class ListyGroupOptions<TItem>
    {
        /// <summary>Returns the group key for an item.</summary>
        public Func<TItem, object> KeySelector { get; set; }

        /// <summary>Renders a group heading from its key and items.</summary>
        public Func<object, IReadOnlyList<TItem>, RenderFragment> Title { get; set; }
    }
}
