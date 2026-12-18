---
order: 7
title: Customize Theme
---

Ant Design Blazor v6 uses the Ant Design v6 Design Token system. Customize the application theme with global tokens, choose a built-in algorithm, or override tokens for one component. These settings are scoped by `ConfigProvider`; they do not require recompiling Less.

## Basic usage

Set global Seed, Map, or Alias tokens through `ThemeConfig.Token`. Token names use the React v6 camelCase names. Values are strings so colors, CSS lengths, numbers, and booleans can all be represented.

```csharp
using AntDesign.Theming;

private static readonly ThemeConfig BrandTheme = new()
{
    Token = new ThemeToken
    {
        ["colorPrimary"] = "#722ed1",
        ["colorSuccess"] = "#389e0d",
        ["borderRadius"] = "8",
        ["controlHeight"] = "36",
    }
};
```

```razor
<ConfigProvider ThemeConfig="@BrandTheme">
    <Button Type="ButtonType.Primary">Themed action</Button>
    <Input Placeholder="Themed input" />
</ConfigProvider>
```

`ThemeConfig.Token` also provides generated typed shortcuts, such as `Token.ColorPrimary`; the string indexer is convenient for object initializers and dynamically supplied token names. Global token properties and their source interfaces are generated from the checked-out Ant Design v6 source into `components/theming/GeneratedThemeTokens.cs` and `components/theming/ThemeTokenProperties.cs`. The generated component-token contract is in `components/theming/GeneratedComponentTokens.cs`.

## Preset algorithms

All theme color calculations and two-tone icons share the independent `AntDesign.Colors` library.
It ports `@ant-design/colors` 8.0.1 and the required `@ant-design/fast-color` 3.0.1 operations
from the pinned Ant Design v6 dependency tree. There is no separate icon palette algorithm or JavaScript color calculation.

```csharp
using AntDesign.Colors;

string[] light = ColorPalette.Generate("#1677ff"); // all 10 swatches
string[] dark = ColorPalette.Generate("#1677ff", dark: true, backgroundColor: "#141414");
string secondary = light[0]; // also used by two-tone icons
```

The default algorithm derives Map and Alias tokens from the supplied Seed tokens. `dark` and `compact` are also available. Seed inputs participate in the algorithm (so compact reduces `controlHeight` and dark transforms `colorPrimary`). Explicit Map overrides are merged before Alias derivation, and explicit Alias overrides take final precedence.

```csharp
private static readonly ThemeConfig DarkTheme = new()
{
    Algorithm = "dark",
    Token = new ThemeToken { ["colorPrimary"] = "#1677ff" }
};

private static readonly ThemeConfig CompactTheme = new()
{
    Algorithm = "compact",
    Token = new ThemeToken { ["controlHeight"] = "28" }
};
```

The available algorithms are also listed in `GeneratedThemeTokens.cs`. Ant Design Blazor currently selects one algorithm per `ThemeConfig` (`default`, `dark`, or `compact`); React's algorithm-composition array is not exposed as a Blazor API.

## Component tokens

Use `SetComponentToken` to scope design changes to a single component. Component token types and CSS variable names are generated from React's v6 style token sources.

```csharp
private static readonly ThemeConfig SelectTheme = new ThemeConfig()
    .SetComponentToken("Select", new SelectComponentToken
    {
        OptionSelectedBg = "#f9f0ff",
        OptionSelectedColor = "#531dab",
        MultipleItemBg = "#efdbff",
    });
```

```razor
<ConfigProvider ThemeConfig="@SelectTheme">
    <Select TItemValue="string" TItem="string" Placeholder="Choose a value">
        <SelectOptions>
            <SelectOption TItemValue="string" TItem="string" Value='@("one")' Label="One" />
            <SelectOption TItemValue="string" TItem="string" Value='@("two")' Label="Two" />
        </SelectOptions>
    </Select>
</ConfigProvider>
```

Every component page's Design Token section documents that component's available tokens. Components without dedicated tokens inherit global tokens and state so explicitly when applicable.

### Motion token

The global `motion` token is included in the generated C# token contract. In the current Blazor styles it is emitted as a CSS variable, but it is not yet a global animation switch equivalent to React's `motion: false`. Setting it to `false` alone does not suppress all component transitions and keyframes. For reduced-motion accessibility, honor the user's operating-system preference in application CSS:

```csharp
var ReducedMotionTheme = new ThemeConfig
{
    Token = new ThemeToken { ["motion"] = "false" }
};
```

The token and `prefers-reduced-motion` are separate mechanisms. For application content, a CSS media query can honor the operating-system preference:

```css
@media (prefers-reduced-motion: reduce) {
  *, *::before, *::after {
    animation-duration: 0.01ms !important;
    animation-iteration-count: 1 !important;
    scroll-behavior: auto !important;
    transition-duration: 0.01ms !important;
  }
}
```

## Nested themes and CSS variables

Nested `ConfigProvider` instances create a local theme scope. Unspecified global values inherit from the parent; overrides only affect descendants of that provider. By default `CssVar` is enabled, and the provider emits resolved tokens as `--ant-*` CSS custom properties on its scope element. Component tokens use names such as `--ant-select-option-selected-bg`.

Inheritance merges explicit configuration, not the parent's already-derived palette. A child with no `Algorithm` setting inherits the parent's algorithm; setting `Algorithm = "default"` explicitly switches back to the default algorithm. Set `Inherit = false` to start a fresh default theme without parent tokens or component overrides.

```razor
<ConfigProvider ThemeConfig="@BrandTheme">
    <Button Type="ButtonType.Primary">Brand theme</Button>

    <ConfigProvider ThemeConfig="@DarkTheme">
        <Card>Locally themed area</Card>
    </ConfigProvider>
</ConfigProvider>
```

For a CSS-only adjustment, target the provider scope instead of `:root` so the override does not unintentionally affect other themed regions:

```css
.ant-theme {
  --ant-color-primary: #722ed1;
}
```

Prefer `ThemeConfig` for tokens that participate in derivation (for example `colorPrimary`); CSS overrides do not recalculate dependent tokens. Set `CssVar = false` only when you intentionally do not want the provider to emit runtime variables.

## Advanced

### Zero-runtime styles

Ant Design Blazor uses prebuilt component styles by default, so component CSS is already in zero-runtime mode. The package ships theme-specific CSS generated from React v6.7.3 with `@ant-design/static-style-extract`; the files and their source revision are listed in `components/wwwroot/css/antd-v6/manifest.json`. The application loads the selected stylesheet, while `ConfigProvider` emits scoped token variables when `ThemeConfig.CssVar` is enabled. Theme switching updates those variables and selects the corresponding prebuilt theme CSS. There is no separate `ZeroRuntime` switch because Blazor does not generate component CSS at runtime.

To regenerate all component and theme styles from the pinned React checkout:

```bash
npm run styles --prefix tools/AntDesign.StyleGen -- \
  --antd-path /path/to/ant-design \
  --output /tmp/antd-v6-ant-design-styles \
  --docs-theme-output components/wwwroot/css/antd-v6
```

The extractor supports full component styles and per-component artifacts, and can apply React theme configurations before writing CSS. `StyleFactory.CreateStyles` is a separate application-level API. Its anonymous C# style objects are compiled when called and can be rendered inline; they do not need to be emitted as individual static CSS files.

### Switch themes dynamically

Update the `ThemeConfig` supplied to `ConfigProvider` and let the owning component render again. The component subtree receives the new scoped tokens:

```razor
<ConfigProvider ThemeConfig="@CurrentTheme">
    <Button Type="ButtonType.Primary">Themed action</Button>
</ConfigProvider>

@code {
    private ThemeConfig CurrentTheme = new();

    private void UseDarkTheme() => CurrentTheme = new ThemeConfig { Algorithm = "dark" };
}
```

### Consume Design Tokens

