// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Text.Json;
#if NET7_0_OR_GREATER
using System.Runtime.CompilerServices;
#endif
#if NET6_0_OR_GREATER || NETSTANDARD2_1
using System.Text.Json.Serialization.Metadata;
#endif
#if NET7_0_OR_GREATER
using System.Diagnostics.CodeAnalysis;
#endif
using System.Threading.Tasks;
using AntDesign.Core.Extensions;
using AntDesign.Core.Helpers;
using AntDesign.Core.JsInterop.ObservableApi;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace AntDesign.JsInterop;

public class DomEventListener(IJSRuntime jsRuntime, DomEventSubscriptionStore domEventSubscriptionStore) : IDomEventListener
{
    private readonly string _id = Guid.NewGuid().ToString();
    private readonly Dictionary<DomEventKey, IDisposable> _exclusiveDotNetObjectStore = [];
    private readonly Dictionary<DomEventKey, IDisposable> _sharedDotNetObjectStore = [];

    private bool? _isResizeObserverSupported = null;
    private bool _isDisposed;

    private DomEventKey FormatKey(object dom, string eventName)
    {
        var selector = dom is ElementReference eleRef ? eleRef.GetSelector() : dom.ToString();
        if (selector.IsIn("window", "document"))
        {
            return new(selector, eventName, string.Empty);
        }
        return new(selector, eventName, _id);
    }

    public void AddExclusive<T>(object dom, string eventName, Action<T> callback, bool preventDefault = false, bool stopPropagation = false)
    {
        var key = FormatKey(dom, eventName);
        if (_exclusiveDotNetObjectStore.ContainsKey(key))
            return;

        var dotNetObject = DotNetObjectReference.Create(new Invoker<T>((p) =>
        {
            callback(p);
        }));
        jsRuntime.InvokeAsync<string>(JSInteropConstants.AddDomEventListener, dom, eventName, preventDefault, dotNetObject, stopPropagation);
        _exclusiveDotNetObjectStore.Add(key, dotNetObject);
    }

    public void AddExclusive<T>(object dom, string eventName, Func<T, Task> callback, bool preventDefault = false, bool stopPropagation = false)
    {
        var key = FormatKey(dom, eventName);
        if (_exclusiveDotNetObjectStore.ContainsKey(key))
            return;

        var dotNetObject = DotNetObjectReference.Create(new AsyncInvoker<T>((p) =>
        {
            return callback(p);
        }));
        jsRuntime.InvokeAsync<string>(JSInteropConstants.AddDomEventListener, dom, eventName, preventDefault, dotNetObject, stopPropagation);
        _exclusiveDotNetObjectStore.Add(key, dotNetObject);
    }

    public void RemoveExclusive(object dom, string eventName)
    {
        var key = FormatKey(dom, eventName);
        if (_exclusiveDotNetObjectStore.TryGetValue(key, out var dotNetObject))
        {
            jsRuntime.InvokeVoidAsync(JSInteropConstants.RemoveDomEventListener, dom, eventName, dotNetObject);
        }
        _exclusiveDotNetObjectStore.Remove(key);
    }

    public void DisposeExclusive()
    {
        foreach (var (key, dotNetObject) in _exclusiveDotNetObjectStore)
        {
            jsRuntime.InvokeVoidAsync(JSInteropConstants.RemoveDomEventListener, key.Selector, key.EventName, dotNetObject);
        }
        _exclusiveDotNetObjectStore.Clear();
    }

    #region SharedEventListerner

    public virtual void AddShared<T>(object dom, string eventName, Action<T> callback, bool preventDefault = false)
    {
#if NET6_0_OR_GREATER || NETSTANDARD2_1
        var jsonTypeInfo = DomEventJsonContext.GetTypeInfo<T>();
        if (jsonTypeInfo != null)
        {
            AddSharedCore(dom, eventName, callback, typeof(T), false, preventDefault, json =>
            {
                callback(JsonSerializer.Deserialize(json, jsonTypeInfo));
                return Task.CompletedTask;
            });
            return;
        }
#endif

        AddSharedReflection<T>(dom, eventName, callback, preventDefault);
    }

#if NET7_0_OR_GREATER
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "The reflection fallback runs only when dynamic code and reflection JSON are available; AOT callers use registered JsonTypeInfo metadata.")]
    [UnconditionalSuppressMessage("Aot", "IL3050", Justification = "The reflection fallback runs only when dynamic code and reflection JSON are available; AOT callers use registered JsonTypeInfo metadata.")]
