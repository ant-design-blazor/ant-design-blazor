using Microsoft.AspNetCore.Components;

namespace AntDesign;

/// <summary>Configures the clear control shared by inputs and selectors.</summary>
public class AllowClearConfig
{
    /// <summary>Custom content shown by the clear control.</summary>
    public RenderFragment ClearIcon { get; set; }

    /// <summary>Disables the clear control while it is visible.</summary>
    public bool? Disabled { get; set; }

    /// <summary>Accessible name of the clear control.</summary>
    public string Label { get; set; }

    /// <summary>Tab order of the clear control.</summary>
    public int? TabIndex { get; set; }
}