For values used by your own CSS, read the scoped CSS variable so nested themes continue to work:

```css
.brand-panel {
  color: var(--ant-color-text);
  background: var(--ant-color-bg-container);
}
```

For C# code, `ThemeConfig.GetResolvedTokenValues()` returns the resolved global token dictionary. `IThemeContext.Token.Get(name)` reads a token with a fallback, and `IThemeContext.Token.CssVar(name)` returns its CSS-variable expression when defining component styles.

For object-based, theme-aware CSS in C#, see the [AntDesign Styles API](/docs/styles), including `CreateStyles`, nested selectors, generated class names, and `StyleSheetResult`.

### Export tokens for static rendering

The `IStaticStyleExporter` service exports scoped token and component-token CSS, with an optional `<style>` tag. Pass application-owned static styles in `StaticCss` when they should be emitted together:

```csharp
var result = exporter.Export(new StaticStyleRequest
{
    Theme = BrandTheme,
    Selector = ".ant-theme[data-theme='brand']",
    StaticCss = ".brand-panel { border-radius: var(--ant-border-radius); }",
    IncludeStyleTag = true,
});
```

The result includes the CSS, a style tag, cache key, scope, and digest. This is a Blazor static-style export API; React's `@ant-design/static-style-extract` package is not used.

### Theme editor

Use the [Theme Preview](/) on the home page to adjust tokens interactively and copy the generated C# theme configuration. React's standalone Theme Editor link and React-specific examples are not Blazor APIs.

## Token model

Ant Design v6 organizes global tokens by derivation: Seed tokens express design intent, the selected algorithm derives Map tokens, and Alias tokens provide names convenient for component styles. A global override may replace a derived token, but changing a Seed token is preferred when related colors, dimensions, or states should remain coherent. Component tokens form a separate, component-scoped layer.

The full current C# surface is generated from `components/theme/interface/seeds.ts`, `components/theme/interface/maps/`, and `components/theme/interface/alias.ts` in the Ant Design repository by `generate-csharp-theme-tokens`. The repository's synchronization report validates that Seed/Alias fields and typed shortcuts remain present; the map token groups are available through `ThemeConfig.Map` and the common token indexer.

## API mapping

| React v6 theme option | Blazor v6 equivalent | Notes |
| --- | --- | --- |
| `token` | `ThemeConfig.Token`, `Seed`, `Map`, `Alias` | The string indexer accepts generated token names. |
| `inherit` | `ThemeConfig.Inherit` | Defaults to `true`; a child theme can start fresh with `false`. |
| `algorithm` | `ThemeConfig.Algorithm` | Blazor currently selects one named algorithm: `default`, `dark`, or `compact`; React can compose algorithms. |
| `components` | `Components` / `SetComponentToken` | Component tokens are scoped to that component within the provider. |
| `cssVar` | `ThemeConfig.CssVar` and `ThemeConfig.ThemeScope` | Blazor emits `--ant-*` variables on its provider scope. React's `cssVar.prefix` and `cssVar.key` are not exposed as equivalent properties. |
| `hashed` | — | No React CSS-in-JS hash option is needed for the shipped Blazor component styles. |
| `zeroRuntime` | — | Blazor already ships component CSS; this React runtime switch has no direct Blazor equivalent. |

React's `useToken` hook, `getDesignToken`, and theme-context remount FAQ are React lifecycle APIs. Use the C# token APIs and the Blazor provider scope described above instead.

## Migration note

Older examples based on v4 Less variables (`@primary-color`, `modifyVars`, or `ant-design-blazor.variable.css`) do not describe the v6 token workflow. The v6 styles use `--ant-*` variables and `ThemeConfig`; component styles are bundled with the package. Use the generated token APIs above rather than relying on the old v4 variable names.

<!-- BEGIN GENERATED GLOBAL TOKEN REFERENCE -->
<h2 id="global-token-reference">Global Token Reference</h2>
Generated from Ant Design React v6 `components/version/token-meta.json`; 234 tokens in total. CSS custom property names follow the Blazor v6 variable format.

### Seed (foundation)

