using System.Linq;
using Bunit;
using Xunit;

namespace AntDesign.Tests.Docs;

public sealed class SpaceDemoParityTests : DocumentationTestBase
{
    [Fact]
    public void Vertical_demo_matches_React_item_count_spacing_and_card_size()
    {
        var cut = RenderComponent<AntDesign.Docs.Demos.Components.Space.demo.Vertical>();

        var space = cut.Find(".ant-space.ant-space-vertical");
        Assert.Contains("ant-space-gap-row-medium", space.ClassList);
        Assert.Equal("display:flex;", space.GetAttribute("style"));
        Assert.Equal(3, space.QuerySelectorAll(":scope > .ant-space-item").Length);
        Assert.Equal(3, cut.FindAll(".ant-card.ant-card-small").Count);
        Assert.All(cut.FindAll(".ant-card"), card => Assert.Null(card.GetAttribute("style")));
        Assert.All(cut.FindAll(".ant-card-body"), body =>
            Assert.Equal(2, body.QuerySelectorAll("p").Length));
    }

    [Fact]
    public void Align_demo_uses_Flex_and_all_five_React_alignment_modes()
    {
        var cut = RenderComponent<AntDesign.Docs.Demos.Components.Space.demo.Align>();

        Assert.NotNull(cut.Find(".ant-flex.ant-flex-wrap-wrap.ant-flex-align-flex-start"));
        var blocks = cut.FindAll(".space-align-block");
        Assert.Equal(5, blocks.Count);
        Assert.Equal(new[] { "center", "start", "end", "baseline", "stretch" },
            blocks.Select(block => block.QuerySelector(".ant-space")!.ClassList
                .First(className => className.StartsWith("ant-space-align-", System.StringComparison.Ordinal))
                .Replace("ant-space-align-", string.Empty, System.StringComparison.Ordinal)));
        Assert.All(blocks, block => Assert.Equal(3, block.QuerySelectorAll(".ant-space-item").Length));
    }
}