#endif
    private void AddSharedReflection<T>(object dom, string eventName, Action<T> callback, bool preventDefault)
    {
#if NET8_0_OR_GREATER
        if (!RuntimeFeature.IsDynamicCodeSupported || !JsonSerializer.IsReflectionEnabledByDefault)
        {
            throw new NotSupportedException($"No source-generated JSON metadata is registered for DOM event type '{typeof(T)}'. Register it with DomEventJsonTypeInfoRegistry before calling AddShared.");
        }
#elif NET7_0_OR_GREATER
        if (!RuntimeFeature.IsDynamicCodeSupported)
        {
            throw new NotSupportedException($"No source-generated JSON metadata is registered for DOM event type '{typeof(T)}'. Register it with DomEventJsonTypeInfoRegistry before calling AddShared.");
        }
#endif
        AddSharedCore(dom, eventName, callback, typeof(T), false, preventDefault, json =>
        {
            callback((T)JsonSerializer.Deserialize(json, typeof(T), JsonSerializerHelper.DefaultOptions));
            return Task.CompletedTask;
        });
    }

    public virtual void AddShared<T>(object dom, string eventName, Func<T, Task> callback, bool preventDefault = false)
    {
#if NET6_0_OR_GREATER || NETSTANDARD2_1
        var jsonTypeInfo = DomEventJsonContext.GetTypeInfo<T>();
        if (jsonTypeInfo != null)
        {
            AddSharedCore(dom, eventName, callback, typeof(T), true, preventDefault, json => callback(JsonSerializer.Deserialize(json, jsonTypeInfo)));
            return;
        }
#endif

        AddSharedReflection<T>(dom, eventName, callback, preventDefault);
    }

#if NET7_0_OR_GREATER
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "The reflection fallback runs only when dynamic code and reflection JSON are available; AOT callers use registered JsonTypeInfo metadata.")]
    [UnconditionalSuppressMessage("Aot", "IL3050", Justification = "The reflection fallback runs only when dynamic code and reflection JSON are available; AOT callers use registered JsonTypeInfo metadata.")]