| Token Name | Description | Type | Default Value | CSS variable |
| --- | --- | --- | --- | --- |
| `blue` | Preset blue color | `color` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#1677FF" aria-hidden="true"></span><code>#1677FF</code></span> | `--ant-blue` |
| `borderRadius` | Border radius of base components | `number` | <code>6</code> | `--ant-border-radius` |
| `colorBgBase` | Used to derive the base variable of the background color gradient. In v5, we added a layer of background color derivation algorithm to produce map token of background color. But PLEASE DO NOT USE this Seed Token directly in the code! | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#fff" aria-hidden="true"></span><code>#fff</code></span> | `--ant-color-bg-base` |
| `colorError` | Used to represent the visual elements of the operation failure, such as the error Button, error Result component, etc. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#ff4d4f" aria-hidden="true"></span><code>#ff4d4f</code></span> | `--ant-color-error` |
| `colorInfo` | Used to represent the operation information of the Token sequence, such as Alert, Tag, Progress, and other components use these map tokens. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#1677ff" aria-hidden="true"></span><code>#1677ff</code></span> | `--ant-color-info` |
| `colorLink` | Control the color of hyperlink. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#1677ff" aria-hidden="true"></span><code>#1677ff</code></span> | `--ant-color-link` |
| `colorPrimary` | Brand color is one of the most direct visual elements to reflect the characteristics and communication of the product. After you have selected the brand color, we will automatically generate a complete color palette and assign it effective design semantics. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#1677ff" aria-hidden="true"></span><code>#1677ff</code></span> | `--ant-color-primary` |
| `colorSuccess` | Used to represent the token sequence of operation success, such as Result, Progress and other components will use these map tokens. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#52c41a" aria-hidden="true"></span><code>#52c41a</code></span> | `--ant-color-success` |
| `colorTextBase` | Used to derive the base variable of the text color gradient. In v5, we added a layer of text color derivation algorithm to produce gradient variables of text color gradient. But please do not use this Seed Token directly in the code! | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#000" aria-hidden="true"></span><code>#000</code></span> | `--ant-color-text-base` |
| `colorWarning` | Used to represent the warning map token, such as Notification, Alert, etc. Alert or Control component(like Input) will use these map tokens. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#faad14" aria-hidden="true"></span><code>#faad14</code></span> | `--ant-color-warning` |
| `controlHeight` | The height of the basic controls such as buttons and input boxes in Ant Design | `number` | <code>32</code> | `--ant-control-height` |
| `cyan` | Preset cyan color | `color` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#13C2C2" aria-hidden="true"></span><code>#13C2C2</code></span> | `--ant-cyan` |
| `focusOutline` | Used to configure whether components show a visible outline when focused | `boolean` | <code>true</code> | `--ant-focus-outline` |
| `fontFamily` | The font family of Ant Design prioritizes the default interface font of the system, and provides a set of alternative font libraries that are suitable for screen display to maintain the readability and readability of the font under different platforms and browsers, reflecting the friendly, stable and professional characteristics. | `string` | <code>-apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, 'Helvetica Neue', Arial, 'Noto Sans', sans-serif, 'Apple Color Emoji', 'Segoe UI Emoji', 'Segoe UI Symbol', 'Noto Color Emoji'</code> | `--ant-font-family` |
| `fontFamilyCode` | Code font, used for code, pre and kbd elements in Typography | `string` | <code>'SFMono-Regular', Consolas, 'Liberation Mono', Menlo, Courier, monospace</code> | `--ant-font-family-code` |
| `fontSize` | The most widely used font size in the design system, from which the text gradient will be derived. | `number` | <code>14</code> | `--ant-font-size` |
| `geekblue` | Preset geekblue color | `color` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#2F54EB" aria-hidden="true"></span><code>#2F54EB</code></span> | `--ant-geekblue` |
| `gold` | Preset gold color | `color` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#FAAD14" aria-hidden="true"></span><code>#FAAD14</code></span> | `--ant-gold` |
| `green` | Preset green color | `color` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#52C41A" aria-hidden="true"></span><code>#52C41A</code></span> | `--ant-green` |
| `lime` | Preset lime color | `color` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#A0D911" aria-hidden="true"></span><code>#A0D911</code></span> | `--ant-lime` |
| `lineType` | Border style of base components | `string` | <code>solid</code> | `--ant-line-type` |
| `lineWidth` | Border width of base components | `number` | <code>1</code> | `--ant-line-width` |
| `magenta` | Preset magenta color | `color` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#EB2F96" aria-hidden="true"></span><code>#EB2F96</code></span> | `--ant-magenta` |
| `motion` | Used to configure the motion effect, when it is `false`, the motion is turned off | `boolean` | <code>true</code> | `--ant-motion` |
| `motionBase` | Animation Base Duration. | `number` | <code>0</code> | `--ant-motion-base` |
| `motionEaseInBack` | Preset motion curve. | `string` | <span class="design-token-motion-value"><svg class="design-token-motion-curve" width="180" height="180" viewBox="0 0 180 180" role="img" aria-label="Cubic bezier motion curve cubic-bezier(0.71, -0.46, 0.88, 0.6)"><title>Cubic Bezier Visualizer</title><defs><pattern id="global-token-motion-motionEaseInBack" width="36" height="36" patternUnits="userSpaceOnUse"><path d="M 0 0 H 36 M 0 0 V 36 M 36 0 V 36 M 0 36 H 36" stroke="var(--ant-color-border-secondary, #f0f0f0)" stroke-width="2" shape-rendering="crispEdges" /></pattern></defs><rect width="180" height="180" fill="var(--ant-color-bg-container, #fff)" /><rect width="180" height="180" fill="url(#global-token-motion-motionEaseInBack)" /><path class="design-token-motion-path" d="M 0 180 C 127.8 262.8, 158.4 72, 180 0" /><path class="design-token-motion-control" d="M 0 180 L 127.8 262.8 L 158.4 72 L 180 0" /><circle class="design-token-motion-point-end" cx="127.8" cy="262.8" r="5" /><circle class="design-token-motion-point-start" cx="158.4" cy="72" r="5" /></svg><code>cubic-bezier(0.71, -0.46, 0.88, 0.6)</code></span> | `--ant-motion-ease-in-back` |
| `motionEaseInOut` | Preset motion curve. | `string` | <span class="design-token-motion-value"><svg class="design-token-motion-curve" width="180" height="180" viewBox="0 0 180 180" role="img" aria-label="Cubic bezier motion curve cubic-bezier(0.645, 0.045, 0.355, 1)"><title>Cubic Bezier Visualizer</title><defs><pattern id="global-token-motion-motionEaseInOut" width="36" height="36" patternUnits="userSpaceOnUse"><path d="M 0 0 H 36 M 0 0 V 36 M 36 0 V 36 M 0 36 H 36" stroke="var(--ant-color-border-secondary, #f0f0f0)" stroke-width="2" shape-rendering="crispEdges" /></pattern></defs><rect width="180" height="180" fill="var(--ant-color-bg-container, #fff)" /><rect width="180" height="180" fill="url(#global-token-motion-motionEaseInOut)" /><path class="design-token-motion-path" d="M 0 180 C 116.1 171.9, 63.9 0, 180 0" /><path class="design-token-motion-control" d="M 0 180 L 116.1 171.9 L 63.9 0 L 180 0" /><circle class="design-token-motion-point-end" cx="116.1" cy="171.9" r="5" /><circle class="design-token-motion-point-start" cx="63.9" cy="0" r="5" /></svg><code>cubic-bezier(0.645, 0.045, 0.355, 1)</code></span> | `--ant-motion-ease-in-out` |
| `motionEaseInOutCirc` | Preset motion curve. | `string` | <span class="design-token-motion-value"><svg class="design-token-motion-curve" width="180" height="180" viewBox="0 0 180 180" role="img" aria-label="Cubic bezier motion curve cubic-bezier(0.78, 0.14, 0.15, 0.86)"><title>Cubic Bezier Visualizer</title><defs><pattern id="global-token-motion-motionEaseInOutCirc" width="36" height="36" patternUnits="userSpaceOnUse"><path d="M 0 0 H 36 M 0 0 V 36 M 36 0 V 36 M 0 36 H 36" stroke="var(--ant-color-border-secondary, #f0f0f0)" stroke-width="2" shape-rendering="crispEdges" /></pattern></defs><rect width="180" height="180" fill="var(--ant-color-bg-container, #fff)" /><rect width="180" height="180" fill="url(#global-token-motion-motionEaseInOutCirc)" /><path class="design-token-motion-path" d="M 0 180 C 140.4 154.8, 27 25.2, 180 0" /><path class="design-token-motion-control" d="M 0 180 L 140.4 154.8 L 27 25.2 L 180 0" /><circle class="design-token-motion-point-end" cx="140.4" cy="154.8" r="5" /><circle class="design-token-motion-point-start" cx="27" cy="25.2" r="5" /></svg><code>cubic-bezier(0.78, 0.14, 0.15, 0.86)</code></span> | `--ant-motion-ease-in-out-circ` |
| `motionEaseInQuint` | Preset motion curve. | `string` | <span class="design-token-motion-value"><svg class="design-token-motion-curve" width="180" height="180" viewBox="0 0 180 180" role="img" aria-label="Cubic bezier motion curve cubic-bezier(0.755, 0.05, 0.855, 0.06)"><title>Cubic Bezier Visualizer</title><defs><pattern id="global-token-motion-motionEaseInQuint" width="36" height="36" patternUnits="userSpaceOnUse"><path d="M 0 0 H 36 M 0 0 V 36 M 36 0 V 36 M 0 36 H 36" stroke="var(--ant-color-border-secondary, #f0f0f0)" stroke-width="2" shape-rendering="crispEdges" /></pattern></defs><rect width="180" height="180" fill="var(--ant-color-bg-container, #fff)" /><rect width="180" height="180" fill="url(#global-token-motion-motionEaseInQuint)" /><path class="design-token-motion-path" d="M 0 180 C 135.9 171, 153.9 169.2, 180 0" /><path class="design-token-motion-control" d="M 0 180 L 135.9 171 L 153.9 169.2 L 180 0" /><circle class="design-token-motion-point-end" cx="135.9" cy="171" r="5" /><circle class="design-token-motion-point-start" cx="153.9" cy="169.2" r="5" /></svg><code>cubic-bezier(0.755, 0.05, 0.855, 0.06)</code></span> | `--ant-motion-ease-in-quint` |
| `motionEaseOut` | Preset motion curve. | `string` | <span class="design-token-motion-value"><svg class="design-token-motion-curve" width="180" height="180" viewBox="0 0 180 180" role="img" aria-label="Cubic bezier motion curve cubic-bezier(0.215, 0.61, 0.355, 1)"><title>Cubic Bezier Visualizer</title><defs><pattern id="global-token-motion-motionEaseOut" width="36" height="36" patternUnits="userSpaceOnUse"><path d="M 0 0 H 36 M 0 0 V 36 M 36 0 V 36 M 0 36 H 36" stroke="var(--ant-color-border-secondary, #f0f0f0)" stroke-width="2" shape-rendering="crispEdges" /></pattern></defs><rect width="180" height="180" fill="var(--ant-color-bg-container, #fff)" /><rect width="180" height="180" fill="url(#global-token-motion-motionEaseOut)" /><path class="design-token-motion-path" d="M 0 180 C 38.7 70.2, 63.9 0, 180 0" /><path class="design-token-motion-control" d="M 0 180 L 38.7 70.2 L 63.9 0 L 180 0" /><circle class="design-token-motion-point-end" cx="38.7" cy="70.2" r="5" /><circle class="design-token-motion-point-start" cx="63.9" cy="0" r="5" /></svg><code>cubic-bezier(0.215, 0.61, 0.355, 1)</code></span> | `--ant-motion-ease-out` |
| `motionEaseOutBack` | Preset motion curve. | `string` | <span class="design-token-motion-value"><svg class="design-token-motion-curve" width="180" height="180" viewBox="0 0 180 180" role="img" aria-label="Cubic bezier motion curve cubic-bezier(0.12, 0.4, 0.29, 1.46)"><title>Cubic Bezier Visualizer</title><defs><pattern id="global-token-motion-motionEaseOutBack" width="36" height="36" patternUnits="userSpaceOnUse"><path d="M 0 0 H 36 M 0 0 V 36 M 36 0 V 36 M 0 36 H 36" stroke="var(--ant-color-border-secondary, #f0f0f0)" stroke-width="2" shape-rendering="crispEdges" /></pattern></defs><rect width="180" height="180" fill="var(--ant-color-bg-container, #fff)" /><rect width="180" height="180" fill="url(#global-token-motion-motionEaseOutBack)" /><path class="design-token-motion-path" d="M 0 180 C 21.6 108, 52.2 -82.8, 180 0" /><path class="design-token-motion-control" d="M 0 180 L 21.6 108 L 52.2 -82.8 L 180 0" /><circle class="design-token-motion-point-end" cx="21.6" cy="108" r="5" /><circle class="design-token-motion-point-start" cx="52.2" cy="-82.8" r="5" /></svg><code>cubic-bezier(0.12, 0.4, 0.29, 1.46)</code></span> | `--ant-motion-ease-out-back` |
| `motionEaseOutCirc` | Preset motion curve. | `string` | <span class="design-token-motion-value"><svg class="design-token-motion-curve" width="180" height="180" viewBox="0 0 180 180" role="img" aria-label="Cubic bezier motion curve cubic-bezier(0.08, 0.82, 0.17, 1)"><title>Cubic Bezier Visualizer</title><defs><pattern id="global-token-motion-motionEaseOutCirc" width="36" height="36" patternUnits="userSpaceOnUse"><path d="M 0 0 H 36 M 0 0 V 36 M 36 0 V 36 M 0 36 H 36" stroke="var(--ant-color-border-secondary, #f0f0f0)" stroke-width="2" shape-rendering="crispEdges" /></pattern></defs><rect width="180" height="180" fill="var(--ant-color-bg-container, #fff)" /><rect width="180" height="180" fill="url(#global-token-motion-motionEaseOutCirc)" /><path class="design-token-motion-path" d="M 0 180 C 14.4 32.4, 30.6 0, 180 0" /><path class="design-token-motion-control" d="M 0 180 L 14.4 32.4 L 30.6 0 L 180 0" /><circle class="design-token-motion-point-end" cx="14.4" cy="32.4" r="5" /><circle class="design-token-motion-point-start" cx="30.6" cy="0" r="5" /></svg><code>cubic-bezier(0.08, 0.82, 0.17, 1)</code></span> | `--ant-motion-ease-out-circ` |
| `motionEaseOutQuint` | Preset motion curve. | `string` | <span class="design-token-motion-value"><svg class="design-token-motion-curve" width="180" height="180" viewBox="0 0 180 180" role="img" aria-label="Cubic bezier motion curve cubic-bezier(0.23, 1, 0.32, 1)"><title>Cubic Bezier Visualizer</title><defs><pattern id="global-token-motion-motionEaseOutQuint" width="36" height="36" patternUnits="userSpaceOnUse"><path d="M 0 0 H 36 M 0 0 V 36 M 36 0 V 36 M 0 36 H 36" stroke="var(--ant-color-border-secondary, #f0f0f0)" stroke-width="2" shape-rendering="crispEdges" /></pattern></defs><rect width="180" height="180" fill="var(--ant-color-bg-container, #fff)" /><rect width="180" height="180" fill="url(#global-token-motion-motionEaseOutQuint)" /><path class="design-token-motion-path" d="M 0 180 C 41.4 0, 57.6 0, 180 0" /><path class="design-token-motion-control" d="M 0 180 L 41.4 0 L 57.6 0 L 180 0" /><circle class="design-token-motion-point-end" cx="41.4" cy="0" r="5" /><circle class="design-token-motion-point-start" cx="57.6" cy="0" r="5" /></svg><code>cubic-bezier(0.23, 1, 0.32, 1)</code></span> | `--ant-motion-ease-out-quint` |
| `motionUnit` | The unit of animation duration change | `number` | <code>0.1</code> | `--ant-motion-unit` |
| `opacityImage` | Control image opacity | `number` | <code>1</code> | `--ant-opacity-image` |
| `orange` | Preset orange color | `color` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#FA8C16" aria-hidden="true"></span><code>#FA8C16</code></span> | `--ant-orange` |
| `pink` | Preset pink color | `color` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#EB2F96" aria-hidden="true"></span><code>#EB2F96</code></span> | `--ant-pink` |
| `purple` | Preset purple color | `color` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#722ED1" aria-hidden="true"></span><code>#722ED1</code></span> | `--ant-purple` |
| `red` | Preset red color | `color` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#F5222D" aria-hidden="true"></span><code>#F5222D</code></span> | `--ant-red` |
| `sizePopupArrow` | The size of the component arrow | `number` | <code>16</code> | `--ant-size-popup-arrow` |
| `sizeStep` | The base step of size change, the size step combined with the size change unit, can derive various size steps. By adjusting the step, you can get different layout modes, such as the size step of the compact mode of V5 is 2 | `number` | <code>4</code> | `--ant-size-step` |
| `sizeUnit` | The unit of size change, in Ant Design, our base unit is 4, which is more fine-grained control of the size step | `number` | <code>4</code> | `--ant-size-unit` |
| `volcano` | Preset volcano color | `color` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#FA541C" aria-hidden="true"></span><code>#FA541C</code></span> | `--ant-volcano` |
| `wireframe` | Used to change the visual effect of the component to wireframe, if you need to use the V4 effect, you need to enable the configuration item | `boolean` | <code>false</code> | `--ant-wireframe` |
| `yellow` | Preset yellow color | `color` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#FADB14" aria-hidden="true"></span><code>#FADB14</code></span> | `--ant-yellow` |
| `zIndexBase` | The base Z axis value of all components, which can be used to control the level of some floating components based on the Z axis value, such as BackTop, Affix, etc. | `number` | <code>0</code> | `--ant-z-index-base` |
| `zIndexPopupBase` | Base zIndex of component like FloatButton, Affix which can be cover by large popup | `number` | <code>1000</code> | `--ant-z-index-popup-base` |

