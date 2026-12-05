using AntDesign;
using Bunit;
using FluentAssertions;
using Xunit;

namespace AntDesign.Tests.Collapse
{
    public class CollapseTests : AntDesignTestBase
    {
        [Theory]
        [InlineData(CollapseSize.Small, "ant-collapse-small")]
        [InlineData(CollapseSize.Medium, null)]
        [InlineData(CollapseSize.Large, "ant-collapse-large")]
        public void Renders_size_class(CollapseSize size, string expectedClass)
        {
            var cut = RenderComponent<AntDesign.Collapse>(parameters => parameters.Add(x => x.Size, size));
            var classes = cut.Find(".ant-collapse").ClassList;

            if (expectedClass is null)
            {
                classes.Should().NotContain("ant-collapse-small");
                classes.Should().NotContain("ant-collapse-large");
            }
            else
            {
                classes.Should().Contain(expectedClass);
            }
        }

        [Fact]
        public void Renders_ghost_class()
        {
            var cut = RenderComponent<AntDesign.Collapse>(parameters => parameters.Add(x => x.Ghost, true));

            cut.Find(".ant-collapse").ClassList.Should().Contain("ant-collapse-ghost");
        }

        [Fact]
        public void Renders_end_expand_icon_placement()
        {
            var cut = RenderComponent<AntDesign.Collapse>(parameters => parameters
                .Add(x => x.ExpandIconPlacement, CollapseExpandIconPlacement.End));

            cut.Find(".ant-collapse").ClassList.Should().Contain("ant-collapse-icon-placement-end");
        }
    }
}
