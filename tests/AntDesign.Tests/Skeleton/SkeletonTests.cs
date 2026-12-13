using System.Collections.Generic;
using Bunit;
using Xunit;

namespace AntDesign.Tests.Skeleton;

public class SkeletonTests : AntDesignTestBase
{
    [Fact]
    public void Loading_and_avatar_changes_recompute_the_layout_and_release_children()
    {
        var cut = RenderComponent<AntDesign.Skeleton>(p => p.AddChildContent("<p>Loaded</p>"));
        Assert.Equal(3, cut.FindAll("li").Count);
        Assert.Contains("38%", cut.Find("h3").GetAttribute("style"));
        Assert.Contains("61%", cut.Find("li:last-child").GetAttribute("style"));
        cut.SetParametersAndRender(p => p.Add(x => x.Avatar, true).Add(x => x.Round, true));
        Assert.Single(cut.FindAll(".ant-skeleton-round .ant-skeleton-header > .ant-skeleton-avatar-lg"));
        Assert.Contains("50%", cut.Find(".ant-skeleton-section h3").GetAttribute("style"));
        Assert.Equal(2, cut.FindAll("li").Count);
        cut.SetParametersAndRender(p => p.Add(x => x.Loading, false));
        Assert.Empty(cut.FindAll(".ant-skeleton"));
        Assert.Equal("Loaded", cut.Find("p").TextContent);
    }

    [Fact]
    public void Element_maps_content_to_the_shape_and_preserves_numeric_avatar_size()
    {
        var cut = RenderComponent<SkeletonElement>(p => p.Add(x => x.Type, SkeletonElementType.Avatar)
            .Add(x => x.Size, "42").Add(x => x.ClassNames, new Dictionary<string, string> { ["content"] = "shape" })
            .AddChildContent("Custom node"));
        Assert.Contains("width:42px", cut.Find(".ant-skeleton-avatar-circle.shape").GetAttribute("style"));
        cut.SetParametersAndRender(p => p.Add(x => x.Type, SkeletonElementType.Node));
        Assert.Equal("Custom node", cut.Find(".ant-skeleton-node.shape").TextContent.Trim());
        cut.SetParametersAndRender(p => p.Add(x => x.Type, SkeletonElementType.Image));
        Assert.NotNull(cut.Find(".ant-skeleton-image.shape svg"));
    }
}