#endif
    private void AddSharedReflection<T>(object dom, string eventName, Func<T, Task> callback, bool preventDefault)
    {
#if NET8_0_OR_GREATER
        if (!RuntimeFeature.IsDynamicCodeSupported || !JsonSerializer.IsReflectionEnabledByDefault)
        {
            throw new NotSupportedException($"No source-generated JSON metadata is registered for DOM event type '{typeof(T)}'. Register it with DomEventJsonTypeInfoRegistry before calling AddShared.");
        }
#elif NET7_0_OR_GREATER
        if (!RuntimeFeature.IsDynamicCodeSupported)
        {
            throw new NotSupportedException($"No source-generated JSON metadata is registered for DOM event type '{typeof(T)}'. Register it with DomEventJsonTypeInfoRegistry before calling AddShared.");
        }
#endif
        AddSharedCore(dom, eventName, callback, typeof(T), true, preventDefault, json => callback((T)JsonSerializer.Deserialize(json, typeof(T), JsonSerializerHelper.DefaultOptions)));
    }

    private void AddSharedCore(object dom, string eventName, Delegate callback, Type type, bool isAsync, bool preventDefault, Func<string, Task> invokeJsonAsync)
    {
        var key = FormatKey(dom, eventName);
        if (!domEventSubscriptionStore.TryGetValue(key, out var list))
        {
            list = [];
            if (domEventSubscriptionStore.TryAdd(key, list))
            {
                var dotNetObject = DotNetObjectReference.Create(new AsyncInvoker<string>(async (p) =>
                {
                    if (!domEventSubscriptionStore.TryGetValue(key, out var tempList))
                        return;

                    DomEventSubscription[] subscriptions;
                    lock (tempList)
                    {
                        // Take a snapshot so callbacks can safely remove or add subscriptions during dispatch.
                        subscriptions = tempList.ToArray();
                    }

                    foreach (var subscription in subscriptions)
                    {
                        await subscription.InvokeJsonAsync(p);
                    }
                }));

                _sharedDotNetObjectStore.Add(key, dotNetObject);

                jsRuntime.InvokeVoidAsync(JSInteropConstants.AddDomEventListener, dom, eventName, preventDefault, dotNetObject);
            }
            else
            {
                _ = domEventSubscriptionStore.TryGetValue(key, out list);
            }
        }
        lock (list)
        {
            list.Add(new DomEventSubscription(callback, type, _id, isAsync, invokeJsonAsync));
        }
    }

    public void RemoveShared<T>(object dom, string eventName, Action<T> callback)
    {
        var key = FormatKey(dom, eventName);
        if (domEventSubscriptionStore.TryGetValue(key, out var subscriptions))
        {
            lock (subscriptions)
            {
                var index = subscriptions.FindIndex(s => s.Id == _id && s.Delegate == (Delegate)callback);
                if (index >= 0)
                {
                    subscriptions.RemoveAt(index);
                }
            }
        }
    }

    public void RemoveShared<T>(object dom, string eventName, Func<T, Task> callback)
    {
        var key = FormatKey(dom, eventName);
        if (domEventSubscriptionStore.TryGetValue(key, out var subscriptions))
        {
            lock (subscriptions)
            {
                var index = subscriptions.FindIndex(s => s.Id == _id && s.Delegate == (Delegate)callback);
                if (index >= 0)
                {
                    subscriptions.RemoveAt(index);
                }
            }
        }
    }

    public void DisposeShared()
    {
        var find = true;

        while (find)
        {
            var (key, subscription) = domEventSubscriptionStore.FindDomEventSubscription(_id);
            if (key != null && subscription != null)
            {
                var tempList = domEventSubscriptionStore[key];
                bool isEmpty;
                lock (tempList)
                {
                    tempList.Remove(subscription);
                    isEmpty = tempList.Count == 0;
                }

                if (isEmpty && _sharedDotNetObjectStore.TryGetValue(key, out var dotNetObject))
                {
                    jsRuntime.InvokeVoidAsync(JSInteropConstants.RemoveDomEventListener, key.Selector, key.EventName, dotNetObject);

                    domEventSubscriptionStore.Remove(key, out var _);
                }
            }
            else
            {
                find = false;
            }
        }
    }

    #endregion SharedEventListerner

    #region ResizeObserver

    public async ValueTask AddResizeObserver(ElementReference dom, Action<List<ResizeObserverEntry>> callback)
    {
        var key = FormatKey(dom.Id, nameof(JSInteropConstants.ObserverConstants.Resize));
        if (!await IsResizeObserverSupported())
        {
            AddShared<JsonElement>("window", "resize", Callback, false);

            void Callback(JsonElement _) => callback.Invoke([new ResizeObserverEntry()]);
        }
        else
        {
            if (!domEventSubscriptionStore.TryGetValue(key, out var subscriptions))
            {
                subscriptions = [];
                if (domEventSubscriptionStore.TryAdd(key, subscriptions))
                {
                    await jsRuntime.InvokeVoidAsync(JSInteropConstants.ObserverConstants.Resize.Create, key.ToString(), DotNetObjectReference.Create(new Invoker<string>((p) =>
                    {
                        foreach (var subscription in subscriptions)
                        {
                            _ = subscription.InvokeJsonAsync(p);
                        }
                    })));
                    await jsRuntime.InvokeVoidAsync(JSInteropConstants.ObserverConstants.Resize.Observe, key.ToString(), dom);
                }
                else
                {
                    _ = domEventSubscriptionStore.TryGetValue(key, out subscriptions);
                }
            }

            subscriptions.Add(CreateResizeObserverSubscription(callback));
        }
    }

    public async ValueTask AddResizeObserver(ElementReference dom, Func<List<ResizeObserverEntry>, Task> callback)
    {
        var key = FormatKey(dom.Id, nameof(JSInteropConstants.ObserverConstants.Resize));
        if (!await IsResizeObserverSupported())
        {
            AddShared<JsonElement>("window", "resize", AsyncCallback, false);

            async void AsyncCallback(JsonElement _) => await callback.Invoke([new ResizeObserverEntry()]);
        }
        else
        {
            if (!domEventSubscriptionStore.TryGetValue(key, out var subscriptions))
            {
                subscriptions = [];
                if (domEventSubscriptionStore.TryAdd(key, subscriptions))
                {
                    await jsRuntime.InvokeVoidAsync(JSInteropConstants.ObserverConstants.Resize.Create, key.ToString(), DotNetObjectReference.Create(new AsyncInvoker<string>(async (p) =>
                    {
                        foreach (var subscription in subscriptions)
                        {
                            await subscription.InvokeJsonAsync(p);
                        }
                    })));
                    await jsRuntime.InvokeVoidAsync(JSInteropConstants.ObserverConstants.Resize.Observe, key.ToString(), dom);
                }
                else
                {
                    _ = domEventSubscriptionStore.TryGetValue(key, out subscriptions);
                }
            }

            subscriptions.Add(CreateResizeObserverSubscription(callback));
        }
    }

    private DomEventSubscription CreateResizeObserverSubscription(Action<List<ResizeObserverEntry>> callback)
    {
#if NET6_0_OR_GREATER || NETSTANDARD2_1
        var jsonTypeInfo = DomEventJsonContext.WebDefault.ResizeObserverEntries;
        return new DomEventSubscription(callback, typeof(List<ResizeObserverEntry>), _id, false, json =>
        {
            callback(JsonSerializer.Deserialize(json, jsonTypeInfo));
            return Task.CompletedTask;
        });
#else
        return new DomEventSubscription(callback, typeof(List<ResizeObserverEntry>), _id, false, json =>
        {
            callback((List<ResizeObserverEntry>)JsonSerializer.Deserialize(json, typeof(List<ResizeObserverEntry>)));
            return Task.CompletedTask;
        });
#endif
    }

    private DomEventSubscription CreateResizeObserverSubscription(Func<List<ResizeObserverEntry>, Task> callback)
    {
#if NET6_0_OR_GREATER || NETSTANDARD2_1
        var jsonTypeInfo = DomEventJsonContext.WebDefault.ResizeObserverEntries;
        return new DomEventSubscription(callback, typeof(List<ResizeObserverEntry>), _id, true, json => callback(JsonSerializer.Deserialize(json, jsonTypeInfo)));
#else
        return new DomEventSubscription(callback, typeof(List<ResizeObserverEntry>), _id, true, json => callback((List<ResizeObserverEntry>)JsonSerializer.Deserialize(json, typeof(List<ResizeObserverEntry>))));
#endif
    }

    public async ValueTask RemoveResizeObserver(ElementReference dom, Action<List<ResizeObserverEntry>> callback)
    {
        var key = FormatKey(dom.Id, nameof(JSInteropConstants.ObserverConstants.Resize));
        if (domEventSubscriptionStore.TryGetValue(key, out var list))
        {
            var index = list.FindIndex(s => s.Delegate == (Delegate)callback);
            if (index >= 0)
            {
                list.RemoveAt(index);
            }
        }

        await Task.CompletedTask;
    }

    public async ValueTask RemoveResizeObserver(ElementReference dom, Func<List<ResizeObserverEntry>, Task> callback)
    {
        var key = FormatKey(dom.Id, nameof(JSInteropConstants.ObserverConstants.Resize));
        if (domEventSubscriptionStore.TryGetValue(key, out var list))
        {
            var index = list.FindIndex(s => s.Delegate == (Delegate)callback && s.IsAsync);
            if (index >= 0)
            {
                list.RemoveAt(index);
            }
        }

        await Task.CompletedTask;
    }

    public async ValueTask DisposeResizeObserver(ElementReference dom)
    {
        var key = FormatKey(dom.Id, nameof(JSInteropConstants.ObserverConstants.Resize));
        if (await IsResizeObserverSupported())
        {
            await jsRuntime.InvokeVoidAsync(JSInteropConstants.ObserverConstants.Resize.Dispose, key.ToString());
        }
        domEventSubscriptionStore.TryRemove(key, out _);
    }

    public async ValueTask DisconnectResizeObserver(ElementReference dom)
    {
        var key = FormatKey(dom.Id, nameof(JSInteropConstants.ObserverConstants.Resize));
        if (await IsResizeObserverSupported())
        {
            await jsRuntime.InvokeVoidAsync(JSInteropConstants.ObserverConstants.Resize.Disconnect, key.ToString());
        }
        if (domEventSubscriptionStore.TryGetValue(key, out var list))
        {
            list.Clear();
        }
    }

    private async ValueTask<bool> IsResizeObserverSupported() => _isResizeObserverSupported ??= await jsRuntime.IsResizeObserverSupported();

    #endregion ResizeObserver

    #region EventListenerToFirstChild

    public void AddEventListenerToFirstChild(object dom, string eventName, Action<JsonElement> callback, bool preventDefault = false)
    {
        AddEventListenerToFirstChildInternal<string>(dom, eventName, preventDefault, (e) =>
        {
            JsonElement jsonElement = JsonDocument.Parse(e).RootElement;
            callback(jsonElement);
        });
    }

    public void AddEventListenerToFirstChild<T>(object dom, string eventName, Action<T> callback, bool preventDefault = false)
    {
        AddEventListenerToFirstChildInternal<string>(dom, eventName, preventDefault, (e) =>
        {
            callback(DeserializeEventPayload<T>(e));
        });
    }

