using Microsoft.AspNetCore.Components;

namespace AntDesign;

/// <summary>Options for the loading indicator shown by a button.</summary>
public sealed record ButtonLoadingOptions
{
    /// <summary>Delay in milliseconds before showing the loading indicator.</summary>
    public double? Delay { get; init; }

    /// <summary>Optional custom content rendered in place of the default spinner.</summary>
    public RenderFragment? Icon { get; init; }
}
