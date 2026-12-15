using Microsoft.AspNetCore.Components;

namespace AntDesign;

/// <summary>Default clear-control behavior for a component subtree.</summary>
public sealed class ClearableComponentConfig
{
    /// <summary>Whether the clear control is enabled by default.</summary>
    public bool? AllowClear { get; set; }

    /// <summary>Options for the clear control, including its icon and accessible attributes.</summary>
    public AllowClearConfig AllowClearOptions { get; set; }

    /// <summary>Custom clear icon used when no icon is specified in AllowClearOptions.</summary>
    public RenderFragment ClearIcon { get; set; }

    internal ClearableComponentConfig Inherit(ClearableComponentConfig parent)
    {
        if (parent == null) return this;
        return new ClearableComponentConfig
        {
            AllowClear = AllowClear ?? parent.AllowClear,
            AllowClearOptions = MergeOptions(AllowClearOptions, parent.AllowClearOptions),
            ClearIcon = ClearIcon ?? parent.ClearIcon
        };
    }

    private static AllowClearConfig MergeOptions(AllowClearConfig current, AllowClearConfig parent)
    {
        if (current == null) return parent;
        if (parent == null) return current;
        return new AllowClearConfig
        {
            ClearIcon = current.ClearIcon ?? parent.ClearIcon,
            Disabled = current.Disabled ?? parent.Disabled,
            Label = current.Label ?? parent.Label,
            TabIndex = current.TabIndex ?? parent.TabIndex
        };
    }
}
