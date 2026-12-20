using System.Collections.Generic;
using System.Text.Json;
using AntDesign.Core;
using Xunit;

namespace AntDesign.Tests.Core;

public class DictionaryConverterTests
{
    [Fact]
    public void ReadAndWrite_SupportNestedObjectsAndArraysWithoutReflectionRoundTrip()
    {
        var options = new JsonSerializerOptions();
        options.Converters.Add(new DictionaryConverter());
        const string json = "{\"name\":\"demo\",\"count\":3,\"nested\":{\"enabled\":true},\"items\":[1,\"x\"]}";

        var dictionary = JsonSerializer.Deserialize<Dictionary<string, object>>(json, options);
        var output = JsonSerializer.Serialize(dictionary, options);
        using var expected = JsonDocument.Parse(json);
        using var actual = JsonDocument.Parse(output);

        Assert.Equal(expected.RootElement.GetRawText(), actual.RootElement.GetRawText());
    }
}
