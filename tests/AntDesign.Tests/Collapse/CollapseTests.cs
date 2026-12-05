using AntDesign;
using Bunit;
using FluentAssertions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using OneOf;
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

        [Fact]
        public void Renders_data_items_and_lazily_mounts_body()
        {
            var item = new CollapsePanelItem
            {
                Key = 1,
                Label = Content("Data panel"),
                Children = Content("Lazy body")
            };
            var cut = RenderComponent<AntDesign.Collapse>(parameters => parameters
                .Add(x => x.Items, new[] { item }));

            cut.Find(".ant-collapse-header").TextContent.Should().Contain("Data panel");
            cut.Markup.Should().NotContain("Lazy body");

            cut.Find(".ant-collapse-header").Click();

            cut.Markup.Should().Contain("Lazy body");
        }

        [Fact]
        public void Destroy_on_hidden_unmounts_content_when_closed()
        {
            var item = new CollapsePanelItem
            {
                Key = "one",
                Label = Content("Data panel"),
                Children = Content("Unmounted body")
            };
            var cut = RenderComponent<AntDesign.Collapse>(parameters => parameters
                .Add(x => x.DestroyOnHidden, true)
                .Add(x => x.DefaultActiveKey, new[] { "one" })
                .Add(x => x.Items, new[] { item }));

            cut.Markup.Should().Contain("Unmounted body");
            cut.Find(".ant-collapse-header").Click();
            cut.Markup.Should().NotContain("Unmounted body");
        }

        [Fact]
        public void Item_semantic_classes_and_styles_are_applied_to_header_and_body()
        {
            var item = new CollapsePanelItem
            {
                Key = "styled",
                Label = Content("Styled panel"),
                Children = Content("Styled body"),
                ClassNames = new System.Collections.Generic.Dictionary<string, string>
                {
                    ["header"] = "item-header",
                    ["body"] = "item-body"
                },
                Styles = new System.Collections.Generic.Dictionary<string, System.Collections.Generic.Dictionary<string, string>>
                {
                    ["header"] = new() { ["backgroundColor"] = "red" }
                }
            };
            var cut = RenderComponent<AntDesign.Collapse>(parameters => parameters
                .Add(x => x.DefaultActiveKey, new[] { "styled" })
                .Add(x => x.Items, new[] { item }));

            cut.Find(".ant-collapse-header").ClassList.Should().Contain("item-header");
            cut.Find(".ant-collapse-header").GetAttribute("style").Should().Contain("background-color: red;");
            cut.Find(".ant-collapse-content-box").ClassList.Should().Contain("item-body");
        }

        [Fact]
        public void Force_render_mounts_inactive_panel_body()
        {
            var item = new CollapsePanelItem
            {
                Key = "forced",
                Label = Content("Forced panel"),
                Children = Content("Forced body"),
                ForceRender = true
            };
            var cut = RenderComponent<AntDesign.Collapse>(parameters => parameters
                .Add(x => x.Items, new[] { item }));

            cut.Markup.Should().Contain("Forced body");
        }

        [Fact]
        public void Semantic_maps_apply_to_root_and_panel_slots()
        {
            var classes = new System.Collections.Generic.Dictionary<string, string>
            {
                ["root"] = "custom-root",
                ["header"] = "custom-header",
                ["icon"] = "custom-icon",
                ["title"] = "custom-title",
                ["body"] = "custom-body"
            };
            var styles = new System.Collections.Generic.Dictionary<string, System.Collections.Generic.Dictionary<string, string>>
            {
                ["root"] = new() { ["backgroundColor"] = "pink" },
                ["body"] = new() { ["paddingInline"] = "8px" }
            };
            var cut = RenderComponent<AntDesign.Collapse>(parameters => parameters
                .Add(x => x.ClassNames, (OneOf<System.Collections.Generic.Dictionary<string, string>, System.Func<CollapseSemanticContext, System.Collections.Generic.Dictionary<string, string>>>)classes)
                .Add(x => x.Styles, (OneOf<System.Collections.Generic.Dictionary<string, System.Collections.Generic.Dictionary<string, string>>, System.Func<CollapseSemanticContext, System.Collections.Generic.Dictionary<string, System.Collections.Generic.Dictionary<string, string>>>>)styles)
                .AddChildContent<Panel>(panel => panel
                    .Add(x => x.Key, "semantic")
                    .Add(x => x.Header, "Semantic title")
                    .Add(x => x.Active, true)
                    .Add(x => x.ChildContent, Content("Semantic body"))));

            cut.Find(".ant-collapse").ClassList.Should().Contain("custom-root");
            cut.Find(".ant-collapse").GetAttribute("style").Should().Contain("background-color: pink;");
            cut.Find(".ant-collapse-header").ClassList.Should().Contain("custom-header");
            cut.Find(".ant-collapse-expand-icon").ClassList.Should().Contain("custom-icon");
            cut.Find(".ant-collapse-header-text").ClassList.Should().Contain("custom-title");
            cut.Find(".ant-collapse-content-box").ClassList.Should().Contain("custom-body");
            cut.Find(".ant-collapse-content-box").GetAttribute("style").Should().Contain("padding-inline: 8px;");
        }

        [Fact]
        public void Icon_collapsible_uses_only_the_expand_icon_as_trigger()
        {
            var item = new CollapsePanelItem
            {
                Key = "icon-trigger",
                Label = Content("Icon trigger"),
                Children = Content("Icon-trigger body"),
                Collapsible = CollapseCollapsible.Icon
            };
            var cut = RenderComponent<AntDesign.Collapse>(parameters => parameters
                .Add(x => x.Items, new[] { item }));

            cut.Find(".ant-collapse-header").Click();
            cut.Markup.Should().NotContain("Icon-trigger body");

            cut.Find(".ant-collapse-expand-icon").Click();
            cut.Markup.Should().Contain("Icon-trigger body");
        }

        [Fact]
        public void Disabled_collapsible_does_not_toggle_from_header_or_icon()
        {
            var item = new CollapsePanelItem
            {
                Key = "disabled-trigger",
                Label = Content("Disabled trigger"),
                Children = Content("Disabled-trigger body"),
                Collapsible = CollapseCollapsible.Disabled
            };
            var cut = RenderComponent<AntDesign.Collapse>(parameters => parameters
                .Add(x => x.Items, new[] { item }));

            cut.Find(".ant-collapse-header").Click();
            cut.Find(".ant-collapse-expand-icon").Click();

            cut.Markup.Should().NotContain("Disabled-trigger body");
        }

        private static RenderFragment Content(string value) => builder => builder.AddContent(0, value);
    }
}
