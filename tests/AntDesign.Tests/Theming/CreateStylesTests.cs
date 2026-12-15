using AntDesign.Theming;
using Xunit;

namespace AntDesign.Tests.Theming;

public sealed class CreateStylesTests
{
    [Fact]
    public void CreateStyles_IsAvailableThroughTheRegisteredFactoryContract()
    {
        IStyleFactory factory = new StyleFactory();

        var styles = factory.CreateStyles("contract-test", new ThemeContext(new ThemeConfig()), _ => new
        {
            root = new { color = "rebeccapurple" }
        });

        Assert.StartsWith("contract-test-root-", styles["root"]);
        Assert.Contains("color: rebeccapurple", styles.Css);
    }

    [Fact]
    public void CreateStyles_EmitsExplicitGlobalSelectorsWithoutScopingThem()
    {
        var styles = new StyleFactory().CreateStyles("global-style-test", new ThemeContext(new ThemeConfig()), _ => new
        {
            root = new
            {
                globalRules = CssStyleRule.Group(
                    CssStyleRule.Global("html", new { fontFamily = "AlibabaSans, sans-serif" }),
                    CssStyleRule.Global("body:has(.preview[data-active='popup']) .popup", new { outline = "2px solid var(--ant-color-warning)" }))
            }
        });

        Assert.Contains("html {", styles.Css);
        Assert.Contains("font-family: AlibabaSans, sans-serif;", styles.Css);
        Assert.Contains("body:has(.preview[data-active='popup']) .popup {", styles.Css);
        Assert.Contains("outline: 2px solid var(--ant-color-warning);", styles.Css);
        Assert.DoesNotContain($".{styles["root"]} body", styles.Css);
    }

    [Fact]
    public void CreateStyles_GeneratesStableNamedClassesAndCssRules()
    {
        var styles = new StyleFactory().CreateStyles("theme-preview", new ThemeContext(new ThemeConfig()), _ => new
        {
            root = new
            {
                display = "flex",
                padding = 12,
                lineHeight = 1.5,
                hover = CssStyleRule.Selector("&:hover", new { backgroundColor = "var(--ant-color-fill-tertiary)" })
            }
        });

        var rootClass = styles.Styles["root"].ClassName;
        Assert.StartsWith("theme-preview-root-", rootClass);
        Assert.Contains($".{rootClass} {{", styles.Css);
        Assert.Contains("display: flex;", styles.Css);
        Assert.Contains("padding: 12px;", styles.Css);
        Assert.Contains($".{rootClass}:hover {{", styles.Css);
        Assert.Contains("background-color: var(--ant-color-fill-tertiary);", styles.Css);
    }

    [Fact]
    public void CreateStyles_ExpandsNestedSelectorsAndMediaRules()
    {
        var styles = new StyleFactory().CreateStyles("semantic-preview", new ThemeContext(new ThemeConfig()), _ => new
        {
            list = new
            {
                listItem = CssStyleRule.Selector("& > li", new { paddingInline = "8px" }),
                mobile = CssStyleRule.Media("(max-width: 600px)", new
                {
                    listItem = CssStyleRule.Selector("& > li", new { paddingInline = "4px" })
                })
            }
        });

        var listClass = styles["list"];
        Assert.Contains($".{listClass} > li {{", styles.Css);
        Assert.Contains("padding-inline: 8px;", styles.Css);
        Assert.Contains("@media (max-width: 600px)", styles.Css);
        Assert.Contains("padding-inline: 4px;", styles.Css);
    }

    [Fact]
    public void CreateStyles_UsesReadableNamesForCamelCaseStyleKeys()
    {
        var styles = new StyleFactory().CreateStyles("home-theme-preview", new ThemeContext(new ThemeConfig()), _ => new
        {
            themeBlock = new { width = 20 },
            previewTabs = new { padding = 3 }
        });

        Assert.StartsWith("home-theme-preview-theme-block-", styles["themeBlock"]);
        Assert.StartsWith("home-theme-preview-preview-tabs-", styles["previewTabs"]);
    }

    [Fact]
    public void CreateStyles_GlobalRulesAndScopedRulesCanShareOneAnonymousDefinition()
    {
        var styles = new StyleFactory().CreateStyles("semantic-preview", new ThemeContext(new ThemeConfig()), _ => new
        {
            root = new
            {
                position = "relative",
                rules = CssStyleRule.Group(
                    CssStyleRule.Selector("&:hover", new { color = "red" }),
                    CssStyleRule.Global("body:has(.preview) .popup", new { zIndex = 10 }))
            }
        });

        Assert.Contains($".{styles["root"]}:hover {{", styles.Css);
        Assert.Contains("body:has(.preview) .popup {", styles.Css);
        Assert.Contains("z-index: 10;", styles.Css);
    }
}
