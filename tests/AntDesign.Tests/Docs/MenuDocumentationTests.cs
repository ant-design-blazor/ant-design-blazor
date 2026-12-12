using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using AntDesign.Docs.Services;
using AntDesign.Docs;
using AntDesign.Extensions.Localization;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;

namespace AntDesign.Tests.Docs;

public sealed class MenuDocumentationTests : DocumentationTestBase
{
    [Theory]
    [InlineData("en-US", "Components Overview", "Changelog", "General")]
    [InlineData("zh-CN", "组件总览", "更新日志", "通用")]
    public async Task Section_pages_precede_categories_and_keep_navigation_in_the_same_language(
        string language, string overview, string changelog, string general)
    {
        var locale = new Mock<ILocalizationService>();
        locale.SetupGet(x => x.CurrentCulture).Returns(CultureInfo.GetCultureInfo(language));
        var navigation = Services.GetRequiredService<Microsoft.AspNetCore.Components.NavigationManager>();
        var service = new DemoService(locale.Object, new HttpClient(), navigation);
        foreach (var path in new[] { "Components", "Components/?theme=dark", "components/overview", "components/changelog", "components/select#api" })
        {
            navigation.NavigateTo($"/{language}/{path}");
            var items = await service.GetCurrentMenuItems();
            Assert.Equal(new[] { overview, changelog, general }, items.Take(3).Select(item => item.Title));
            Assert.Equal(new[] { "menuItem", "menuItem", "itemGroup" }, items.Take(3).Select(item => item.Type));
            Assert.Equal("Components/overview", items[0].Url);
            Assert.Equal("Components/changelog", items[1].Url);
            Assert.Single(items.Where(item => item.Title == changelog));
        }
        var adjacent = await service.GetPrevNextMenu("components", "changelog");
        Assert.Equal(overview, adjacent[0].Title);
        Assert.Equal("Button", adjacent[1].Title);
        navigation.NavigateTo($"/{language}/docs/introduce");
        var docs = await service.GetCurrentMenuItems();
        Assert.NotEmpty(docs);
        Assert.Equal(docs.Length, docs.Select(item => item.Url).Distinct().Count());
    }

    [Fact]
    public async Task Component_menu_includes_the_version_from_demo_front_matter()
    {
        var locale = new Mock<ILocalizationService>();
        locale.SetupGet(x => x.CurrentCulture).Returns(CultureInfo.GetCultureInfo("en-US"));
        var navigation = Services.GetService(typeof(Microsoft.AspNetCore.Components.NavigationManager)) as Microsoft.AspNetCore.Components.NavigationManager;
        var service = new DemoService(locale.Object, new HttpClient(), navigation);

        var menu = await service.GetMenuAsync();
        var masonry = menu.SelectMany(section => section.Children ?? [])
            .SelectMany(group => group.Children ?? [])
            .Single(item => item.Title == "Masonry");
        var component = await service.GetComponentAsync("components/masonry");
        var basicDemo = component.DemoList.Single(item => item.Name == "basic");

        Assert.Equal("6.0.0", masonry.Version);
        Assert.Equal("6.0.0", basicDemo.Version);
    }

    [Fact]
    public async Task Real_demos_render_inside_a_local_scroll_wrapper()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        JSInterop.Setup<AntDesign.JsInterop.HtmlElement>(JSInteropConstants.GetFirstChildDomInfo, _ => true)
            .SetResult(new AntDesign.JsInterop.HtmlElement { ClientWidth = 100 });
        var locale = new Mock<ILocalizationService>();
        locale.SetupGet(x => x.CurrentCulture).Returns(CultureInfo.GetCultureInfo("en-US"));
        Services.AddSingleton(locale.Object);
        Services.AddSingleton(new HttpClient());
        Services.AddScoped<DemoService>();
        var menu = await Services.GetRequiredService<DemoService>().GetComponentAsync("components/menu");
        var demo = menu.DemoList.Single(x => x.Name == "responsive");
        var cut = RenderComponent<AntDesign.Docs.Shared.CodeBox>(p => p.Add(x => x.Demo, demo).Add(x => x.ComponentName, "Menu"));
        await cut.Instance.RenderDemoWhenVisible();
        cut.WaitForAssertion(() => Assert.NotNull(cut.Find(".code-box-demo > .demo .ant-menu")));
        Assert.Matches(@"\.code-box-demo\s*>\s*\.demo\s*\{\s*overflow:\s*auto;?\s*\}", string.Join("\n", cut.FindAll("style").Select(x => x.TextContent)));
    }

    [Fact]
    public async Task CodeBox_replaces_skeleton_when_visibility_callback_fires()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        var locale = new Mock<ILocalizationService>();
        locale.SetupGet(x => x.CurrentCulture).Returns(CultureInfo.GetCultureInfo("en-US"));
        Services.AddSingleton(locale.Object);
        Services.AddSingleton(new HttpClient());
        Services.AddScoped<DemoService>();
        var menu = await Services.GetRequiredService<DemoService>().GetComponentAsync("components/menu");
        var demo = menu.DemoList.Single(x => x.Name == "responsive");
        var cut = RenderComponent<AntDesign.Docs.Shared.CodeBox>(p => p.Add(x => x.Demo, demo).Add(x => x.ComponentName, "Menu"));

        Assert.NotEmpty(cut.FindAll(".ant-skeleton"));
        await cut.Instance.RenderDemoWhenVisible();

        cut.WaitForAssertion(() => Assert.NotEmpty(cut.FindAll(".code-box-demo > .demo")));
        Assert.Empty(cut.FindAll(".code-box-demo > .ant-skeleton"));
    }

    // React index explicitly marks seven debug examples; Blazor-only examples
    // do not compensate for a missing React name.
    [Theory]
    [InlineData("en-US")]
    [InlineData("zh-CN")]
    public async Task Every_React_menu_example_has_a_registered_implementation(string language)
    {
        var locale = new Mock<ILocalizationService>();
        locale.SetupGet(x => x.CurrentCulture).Returns(CultureInfo.GetCultureInfo(language));
        var service = new DemoService(locale.Object, new HttpClient(), Services.GetService(typeof(Microsoft.AspNetCore.Components.NavigationManager)) as Microsoft.AspNetCore.Components.NavigationManager);
        var menu = await service.GetComponentAsync("components/menu");
        Assert.NotNull(menu);
        var publicNames = new[] { "horizontal", "inline", "inline-collapsed", "tooltip", "sider-current", "vertical", "theme", "submenu-theme", "switch-mode", "style-class", "custom-popup-render" };
        var debugNames = new[] { "horizontal-dark", "style-debug", "menu-v4", "component-token", "extra-style", "extra-collapsed-debug", "collapsed-icon-debug" };
        foreach (var name in publicNames.Concat(debugNames))
        {
            var demo = Assert.Single(menu.DemoList.Where(x => x.Name == name));
            Assert.Equal(debugNames.Contains(name), demo.Debug);
            Assert.NotNull(demo.Component);
            Assert.False(string.IsNullOrWhiteSpace(demo.Description));
            Assert.False(string.IsNullOrWhiteSpace(demo.Code));
        }
    }
}
