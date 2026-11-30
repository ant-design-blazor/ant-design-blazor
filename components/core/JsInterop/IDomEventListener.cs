// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
#if NET6_0_OR_GREATER || NETSTANDARD2_1
using System.Text.Json.Serialization.Metadata;
#endif
using System.Text.Json;
using System.Threading.Tasks;
using AntDesign.Core.JsInterop.ObservableApi;
using Microsoft.AspNetCore.Components;

namespace AntDesign.JsInterop
{
    public interface IDomEventListener : IDisposable
    {
        void AddEventListenerToFirstChild(object dom, string eventName, Action<JsonElement> callback, bool preventDefault = false);

#if NET7_0_OR_GREATER
        [System.Diagnostics.CodeAnalysis.RequiresUnreferencedCode("The event argument type must be preserved for JSON deserialization. Use the overload that accepts JsonTypeInfo<T>.")]
        [System.Diagnostics.CodeAnalysis.RequiresDynamicCode("JSON deserialization may require runtime code generation. Use the overload that accepts JsonTypeInfo<T>.")]
#endif
        void AddEventListenerToFirstChild<T>(object dom, string eventName, Action<T> callback, bool preventDefault = false);

        void AddExclusive<T>(object dom, string eventName, Action<T> callback, bool preventDefault = false, bool stopPropagation = false);

        void AddExclusive<T>(object dom, string eventName, Func<T, Task> callback, bool preventDefault = false, bool stopPropagation = false);

        ValueTask AddResizeObserver(ElementReference dom, Action<List<ResizeObserverEntry>> callback);

        ValueTask AddResizeObserver(ElementReference dom, Func<List<ResizeObserverEntry>, Task> callback);

#if NET7_0_OR_GREATER
        [System.Diagnostics.CodeAnalysis.RequiresUnreferencedCode("The event argument type must be preserved for JSON deserialization. Use AddSharedAot or the overload that accepts JsonTypeInfo<T>.")]
        [System.Diagnostics.CodeAnalysis.RequiresDynamicCode("JSON deserialization may require runtime code generation. Use AddSharedAot or the overload that accepts JsonTypeInfo<T>.")]
#endif
        void AddShared<T>(object dom, string eventName, Action<T> callback, bool preventDefault = false);

#if NET7_0_OR_GREATER
        [System.Diagnostics.CodeAnalysis.RequiresUnreferencedCode("The event argument type must be preserved for JSON deserialization. Use AddSharedAot or the overload that accepts JsonTypeInfo<T>.")]
        [System.Diagnostics.CodeAnalysis.RequiresDynamicCode("JSON deserialization may require runtime code generation. Use AddSharedAot or the overload that accepts JsonTypeInfo<T>.")]
#endif
        void AddShared<T>(object dom, string eventName, Func<T, Task> callback, bool preventDefault = false);

#if NET6_0_OR_GREATER || NETSTANDARD2_1
        void AddEventListenerToFirstChild<T>(object dom, string eventName, Action<T> callback, JsonTypeInfo<T> jsonTypeInfo, bool preventDefault = false);

        void AddShared<T>(object dom, string eventName, Action<T> callback, JsonTypeInfo<T> jsonTypeInfo, bool preventDefault = false);

        void AddShared<T>(object dom, string eventName, Func<T, Task> callback, JsonTypeInfo<T> jsonTypeInfo, bool preventDefault = false);
#endif

        ValueTask DisconnectResizeObserver(ElementReference dom);

        void DisposeExclusive();

        ValueTask DisposeResizeObserver(ElementReference dom);

        void RemoveExclusive(object dom, string eventName);

        ValueTask RemoveResizeObserver(ElementReference dom, Action<List<ResizeObserverEntry>> callback);

        ValueTask RemoveResizeObserver(ElementReference dom, Func<List<ResizeObserverEntry>, Task> callback);

        void RemoveShared<T>(object dom, string eventName, Action<T> callback);

        void RemoveShared<T>(object dom, string eventName, Func<T, Task> callback);

        void DisposeShared();
    }
}
