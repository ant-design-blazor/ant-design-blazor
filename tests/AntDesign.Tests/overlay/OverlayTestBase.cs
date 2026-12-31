// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using AngleSharp.Dom;
using AntDesign.Core.JsInterop.Modules.Components;
using AntDesign.JsInterop;
using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Xunit;

namespace AntDesign.Tests.Overlay
{
    /// <summary>
    /// Drives overlays without waiting for a lucky moment: the browser answers when the test says so,
    /// and events that must not be interrupted by a timer are raised in one <see cref="Together"/> call.
    /// </summary>
    public abstract class OverlayTestBase : AntDesignTestBase
    {
        private static readonly OverlayPosition _position = new() { Top = 1, Left = 1, ZIndex = 1050, Placement = Placement.Bottom };

        private readonly JSRuntimeInvocationHandler<OverlayPosition> _add;
        private readonly JSRuntimeInvocationHandler<OverlayPosition> _update;

        protected OverlayTestBase()
        {
            JSInterop.Mode = JSRuntimeMode.Loose;
            _add = JSInterop.Setup<OverlayPosition>(JSInteropConstants.OverlayComponentHelper.AddOverlayToContainer, _ => true);
            _update = JSInterop.Setup<OverlayPosition>(JSInteropConstants.OverlayComponentHelper.UpdateOverlayPosition, _ => true);
        }

        /// <summary>The browser adds the overlay to the page. Without this call it is still busy with it.</summary>
        protected void BrowserAddsOverlay() => _add.SetResult(_position);

        /// <summary>The browser updates the position. Without this call it is still busy with it.</summary>
        protected void BrowserUpdatesPosition() => _update.SetResult(_position);

        protected void BrowserAnswersAtOnce()
        {
            BrowserAddsOverlay();
            BrowserUpdatesPosition();
        }

        protected int AddedOverlays => _add.Invocations.Count;

        /// <summary>An overlay asks for the position right before its leave animation.</summary>
        protected int PositionUpdates => _update.Invocations.Count;

        /// <summary>The place inside the trigger that the last position update asked for, empty for the placement of the trigger.</summary>
        protected (int? Left, int? Top) LastUpdatedCoordinates
        {
            get
            {
                var arguments = _update.Invocations.Last().Arguments;
                return ((int?)arguments[12], (int?)arguments[11]);
            }
        }

        /// <summary>Runs all actions before any continuation of a delay can run, then waits for their tasks.</summary>
        protected Task Together(params Func<Task>[] actions)
        {
            return Renderer.Dispatcher.InvokeAsync(() => Task.WhenAll(actions.Select(x => x()).ToArray()));
        }

        /// <summary>Waits for something that must happen, however long it takes. The limit only ends a failed test.</summary>
        protected static async Task WaitUntil(Func<bool> condition)
        {
            for (var i = 0; !condition(); i++)
            {
                Assert.True(i < 1000, "The expected state was not reached in time.");
                await Task.Delay(10);
            }
        }

        protected static Task Enter(IElement element) => element.TriggerEventAsync("onmouseenter", new MouseEventArgs());

        protected static Task Leave(IElement element) => element.TriggerEventAsync("onmouseleave", new MouseEventArgs());

        /// <summary>Raises the events of the DOM that an Unbound trigger has subscribed to.</summary>
        protected Task RaiseOnUnbound(params string[] eventNames)
        {
            return Renderer.Dispatcher.InvokeAsync(() =>
            {
                foreach (var eventName in eventNames)
                {
                    var callbacks = MockedDomEventListener.Invocations
                        .Where(x => x.Method.Name == nameof(IDomEventListener.AddExclusive) && eventName.Equals(x.Arguments[1]))
                        .Select(x => x.Arguments[2])
                        .Cast<Action<JsonElement>>()
                        .ToArray();

                    foreach (var callback in callbacks)
                    {
                        callback(default);
                    }
                }
            });
        }

        // what a browser raises on the trigger element: mouseover and mouseout also bubble from its child elements
        protected Task EnterUnbound() => RaiseOnUnbound("mouseover", "mouseenter");

        protected Task LeaveUnbound() => RaiseOnUnbound("mouseout", "mouseleave");

        protected Task MoveBetweenChildrenOfUnbound() => RaiseOnUnbound("mouseout", "mouseover");
    }
}
