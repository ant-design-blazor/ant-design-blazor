using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using Microsoft.AspNetCore.Components;
using AntDesign.Docs.Services;
using AntDesign.Docs.Shared;
using AntDesign.Extensions.Localization;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;

namespace AntDesign.Tests.Docs;

public sealed class HeaderResponsiveTests : DocumentationTestBase
{
    public HeaderResponsiveTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        JSInterop.Setup<AntDesign.JsInterop.HtmlElement>(JSInteropConstants.GetFirstChildDomInfo, _ => true)
            .SetResult(new AntDesign.JsInterop.HtmlElement { ClientWidth = 56, ClientHeight = 64 });
        var locale = new Mock<ILocalizationService>();
        locale.SetupGet(x => x.CurrentCulture).Returns(CultureInfo.GetCultureInfo("en-US"));
        Services.AddSingleton(locale.Object);
        Services.AddSingleton(new HttpClient());
        Services.AddScoped<DemoService>();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Components_link_targets_a_registered_overview_route(bool mobile)
    {
        var cut = RenderComponent<HeaderMenu>(parameters => parameters.Add(x => x.IsMobile, mobile));
        var href = cut.Find("a[href='/en-US/Components']").GetAttribute("href");
        var routes = typeof(AntDesign.Docs.Pages.Static.Components.Overview).GetCustomAttributes<RouteAttribute>();
        Assert.Contains(routes, route => string.Equals(route.Template.Replace("{locale}", "en-US"), href, System.StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void Desktop_uses_one_measured_overflow_menu_for_navigation_and_utilities()
    {
        var cut = RenderComponent<HeaderMenu>();
        Assert.False(cut.FindComponent<AntDesign.Menu>().Instance.DisabledOverflow);
        Assert.NotEmpty(cut.FindAll("[data-menu-overflow-item]"));
        Assert.Single(cut.FindAll("[data-menu-overflow-rest]"));
        Assert.Empty(cut.FindAll(".header-more-options.ant-menu-submenu"));
        Assert.NotNull(cut.Find(".header-desktop-utilities"));
        var items = cut.FindAll(".header-additional-item[data-menu-overflow-item]");
        Assert.Equal(new[] { "Github", "简体中文", "RTL" }, items.Select(item => item.TextContent.Trim()));
    }

    [Fact]
    public void Mobile_renders_additional_actions_inline_not_in_a_hidden_desktop_group()
    {
        var cut = RenderComponent<HeaderMenu>(parameters => parameters.Add(x => x.IsMobile, true));
        Assert.True(cut.FindComponent<AntDesign.Menu>().Instance.DisabledOverflow);
        Assert.Empty(cut.FindAll(".header-desktop-utilities,.header-more-options"));
        Assert.Contains("Github", cut.Markup);
        Assert.Contains("简体中文", cut.Markup);
        Assert.Contains("RTL", cut.Markup);
    }
}
