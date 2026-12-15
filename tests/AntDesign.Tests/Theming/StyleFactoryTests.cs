using AntDesign.Theming;
using Xunit;

namespace AntDesign.Tests.Theming
{
    public sealed class StyleFactoryTests
    {
        [Fact]
        public void ExposesResolvedTokenAndCssVariableViews()
        {
            var theme = new ThemeContext(new ThemeConfig { Token = { ["colorPrimary"] = "#1677ff" } });
            var factory = new StyleFactory();
            var result = factory.Create("button", "root", theme, context => new StyleDefinition
            {
                Selector = ".ant-btn",
                Declarations = { new StyleDeclaration { Property = "color", Value = context.CssVar("colorPrimary") } }
            });

            Assert.Equal("#1677ff", theme.Token.Get("colorPrimary"));
            Assert.Equal("var(--ant-color-primary)", theme.Token.CssVar("colorPrimary"));
            Assert.Contains("var(--ant-color-primary)", result.Css);
        }

        [Fact]
        public void CachesEquivalentDefinitionsAndMergesClassesDeterministically()
        {
            var theme = new ThemeContext(new ThemeConfig());
            var factory = new StyleFactory();
            StyleDefinition Definition(StyleContext _) => new() { Selector = ".x", Declarations = { new StyleDeclaration { Property = "display", Value = "block" } } };
            var first = factory.Create("button", "root", theme, Definition);
            var second = factory.Create("button", "root", theme, Definition);

            Assert.Same(first, second);
            Assert.Equal("a b c", factory.Cx("a b", "b", "c"));
        }

        [Fact]
        public void UsesTypedAndInheritedThemeSnapshots()
        {
            var parent = new ThemeContext(new ThemeConfig
            {
                Seed = new GeneratedSeedToken { ColorPrimary = "#1677ff" }
            });
            var child = new ThemeContext(new ThemeConfig
            {
                Token = { ColorSuccess = "#52c41a" }
            }, parent);

            Assert.Equal("#1677ff", child.Token.Get("colorPrimary"));
            Assert.Equal("#52c41a", child.Token.Get("colorSuccess"));
            Assert.Equal("var(--ant-color-primary)", child.Token.CssVar("colorPrimary"));
            Assert.Equal(":where(.ant-theme[data-theme='default'])", child.ScopeSelector);
        }

        [Fact]
        public void CreateStylesConvertsAnonymousPropertiesToCssDeclarations()
        {
            var style = new StyleFactory().CreateStyles("inline-style", new ThemeContext(new ThemeConfig()), _ => new
            {
                root = new
                {
                    backgroundColor = "var(--ant-color-bg-container)",
                    marginInlineStart = 8,
                    lineHeight = 1.5,
                    opacity = 0.8,
                    zIndex = 2,
                    width = 0,
                    WebkitLineClamp = 2
                }
            });

            Assert.Contains("background-color: var(--ant-color-bg-container);", style.Css);
            Assert.Contains("margin-inline-start: 8px;", style.Css);
            Assert.Contains("line-height: 1.5;", style.Css);
            Assert.Contains("opacity: 0.8;", style.Css);
            Assert.Contains("z-index: 2;", style.Css);
            Assert.Contains("width: 0;", style.Css);
            Assert.Contains("-webkit-line-clamp: 2;", style.Css);
        }

        [Fact]
        public void CreatesDynamicTokenStylesWithNestedSelectorsAndMediaRules()
        {
            var theme = new ThemeContext(new ThemeConfig { Token = { ["colorPrimary"] = "#1677ff" } });
            var factory = new StyleFactory();
            var result = factory.CreateStyles("theme-card", theme, context => new
            {
                root = new
                {
                    color = context.CssVar("colorPrimary"),
                    fontFamilyVariable = new StyleDeclaration { Property = "--docs-font-family", Value = "AlibabaSans, sans-serif" },
                    padding = 16,
                    lineHeight = 1.5,
                    hover = CssStyleRule.Selector("&:hover", new { color = "#0958d9" }),
                    mobile = CssStyleRule.Media("(max-width: 600px)", new { padding = 8 })
                },
                title = new { fontWeight = 600 }
            });

            Assert.Contains("var(--ant-color-primary)", result.Css);
            Assert.Contains("--docs-font-family: AlibabaSans, sans-serif;", result.Css);
            Assert.StartsWith("theme-card-root-", result.Styles["root"].ClassName);
            Assert.Equal(result.Styles["root"].ClassName, result["root"]);
            Assert.Contains(".theme-card-root-", result.Css);
            Assert.Contains(":hover", result.Css);
            Assert.Contains("@media (max-width: 600px)", result.Css);
            Assert.Contains("padding: 16px", result.Css);
            Assert.Contains("padding: 8px", result.Css);
            Assert.Contains("line-height: 1.5", result.Css);
            Assert.Equal($"custom {result.Styles["root"].ClassName}", result.Cx("custom", "root"));
            var repeated = factory.CreateStyles("theme-card", theme, context => new
            {
                root = new
                {
                    color = context.CssVar("colorPrimary"),
                    fontFamilyVariable = new StyleDeclaration { Property = "--docs-font-family", Value = "AlibabaSans, sans-serif" },
                    padding = 16,
                    lineHeight = 1.5,
                    hover = CssStyleRule.Selector("&:hover", new { color = "#0958d9" }),
                    mobile = CssStyleRule.Media("(max-width: 600px)", new { padding = 8 })
                },
                title = new { fontWeight = 600 }
            });
            Assert.Same(result.Styles["root"], repeated.Styles["root"]);
        }

        [Fact]
        public void GroupsRuntimeSelectorsInsideAnonymousStyleDefinitions()
        {
            var theme = new ThemeContext(new ThemeConfig());
            var selectors = new[]
            {
                CssStyleRule.Selector("&[data-slot='first']", new { outline = "2px solid red" }),
                CssStyleRule.Selector("&[data-slot='second']", new { outline = "2px solid blue" })
            };

            var sheet = new StyleFactory().CreateStyles("semantic-preview", theme, _ => new
            {
                root = new
                {
                    position = "relative",
                    dynamicRules = CssStyleRule.Group(selectors)
                }
            });

            var root = sheet["root"];
            Assert.Contains($".{root}[data-slot='first']", sheet.Css);
            Assert.Contains("outline: 2px solid red;", sheet.Css);
            Assert.Contains($".{root}[data-slot='second']", sheet.Css);
            Assert.Contains("outline: 2px solid blue;", sheet.Css);
        }
    }
}
