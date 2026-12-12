---
category: Components
type: Layout
title: Space
description: Set components spacing.
cols: 1
cover: https://mdn.alipayobjects.com/huamei_7uahnr/afts/img/A*ZiJ3SbOH9SUAAAAAAAAAAAAADrJ8AQ/original
coverDark: https://mdn.alipayobjects.com/huamei_7uahnr/afts/img/A*37T2R6O9oi0AAAAAAAAAAAAADrJ8AQ/original
---

Set components spacing.

## When To Use

- Avoid components clinging together and set a unified space.
- Use `SpaceCompact` when adjacent form controls should share borders.

### Difference with Flex component

- `Space` adds an item wrapper around each child and is intended for evenly spaced inline content.
- `Flex` does not add an item wrapper and is intended for arranging block content in rows or columns.

## API

### Space

| Property | Description | Type | Default | Version |
| --- | --- | --- | --- | --- |
| Align | Alignment of items | `SpaceAlign` (`Start` \| `End` \| `Center` \| `Baseline` \| `Stretch`) | `Center` for horizontal layout | 4.2.0 |
| ClassNames | Custom classes for the `root`, `item`, and `separator` semantic slots | `IReadOnlyDictionary<string, string>` | - | 5.6.0 |
| Direction | Legacy direction setting; prefer `Orientation` | `SpaceDirection` | `Horizontal` | 4.1.0 |
| Orientation | Preferred direction setting | `SpaceDirection` | - | - |
| Vertical | Vertical orientation alias; `Orientation` takes precedence | `bool` | false | - |
| Size | Preset, CSS gap value, or `(horizontal, vertical)` gap values | `SpaceSize` \| `string` \| `(string, string)` | `Small` | 4.1.0; array equivalent: 4.9.0 |
| Separator | Content placed between items; preferred over `Split` | `RenderFragment` | - | - |
| Split | Legacy separator content; prefer `Separator` | `RenderFragment` | - | 4.7.0 |
| Styles | Custom inline styles for the `root`, `item`, and `separator` semantic slots | `IReadOnlyDictionary<string, string>` | - | 5.6.0 |
| Wrap | Allow horizontal items to wrap | `bool` | false | 4.9.0 |
| ChildContent | Space items; wrap each child in `SpaceItem` | `RenderFragment` | - | - |

`SpaceSize` supports `Small`, `Middle`, and `Large`. Use a CSS size string for a uniform custom gap or a `(horizontal, vertical)` tuple for separate gaps. `Styles` uses CSS strings; React accepts `CSSProperties` objects and class/style resolver functions.

### SpaceCompact

Use `SpaceCompact` to connect supported controls. Wrap each child in `SpaceCompactItem` and set its `Position` so the controls receive the correct edge radii. Unlike React, Blazor currently requires these position wrappers.

| Property | Description | Type | Default |
| --- | --- | --- | --- |
| Block | Fill the available width | `bool` | false |
| Direction | Legacy direction setting | `SpaceDirection?` | - |
| Orientation | Preferred direction; takes precedence over `Vertical` and `Direction` | `SpaceDirection?` | - |
| Vertical | Use vertical compact layout | `bool` | false |
| Size | Size inherited by supported child controls | `InputSize?` | Inherited |
| ChildContent | Compact controls, each wrapped in `SpaceCompactItem` | `RenderFragment` | - |

### SpaceCompactItem

| Property | Description | Type | Default |
| --- | --- | --- | --- |
| Position | Edge position used to style compact child corners | `Only` \| `First` \| `Middle` \| `Last` | `Only` |
| ChildContent | The control or addon | `RenderFragment` | - |

### SpaceAddon

`SpaceAddon` is the Blazor counterpart to the React `Space.Addon` cell (available in React since 5.29.0). It accepts `ChildContent`, `Variant`, `Status`, `Size`, and `Disabled`, and also forwards unmatched HTML attributes.

### Semantic styling

The semantic preview demonstrates the `root`, `item`, and `separator` slots. `ClassNames` and `Styles` use these keys.