#if NET7_0_OR_GREATER
    [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "This legacy overload uses registered JSON metadata when available and keeps its reflection fallback for source compatibility. AOT callers can register metadata or use the JsonTypeInfo overload.")]
    [UnconditionalSuppressMessage("Aot", "IL3050", Justification = "This legacy overload uses registered JSON metadata when available and keeps its reflection fallback for source compatibility. AOT callers can register metadata or use the JsonTypeInfo overload.")]
#endif
    private static T DeserializeEventPayload<T>(string json)
    {
#if NET6_0_OR_GREATER || NETSTANDARD2_1
        var jsonTypeInfo = DomEventJsonContext.GetTypeInfo<T>();
        if (jsonTypeInfo != null)
        {
            return JsonSerializer.Deserialize(json, jsonTypeInfo);
        }
#endif
#if NET8_0_OR_GREATER
        if (!JsonSerializer.IsReflectionEnabledByDefault)
        {
            throw new NotSupportedException($"No source-generated JSON metadata is registered for DOM event type '{typeof(T)}'. Register it with DomEventJsonTypeInfoRegistry or use the overload that accepts JsonTypeInfo<T>.");
        }
#endif
        return JsonSerializer.Deserialize<T>(json);
    }

#if NET6_0_OR_GREATER || NETSTANDARD2_1
    public void AddEventListenerToFirstChild<T>(object dom, string eventName, Action<T> callback, JsonTypeInfo<T> jsonTypeInfo, bool preventDefault = false)
    {
        AddEventListenerToFirstChildInternal<string>(dom, eventName, preventDefault, json =>
        {
            callback(JsonSerializer.Deserialize(json, jsonTypeInfo));
        });
    }
