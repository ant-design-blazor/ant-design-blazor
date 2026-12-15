# Theme aware object styles

`StyleFactory.CreateStyles` brings the object-based `createStyles` model from
[antd-style](https://github.com/ant-design/antd-style) to Blazor. It evaluates
the style callback against a theme context, converts anonymous C# objects to CSS,
and returns one generated class for each named style.

```csharp
var styles = styleFactory.CreateStyles("profile-card", themeContext, context => new
{
    root = new
    {
        color = context.CssVar("colorText"),
        backgroundColor = context.CssVar("colorBgContainer"),
        borderRadius = 12,
        lineHeight = 1.5
    }
});
```

For selectors computed at runtime, group them in a `CssStyleRule` while keeping
the style definition itself anonymous:

```csharp
var highlightRules = nodes.Select(node => CssStyleRule.Selector(
    $"&[data-active='{node.Key}']",
    new { outline = "2px solid var(--ant-color-warning)" }));

var styles = styleFactory.CreateStyles("semantic-preview", themeContext, _ => new
{
    root = new
    {
        position = "relative",
        runtimeHighlights = CssStyleRule.Group(highlightRules)
    }
});
```

When a rule must target a portal rendered outside the generated class, use an
explicit global selector. The style definition remains an anonymous object and
the same compiler handles both scoped and global rules:

```csharp
var styles = styleFactory.CreateStyles("semantic-preview", themeContext, _ => new
{
    root = new
    {
        position = "relative",
        portalHighlight = CssStyleRule.Global(
            "body:has(.semantic-preview-root[data-active='popup']) .ant-popover",
            new { outline = "2px solid var(--ant-color-warning)" })
    }
});
```

Global selectors are emitted as written; use them only when a selector needs to
cross a portal boundary. Prefer scoped selectors for ordinary component styles.

C# anonymous types cannot declare members with selector names. Use
`CssStyleRule.Selector` and `CssStyleRule.Media` as values in the anonymous
style object to express nested rules without switching the style definition to
a dictionary:

```csharp
var styles = styleFactory.CreateStyles("profile-card", themeContext, context => new
{
    root = new
    {
        color = context.CssVar("colorText"),
        hover = CssStyleRule.Selector("&:hover", new { color = context.CssVar("colorPrimary") }),
        mobile = CssStyleRule.Media("(max-width: 600px)", new { padding = 8 })
    }
});
```

Render `styles.Css` once in a `<style>` element and use `styles.Cx(...)` to mix
ordinary classes with style keys. `styles.Styles["root"].ClassName` provides the
generated class directly. Dynamic numbers become pixel dimensions except for
zero, CSS custom properties, and unitless properties such as `opacity` and
`lineHeight`.

Use `CreateStyles` for component styles, including simple declarations. This
keeps generated CSS scoped and gives the component a stable class key instead
of passing CSS property dictionaries through inline `style` attributes.

CSS custom properties can be declared from an anonymous object with
`StyleDeclaration`, which preserves the CSS property name while keeping the
style definition object based:

```csharp
var styles = styleFactory.CreateStyles("themed-panel", themeContext, context => new
{
    root = new
    {
        color = context.CssVar("colorText"),
        fontFamily = new StyleDeclaration
        {
            Property = "--panel-font-family",
            Value = "AlibabaSans, sans-serif"
        }
    }
});
```
