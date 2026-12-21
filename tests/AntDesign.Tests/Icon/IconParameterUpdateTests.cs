using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Xunit;

namespace AntDesign.Tests.Icon;

public sealed class IconParameterUpdateTests : AntDesignTestBase
{
    [Fact]
    public void Named_icons_keep_wrapper_spin_and_revert_to_the_catalog_after_overrides()
    {
        var cut = RenderComponent<AntDesign.Icon>(p => p.Add(x => x.Type, "home").Add(x => x.Spin, true));
        Assert.Contains("anticon-spin", cut.Find("span").ClassList);
        var original = cut.Find("svg").OuterHtml;
        cut.SetParametersAndRender(p => p.Add(x => x.Width, "2em").Add(x => x.Height, "3em")
            .Add(x => x.Fill, "red").Add(x => x.Rotate, 45));
        var svg = cut.Find("svg");
        Assert.Equal("2em", svg.GetAttribute("width"));
        Assert.Equal("3em", svg.GetAttribute("height"));
        Assert.Equal("red", svg.GetAttribute("fill"));
        Assert.Contains("rotate(45deg)", svg.GetAttribute("style"));
        cut.SetParametersAndRender(p => p.Add(x => x.Width, "1em").Add(x => x.Height, "1em")
            .Add(x => x.Fill, "currentColor").Add(x => x.Rotate, 0));
        Assert.Equal(original, cut.Find("svg").OuterHtml);
    }

    [Fact]
    public void ConfigProvider_icon_prefix_is_inherited_and_nested_provider_overrides_it()
    {
        var cut = RenderComponent<ConfigProvider>(p => p.Add(x => x.IconPrefixCls, "custom-icon")
            .AddChildContent<AntDesign.Icon>(icon => icon.Add(x => x.Type, "home").Add(x => x.Spin, true)));

        Assert.Equal("custom-icon custom-icon-home custom-icon-spin", cut.Find("span").GetAttribute("class"));

        var nested = RenderComponent<ConfigProvider>(p => p.Add(x => x.IconPrefixCls, "outer-icon")
            .AddChildContent<ConfigProvider>(inner => inner.Add(x => x.IconPrefixCls, "inner-icon")
                .AddChildContent<AntDesign.Icon>(icon => icon.Add(x => x.Type, "home"))));

        Assert.Equal("inner-icon inner-icon-home", nested.Find("span").GetAttribute("class"));
    }

    [Fact]
    public void Svg_root_overrides_preserve_other_attributes_and_nested_fills()
    {
        const string svg = """<svg data-width="42" WIDTH='10' fill="red"><path fill="none" /></svg>""";
        var cut = RenderComponent<AntDesign.Icon>(p => p.Add(x => x.Type, svg)
            .Add(x => x.Width, "2em").Add(x => x.Fill, "url(#brush$1)"));
        var root = cut.Find("svg");
        Assert.Equal("2em", root.GetAttribute("width"));
        Assert.Equal("42", root.GetAttribute("data-width"));
        Assert.Equal("url(#brush$1)", root.GetAttribute("fill"));
        Assert.Equal("true", root.GetAttribute("aria-hidden"));
        Assert.Equal("none", cut.Find("path").GetAttribute("fill"));

        cut.SetParametersAndRender(p => p.Add(x => x.Width, "3em").Add(x => x.Fill, "currentColor"));
        Assert.Equal("3em", cut.Find("svg").GetAttribute("width"));
        Assert.Equal("currentColor", cut.Find("svg").GetAttribute("fill"));
    }

    [Fact]
    public void Accessibility_attributes_follow_parameter_changes_and_remove_old_values()
    {
        var cut = RenderComponent<AntDesign.Icon>(p => p.Add(x => x.Type, "home")
            .Add(x => x.AriaLabel, "Before").Add(x => x.Alt, "Old alt"));
        cut.SetParametersAndRender(p => p.Add(x => x.AriaLabel, "After").Add(x => x.Role, ""));
        Assert.Equal("After", cut.Find("span").GetAttribute("aria-label"));
        Assert.Equal("true", cut.Find("span").GetAttribute("aria-hidden"));
        Assert.False(cut.Find("span").HasAttribute("role"));
        Assert.False(cut.Find("span").HasAttribute("alt"));
        cut.SetParametersAndRender(p => p.Add(x => x.Role, "img").Add(x => x.Alt, "New alt"));
        Assert.Equal("img", cut.Find("span").GetAttribute("role"));
        Assert.Equal("New alt", cut.Find("span").GetAttribute("alt"));
        Assert.False(cut.Find("span").HasAttribute("aria-hidden"));
    }

    [Fact]
    public void Named_icons_use_the_icon_name_as_the_default_accessible_name()
    {
        var cut = RenderComponent<AntDesign.Icon>(p => p.Add(x => x.Type, "Smile"));
        Assert.Equal("smile", cut.Find("span").GetAttribute("aria-label"));
        Assert.Null(cut.Find("span").GetAttribute("id"));

        cut.SetParametersAndRender(p => p.Add(x => x.AriaLabel, "Friendly face"));
        Assert.Equal("Friendly face", cut.Find("span").GetAttribute("aria-label"));
    }

    [Fact]
    public void Iconfont_only_renders_an_accessible_name_when_one_is_explicit()
    {
        var cut = RenderComponent<AntDesign.IconFont>(p => p.Add(x => x.Type, "icon-twitter"));
        Assert.False(cut.Find("span").HasAttribute("aria-label"));

        cut.SetParametersAndRender(p => p.Add(x => x.AriaLabel, "Twitter"));
        Assert.Equal("Twitter", cut.Find("span").GetAttribute("aria-label"));
    }

    [Fact]
    public void Explicit_icon_id_is_preserved()
    {
        var cut = RenderComponent<AntDesign.Icon>(p => p.Add(x => x.Type, "Smile").Add(x => x.Id, "custom-icon-id"));

        Assert.Equal("custom-icon-id", cut.Find("span").GetAttribute("id"));
    }

    [Fact]
    public void A_click_callback_added_after_initial_render_is_registered_with_the_React_tabindex_default()
    {
        var clicks = 0;
        var cut = RenderComponent<AntDesign.Icon>(p => p.Add(x => x.Type, "home"));
        Assert.Null(cut.Find("span").GetAttribute("tabindex"));
        var callback = EventCallback.Factory.Create<MouseEventArgs>(this, () => clicks++);
        cut.SetParametersAndRender(p => p.Add(x => x.OnClick, callback));
        cut.Find("span").Click();
        Assert.Equal(1, clicks);
        Assert.Equal("-1", cut.Find("span").GetAttribute("tabindex"));
        cut.SetParametersAndRender(p => p.Add(x => x.TabIndex, "0"));
        Assert.Equal("0", cut.Find("span").GetAttribute("tabindex"));
    }

    [Fact]
    public void An_unset_name_is_safe_and_can_be_supplied_later()
    {
        var cut = RenderComponent<AntDesign.Icon>();
        Assert.Empty(cut.FindAll("svg"));
        cut.SetParametersAndRender(p => p.Add(x => x.Type, "home"));
        Assert.Single(cut.FindAll("svg"));
    }
}
