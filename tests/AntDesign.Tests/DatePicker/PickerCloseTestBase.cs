// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading.Tasks;
using AngleSharp.Dom;
using AntDesign.Core.JsInterop.Modules.Components;
using AntDesign.JsInterop;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;

namespace AntDesign.Tests.DatePicker
{
    /// <summary>
    /// Opens and closes a picker the way a user does: the input loses focus first, then the panel is hidden.
    /// </summary>
    public abstract class PickerCloseTestBase : AntDesignTestBase
    {
        protected PickerCloseTestBase()
        {
            foreach (var identifier in new[]
            {
                JSInteropConstants.AddPreventKeys, JSInteropConstants.RemovePreventKeys,
                JSInteropConstants.Focus, JSInteropConstants.Blur, JSInteropConstants.SmoothScrollTo
            })
            {
                JSInterop.SetupVoid(identifier, _ => true).SetVoidResult();
            }

            JSInterop.Setup<HtmlElement>(JSInteropConstants.GetDomInfo, _ => true).SetResult(new HtmlElement());
            foreach (var identifier in new[]
            {
                JSInteropConstants.OverlayComponentHelper.AddOverlayToContainer,
                JSInteropConstants.OverlayComponentHelper.UpdateOverlayPosition
            })
            {
                JSInterop.Setup<OverlayPosition>(identifier, _ => true)
                    .SetResult(new OverlayPosition { ZIndex = 5000, Placement = Placement.BottomLeft });
            }
        }

        protected static IElement Input(IRenderedFragment cut, int index = 0) => cut.FindAll(".ant-picker input")[index];

        protected static string? Text(IRenderedFragment cut, int index = 0) => Input(cut, index).GetAttribute("value");

        protected static async Task OpenAsync(IRenderedFragment cut, int index = 0)
        {
            await FocusAsync(cut, index);
            await cut.InvokeAsync(() => Input(cut, index).ClickAsync(new MouseEventArgs()));
            cut.WaitForElement(".ant-picker-dropdown .ant-picker-panel-container");
            cut.WaitForState(() => IsOpen(cut));

            // Do not wait for the whole closing animation in each test
            cut.FindComponent<AntDesign.Internal.Overlay>().SetParametersAndRender(parameters => parameters
                .Add(overlay => overlay.HideMillisecondsDelay, 10)
                .Add(overlay => overlay.WaitForHideAnimMilliseconds, 20));
        }

        // The panel closes in the background and renders the picker again. An element is found and
        // used inside InvokeAsync, so that no render can replace its event handlers in between.
        protected static Task FocusAsync(IRenderedFragment cut, int index = 0)
            => cut.InvokeAsync(() => Input(cut, index).FocusAsync(new FocusEventArgs()));

        protected static Task BlurAsync(IRenderedFragment cut, int index = 0)
            => cut.InvokeAsync(() => Input(cut, index).BlurAsync(new FocusEventArgs()));

        protected static Task TypeAsync(IRenderedFragment cut, string text, int index = 0)
            => cut.InvokeAsync(() => Input(cut, index).InputAsync(new ChangeEventArgs { Value = text }));

        protected static Task PressAsync(IRenderedFragment cut, string key, int index = 0)
            => cut.InvokeAsync(() => Input(cut, index).KeyDownAsync(new KeyboardEventArgs { Key = key }));

        protected static Task PickAsync(IRenderedFragment cut, string title)
            => ClickAsync(cut, $"td.ant-picker-cell-in-view[title='{title}']");

        protected static Task ClickAsync(IRenderedFragment cut, string selector) => TriggerAsync(cut, selector, "onclick");

        protected static Task TriggerAsync(IRenderedFragment cut, string selector, string eventName)
            => cut.InvokeAsync(() => cut.Find(selector).TriggerEventAsync(eventName, new MouseEventArgs()));

        protected static async Task ClickOutsideAsync(IRenderedFragment cut, int focusedIndex = 0)
        {
            await BlurAsync(cut, focusedIndex);
            await cut.InvokeAsync(() => cut.FindComponent<AntDesign.Internal.Overlay>().Instance.Hide(true));
            await WaitUntilClosedAsync(cut);
        }

        protected static async Task WaitUntilClosedAsync(IRenderedFragment cut)
        {
            cut.WaitForState(() => !IsOpen(cut), TimeSpan.FromSeconds(5));

            // The overlay is marked as closed just before the picker handles it
            await cut.InvokeAsync(() => { });
        }

        private static bool IsOpen(IRenderedFragment cut) => cut.FindComponent<AntDesign.Internal.Overlay>().Instance.IsPopup();

        /// <summary>
        /// Holds the bound value and renders the picker again after each change, as a page does.
        /// </summary>
        protected class BoundParent<TValue> : ComponentBase
        {
            [Parameter]
            public TValue Value { get; set; } = default!;

            [Parameter]
            public RenderFragment<BoundParent<TValue>> ChildContent { get; set; } = default!;

            public EventCallback<TValue> ValueChanged => EventCallback.Factory.Create<TValue>(this, value => Value = value);

            public void SetValue(TValue value)
            {
                Value = value;
                StateHasChanged();
            }

            protected override void BuildRenderTree(RenderTreeBuilder builder) => builder.AddContent(0, ChildContent(this));
        }

        protected IRenderedComponent<BoundParent<TValue>> RenderBound<TValue>(TValue value, RenderFragment<BoundParent<TValue>> picker)
            => RenderComponent<BoundParent<TValue>>(parameters => parameters
                .Add(parent => parent.Value, value)
                .Add(parent => parent.ChildContent, picker));
    }
}
