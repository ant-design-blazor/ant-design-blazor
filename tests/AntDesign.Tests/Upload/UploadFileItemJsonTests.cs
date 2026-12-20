#if NET6_0_OR_GREATER
using System.Text.Json;
using System.Text.Json.Serialization;
using Xunit;

namespace AntDesign.Tests.Upload;

public class UploadFileItemJsonTests
{
    [Fact]
    public void GetResponse_WithoutJsonTypeInfoUsesReflectionCompatibleOverload()
    {
        var file = new UploadFileItem { Response = "{\"name\":\"report.csv\"}" };

        var response = file.GetResponse<UploadResponse>();

        Assert.Equal("report.csv", response.Name);
    }

    [Fact]
    public void GetResponse_UsesSuppliedJsonMetadata()
    {
        var file = new UploadFileItem { Response = "{\"name\":\"report.csv\"}" };

        var response = file.GetResponse<UploadResponse>(UploadResponseJsonContext.Default.UploadResponse);

        Assert.Equal("report.csv", response.Name);
    }

}

internal sealed class UploadResponse
{
    public string Name { get; set; }
}

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(UploadResponse))]
internal partial class UploadResponseJsonContext : JsonSerializerContext
{
}

#endif
