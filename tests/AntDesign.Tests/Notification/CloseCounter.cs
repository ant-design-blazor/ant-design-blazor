// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace AntDesign.Tests.Notification
{
    /// <summary>
    /// A page that shows how many times its OnClose callback was called
    /// </summary>
    public class CloseCounter : ComponentBase
    {
        private int _count;

        public void OnClose()
        {
            _count++;
            StateHasChanged();
        }

        protected override void BuildRenderTree(RenderTreeBuilder builder) => builder.AddContent(0, $"closed {_count}");
    }
}