### Map (derived)

| Token Name | Description | Type | Default Value | CSS variable |
| --- | --- | --- | --- | --- |
| `borderRadiusLG` | LG size border radius, used in some large border radius components, such as Card, Modal and other components. | `number` | <code>8</code> | `--ant-border-radius-lg` |
| `borderRadiusOuter` | Outer border radius | `number` | <code>4</code> | `--ant-border-radius-outer` |
| `borderRadiusSM` | SM size border radius, used in small size components, such as Button, Input, Select and other input components in small size | `number` | <code>4</code> | `--ant-border-radius-sm` |
| `borderRadiusXS` | XS size border radius, used in some small border radius components, such as Segmented, Arrow and other components with small border radius. | `number` | <code>2</code> | `--ant-border-radius-xs` |
| `colorBgBlur` | Control the background color of frosted glass container, usually transparent. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:transparent" aria-hidden="true"></span><code>transparent</code></span> | `--ant-color-bg-blur` |
| `colorBgContainer` | Container background color, e.g: default button, input box, etc. Be sure not to confuse this with `colorBgElevated`. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#ffffff" aria-hidden="true"></span><code>#ffffff</code></span> | `--ant-color-bg-container` |
| `colorBgElevated` | Container background color of the popup layer, in dark mode the color value of this token will be a little brighter than `colorBgContainer`. E.g: modal, pop-up, menu, etc. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#ffffff" aria-hidden="true"></span><code>#ffffff</code></span> | `--ant-color-bg-elevated` |
| `colorBgLayout` | This color is used for the background color of the overall layout of the page. This token will only be used when it is necessary to be at the B1 visual level in the page. Other usages are wrong. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#f5f5f5" aria-hidden="true"></span><code>#f5f5f5</code></span> | `--ant-color-bg-layout` |
| `colorBgMask` | The background color of the mask, used to cover the content below the mask, Modal, Drawer, Image and other components use this token | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.45)" aria-hidden="true"></span><code>rgba(0,0,0,0.45)</code></span> | `--ant-color-bg-mask` |
| `colorBgSolid` | Solid background color, currently only used for the default solid button background color. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgb(0,0,0)" aria-hidden="true"></span><code>rgb(0,0,0)</code></span> | `--ant-color-bg-solid` |
| `colorBgSolidActive` | Solid background color active state, currently only used in the active effect of the default solid button. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.95)" aria-hidden="true"></span><code>rgba(0,0,0,0.95)</code></span> | `--ant-color-bg-solid-active` |
| `colorBgSolidHover` | Solid background color hover state, currently only used in the hover effect of the default solid button. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.75)" aria-hidden="true"></span><code>rgba(0,0,0,0.75)</code></span> | `--ant-color-bg-solid-hover` |
| `colorBgSpotlight` | This color is used to draw the user's strong attention to the background color, and is currently only used in the background color of Tooltip. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.85)" aria-hidden="true"></span><code>rgba(0,0,0,0.85)</code></span> | `--ant-color-bg-spotlight` |
| `colorBorder` | Default border color, used to separate different elements, such as: form separator, card separator, etc. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#d9d9d9" aria-hidden="true"></span><code>#d9d9d9</code></span> | `--ant-color-border` |
| `colorBorderDisabled` | Control the border color of the element in the disabled state. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#d9d9d9" aria-hidden="true"></span><code>#d9d9d9</code></span> | `--ant-color-border-disabled` |
| `colorBorderSecondary` | Slightly lighter than the default border color, this color is the same as `colorSplit`. Solid color is used. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#f0f0f0" aria-hidden="true"></span><code>#f0f0f0</code></span> | `--ant-color-border-secondary` |
| `colorErrorActive` | The active state of the error color. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#d9363e" aria-hidden="true"></span><code>#d9363e</code></span> | `--ant-color-error-active` |
| `colorErrorBg` | The background color of the error state. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#fff2f0" aria-hidden="true"></span><code>#fff2f0</code></span> | `--ant-color-error-bg` |
| `colorErrorBgActive` | The active state background color of the error state. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#ffccc7" aria-hidden="true"></span><code>#ffccc7</code></span> | `--ant-color-error-bg-active` |
| `colorErrorBgFilledHover` | The wrong color fills the background color of the suspension state, which is currently only used in the hover effect of the dangerous filled button. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#ffdfdc" aria-hidden="true"></span><code>#ffdfdc</code></span> | `--ant-color-error-bg-filled-hover` |
| `colorErrorBgHover` | The hover state background color of the error state. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#fff1f0" aria-hidden="true"></span><code>#fff1f0</code></span> | `--ant-color-error-bg-hover` |
| `colorErrorBorder` | The border color of the error state. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#ffccc7" aria-hidden="true"></span><code>#ffccc7</code></span> | `--ant-color-error-border` |
| `colorErrorBorderHover` | The hover state border color of the error state. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#ffa39e" aria-hidden="true"></span><code>#ffa39e</code></span> | `--ant-color-error-border-hover` |
| `colorErrorHover` | The hover state of the error color. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#ff7875" aria-hidden="true"></span><code>#ff7875</code></span> | `--ant-color-error-hover` |
| `colorErrorText` | The default state of the text in the error color. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#ff4d4f" aria-hidden="true"></span><code>#ff4d4f</code></span> | `--ant-color-error-text` |
| `colorErrorTextActive` | The active state of the text in the error color. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#d9363e" aria-hidden="true"></span><code>#d9363e</code></span> | `--ant-color-error-text-active` |
| `colorErrorTextHover` | The hover state of the text in the error color. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#ff7875" aria-hidden="true"></span><code>#ff7875</code></span> | `--ant-color-error-text-hover` |
| `colorFill` | The darkest fill color is used to distinguish between the second and third level of fill color, and is currently only used in the hover effect of Slider. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.15)" aria-hidden="true"></span><code>rgba(0,0,0,0.15)</code></span> | `--ant-color-fill` |
| `colorFillQuaternary` | The weakest level of fill color is suitable for color blocks that are not easy to attract attention, such as zebra stripes, color blocks that distinguish boundaries, etc. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.02)" aria-hidden="true"></span><code>rgba(0,0,0,0.02)</code></span> | `--ant-color-fill-quaternary` |
| `colorFillSecondary` | The second level of fill color can outline the shape of the element more clearly, such as Rate, Skeleton, etc. It can also be used as the Hover state of the third level of fill color, such as Table, etc. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.06)" aria-hidden="true"></span><code>rgba(0,0,0,0.06)</code></span> | `--ant-color-fill-secondary` |
| `colorFillTertiary` | The third level of fill color is used to outline the shape of the element, such as Slider, Segmented, etc. If there is no emphasis requirement, it is recommended to use the third level of fill color as the default fill color. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.04)" aria-hidden="true"></span><code>rgba(0,0,0,0.04)</code></span> | `--ant-color-fill-tertiary` |
| `colorInfoActive` | Active state of dark color of information color. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#0958d9" aria-hidden="true"></span><code>#0958d9</code></span> | `--ant-color-info-active` |
| `colorInfoBg` | Light background color of information color. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#e6f4ff" aria-hidden="true"></span><code>#e6f4ff</code></span> | `--ant-color-info-bg` |
| `colorInfoBgHover` | Hover state of light background color of information color. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#bae0ff" aria-hidden="true"></span><code>#bae0ff</code></span> | `--ant-color-info-bg-hover` |
| `colorInfoBorder` | Border color of information color. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#91caff" aria-hidden="true"></span><code>#91caff</code></span> | `--ant-color-info-border` |
| `colorInfoBorderHover` | Hover state of border color of information color. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#69b1ff" aria-hidden="true"></span><code>#69b1ff</code></span> | `--ant-color-info-border-hover` |
| `colorInfoHover` | Hover state of dark color of information color. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#69b1ff" aria-hidden="true"></span><code>#69b1ff</code></span> | `--ant-color-info-hover` |
| `colorInfoText` | Default state of text color of information color. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#1677ff" aria-hidden="true"></span><code>#1677ff</code></span> | `--ant-color-info-text` |
| `colorInfoTextActive` | Active state of text color of information color. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#0958d9" aria-hidden="true"></span><code>#0958d9</code></span> | `--ant-color-info-text-active` |
| `colorInfoTextHover` | Hover state of text color of information color. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#4096ff" aria-hidden="true"></span><code>#4096ff</code></span> | `--ant-color-info-text-hover` |
| `colorLinkActive` | Control the color of hyperlink when clicked. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#0958d9" aria-hidden="true"></span><code>#0958d9</code></span> | `--ant-color-link-active` |
| `colorLinkHover` | Control the color of hyperlink when hovering. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#69b1ff" aria-hidden="true"></span><code>#69b1ff</code></span> | `--ant-color-link-hover` |
| `colorPrimaryActive` | Dark active state under the main color gradient. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#0958d9" aria-hidden="true"></span><code>#0958d9</code></span> | `--ant-color-primary-active` |
| `colorPrimaryBg` | Light background color of primary color, usually used for weak visual level selection state. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#e6f4ff" aria-hidden="true"></span><code>#e6f4ff</code></span> | `--ant-color-primary-bg` |
| `colorPrimaryBgHover` | The hover state color corresponding to the light background color of the primary color. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#bae0ff" aria-hidden="true"></span><code>#bae0ff</code></span> | `--ant-color-primary-bg-hover` |
| `colorPrimaryBorder` | The stroke color under the main color gradient, used on the stroke of components such as Slider. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#91caff" aria-hidden="true"></span><code>#91caff</code></span> | `--ant-color-primary-border` |
| `colorPrimaryBorderHover` | The hover state of the stroke color under the main color gradient, which will be used when the stroke Hover of components such as Slider and Button. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#69b1ff" aria-hidden="true"></span><code>#69b1ff</code></span> | `--ant-color-primary-border-hover` |
| `colorPrimaryHover` | Hover state under the main color gradient. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#4096ff" aria-hidden="true"></span><code>#4096ff</code></span> | `--ant-color-primary-hover` |
| `colorPrimaryText` | Text color under the main color gradient. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#1677ff" aria-hidden="true"></span><code>#1677ff</code></span> | `--ant-color-primary-text` |
| `colorPrimaryTextActive` | Active state of text color under the main color gradient. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#0958d9" aria-hidden="true"></span><code>#0958d9</code></span> | `--ant-color-primary-text-active` |
| `colorPrimaryTextHover` | Hover state of text color under the main color gradient. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#4096ff" aria-hidden="true"></span><code>#4096ff</code></span> | `--ant-color-primary-text-hover` |
| `colorSuccessActive` | Active state color of dark success color | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#389e0d" aria-hidden="true"></span><code>#389e0d</code></span> | `--ant-color-success-active` |
| `colorSuccessBg` | Light background color of success color, used for Tag and Alert success state background color | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#f6ffed" aria-hidden="true"></span><code>#f6ffed</code></span> | `--ant-color-success-bg` |
| `colorSuccessBgHover` | Light background color of success color, but antd does not use this token currently | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#d9f7be" aria-hidden="true"></span><code>#d9f7be</code></span> | `--ant-color-success-bg-hover` |
| `colorSuccessBorder` | Border color of success color, used for Tag and Alert success state border color | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#b7eb8f" aria-hidden="true"></span><code>#b7eb8f</code></span> | `--ant-color-success-border` |
| `colorSuccessBorderHover` | Hover state color of success color border | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#95de64" aria-hidden="true"></span><code>#95de64</code></span> | `--ant-color-success-border-hover` |
| `colorSuccessHover` | Hover state color of dark success color | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#95de64" aria-hidden="true"></span><code>#95de64</code></span> | `--ant-color-success-hover` |
| `colorSuccessText` | Default state color of success color text | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#52c41a" aria-hidden="true"></span><code>#52c41a</code></span> | `--ant-color-success-text` |
| `colorSuccessTextActive` | Active state color of success color text | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#389e0d" aria-hidden="true"></span><code>#389e0d</code></span> | `--ant-color-success-text-active` |
| `colorSuccessTextHover` | Hover state color of success color text | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#73d13d" aria-hidden="true"></span><code>#73d13d</code></span> | `--ant-color-success-text-hover` |
| `colorText` | Default text color which comply with W3C standards, and this color is also the darkest neutral color. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.88)" aria-hidden="true"></span><code>rgba(0,0,0,0.88)</code></span> | `--ant-color-text` |
| `colorTextQuaternary` | The fourth level of text color is the lightest text color, such as form input prompt text, disabled color text, etc. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.25)" aria-hidden="true"></span><code>rgba(0,0,0,0.25)</code></span> | `--ant-color-text-quaternary` |
| `colorTextSecondary` | The second level of text color is generally used in scenarios where text color is not emphasized, such as label text, menu text selection state, etc. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.65)" aria-hidden="true"></span><code>rgba(0,0,0,0.65)</code></span> | `--ant-color-text-secondary` |
| `colorTextTertiary` | The third level of text color is generally used for descriptive text, such as form supplementary explanation text, list descriptive text, etc. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.45)" aria-hidden="true"></span><code>rgba(0,0,0,0.45)</code></span> | `--ant-color-text-tertiary` |
| `colorWarningActive` | The active state of the warning color. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#d48806" aria-hidden="true"></span><code>#d48806</code></span> | `--ant-color-warning-active` |
| `colorWarningBg` | The background color of the warning state. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#fffbe6" aria-hidden="true"></span><code>#fffbe6</code></span> | `--ant-color-warning-bg` |
| `colorWarningBgHover` | The hover state background color of the warning state. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#fff1b8" aria-hidden="true"></span><code>#fff1b8</code></span> | `--ant-color-warning-bg-hover` |
| `colorWarningBorder` | The border color of the warning state. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#ffe58f" aria-hidden="true"></span><code>#ffe58f</code></span> | `--ant-color-warning-border` |
| `colorWarningBorderHover` | The hover state border color of the warning state. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#ffd666" aria-hidden="true"></span><code>#ffd666</code></span> | `--ant-color-warning-border-hover` |
| `colorWarningHover` | The hover state of the warning color. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#ffd666" aria-hidden="true"></span><code>#ffd666</code></span> | `--ant-color-warning-hover` |
| `colorWarningText` | The default state of the text in the warning color. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#faad14" aria-hidden="true"></span><code>#faad14</code></span> | `--ant-color-warning-text` |
| `colorWarningTextActive` | The active state of the text in the warning color. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#d48806" aria-hidden="true"></span><code>#d48806</code></span> | `--ant-color-warning-text-active` |
| `colorWarningTextHover` | The hover state of the text in the warning color. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#ffc53d" aria-hidden="true"></span><code>#ffc53d</code></span> | `--ant-color-warning-text-hover` |
| `colorWhite` | Pure white color don't changed by theme | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#fff" aria-hidden="true"></span><code>#fff</code></span> | `--ant-color-white` |
| `controlHeightLG` | LG component height | `number` | <code>40</code> | `--ant-control-height-lg` |
| `controlHeightSM` | SM component height | `number` | <code>24</code> | `--ant-control-height-sm` |
| `controlHeightXS` | XS component height | `number` | <code>16</code> | `--ant-control-height-xs` |
| `fontSizeHeading1` | Font size of h1 tag. | `string \| number` | <code>38</code> | `--ant-font-size-heading1` |
| `fontSizeHeading2` | Font size of h2 tag. | `string \| number` | <code>30</code> | `--ant-font-size-heading2` |
| `fontSizeHeading3` | Font size of h3 tag. | `string \| number` | <code>24</code> | `--ant-font-size-heading3` |
| `fontSizeHeading4` | Font size of h4 tag. | `string \| number` | <code>20</code> | `--ant-font-size-heading4` |
| `fontSizeHeading5` | Font size of h5 tag. | `string \| number` | <code>16</code> | `--ant-font-size-heading5` |
| `fontSizeLG` | Large font size | `number` | <code>16</code> | `--ant-font-size-lg` |
| `fontSizeSM` | Small font size | `number` | <code>12</code> | `--ant-font-size-sm` |
| `fontSizeXL` | Super large font size | `number` | <code>20</code> | `--ant-font-size-xl` |
| `lineHeight` | Line height of text. | `number` | <code>1.5714285714285714</code> | `--ant-line-height` |
| `lineHeightHeading1` | Line height of h1 tag. | `number` | <code>1.2105263157894737</code> | `--ant-line-height-heading1` |
| `lineHeightHeading2` | Line height of h2 tag. | `number` | <code>1.2666666666666666</code> | `--ant-line-height-heading2` |
| `lineHeightHeading3` | Line height of h3 tag. | `number` | <code>1.3333333333333333</code> | `--ant-line-height-heading3` |
| `lineHeightHeading4` | Line height of h4 tag. | `number` | <code>1.4</code> | `--ant-line-height-heading4` |
| `lineHeightHeading5` | Line height of h5 tag. | `number` | <code>1.5</code> | `--ant-line-height-heading5` |
| `lineHeightLG` | Line height of large text. | `number` | <code>1.5</code> | `--ant-line-height-lg` |
| `lineHeightSM` | Line height of small text. | `number` | <code>1.6666666666666667</code> | `--ant-line-height-sm` |
| `lineWidthBold` | The default line width of the outline class components, such as Button, Input, Select, etc. | `number` | <code>2</code> | `--ant-line-width-bold` |
| `motionDurationFast` | Motion speed, fast speed. Used for small element animation interaction. | `string` | <code>0.1s</code> | `--ant-motion-duration-fast` |
| `motionDurationMid` | Motion speed, medium speed. Used for medium element animation interaction. | `string` | <code>0.2s</code> | `--ant-motion-duration-mid` |
| `motionDurationSlow` | Motion speed, slow speed. Used for large element animation interaction. | `string` | <code>0.3s</code> | `--ant-motion-duration-slow` |
| `size` | Medium size | `number` | <code>16</code> | `--ant-size` |
| `sizeLG` | Large size | `number` | <code>24</code> | `--ant-size-lg` |
| `sizeMD` | Medium-large size | `number` | <code>20</code> | `--ant-size-md` |
| `sizeMS` | Same as `size`, but could be larger in compact mode | `number` | <code>16</code> | `--ant-size-ms` |
| `sizeSM` | Medium-small size | `number` | <code>12</code> | `--ant-size-sm` |
| `sizeXL` | Extra-large size | `number` | <code>32</code> | `--ant-size-xl` |
| `sizeXS` | Small size | `number` | <code>8</code> | `--ant-size-xs` |
| `sizeXXL` | Largest size | `number` | <code>48</code> | `--ant-size-xxl` |
| `sizeXXS` | Smallest size | `number` | <code>4</code> | `--ant-size-xxs` |

