using System;
using System.Text.Json;
using System.Threading.Tasks;
using AntDesign.JsInterop;

namespace AntDesign;

internal static class DomEventListenerAotExtensions
{
    internal static void AddSharedAot<T>(this IDomEventListener listener, object dom, string eventName, Action<T> callback, bool preventDefault = false)
    {
#if NET6_0_OR_GREATER || NETSTANDARD2_1
        listener.AddShared(dom, eventName, callback, GetJsonTypeInfo<T>(), preventDefault);
#else
        listener.AddShared(dom, eventName, callback, preventDefault);
#endif
    }

    internal static void AddSharedAot<T>(this IDomEventListener listener, object dom, string eventName, Func<T, Task> callback, bool preventDefault = false)
    {
#if NET6_0_OR_GREATER || NETSTANDARD2_1
        listener.AddShared(dom, eventName, callback, GetJsonTypeInfo<T>(), preventDefault);
#else
        listener.AddShared(dom, eventName, callback, preventDefault);
#endif
    }

#if NET6_0_OR_GREATER || NETSTANDARD2_1
    private static System.Text.Json.Serialization.Metadata.JsonTypeInfo<T> GetJsonTypeInfo<T>()
    {
        var type = typeof(T);
        if (type == typeof(JsonElement))
        {
            return (System.Text.Json.Serialization.Metadata.JsonTypeInfo<T>)(object)DomEventJsonContext.WebDefault.JsonElement;
        }
        if (type == typeof(object))
        {
            return (System.Text.Json.Serialization.Metadata.JsonTypeInfo<T>)(object)DomEventJsonContext.WebDefault.Object;
        }
        if (type == typeof(Window))
        {
            return (System.Text.Json.Serialization.Metadata.JsonTypeInfo<T>)(object)DomEventJsonContext.WebDefault.Window;
        }
        if (type == typeof(Microsoft.AspNetCore.Components.Web.KeyboardEventArgs))
        {
            return (System.Text.Json.Serialization.Metadata.JsonTypeInfo<T>)(object)DomEventJsonContext.WebDefault.KeyboardEventArgs;
        }

        throw new NotSupportedException($"No source-generated DOM event JSON metadata is registered for '{type}'.");
    }
#endif
}
