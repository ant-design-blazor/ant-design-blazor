using System.Text.Json.Serialization;

namespace AntDesign.Docs.Demos.Components.Select;

[JsonSerializable(typeof(string))]
public partial class SelectDemoJsonContext : JsonSerializerContext
{
}
