---
category: Components
group: Other
type: Other
title: BorderBeam
description: Animated decorative beam along a container border.
tag: 6.4.0
---

## When To Use

Use BorderBeam to add a decorative moving highlight to a container, such as a feature card or an emphasized panel. It is decorative and should not replace focus, validation, or status indicators.

## Examples

<code src="./demo/Basic.razor">Basic</code>
<code src="./demo/Hover.razor">Show on hover</code>
<code src="./demo/Count.razor">Multiple beams</code>
<code src="./demo/CustomContainer.razor">Custom container</code>
<code src="./demo/CustomizedColor.razor">Gradients</code>
<code src="./demo/Duration.razor">Duration</code>
<code src="./demo/Size.razor">Size</code>
<code src="./demo/LineWidth.razor">Line width</code>
<code src="./demo/NonUniformRadius.razor" debug>Non-uniform radius</code>
<code src="./demo/ComponentToken.razor" debug>Component token</code>

## API

| Parameter | Description | Type | Default | Version |
| --- | --- | --- | --- | --- |
| Count | Number of evenly spaced beams | int | 1 | 6.6.0 |
| Color | Beam color or gradient stops; the trailing segment fades to transparent | `OneOf<string, IReadOnlyList<BorderBeamGradientStop>>` | - | 6.4.0 |
| Duration | Seconds for one circuit | double? | 6 | 6.5.0 |
| LineWidth | Beam thickness; numbers are interpreted as pixels | `OneOf<double, string>?` | global line width | 6.5.0 |
| Outset | Outward offset from the host border; numbers are interpreted as pixels | `OneOf<double, string>?` | computed from host border | 6.4.0 |
| Size | Length of the visible beam segment; numbers are interpreted as pixels | `OneOf<double, string>?` | 100px | 6.5.0 |

Place `<BorderBeam />` in a positioned container's decoration slot, such as `Card.Decoration`. The host needs a positioning context, usually `position: relative`. Unlike React, Blazor currently renders the decoration from this host slot rather than wrapping arbitrary `ChildContent`.

```razor
<div style="position:relative; overflow:hidden; border:1px solid #eee; border-radius:12px; padding:24px">
    <BorderBeam />
    <h3>Feature panel</h3>
    <p>Decorative border highlight.</p>
</div>
```

## FAQ

### How does BorderBeam behave when reduced motion is enabled?

The decorative beam is hidden when the browser requests reduced motion.

### What does percent mean in color?

The Blazor `Color` parameter accepts a CSS color string or a list of `BorderBeamGradientStop` values. Each stop has a CSS `Color` and a `Percent` from 0 to 100; the beam fades to transparent after the last stop.

### Why is BorderBeam not working?

Place it inside the DOM container to decorate and give that container a positioning context, usually `position: relative`.
