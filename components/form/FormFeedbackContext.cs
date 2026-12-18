using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using AntDesign.Core.Documentation;

namespace AntDesign;

/// <summary>Validation state passed to a custom Form feedback icon provider.</summary>
public sealed class FormFeedbackContext
{
    /// <summary>The current field status.</summary>
    [PublicApi("5.9.0")]
    public FormValidateStatus Status { get; init; }

    /// <summary>Current validation error messages.</summary>
    [PublicApi("5.9.0")]
    public IReadOnlyList<string> Errors { get; init; } = Array.Empty<string>();

    /// <summary>Current warning messages. Blazor Form currently has no separate warning store.</summary>
    [PublicApi("5.9.0")]
    public IReadOnlyList<string> Warnings { get; init; } = Array.Empty<string>();
}

/// <summary>A custom feedback icon, or an instruction to suppress the default icon.</summary>
public sealed class FormFeedbackIcon
{
    private FormFeedbackIcon(RenderFragment content, bool suppressDefault)
    {
        Content = content;
        SuppressDefault = suppressDefault;
    }

    /// <summary>Icon content to render.</summary>
    [PublicApi("5.9.0")]
    public RenderFragment Content { get; }

    /// <summary>Whether to suppress the built-in icon for this status.</summary>
    [PublicApi("5.9.0")]
    public bool SuppressDefault { get; }

    /// <summary>Suppresses the built-in icon for a status without rendering replacement content.</summary>
    [PublicApi("5.9.0")]
    public static FormFeedbackIcon Hidden { get; } = new(null, true);

    /// <summary>Creates a custom feedback icon.</summary>
    [PublicApi("5.9.0")]
    public static FormFeedbackIcon Create(RenderFragment content) => new(content, false);

    public static implicit operator FormFeedbackIcon(RenderFragment content) => Create(content);
}

/// <summary>Returns custom feedback icons keyed by field status. Omitted statuses use the built-in icon.</summary>
public delegate IReadOnlyDictionary<FormValidateStatus, FormFeedbackIcon> FormFeedbackIconProvider(FormFeedbackContext context);
