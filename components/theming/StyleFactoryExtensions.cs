using System;

namespace AntDesign.Theming;

/// <summary>Convenience extensions for creating object-based, theme-aware style sheets.</summary>
public static class StyleFactoryExtensions
{
    /// <summary>Creates styles using the antd-style createStyles model.</summary>
    public static StyleSheetResult CreateStyles(
        this IStyleFactory factory,
        string component,
        IThemeContext theme,
        Func<StyleContext, object> styles) => factory.CreateStyles(component, theme, styles);
}
