---
order: 8
title: AntDesign Styles
---

`AntDesign.Theming` includes a small object-based CSS-in-C# API inspired by the
`createStyles` model in [antd-style](https://github.com/ant-design/antd-style).
Use it for application and documentation styles that need theme tokens and
generated class names. Ant Design component styles remain supplied by the
library's stylesheet. In React 6.7.3, component styles use `@ant-design/cssinjs`
style hooks, while the dumi documentation and many demos use `antd-style`'s
runtime `createStyles` API. This Blazor API targets that application and docs
authoring use case.

## Create a theme-aware style sheet

Call `IStyleFactory.CreateStyles` (or the `StyleFactoryExtensions.CreateStyles`
extension) with a component key, an `IThemeContext`, and a callback returning a
C# anonymous object. Each top-level property is a style key; each nested object
contains CSS declarations.

```csharp
using AntDesign.Theming;

private readonly IStyleFactory _styleFactory = new StyleFactory();
private readonly IThemeContext _theme = new ThemeContext(new ThemeConfig());

private StyleSheetResult Styles => _styleFactory.CreateStyles(
    "profile-card",
    _theme,
    context => new
    {
        root = new
        {
            color = context.CssVar("colorText"),
            backgroundColor = context.CssVar("colorBgContainer"),
            borderRadius = 8,
            lineHeight = 1.5
        },
        title = new
        {
            color = context.CssVar("colorTextHeading"),
            fontWeight = 600
        }
    });
```

Render the generated CSS and attach the generated class to elements:

```razor
<style>@((MarkupString)Styles.Css)</style>
<section class="@Styles["root"]">
    <h2 class="@Styles["title"]">Profile</h2>
</section>
```

`CreateStyles` currently compiles the object into a CSS string when the method
is called. The caller can render that string in a `<style>` element, but this
does not produce a build-time `.css` asset. The StyleGen static CSS pipeline
currently generates React component styles and theme files; it does not yet
consume C# `CreateStyles` declarations. Build-time extraction of these
definitions into static CSS files is a separate capability and remains to be
implemented. Theme values expressed with `CssVar` are suitable for static CSS
because the generated rules can refer to variables resolved by the active
theme scope.

Numeric values are emitted in pixels for dimensional properties (for example,
`borderRadius = 8` becomes `8px`). Zero, CSS custom properties, and unitless
properties such as `opacity`, `zIndex`, and `lineHeight` do not receive a unit.
Use strings for explicit units or CSS expressions, such as `"1.25rem"` or
`"calc(100% - 16px)"`. Property names use C# camelCase and are converted to
CSS kebab-case.

## StyleContext and theme tokens

The callback receives a `StyleContext`:

| API | Description |
| --- | --- |
| `StyleContext.Theme` | The supplied `IThemeContext`. |
| `StyleContext.Token` | The theme's `TokenView` for reading resolved values. |
| `StyleContext.CssVar(name)` | Returns the CSS variable reference for a token, for example `var(--ant-color-text)`. |

Prefer `CssVar` when emitting CSS so nested `ConfigProvider` themes can supply
the value at runtime. `ThemeContext` implements `IThemeContext` and can be
created from a `ThemeConfig`, optionally inheriting from a parent context.

## Nested rules

Use nested properties for ordinary pseudo selectors, child selectors, and
at-rules:

```csharp
root = new
{
    padding = 16,
    hover = CssStyleRule.Selector("&:hover", new
    {
        color = context.CssVar("colorPrimary")
    }),
    mobile = CssStyleRule.Media("(max-width: 600px)", new { padding = 8 })
}
```

`CssStyleRule` provides these helpers:

| API | Use |
| --- | --- |
| `Selector(selector, styles)` | A nested selector. `&` is replaced by the generated class; selectors without `&` are nested below it. |
| `Media(query, styles)` | A nested `@media` rule. |
| `AtRule(rule, styles)` | Any complete at-rule beginning with `@`, such as `@supports (...)`. |
| `Global(selector, styles)` | A selector emitted outside the generated class. Use when styling content rendered in a portal. |
| `Group(rules)` | A group of runtime-generated `CssStyleRule` instances. |

Global rules bypass the generated class scope. Keep them narrowly targeted and
use them only when a rule must cross a portal boundary.

## StyleSheetResult and class names

`CreateStyles` returns a `StyleSheetResult`:

| API | Description |
| --- | --- |
| `Css` / `CssText` | The compiled CSS for all style keys. Render it once in a `<style>` element. |
| `Styles` | Read-only map from a style key to its `StyleResult`, including `ClassName`, CSS, digest, and cache key. |
| `result["root"]` | Shorthand for the generated class name of a style key. |
| `Cx(params string[])` | Replaces style keys with their generated class names and combines them with normal CSS classes. |

```razor
<div class="@Styles.Cx("root", "my-extra-class")">...</div>
```

Use `StyleDeclaration` when a CSS property name cannot be expressed as a C#
anonymous-object member, such as a custom property:

```csharp
root = new
{
    color = context.CssVar("colorText"),
    customFont = new StyleDeclaration
    {
        Property = "--profile-font-family",
        Value = "Inter, sans-serif"
    }
}
```

## Related APIs

`IStyleFactory.Create(component, name, theme, definition)` creates one
`StyleResult` from a `StyleDefinition` selector, declaration list, and at-rules.
`IStyleFactory.Cx(...)` combines ordinary class names. For new object-based
styles, prefer `CreateStyles`; it provides named generated classes and supports
nested rules in the same definition.

For global and component design tokens, preset algorithms, and nested theme
scopes, see [Customize Theme](/docs/customize-theme).
