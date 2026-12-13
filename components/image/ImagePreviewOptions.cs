using Microsoft.AspNetCore.Components;

namespace AntDesign;

/// <summary>Options for an Image or ImagePreviewGroup preview.</summary>
public sealed class ImagePreviewOptions
{
    /// <summary>Minimum zoom scale.</summary>
    public double MinScale { get; set; } = 1;

    /// <summary>Maximum zoom scale.</summary>
    public double MaxScale { get; set; } = 50;

    /// <summary>Zoom multiplier increment; each step multiplies by 1 + this value.</summary>
    public double ScaleStep { get; set; } = 0.5;

    /// <summary>Whether mouse-wheel zoom is enabled.</summary>
    public bool Wheel { get; set; } = true;

    /// <summary>Whether the preview image can be dragged.</summary>
    public bool Movable { get; set; } = true;

    /// <summary>Whether keyboard focus is trapped inside the open preview.</summary>
    public bool FocusTrap { get; set; } = true;

    /// <summary>Preview mount target: a CSS selector, ElementReference, resolver callback, or false to render inline. Defaults to body.</summary>
    public object GetContainer { get; set; } = "body";

    /// <summary>Optional class shared by the thumbnail and preview root.</summary>
    public string RootClassName { get; set; }

    /// <summary>Overrides the thumbnail mask settings when provided. Accepts a boolean or a mask configuration.</summary>
    public ImagePreviewMask Mask { get; set; }

    /// <summary>Whether clicking the preview mask closes the preview.</summary>
    public bool MaskClosable { get; set; } = true;

    /// <summary>Custom close button content.</summary>
    public RenderFragment CloseIcon { get; set; }

    /// <summary>Custom preview count content for an image group.</summary>
    public RenderFragment<ImagePreviewCountRenderContext> CountRender { get; set; }

    /// <summary>Called when the preview opens or closes.</summary>
    public EventCallback<bool> OnOpenChange { get; set; }

    /// <summary>Called after a zoom, rotation, flip, or reset action.</summary>
    public EventCallback<ImagePreviewTransformEventArgs> OnTransform { get; set; }

    /// <summary>Called when the active image in a group changes.</summary>
    public EventCallback<ImagePreviewChangeEventArgs> OnChange { get; set; }
}

/// <summary>Preview mask appearance. An unspecified Closable falls back to MaskClosable.</summary>
public sealed record ImagePreviewMask(bool Enabled = true, bool Blur = false, bool? Closable = null)
{
    public static implicit operator ImagePreviewMask(bool enabled) => new(enabled);
}

/// <summary>Image preview transform snapshot.</summary>
public sealed record ImagePreviewTransformEventArgs(double Scale, int Rotation, bool FlipX, bool FlipY, string Action);

/// <summary>Image preview group index change.</summary>
public sealed record ImagePreviewChangeEventArgs(int Current, int Previous);

/// <summary>Image preview group count data.</summary>
public sealed record ImagePreviewCountRenderContext(int Current, int Total);

/// <summary>An image source supplied to ImagePreviewGroup.Items.</summary>
public sealed class ImagePreviewItem
{
    /// <summary>Image URL.</summary>
    public string Src { get; set; }

    /// <summary>Alternative text for the image.</summary>
    public string Alt { get; set; }

    /// <summary>Declared image width.</summary>
    public string Width { get; set; }

    /// <summary>Declared image height.</summary>
    public string Height { get; set; }
}
