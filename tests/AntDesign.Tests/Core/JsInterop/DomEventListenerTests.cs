// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using AntDesign.Core.JsInterop.ObservableApi;
using AntDesign.JsInterop;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Xunit;

namespace AntDesign.Tests.Core.JsInterop
{
    public class DomEventListenerTests : TestContext
    {
        private static readonly ElementReference _element = new("element");

        private readonly DomEventService _service;
        private readonly List<string> _calls = [];

        public DomEventListenerTests()
        {
            JSInterop.Mode = JSRuntimeMode.Loose;
            JSInterop.Setup<bool>(JSInteropConstants.ObserverConstants.Resize.IsResizeObserverSupported).SetResult(true);
            _service = new DomEventService(JSInterop.JSRuntime);
        }

        [Fact]
        public void Shared_subscriber_can_unsubscribe_during_the_event()
        {
            var (first, removed, last) = CreateListeners();

            first.AddShared<JsonElement>("window", "resize", _ => { _calls.Add("first"); first.Dispose(); removed.Dispose(); });
            removed.AddShared<JsonElement>("window", "resize", _ => _calls.Add("removed"));
            last.AddShared<JsonElement>("window", "resize", _ => _calls.Add("last"));

            Raise<Invoker<string>>(JSInteropConstants.AddDomEventListener).Invoke("{}");

            Assert.Equal(new[] { "first", "last" }, _calls);
        }

        [Fact]
        public async Task Shared_async_subscriber_can_unsubscribe_during_the_event()
        {
            var (first, removed, last) = CreateListeners();

            first.AddShared<JsonElement>("window", "resize", async _ => { await Task.Yield(); _calls.Add("first"); first.Dispose(); removed.Dispose(); });
            removed.AddShared<JsonElement>("window", "resize", _ => { _calls.Add("removed"); return Task.CompletedTask; });
            last.AddShared<JsonElement>("window", "resize", _ => { _calls.Add("last"); return Task.CompletedTask; });

            await Raise<AsyncInvoker<string>>(JSInteropConstants.AddDomEventListener).Invoke("{}");

            Assert.Equal(new[] { "first", "last" }, _calls);
        }

        [Fact]
        public async Task Resize_observer_subscriber_can_unsubscribe_during_the_event()
        {
            var (listener, _, _) = CreateListeners();

            void Removed(List<ResizeObserverEntry> _) => _calls.Add("removed");
            void First(List<ResizeObserverEntry> _)
            {
                _calls.Add("first");
                listener.RemoveResizeObserver(_element, First);
                listener.RemoveResizeObserver(_element, Removed);
            }

            await listener.AddResizeObserver(_element, First);
            await listener.AddResizeObserver(_element, Removed);
            await listener.AddResizeObserver(_element, (List<ResizeObserverEntry> _) => _calls.Add("last"));

            Raise<Invoker<string>>(JSInteropConstants.ObserverConstants.Resize.Create).Invoke("[]");

            Assert.Equal(new[] { "first", "last" }, _calls);
        }

        [Fact]
        public async Task Resize_observer_async_subscriber_can_unsubscribe_during_the_event()
        {
            var (listener, _, _) = CreateListeners();

            Task Removed(List<ResizeObserverEntry> _)
            {
                _calls.Add("removed");
                return Task.CompletedTask;
            }

            async Task First(List<ResizeObserverEntry> _)
            {
                await Task.Yield();
                _calls.Add("first");
                await listener.RemoveResizeObserver(_element, First);
                await listener.RemoveResizeObserver(_element, Removed);
            }

            await listener.AddResizeObserver(_element, First);
            await listener.AddResizeObserver(_element, Removed);
            await listener.AddResizeObserver(_element, (List<ResizeObserverEntry> _) => { _calls.Add("last"); return Task.CompletedTask; });

            await Raise<AsyncInvoker<string>>(JSInteropConstants.ObserverConstants.Resize.Create).Invoke("[]");

            Assert.Equal(new[] { "first", "last" }, _calls);
        }

        private (IDomEventListener, IDomEventListener, IDomEventListener) CreateListeners()
            => (_service.CreateDomEventListerner(), _service.CreateDomEventListerner(), _service.CreateDomEventListerner());

        // The object that the browser calls when the event occurs.
        private TInvoker Raise<TInvoker>(string subscribeIdentifier) where TInvoker : class
            => JSInterop.Invocations[subscribeIdentifier].Single().Arguments.OfType<DotNetObjectReference<TInvoker>>().Single().Value;
    }
}
