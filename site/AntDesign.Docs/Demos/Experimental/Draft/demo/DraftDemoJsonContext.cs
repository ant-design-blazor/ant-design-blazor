using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AntDesign.Docs.Demos.Experimental.Draft.demo;

public sealed class DraftUserProfile
{
    public string Nickname { get; set; }
    public string Bio { get; set; }
    public string Interests { get; set; }
}

public sealed class DraftFormIntegrationModel
{
    [Required(ErrorMessage = "Please enter username")]
    public string Username { get; set; }

    [Required(ErrorMessage = "Please enter email")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address")]
    public string Email { get; set; }

    [Required(ErrorMessage = "Please enter password")]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
    public string Password { get; set; }

    public string Bio { get; set; }
    public bool RememberMe { get; set; }
}

public sealed class DraftCustomTemplateModel
{
    public string Username { get; set; }
    public string Email { get; set; }
    public string Remarks { get; set; }
}

public sealed class DraftDocumentFormData
{
    public string Title { get; set; }
    public string Content { get; set; }
    public string Tags { get; set; }
    public int Version { get; set; } = 1;
}

[JsonSerializable(typeof(DraftUserProfile))]
[JsonSerializable(typeof(DraftFormIntegrationModel))]
[JsonSerializable(typeof(DraftCustomTemplateModel))]
[JsonSerializable(typeof(DraftDocumentFormData))]
[JsonSerializable(typeof(string))]
public partial class DraftDemoJsonContext : JsonSerializerContext
{
}
