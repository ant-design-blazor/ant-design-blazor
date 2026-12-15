using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using AntDesign.Docs.Components;
using AntDesign.Docs.Services;
using AntDesign.Theming;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace AntDesign.Tests.Docs;

public sealed class HomeThemePreviewTests : DocumentationTestBase
{
    public HomeThemePreviewTests()
    {
        Context.JSInterop.Mode = JSRuntimeMode.Loose;
        JSInterop.Setup<AntDesign.JsInterop.DomRect>(JSInteropConstants.GetBoundingClientRect, _ => true)
            .SetResult(new AntDesign.JsInterop.DomRect { Width = 300, Height = 32 });
        JSInterop.Setup<AntDesign.Internal.TextAreaInfo>(JSInteropConstants.InputComponentHelper.GetTextAreaInfo, _ => true)
            .SetResult(new AntDesign.Internal.TextAreaInfo { LineHeight = 22 });
        Context.Services.AddSingleton(new HttpClient(new StubHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.ServiceUnavailable))));
    }
    [Fact]
    public void Renders_all_themes_and_switches_view_and_theme()
    {
        var cut = Context.RenderComponent<HomeThemePreview>();

        var swatches = cut.FindAll("[role='tab'].home-theme-swatch");
        Assert.Equal(GeneratedPreviewThemes.All.Count, swatches.Count);
        Assert.Equal(
            GeneratedPreviewThemes.All.Select(theme => theme.Name),
            swatches.Select(item => item.GetAttribute("aria-label")));
        Assert.Equal("true", swatches[0].GetAttribute("aria-selected"));
        Assert.All(swatches.Skip(1), swatch => Assert.Equal("false", swatch.GetAttribute("aria-selected")));
        Assert.NotNull(cut.Find(".home-theme-components"));
        Assert.Contains("@media(max-width:600px)", NormalizeCss(cut.Find("style").TextContent));
        Assert.Contains("@media(width<768px)", NormalizeCss(cut.Find("#home-theme-preview-style").TextContent));
        Assert.Contains("overflow-x:auto", NormalizeCss(cut.Find("#home-theme-preview-style").TextContent));
        Assert.Contains("flex-shrink:0", NormalizeCss(cut.Find("#home-theme-preview-style").TextContent));

        cut.FindAll(".home-theme-tabs input[type=radio]")[1].Change(true);
        Assert.Empty(cut.FindAll(".home-theme-components"));
        Assert.NotEmpty(cut.FindAll(".home-theme-dashboard"));
        Assert.Contains("ant-segmented-item-selected", cut.FindAll(".home-theme-tabs .ant-segmented-item")[1].GetAttribute("class"));

        // The outer view switch must not render when dashboard-local tabs change.
        var viewSwitch = cut.FindComponents<AntDesign.Segmented<string>>()
            .Single(control => control.Instance.Value == "dashboard");
        var renders = viewSwitch.RenderCount;
        cut.FindAll(".home-theme-dashboard .ant-segmented input")[1].Change(true);
        cut.FindAll(".home-theme-dashboard .ant-segmented input")[2].Change(true);
        Assert.Equal("Expenses", cut.Find(".home-theme-dashboard .ant-segmented-item-selected").TextContent.Trim());
        Assert.Equal(renders, viewSwitch.RenderCount);

        var lightTabsClass = cut.Find(".home-theme-tabs").GetAttribute("class");
        var lightTabItemClass = cut.Find(".home-theme-tabs .ant-segmented-item").GetAttribute("class");
        cut.Find("[role='tab'][data-theme-key='dark']").Click();

        cut.WaitForAssertion(
            () => Assert.NotEqual(lightTabsClass, cut.Find(".home-theme-tabs").GetAttribute("class")),
            TimeSpan.FromSeconds(10));
        Assert.Contains("--home-theme-primary:#1668dc", NormalizeCss(cut.Find("#home-theme-preview-style").TextContent));
        Assert.Equal("true", cut.Find("[role='tab'][data-theme-key='dark']").GetAttribute("aria-selected"));
        Assert.Equal("false", cut.Find("[role='tab'][data-theme-key='light']").GetAttribute("aria-selected"));

        cut.FindAll("[role='tab'].home-theme-swatch").First(swatch => swatch.GetAttribute("aria-label") == "Geek").Click();
        var darkBackgroundCss = cut.Find("#home-theme-preview-style").TextContent;
        Assert.Contains("rgba(255,255,255,.14)", darkBackgroundCss);
        Assert.Contains("rgba(255,255,255,.78)", darkBackgroundCss);
        Assert.NotEqual(lightTabItemClass, cut.Find(".home-theme-tabs .ant-segmented-item").GetAttribute("class"));
    }

    [Fact]
    public void Theme_preview_matches_react_group_structure_and_background_styles()
    {
        var cut = Context.RenderComponent<HomeThemePreview>();

        var previewRoot = cut.Find(".home-theme-preview");
        Assert.Equal("DIV", previewRoot.TagName);
        Assert.Null(previewRoot.GetAttribute("aria-hidden"));
        Assert.NotNull(cut.Find($".home-theme-preview > .{StyleSelector(cut, "GroupContainer").TrimStart('.')}"));
        Assert.NotNull(cut.Find($".home-theme-preview > .{StyleSelector(cut, "GroupMask").TrimStart('.')} > .{StyleSelector(cut, "TypographyWrapper").TrimStart('.')}"));
        Assert.NotNull(cut.Find($".{StyleSelector(cut, "GroupChildren").TrimStart('.')} > .{StyleSelector(cut, "ThemeContainer").TrimStart('.')} > .{StyleSelector(cut, "Wrapper").TrimStart('.')}"));
        var heading = cut.Find($".{StyleSelector(cut, "Heading").TrimStart('.')} h1.ant-typography");
        Assert.Null(heading.GetAttribute("style"));
        var headingTypography = cut.FindAll($".{StyleSelector(cut, "Heading").TrimStart('.')} .ant-typography");
        Assert.True(headingTypography.Count == 2,
            string.Join("; ", cut.FindAll($".{StyleSelector(cut, "Heading").TrimStart('.')} *").Select(element => $"{element.TagName}.{element.GetAttribute("class")}: {element.TextContent.Trim()}")));
        Assert.Contains(headingTypography, element => element.TagName == "H1");
        Assert.Contains(headingTypography, element => element.TagName == "DIV");
        var generatedCss = NormalizeCss(cut.Find("#home-theme-preview-style").TextContent);
        Assert.Contains("font-weight:900", generatedCss);
        Assert.Contains($"{StyleSelector(cut, "Heading").TrimStart('.')}.home-theme-headingh1.ant-typography", generatedCss);
        Assert.Contains(".ant-typography:not(h1)", generatedCss);
        Assert.Contains("display:flex;", generatedCss.Substring(generatedCss.IndexOf(StyleSelector(cut, "ThemeTools"), StringComparison.Ordinal)));
        Assert.Contains("max-width:100%;", generatedCss);
        Assert.Contains("flex-wrap:wrap;", generatedCss);
        Assert.Contains("min-width:28px", generatedCss);
        Assert.Contains("min-inline-size:28px", generatedCss);
        Assert.Contains("padding:0", generatedCss);
        Assert.Contains("button.ant-btn-icon-only{width:28px;inline-size:28px;}", generatedCss);
        Assert.Contains(StyleSelector(cut, "ActionEdit").TrimStart('.'), generatedCss);
        var editLink = cut.Find(".home-theme-actions a");
        Assert.Equal("https://ant.design/theme-editor", editLink.GetAttribute("href"));
        Assert.Equal("_blank", editLink.GetAttribute("target"));
        Assert.Contains("noopener", editLink.GetAttribute("rel"));
        Assert.Null(editLink.GetAttribute("title"));
        Assert.NotEmpty(editLink.QuerySelector("button")?.GetAttribute("aria-label") ?? string.Empty);
        Assert.Equal(3, cut.FindAll(".home-theme-actions button").Count);
        Assert.Contains("background-position:50%0%", generatedCss);
        Assert.DoesNotContain("background-color:var(--home-theme-bg)", generatedCss);
        Assert.Contains("position:relative;z-index:1;padding-block:var(--ant-margin-far-sm,80px)", generatedCss);
        Assert.Contains($"{StyleSelector(cut, "PromptDrawer").TrimStart('.')}{{display:flex;flex-direction:column;gap:16px;width:100%;max-width:900px;height:100%;margin-inline:auto;padding-inline:8px;box-sizing:border-box;", generatedCss);
        Assert.Contains($"{StyleSelector(cut, "PromptDrawerOverlay").TrimStart('.')}{{z-index:var(--ant-z-index-popup-base,1000);width:100vw;", generatedCss);
        Assert.Contains("--ant-font-family:AlibabaSans", generatedCss);
        Assert.Contains("@media(max-width:768px)", generatedCss);
        Assert.Contains("min-width:48px", generatedCss);
        Assert.Contains("field-sizing:content", generatedCss);
        Assert.Contains("max-height:186px", generatedCss);
        Assert.Empty(cut.FindAll(".ant-drawer-title").Where(title => title.TextContent.Trim().StartsWith("🎨 ", StringComparison.Ordinal)));
        cut.Find($".{StyleSelector(cut, "ActionAi").TrimStart('.')} button").Click();
        cut.WaitForAssertion(() => Assert.Single(cut.FindAll(".ant-drawer-title").Where(title => title.TextContent.Trim().StartsWith("🎨 ", StringComparison.Ordinal))), TimeSpan.FromSeconds(10));
        var promptDrawer = cut.FindAll(".ant-drawer").First(drawer => drawer.QuerySelector(".ant-drawer-title")?.TextContent.Trim().StartsWith("🎨 ", StringComparison.Ordinal) == true);
        Assert.Contains("prompt-drawer-overlay", promptDrawer.GetAttribute("class"));
        Assert.Contains("position:fixed;inset:0;overflow:visible", promptDrawer.GetAttribute("style"));
        Assert.All(cut.FindAll(".home-theme-prompt-drawer, .home-theme-prompt-welcome, .home-theme-prompt-chat, .promptUserMessage, .promptResponseCard, .home-theme-prompt-response"),
            element => Assert.Null(element.GetAttribute("style")));
        Assert.NotNull(cut.Find(".home-theme-prompt-welcome .ant-avatar img[alt='Ant Design']"));
        Assert.StartsWith("🎨 ", cut.Find(".ant-drawer-title").TextContent.Trim());
        Assert.NotEmpty(cut.Find($".{StyleSelector(cut, "PromptWelcomeTitle").TrimStart('.')}").TextContent.Trim());
        Assert.Equal(4, cut.FindAll($".{StyleSelector(cut, "Recommendation").TrimStart('.')}").Count);
        Assert.All(cut.FindAll($".{StyleSelector(cut, "Recommendation").TrimStart('.')}"), item => Assert.Equal("BUTTON", item.TagName));
        Assert.Empty(cut.FindAll(".ant-welcome, .ant-prompts, .ant-sender"));
        Assert.NotNull(cut.Find($".{StyleSelector(cut, "PromptSenderInput").TrimStart('.')}.ant-input-borderless"));
        Assert.Contains("ant-btn-circle", cut.Find($".{StyleSelector(cut, "PromptSenderButton").TrimStart('.')}").GetAttribute("class"));
        var themeTools = cut.Find($".{StyleSelector(cut, "ThemeTools").TrimStart('.')}");
        Assert.Equal(GeneratedPreviewThemes.All.Count, themeTools.QuerySelectorAll(":scope > [role='tab']").Length);
        Assert.Equal("DIV", themeTools.QuerySelector(":scope > [role='tab']").TagName);
        Assert.Equal("Ant Design", themeTools.QuerySelector(":scope > [role='tab']").GetAttribute("aria-label"));
        Assert.Null(themeTools.QuerySelector(":scope > [role='tablist']"));
        Assert.NotNull(themeTools.QuerySelector($":scope > .{StyleSelector(cut, "Actions").TrimStart('.')}"));
        Assert.Equal(3, cut.FindAll($".{StyleSelector(cut, "Actions").TrimStart('.')} > div").Count);
    }

    [Fact]
    public void Dark_background_theme_uses_white_group_title_and_description()
    {
        var cut = Context.RenderComponent<HomeThemePreview>();
        var lightHeadingClass = cut.Find(".home-theme-heading").GetAttribute("class");

        cut.FindAll("[role='tab'].home-theme-swatch").First(swatch => swatch.GetAttribute("aria-label") == "Geek").Click();

        Assert.Equal("true", cut.FindAll("[role='tab'].home-theme-swatch").First(swatch => swatch.GetAttribute("aria-label") == "Geek").GetAttribute("aria-selected"));
        Assert.NotEqual(lightHeadingClass, cut.Find(".home-theme-heading").GetAttribute("class"));
        Assert.Contains("color:#fff", NormalizeCss(cut.Find("#home-theme-preview-style").TextContent));
    }

    [Fact]
    public void Exposes_keyboard_and_screen_reader_theme_controls()
    {
        var cut = Context.RenderComponent<HomeThemePreview>();

        Assert.Equal(2, cut.FindAll(".home-theme-tabs input[type=radio]").Count);
        Assert.Null(cut.Find($".{StyleSelector(cut, "ThemeTools").TrimStart('.')}").QuerySelector(":scope > [role='tablist']"));
        Assert.All(cut.FindAll("[role='tab'].home-theme-swatch"), swatch =>
        {
            Assert.NotEmpty(swatch.GetAttribute("tabindex") ?? string.Empty);
            Assert.NotEmpty(swatch.GetAttribute("aria-label") ?? string.Empty);
            Assert.Null(swatch.QuerySelector("[title], svg title"));
            Assert.Equal("tab", swatch.GetAttribute("role"));
        });
    }

    [Fact]
    public void Theme_swatches_use_a_hover_tooltip_with_the_theme_name()
    {
        var cut = Context.RenderComponent<HomeThemePreview>();
        var muiTooltip = cut.FindComponents<AntDesign.Tooltip>().Single(component => component.Instance.Title == "MUI");

        Assert.Contains(Trigger.Hover, muiTooltip.Instance.Trigger);
        Assert.Equal("MUI", muiTooltip.Instance.Title);
    }

    [Fact]
    public void Contributor_avatars_use_stable_ant_design_blazor_fallback_data()
    {
        var cut = Context.RenderComponent<HomeThemePreview>();
        var avatars = cut.FindAll(".home-theme-contributors .ant-avatar");
        var images = cut.FindAll(".home-theme-contributors .ant-avatar img");

        Assert.Equal(7, avatars.Count);
        Assert.Equal(new[]
        {
            "https://avatars.githubusercontent.com/u/7550366?v=4",
            "https://avatars.githubusercontent.com/u/6518006?v=4",
            "https://avatars.githubusercontent.com/u/24973084?v=4",
            "https://avatars.githubusercontent.com/u/54608128?v=4",
            "https://avatars.githubusercontent.com/u/3509249?v=4",
            "https://avatars.githubusercontent.com/u/52560244?v=4",
        }, images.Select(image => image.GetAttribute("src")));
        Assert.All(avatars, avatar =>
        {
            Assert.Contains("width:46px;height:46px;line-height:46px;", avatar.GetAttribute("style"));
            Assert.Equal("false", avatar.GetAttribute("draggable"));
        });
        Assert.All(images, image =>
            Assert.StartsWith("Contributor: ", image.GetAttribute("alt")));
        Assert.Equal(new[] { "ElderJames", "anddrzejb", "zxyao145", "anranruye", "mutouzdl", "pankey888" },
            avatars.Take(6).Select(avatar => avatar.GetAttribute("aria-label")?.Replace("Contributor: ", string.Empty, StringComparison.Ordinal)));
        Assert.Equal("+5", avatars[^1].TextContent.Trim());
        Assert.Contains("We've sent a code to a****@gmail.com", cut.Find(".home-theme-verify").TextContent);
    }

    [Fact]
    public void Contributor_avatars_fetch_ant_design_blazor_contributor_data_in_repo_order_and_exclude_bots()
    {
        const string response = """
            [
              {"avatar_url":"https://avatars.githubusercontent.com/u/1?v=4","login":"alice","type":"User"},
              {"avatar_url":"https://avatars.githubusercontent.com/u/2?v=4","login":"github-actions[bot]","type":"Bot"},
              {"avatar_url":"https://avatars.githubusercontent.com/u/3?v=4","login":"renovate-helper","type":"User"},
              {"avatar_url":"https://avatars.githubusercontent.com/u/4?v=4","login":"bob","type":"User"},
              {"avatar_url":"https://avatars.githubusercontent.com/u/5?v=4","login":"carol","type":"User"},
              {"avatar_url":"https://avatars.githubusercontent.com/u/6?v=4","login":"dave","type":"User"},
              {"avatar_url":"https://avatars.githubusercontent.com/u/7?v=4","login":"erin","type":"User"},
              {"avatar_url":"https://avatars.githubusercontent.com/u/8?v=4","login":"frank","type":"User"},
              {"avatar_url":"https://avatars.githubusercontent.com/u/9?v=4","login":"grace","type":"User"}
            ]
            """;
        var requestUri = string.Empty;
        var userAgent = string.Empty;
        var accept = string.Empty;
        Context.Services.AddSingleton(new HttpClient(new StubHttpMessageHandler(request =>
        {
            requestUri = request.RequestUri?.ToString() ?? string.Empty;
            userAgent = request.Headers.UserAgent.ToString();
            accept = request.Headers.Accept.ToString();
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(response, Encoding.UTF8, "application/json")
            };
        })));

        var cut = Context.RenderComponent<HomeThemePreview>();
        var avatars = cut.FindAll(".home-theme-contributors .ant-avatar");
        var contributorAvatars = avatars.Take(6).ToArray();

        Assert.Equal("https://api.github.com/repos/ant-design-blazor/ant-design-blazor/contributors?per_page=100", requestUri);
        Assert.Equal("ant-design-blazor-docs", userAgent);
        Assert.Equal("application/vnd.github+json", accept);
        Assert.Equal(7, avatars.Count);
        Assert.Equal(6, contributorAvatars.Length);
        Assert.DoesNotContain(contributorAvatars, avatar => avatar.GetAttribute("aria-label")?.Contains("github-actions", System.StringComparison.OrdinalIgnoreCase) == true);
        Assert.DoesNotContain(contributorAvatars, avatar => avatar.GetAttribute("aria-label")?.Contains("renovate", System.StringComparison.OrdinalIgnoreCase) == true);
        Assert.All(contributorAvatars, avatar =>
        {
            Assert.Contains(new[] { "alice", "bob", "carol", "dave", "erin", "frank", "grace" }, login =>
                avatar.GetAttribute("aria-label") == $"Contributor: {login}");
            Assert.Contains("width:46px;height:46px;line-height:46px;", avatar.GetAttribute("style"));
            Assert.Equal("false", avatar.GetAttribute("draggable"));
        });
    }

    [Fact]
    public async Task Every_theme_uses_its_generated_global_and_component_configuration()
    {
        var cut = Context.RenderComponent<HomeThemePreview>();
        foreach (var definition in GeneratedPreviewThemes.All)
        {
            await cut.Find($"[role='tab'][data-theme-key='{definition.Key}']").ClickAsync(new Microsoft.AspNetCore.Components.Web.MouseEventArgs());
            cut.WaitForState(() => cut.FindComponent<ConfigProvider>().Instance.ThemeConfig.Key == definition.Key);
            var provider = cut.FindComponent<ConfigProvider>().Instance;
            Assert.False(provider.ThemeConfig.Inherit);
            Assert.Equal(definition.Key, provider.ThemeConfig.Key);
            Assert.Equal(definition.Algorithm, provider.ResolvedAlgorithm);
            Assert.Equal(definition.Tokens.Count, provider.ThemeConfig.GetExplicitTokenValues().Count);
            Assert.Equal(definition.Components.Count, provider.ThemeConfig.Components.Count);
            foreach (var component in definition.Components)
                foreach (var token in component.Value)
                    Assert.Equal(token.Value, provider.ThemeConfig.Components[component.Key][token.Key]);
        }
        Assert.NotNull(cut.Find(".home-theme-swatch[aria-label='Serene'] svg[aria-hidden='true']"));
        Assert.All(cut.FindComponents<AntDesign.Progress>().Where(p => p.Instance.Type == ProgressType.Line), p => Assert.True(p.Instance.ShowInfo));
        Assert.Empty(cut.FindAll(".home-theme-progress-list > span"));
        Assert.NotNull(cut.Find(".ant-space-compact"));
        Assert.Equal(2, cut.FindAll(".home-theme-compact button").Count);
        Assert.NotNull(cut.Find($".{StyleSelector(cut, "MainCard").TrimStart('.')} > .ant-border-beam[aria-hidden=true]"));
        Assert.NotNull(cut.Find(".home-theme-segments .anticon-message"));
        Assert.NotNull(cut.Find(".home-theme-segments .anticon-mail"));
    }

    [Fact]
    public void Progress_uses_the_v6_rail_and_inline_circle_hides_its_label()
    {
        var cut = Context.RenderComponent<HomeThemePreview>();
        Assert.All(cut.FindAll(".home-theme-progress-list .ant-progress-rail"), rail => Assert.Contains("height:8px", rail.GetAttribute("style")));
        Assert.Empty(cut.FindAll(".ant-progress-inline-circle .ant-progress-text"));
        Assert.Equal("15", cut.Find(".ant-progress-inline-circle .ant-progress-circle-rail").GetAttribute("stroke-width"));
    }

    [Fact]
    public void Copied_theme_contains_complete_CSharp_configuration()
    {
        var config = PreviewThemeConfigFactory.Create("mui");
        config.Inherit = false;
        var code = PreviewThemeCodeFormatter.Format(config);
        Assert.Contains("var theme = new ThemeConfig", code);
        Assert.Contains("[\"colorPrimary\"] = \"#1976d2\"", code);
        Assert.Contains("[\"Button\"] = new Dictionary<string, string>", code);
        Assert.Contains("[\"paddingInline\"] = \"16\"", code);
        Assert.Contains("Inherit = false", code);
        var tree = Microsoft.CodeAnalysis.CSharp.CSharpSyntaxTree.ParseText(code);
        Assert.Empty(tree.GetDiagnostics().Where(d => d.Severity == Microsoft.CodeAnalysis.DiagnosticSeverity.Error));
    }

    [Fact]
    public void Theme_actions_copy_the_active_theme_and_expose_accessible_titles()
    {
        var copiedCodes = new System.Collections.Generic.List<string>();
        JSInterop.SetupVoid("navigator.clipboard.writeText", args =>
        {
            copiedCodes.Add(args.Arguments[0]?.ToString() ?? string.Empty);
            return true;
        }).SetVoidResult();

        var cut = Context.RenderComponent<HomeThemePreview>();
        var actions = cut.FindAll(".home-theme-actions button");
        Assert.Equal(3, actions.Count);
        Assert.All(actions, button =>
        {
            Assert.NotEmpty(button.GetAttribute("aria-label") ?? string.Empty);
            Assert.Null(button.GetAttribute("title"));
        });
        Assert.NotNull(actions[2].QuerySelector("svg path[d^='M7.02 3.635']"));

        actions[0].Click();
        cut.WaitForAssertion(() => Assert.Single(copiedCodes));
        Assert.Contains("Key = \"light\"", copiedCodes[0]);
        Assert.Contains("Algorithm = \"default\"", copiedCodes[0]);

        cut.Find("[role='tab'][data-theme-key='dark']").Click();
        cut.FindAll(".home-theme-actions button")[0].Click();
        cut.WaitForAssertion(() => Assert.Equal(2, copiedCodes.Count));
        Assert.Contains("Key = \"dark\"", copiedCodes[1]);
        Assert.NotEqual(copiedCodes[0], copiedCodes[1]);
    }

    [Fact]
    public void AI_theme_drawer_loads_recommendations_and_applies_streamed_theme()
    {
        var recommendationText = "Warm sunrise,Ocean blue,Forest green,Neon purple";
        var generatedTheme = "{\"algorithm\":\"default\",\"token\":{\"colorPrimary\":\"#ff0000\"}}";
        var requestCount = 0;
        Context.Services.AddSingleton(new HttpClient(new StubHttpMessageHandler(request =>
        {
            if (request.RequestUri?.AbsolutePath.EndsWith("agent_tbox_antd", StringComparison.Ordinal) != true)
                return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable);
            var text = requestCount++ == 0 ? recommendationText : generatedTheme;
            var payload = System.Text.Json.JsonSerializer.Serialize(new { payload = System.Text.Json.JsonSerializer.Serialize(new { text }) });
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent($"event: message\ndata: {payload}\n\n", Encoding.UTF8, "text/event-stream")
            };
        })));

        var cut = Context.RenderComponent<HomeThemePreview>();
        cut.FindAll(".home-theme-actions button").Last().Click();

        cut.WaitForAssertion(() => Assert.Equal(1, requestCount));
        cut.WaitForAssertion(() => Assert.Contains("Warm sunrise", cut.Markup));
        Assert.Contains($"{StyleSelector(cut, "GroupMaskDrawerOpen").TrimStart('.')}", cut.Find(".home-theme-preview-group-mask").ClassList);
        Assert.Contains("background-color:rgba(255,255,255,.7)", NormalizeCss(cut.Find("#home-theme-preview-style").TextContent));
        Assert.NotNull(cut.Find(".home-theme-prompt-welcome"));
        Assert.Equal(2, cut.FindAll(".ant-drawer .ant-splitter-panel").Count);
        Assert.NotNull(cut.Find(".ant-drawer [data-theme-preview-pane]"));
        Assert.NotNull(cut.Find(".ant-drawer .home-theme-prompt-drawer"));
        Assert.NotNull(cut.Find(".ant-drawer .ant-modal-pure-panel"));
        Assert.NotNull(cut.Find(".ant-drawer .ant-alert-no-icon"));
        Assert.Equal(2, cut.FindAll(".ant-drawer [data-theme-preview-pane] .ant-select-multiple").Count);
        Assert.NotNull(cut.Find(".ant-drawer [data-theme-preview-pane] .ant-color-picker-trigger"));
        Assert.Equal(1, cut.FindAll(".ant-drawer [data-theme-preview-pane] .ant-checkbox-group").Count);
        Assert.Equal(2, cut.FindAll(".ant-drawer [data-theme-preview-pane] .ant-radio-group").Count);
        Assert.Equal(1, cut.FindAll(".ant-drawer [data-theme-preview-pane] .ant-segmented").Count);
        cut.FindAll($".{StyleSelector(cut, "Recommendation").TrimStart('.')}")[0].Click();

        cut.WaitForAssertion(() => Assert.Contains("--home-theme-primary:#ff0000", NormalizeCss(cut.Find("#home-theme-preview-style").TextContent)));
        Assert.Equal(2, requestCount);
    }

    private static string StyleSelector(IRenderedFragment cut, string key)
    {
        var cssKey = System.Text.RegularExpressions.Regex.Replace(key, "([a-z0-9])([A-Z])", "$1-$2").ToLowerInvariant();
        var pattern = $@"\.home-theme-preview-{System.Text.RegularExpressions.Regex.Escape(cssKey)}-[a-f0-9]{{8}}";
        var match = System.Text.RegularExpressions.Regex.Match(cut.Find("#home-theme-preview-style").TextContent, pattern);
        Assert.True(match.Success, $"CreateStyles output for '{key}' was not found.");
        return match.Value;
    }

    private static string NormalizeCss(string css) => System.Text.RegularExpressions.Regex.Replace(css, @"\s+", string.Empty);

    private sealed class StubHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => Task.FromResult(respond(request));
    }
}
