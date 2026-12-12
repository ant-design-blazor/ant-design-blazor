using System.Collections.Generic;
using Bunit;
using Xunit;

namespace AntDesign.Tests.Docs;

public sealed class DescriptionsSemanticTests : DocumentationTestBase
{
    [Theory]
    [InlineData(DescriptionsLayout.Horizontal, false)]
    [InlineData(DescriptionsLayout.Horizontal, true)]
    [InlineData(DescriptionsLayout.Vertical, false)]
    [InlineData(DescriptionsLayout.Vertical, true)]
    public void Applies_semantic_classes_and_styles_to_all_six_slots(DescriptionsLayout layout, bool bordered)
    {
        var classes = new Dictionary<string, string>();
        var styles = new Dictionary<string, string>();
        foreach (var name in new[] { "root", "header", "title", "extra", "label", "content" })
        {
            classes[name] = "custom-" + name;
            styles[name] = "color:blue";
        }

        var cut = RenderComponent<Descriptions>(parameters => parameters
            .Add(x => x.Title, "Details")
            .Add(x => x.Extra, "Edit")
            .Add(x => x.Bordered, bordered)
            .Add(x => x.Layout, layout)
            .Add(x => x.ClassNames, classes)
            .Add(x => x.Styles, styles)
            .AddChildContent<DescriptionsItem>(item => item
                .Add(x => x.Title, "Name")
                .Add(x => x.ContentStyle, "color:red")
                .AddChildContent("Ant Design")));

        foreach (var name in classes.Values)
            Assert.Contains("color:blue", cut.Find("." + name).GetAttribute("style"));
        Assert.Equal("Edit", cut.Find(".ant-descriptions-header .ant-descriptions-extra").TextContent);
        Assert.Equal("color:blue;color:red", cut.Find(".ant-descriptions-item-content").GetAttribute("style"));
        Assert.Equal("Name", cut.Find(".ant-descriptions-item-label").TextContent.Trim());
    }
}
