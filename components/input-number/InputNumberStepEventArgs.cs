using Microsoft.AspNetCore.Components;

namespace AntDesign;

/// <summary>The updated value, applied step, direction and source of a number step.</summary>
public sealed class InputNumberStepEventArgs<TValue>
{
    public TValue Value { get; internal set; }
    public TValue Offset { get; internal set; }
    public string Type { get; internal set; }
    public string Emitter { get; internal set; }
}

/// <summary>Custom icon, accessible label and keyboard order of the clear button.</summary>
public sealed class InputNumberAllowClearOptions
{
    public RenderFragment ClearIcon { get; set; }
    public bool Disabled { get; set; }
    public string Label { get; set; }
    public int? TabIndex { get; set; }
}
