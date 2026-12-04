#if NET8_0_OR_GREATER
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using AntDesign.Select.Internal;
using Xunit;

namespace AntDesign.Tests.Select;

public class ValueLabelSerializerTests
{
    [Fact]
    public void Serialize_UsesCallerSuppliedValueMetadata()
    {
        var metadata = (JsonTypeInfo<int>)ValueLabelTestJsonContext.Default.GetTypeInfo(typeof(int));

        var json = ValueLabelSerializer.Serialize(7, "Seven", metadata);

        using var document = JsonDocument.Parse(json);
        Assert.Equal(7, document.RootElement.GetProperty("value").GetInt32());
        Assert.Equal("Seven", document.RootElement.GetProperty("label").GetString());
    }
}

[JsonSerializable(typeof(int))]
internal partial class ValueLabelTestJsonContext : JsonSerializerContext
{
}

#endif
