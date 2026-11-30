using System.Text.Json;
using System.Text.Json.Serialization;

namespace AntDesign.Docs.Demos.Components.Upload;

public sealed class UploadDemoResponse
{
    public string name { get; set; }
    public string status { get; set; }
    public string url { get; set; }
    public string thumbUrl { get; set; }
}

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(UploadDemoResponse))]
public partial class UploadDemoJsonContext : JsonSerializerContext
{
}
