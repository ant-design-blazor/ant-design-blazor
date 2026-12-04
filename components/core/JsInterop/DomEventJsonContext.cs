#if NET6_0_OR_GREATER || NETSTANDARD2_1
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using AntDesign.Core.JsInterop.ObservableApi;
using AntDesign.JsInterop;
using Microsoft.AspNetCore.Components.Web;

namespace AntDesign;

[JsonSourceGenerationOptions]
[JsonSerializable(typeof(JsonElement))]
[JsonSerializable(typeof(object))]
[JsonSerializable(typeof(Window))]
[JsonSerializable(typeof(KeyboardEventArgs))]
[JsonSerializable(typeof(List<ResizeObserverEntry>), TypeInfoPropertyName = "ResizeObserverEntries")]
internal partial class DomEventJsonContext : JsonSerializerContext
{
    internal static DomEventJsonContext WebDefault { get; } = new(new JsonSerializerOptions(AntDesign.Core.Helpers.JsonSerializerHelper.DefaultOptions));

    internal static JsonTypeInfo<T> GetTypeInfo<T>()
    {
        if (DomEventJsonTypeInfoRegistry.TryGet<T>(out var registeredTypeInfo))
        {
            return registeredTypeInfo;
        }

        var type = typeof(T);
        if (type == typeof(JsonElement))
        {
            return (JsonTypeInfo<T>)(object)WebDefault.JsonElement;
        }
        if (type == typeof(object))
        {
            return (JsonTypeInfo<T>)(object)WebDefault.Object;
        }
        if (type == typeof(Window))
        {
            return (JsonTypeInfo<T>)(object)WebDefault.Window;
        }
        if (type == typeof(KeyboardEventArgs))
        {
            return (JsonTypeInfo<T>)(object)WebDefault.KeyboardEventArgs;
        }

        return null;
    }
}

/// <summary>
/// Registers source-generated JSON metadata used by the existing DOM event listener APIs.
/// </summary>
public static class DomEventJsonTypeInfoRegistry
{
    private static readonly ConcurrentDictionary<Type, JsonTypeInfo> TypeInfos = new();

    /// <summary>
    /// Registers metadata for a DOM event payload type so <see cref="IDomEventListener.AddShared{T}(object, string, Action{T}, bool)"/> can use it without reflection.
    /// </summary>
    public static void Register<T>(JsonTypeInfo<T> jsonTypeInfo)
    {
        if (jsonTypeInfo == null)
        {
            throw new ArgumentNullException(nameof(jsonTypeInfo));
        }

        TypeInfos[typeof(T)] = jsonTypeInfo;
    }

    internal static bool TryGet<T>(out JsonTypeInfo<T> jsonTypeInfo)
    {
        if (TypeInfos.TryGetValue(typeof(T), out var registeredTypeInfo))
        {
            jsonTypeInfo = (JsonTypeInfo<T>)registeredTypeInfo;
            return true;
        }

        jsonTypeInfo = null;
        return false;
    }
}
#endif
