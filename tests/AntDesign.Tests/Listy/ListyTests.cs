using System.Collections.Generic;
using AntDesign;
using AntDesign.Tests;
using Bunit;
using Microsoft.AspNetCore.Components;
using OneOf;
using Xunit;

namespace AntDesign.Tests.Listy
{
    public class ListyTests : AntDesignTestBase
    {
        [Fact]
        public void Renders_items_with_default_row_keys_and_item_semantics()
        {
            var items = new[] { "Alpha", "Beta" };
            RenderFragment<string> itemRender = item => builder => builder.AddContent(0, item);
            var cut = Context.RenderComponent<AntDesign.Listy<string>>(parameters => parameters
                .Add(x => x.Items, items)
                .Add(x => x.ItemRender, itemRender));

            var rows = cut.FindAll(".ant-listy-item");
            Assert.Equal(2, rows.Count);
            Assert.Equal("Alpha", rows[0].TextContent);
            Assert.Equal("0", rows[0].GetAttribute("data-listy-key"));
            Assert.Equal("1", rows[1].GetAttribute("data-listy-key"));
        }

        [Fact]
        public void Groups_items_and_applies_semantic_classes_and_styles()
        {
            var classNames = new Dictionary<string, string> { ["root"] = "custom-root", ["item"] = "custom-item", ["groupHeader"] = "custom-group" };
            var styles = new Dictionary<string, Dictionary<string, string>> { ["groupHeader"] = new() { ["color"] = "red" } };
            RenderFragment<string> itemRender = item => builder => builder.AddContent(0, item);
            var cut = Context.RenderComponent<AntDesign.Listy<string>>(parameters => parameters
                .Add(x => x.Items, new[] { "A-one", "A-two", "B-one" })
                .Add(x => x.ItemRender, itemRender)
                .Add(x => x.Group, new ListyGroupOptions<string> { KeySelector = item => item.Substring(0, 1) })
                .Add(x => x.ClassNames, (OneOf<Dictionary<string, string>, System.Func<ListySemanticContext<string>, Dictionary<string, string>>>)classNames)
                .Add(x => x.Styles, (OneOf<Dictionary<string, Dictionary<string, string>>, System.Func<ListySemanticContext<string>, Dictionary<string, Dictionary<string, string>>>>)styles));

            Assert.Contains("custom-root", cut.Find(".ant-listy").ClassName);
            Assert.Equal(2, cut.FindAll(".ant-listy-group-header").Count);
            Assert.Equal("A", cut.FindAll(".ant-listy-group-header")[0].TextContent);
            Assert.Contains("custom-group", cut.FindAll(".ant-listy-group-header")[0].ClassName);
            Assert.Equal("color: red;", cut.FindAll(".ant-listy-group-header")[0].GetAttribute("style"));
            Assert.Equal(3, cut.FindAll(".ant-listy-item").Count);
            Assert.Contains("custom-item", cut.Find(".ant-listy-item").ClassName);
        }
    }
}
