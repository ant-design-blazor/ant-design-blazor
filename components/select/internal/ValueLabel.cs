// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Text.Json.Serialization;
#if NET6_0_OR_GREATER || NETSTANDARD2_1
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
#endif

namespace AntDesign.Select.Internal
{
    internal class ValueLabel<TItemValue>
    {
        [JsonPropertyName("value")]
        public TItemValue Value { get; set; }
        [JsonPropertyName("label")]
        public string Label { get; set; }
    }

#if NET6_0_OR_GREATER || NETSTANDARD2_1
    internal static class ValueLabelSerializer
    {
        public static string Serialize<TItemValue>(TItemValue value, string label, JsonTypeInfo<TItemValue> valueJsonTypeInfo)
        {
            using var stream = new MemoryStream();
            using (var writer = new Utf8JsonWriter(stream))
            {
                writer.WriteStartObject();
                writer.WritePropertyName("value");
                JsonSerializer.Serialize(writer, value, valueJsonTypeInfo);
                writer.WriteString("label", label);
                writer.WriteEndObject();
            }
            return System.Text.Encoding.UTF8.GetString(stream.ToArray());
        }
    }
#endif
}
