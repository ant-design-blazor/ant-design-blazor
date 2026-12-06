using Bunit;
using Xunit;

namespace AntDesign.Tests.Flex;

public sealed class FlexTests : AntDesignTestBase
{
    [Fact]
    public void Enum_gap_and_wrap_use_only_their_semantic_classes()
    {
        var cut = Context.RenderComponent<AntDesign.Flex>(parameters => parameters
            .Add(component => component.Gap, FlexGap.Small)
            .Add(component => component.Wrap, FlexWrap.Wrap)
            .AddChildContent("buttons"));

        var root = cut.Find("div");
        Assert.Equal("ant-flex ant-flex-wrap-wrap ant-flex-gap-small", root.GetAttribute("class"));
        Assert.False(root.HasAttribute("style"));
    }

    [Fact]
    public void Vertical_default_alignment_uses_stretch_without_a_normal_alignment_class()
    {
        var cut = Context.RenderComponent<AntDesign.Flex>(parameters => parameters
            .Add(component => component.Direction, FlexDirection.Vertical)
            .AddChildContent("content"));

        Assert.Equal("ant-flex ant-flex-align-stretch ant-flex-vertical", cut.Find("div").GetAttribute("class"));
    }

    [Fact]
    public void React_compatible_orientation_controls_direction_and_takes_precedence()
    {
        var cut = Context.RenderComponent<AntDesign.Flex>(parameters => parameters
            .Add(component => component.Direction, FlexDirection.Horizontal)
            .Add(component => component.Orientation, FlexDirection.Vertical)
            .AddChildContent("content"));

        Assert.Equal("ant-flex ant-flex-align-stretch ant-flex-vertical", cut.Find("div").GetAttribute("class"));
    }

    [Theory]
    [InlineData(FlexGap.Middle)]
    [InlineData(FlexGap.Medium)]
    public void Middle_and_medium_gaps_use_compatible_gap_classes(FlexGap gap)
    {
        var cut = Context.RenderComponent<AntDesign.Flex>(parameters => parameters
            .Add(component => component.Gap, gap)
            .AddChildContent("content"));

        var suffix = gap == FlexGap.Middle ? "middle" : "medium";
        Assert.Equal($"ant-flex ant-flex-gap-{suffix}", cut.Find("div").GetAttribute("class"));
    }

    [Theory]
    [InlineData(true, "ant-flex ant-flex-wrap-wrap")]
    [InlineData(false, "ant-flex")]
    public void Boolean_wrap_matches_the_react_boolean_shorthand(bool wrap, string expectedClass)
    {
        var cut = Context.RenderComponent<AntDesign.Flex>(parameters => parameters
            .Add(component => component.Wrap, wrap)
            .AddChildContent("content"));

        var root = cut.Find("div");
        Assert.Equal(expectedClass, root.GetAttribute("class"));
        Assert.False(root.HasAttribute("style"));
    }

    [Fact]
    public void Numeric_gap_is_rendered_as_css_length()
    {
        var cut = Context.RenderComponent<AntDesign.Flex>(parameters => parameters
            .Add(component => component.Gap, 12d)
            .AddChildContent("content"));

        Assert.Equal("gap: 12px;", cut.Find("div").GetAttribute("style"));
    }

    [Theory]
    [InlineData("1 1 auto", "flex: 1 1 auto;")]
    [InlineData(2d, "flex: 2;")]
    public void React_flex_shorthand_accepts_string_and_number(object value, string expectedStyle)
    {
        var cut = Context.RenderComponent<AntDesign.Flex>(parameters => parameters
            .Add(component => component.FlexValue, value)
            .Add(component => component.FlexCss, "0 1 50%")
            .AddChildContent("content"));

        Assert.Equal(expectedStyle, cut.Find("div").GetAttribute("style"));
    }

    [Fact]
    public void Root_class_name_is_merged_with_the_existing_class()
    {
        var cut = Context.RenderComponent<AntDesign.Flex>(parameters => parameters
            .Add(component => component.Class, "custom-class")
            .Add(component => component.RootClassName, "react-root-class")
            .AddChildContent("content"));

        Assert.Equal("ant-flex custom-class react-root-class", cut.Find("div").GetAttribute("class"));
    }

    [Fact]
    public void Flex_css_remains_a_legacy_fallback()
    {
        var cut = Context.RenderComponent<AntDesign.Flex>(parameters => parameters
            .Add(component => component.FlexCss, "0 1 50%")
            .AddChildContent("content"));

        Assert.Equal("flex: 0 1 50%;", cut.Find("div").GetAttribute("style"));
    }
}