#endif

    private void AddEventListenerToFirstChildInternal<T>(object dom, string eventName, bool preventDefault, Action<T> callback)
    {
        var key = FormatKey(dom, eventName);
        if (!_exclusiveDotNetObjectStore.ContainsKey(key))
        {
            var dotNetObject = DotNetObjectReference.Create(new Invoker<T>((p) =>
            {
                callback?.Invoke(p);
            }));

            jsRuntime.InvokeAsync<string>(JSInteropConstants.AddDomEventListenerToFirstChild, dom, eventName, preventDefault, dotNetObject);
            _exclusiveDotNetObjectStore.Add(key, dotNetObject);
        }
    }

    #endregion EventListenerToFirstChild

    public void Dispose()
    {
        if (!_isDisposed)
        {
            DisposeExclusive();
            DisposeShared();
            _isDisposed = true;
        }
    }
}

public class Invoker<T>(Action<T> invoker)
{
    [JSInvokable]
    public void Invoke(T param)
    {
        invoker.Invoke(param);
    }
}

public class AsyncInvoker<T>
{
    private readonly Func<T, Task> _invoker;

    public AsyncInvoker(Func<T, Task> invoker)
    {
        _invoker = invoker;
    }

    [JSInvokable]
    public Task Invoke(T param)
    {
        return _invoker(param);
    }
}
