#if NET6_0_OR_GREATER || NETSTANDARD2_1
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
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
}
#endif