### Alias (semantic aliases)

| Token Name | Description | Type | Default Value | CSS variable |
| --- | --- | --- | --- | --- |
| `boxShadow` | Control the box shadow style of an element. | `string` | <code>0 6px 16px 0 rgba(0,0,0,0.08), 0 3px 6px -4px rgba(0,0,0,0.12), 0 9px 28px 8px rgba(0,0,0,0.05)</code> | `--ant-box-shadow` |
| `boxShadowSecondary` | Control the secondary box shadow style of an element. | `string` | <code>0 6px 16px 0 rgba(0,0,0,0.08), 0 3px 6px -4px rgba(0,0,0,0.12), 0 9px 28px 8px rgba(0,0,0,0.05)</code> | `--ant-box-shadow-secondary` |
| `boxShadowTertiary` | Control the tertiary box shadow style of an element. | `string` | <code>0 1px 2px 0 rgba(0,0,0,0.05), 0 1px 6px -1px rgba(0,0,0,0.03), 0 2px 4px 0 rgba(0,0,0,0.03)</code> | `--ant-box-shadow-tertiary` |
| `colorBgContainerDisabled` | Control the background color of container in disabled state. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.04)" aria-hidden="true"></span><code>rgba(0,0,0,0.04)</code></span> | `--ant-color-bg-container-disabled` |
| `colorBgTextActive` | Control the background color of text in active state. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.15)" aria-hidden="true"></span><code>rgba(0,0,0,0.15)</code></span> | `--ant-color-bg-text-active` |
| `colorBgTextHover` | Control the background color of text in hover state. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.06)" aria-hidden="true"></span><code>rgba(0,0,0,0.06)</code></span> | `--ant-color-bg-text-hover` |
| `colorBorderBg` | Control the color of background border of element. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#ffffff" aria-hidden="true"></span><code>#ffffff</code></span> | `--ant-color-border-bg` |
| `colorErrorAffix` | Control the color of form control prefix/suffix in error state. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#ff4d4f" aria-hidden="true"></span><code>#ff4d4f</code></span> | `--ant-color-error-affix` |
| `colorErrorOutline` | Control the outline color of input component in error state. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(255,38,5,0.06)" aria-hidden="true"></span><code>rgba(255,38,5,0.06)</code></span> | `--ant-color-error-outline` |
| `colorFillAlter` | Control the alternative background color of element. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.02)" aria-hidden="true"></span><code>rgba(0,0,0,0.02)</code></span> | `--ant-color-fill-alter` |
| `colorFillContent` | Control the background color of content area. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.06)" aria-hidden="true"></span><code>rgba(0,0,0,0.06)</code></span> | `--ant-color-fill-content` |
| `colorFillContentHover` | Control the style of background color of content area when mouse hovers over it. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.15)" aria-hidden="true"></span><code>rgba(0,0,0,0.15)</code></span> | `--ant-color-fill-content-hover` |
| `colorHighlight` | Control the color of page element when highlighted. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#ff4d4f" aria-hidden="true"></span><code>#ff4d4f</code></span> | `--ant-color-highlight` |
| `colorIcon` | Weak action. Such as `allowClear` or Alert close button | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.45)" aria-hidden="true"></span><code>rgba(0,0,0,0.45)</code></span> | `--ant-color-icon` |
| `colorIconHover` | Weak action hover color. Such as `allowClear` or Alert close button | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.88)" aria-hidden="true"></span><code>rgba(0,0,0,0.88)</code></span> | `--ant-color-icon-hover` |
| `colorSplit` | Used as the color of separator, this color is the same as colorBorderSecondary but with transparency. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(5,5,5,0.06)" aria-hidden="true"></span><code>rgba(5,5,5,0.06)</code></span> | `--ant-color-split` |
| `colorTextDescription` | Control the font color of text description. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.45)" aria-hidden="true"></span><code>rgba(0,0,0,0.45)</code></span> | `--ant-color-text-description` |
| `colorTextDisabled` | Control the color of text in disabled state. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.25)" aria-hidden="true"></span><code>rgba(0,0,0,0.25)</code></span> | `--ant-color-text-disabled` |
| `colorTextHeading` | Control the font color of heading. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.88)" aria-hidden="true"></span><code>rgba(0,0,0,0.88)</code></span> | `--ant-color-text-heading` |
| `colorTextLabel` | Control the font color of text label. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.65)" aria-hidden="true"></span><code>rgba(0,0,0,0.65)</code></span> | `--ant-color-text-label` |
| `colorTextLightSolid` | Control the highlight color of text with background color, such as the text in Primary Button components. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#fff" aria-hidden="true"></span><code>#fff</code></span> | `--ant-color-text-light-solid` |
| `colorTextPlaceholder` | Control the color of placeholder text. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.25)" aria-hidden="true"></span><code>rgba(0,0,0,0.25)</code></span> | `--ant-color-text-placeholder` |
| `colorWarningAffix` | Control the color of form control prefix/suffix in warning state. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#faad14" aria-hidden="true"></span><code>#faad14</code></span> | `--ant-color-warning-affix` |
| `colorWarningOutline` | Control the outline color of input component in warning state. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(255,215,5,0.1)" aria-hidden="true"></span><code>rgba(255,215,5,0.1)</code></span> | `--ant-color-warning-outline` |
| `controlInteractiveSize` | Control the interactive size of control component. | `number` | <code>16</code> | `--ant-control-interactive-size` |
| `controlItemBgActive` | Control the background color of control component item when active. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#e6f4ff" aria-hidden="true"></span><code>#e6f4ff</code></span> | `--ant-control-item-bg-active` |
| `controlItemBgActiveDisabled` | Control the background color of control component item when active and disabled. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.15)" aria-hidden="true"></span><code>rgba(0,0,0,0.15)</code></span> | `--ant-control-item-bg-active-disabled` |
| `controlItemBgActiveHover` | Control the background color of control component item when hovering and active. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:#bae0ff" aria-hidden="true"></span><code>#bae0ff</code></span> | `--ant-control-item-bg-active-hover` |
| `controlItemBgHover` | Control the background color of control component item when hovering. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(0,0,0,0.04)" aria-hidden="true"></span><code>rgba(0,0,0,0.04)</code></span> | `--ant-control-item-bg-hover` |
| `controlOutline` | Control the outline color of input component. | `string` | <span class="design-token-color-value"><span class="design-token-color-swatch" style="background-color:rgba(5,145,255,0.1)" aria-hidden="true"></span><code>rgba(5,145,255,0.1)</code></span> | `--ant-control-outline` |
| `controlOutlineWidth` | Control the outline width of input component. | `number` | <code>2</code> | `--ant-control-outline-width` |
| `controlPaddingHorizontal` | Control the horizontal padding of an element. | `number` | <code>12</code> | `--ant-control-padding-horizontal` |
| `controlPaddingHorizontalSM` | Control the horizontal padding of an element with a small-medium size. | `number` | <code>8</code> | `--ant-control-padding-horizontal-sm` |
| `fontSizeIcon` | Control the font size of operation icon in Select, Cascader, etc. Normally same as fontSizeSM. | `number` | <code>12</code> | `--ant-font-size-icon` |
| `fontWeightStrong` | Control the font weight of heading components (such as h1, h2, h3) or selected item. | `number` | <code>600</code> | `--ant-font-weight-strong` |
| `lineWidthFocus` | Control the width of the line when the component is in focus state. | `number` | <code>3</code> | `--ant-line-width-focus` |
| `linkDecoration` | Control the text decoration style of a link. | `TextDecoration<string \| number> \| undefined` | <code>none</code> | `--ant-link-decoration` |
| `linkFocusDecoration` | Control the text decoration style of a link on focus. | `TextDecoration<string \| number> \| undefined` | <code>none</code> | `--ant-link-focus-decoration` |
| `linkHoverDecoration` | Control the text decoration style of a link on mouse hover. | `TextDecoration<string \| number> \| undefined` | <code>none</code> | `--ant-link-hover-decoration` |
| `margin` | Control the margin of an element, with a medium size. | `number` | <code>16</code> | `--ant-margin` |
| `marginLG` | Control the margin of an element, with a large size. | `number` | <code>24</code> | `--ant-margin-lg` |
| `marginMD` | Control the margin of an element, with a medium-large size. | `number` | <code>20</code> | `--ant-margin-md` |
| `marginSM` | Control the margin of an element, with a medium-small size. | `number` | <code>12</code> | `--ant-margin-sm` |
| `marginXL` | Control the margin of an element, with an extra-large size. | `number` | <code>32</code> | `--ant-margin-xl` |
| `marginXS` | Control the margin of an element, with a small size. | `number` | <code>8</code> | `--ant-margin-xs` |
| `marginXXL` | Control the margin of an element, with the largest size. | `number` | <code>48</code> | `--ant-margin-xxl` |
| `marginXXS` | Control the margin of an element, with the smallest size. | `number` | <code>4</code> | `--ant-margin-xxs` |
| `opacityLoading` | Control the opacity of the loading state. | `number` | <code>0.65</code> | `--ant-opacity-loading` |
| `padding` | Control the padding of the element. | `number` | <code>16</code> | `--ant-padding` |
| `paddingContentHorizontal` | Control the horizontal padding of content element. | `number` | <code>16</code> | `--ant-padding-content-horizontal` |
| `paddingContentHorizontalLG` | Control the horizontal padding of content element, suitable for large screen devices. | `number` | <code>24</code> | `--ant-padding-content-horizontal-lg` |
| `paddingContentHorizontalSM` | Control the horizontal padding of content element, suitable for small screen devices. | `number` | <code>16</code> | `--ant-padding-content-horizontal-sm` |
| `paddingContentVertical` | Control the vertical padding of content element. | `number` | <code>12</code> | `--ant-padding-content-vertical` |
| `paddingContentVerticalLG` | Control the vertical padding of content element, suitable for large screen devices. | `number` | <code>16</code> | `--ant-padding-content-vertical-lg` |
| `paddingContentVerticalSM` | Control the vertical padding of content element, suitable for small screen devices. | `number` | <code>8</code> | `--ant-padding-content-vertical-sm` |
| `paddingLG` | Control the large padding of the element. | `number` | <code>24</code> | `--ant-padding-lg` |
| `paddingMD` | Control the medium padding of the element. | `number` | <code>20</code> | `--ant-padding-md` |
| `paddingSM` | Control the small padding of the element. | `number` | <code>12</code> | `--ant-padding-sm` |
| `paddingXL` | Control the extra large padding of the element. | `number` | <code>32</code> | `--ant-padding-xl` |
| `paddingXS` | Control the extra small padding of the element. | `number` | <code>8</code> | `--ant-padding-xs` |
| `paddingXXS` | Control the extra extra small padding of the element. | `number` | <code>4</code> | `--ant-padding-xxs` |
| `screenLG` | Control the screen width of large screens. | `number` | <code>992</code> | `--ant-screen-lg` |
| `screenLGMax` | Control the maximum width of large screens. | `number` | <code>1199</code> | `--ant-screen-lg-max` |
| `screenLGMin` | Control the minimum width of large screens. | `number` | <code>992</code> | `--ant-screen-lg-min` |
| `screenMD` | Control the screen width of medium screens. | `number` | <code>768</code> | `--ant-screen-md` |
| `screenMDMax` | Control the maximum width of medium screens. | `number` | <code>991</code> | `--ant-screen-md-max` |
| `screenMDMin` | Control the minimum width of medium screens. | `number` | <code>768</code> | `--ant-screen-md-min` |
| `screenSM` | Control the screen width of small screens. | `number` | <code>576</code> | `--ant-screen-sm` |
| `screenSMMax` | Control the maximum width of small screens. | `number` | <code>767</code> | `--ant-screen-sm-max` |
| `screenSMMin` | Control the minimum width of small screens. | `number` | <code>576</code> | `--ant-screen-sm-min` |
| `screenXL` | Control the screen width of extra large screens. | `number` | <code>1200</code> | `--ant-screen-xl` |
| `screenXLMax` | Control the maximum width of extra large screens. | `number` | <code>1599</code> | `--ant-screen-xl-max` |
| `screenXLMin` | Control the minimum width of extra large screens. | `number` | <code>1200</code> | `--ant-screen-xl-min` |
| `screenXS` | Control the screen width of extra small screens. | `number` | <code>480</code> | `--ant-screen-xs` |
| `screenXSMax` | Control the maximum width of extra small screens. | `number` | <code>575</code> | `--ant-screen-xs-max` |
| `screenXSMin` | Control the minimum width of extra small screens. | `number` | <code>480</code> | `--ant-screen-xs-min` |
| `screenXXL` | Control the screen width of extra extra large screens. | `number` | <code>1600</code> | `--ant-screen-xxl` |
| `screenXXLMax` | Control the maximum width of extra extra large screens. | `number` | <code>1919</code> | `--ant-screen-xxl-max` |
| `screenXXLMin` | Control the minimum width of extra extra large screens. | `number` | <code>1600</code> | `--ant-screen-xxl-min` |
| `screenXXXL` | Control the screen width of XXXL screens. | `number` | <code>1920</code> | `--ant-screen-xxxl` |
| `screenXXXLMin` | Control the minimum width of XXXL screens. | `number` | <code>1920</code> | `--ant-screen-xxxl-min` |
<!-- END GENERATED GLOBAL TOKEN REFERENCE -->
