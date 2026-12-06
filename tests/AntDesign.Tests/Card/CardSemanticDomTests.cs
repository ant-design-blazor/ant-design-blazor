// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using Bunit;
using OneOf;
using Xunit;
using Microsoft.AspNetCore.Components;

namespace AntDesign.Tests.Card
{
    public class CardSemanticDomTests : AntDesignTestBase
    {
        [Fact]
        public void Semantic_maps_apply_to_card_slots_and_root_class()
        {
            var classNames = new Dictionary<string, string>
            {
                ["root"] = "custom-root",
                ["header"] = "custom-header",
                ["title"] = "custom-title",
                ["body"] = "custom-body",
            };
            var styles = new Dictionary<string, Dictionary<string, string>>
            {
                ["header"] = new() { ["color"] = "red" },
                ["body"] = new() { ["padding"] = "4px" },
            };

            var cut = Context.RenderComponent<AntDesign.Card>(parameters => parameters
                .Add(x => x.Title, "Semantic card")
                .Add(x => x.RootClassName, "page-card")
                .Add(x => x.ClassNames, (OneOf<Dictionary<string, string>, System.Func<CardSemanticContext, Dictionary<string, string>>>)classNames)
                .Add(x => x.Styles, (OneOf<Dictionary<string, Dictionary<string, string>>, System.Func<CardSemanticContext, Dictionary<string, Dictionary<string, string>>>>)styles)
                .AddChildContent("Body content"));

            Assert.Contains("page-card", cut.Find(".ant-card").ClassName);
            Assert.Contains("custom-root", cut.Find(".ant-card").ClassName);
            Assert.Contains("custom-header", cut.Find(".ant-card-head").ClassName);
            Assert.Contains("custom-title", cut.Find(".ant-card-head-title").ClassName);
            Assert.Contains("custom-body", cut.Find(".ant-card-body").ClassName);
            Assert.Equal("color: red;", cut.Find(".ant-card-head").GetAttribute("style"));
            Assert.Equal("padding: 4px;", cut.Find(".ant-card-body").GetAttribute("style"));
        }

        [Fact]
        public void Semantic_callbacks_receive_current_card_parameters()
        {
            var cut = Context.RenderComponent<AntDesign.Card>(parameters => parameters
                .Add(x => x.Title, "Callback title")
                .Add(x => x.ClassNames, (OneOf<Dictionary<string, string>, System.Func<CardSemanticContext, Dictionary<string, string>>>)((context) =>
                {
                    Assert.Equal("Callback title", context.Props.Title);
                    return new Dictionary<string, string> { ["title"] = "callback-title" };
                }))
                .AddChildContent("Body content"));

            Assert.Contains("callback-title", cut.Find(".ant-card-head-title").ClassName);
        }

        [Fact]
        public void Card_grid_is_hoverable_by_default()
        {
            var cut = Context.RenderComponent<AntDesign.CardGrid>();

            Assert.Contains("ant-card-hoverable", cut.Find(".ant-card-grid").ClassName);
        }

        [Fact]
        public void Card_tab_list_renders_tabs_and_reports_active_key_changes()
        {
            JSInterop.Mode = JSRuntimeMode.Loose;
            var changedKey = (string)null;
            var cut = Context.RenderComponent<AntDesign.Card>(parameters => parameters
                .Add(x => x.Title, "Card with tabs")
                .Add(x => x.TabList, new List<CardTabListItem>
                {
                    new() { Key = "article", Title = "Article", Closable = false },
                    new() { Key = "app", Title = "App" },
                })
                .Add(x => x.DefaultActiveTabKey, "article")
                .Add(x => x.OnTabChange, EventCallback.Factory.Create<string>(this, key => changedKey = key))
                .AddChildContent("Card body"));

            var tabs = cut.FindAll(".ant-card-head-tabs .ant-tabs-tab");
            Assert.True(tabs.Count == 2, cut.Markup);
            Assert.Contains("ant-tabs-tab-active", tabs[0].ClassName);
            Assert.False(cut.FindComponents<AntDesign.TabPane>()[0].Instance.Closable);

            tabs[1].Click();

            Assert.Equal("app", changedKey);
            Assert.Contains("ant-tabs-tab-active", cut.FindAll(".ant-card-head-tabs .ant-tabs-tab")[1].ClassName);
        }

        [Fact]
        public void Card_tab_list_preserves_empty_string_keys()
        {
            JSInterop.Mode = JSRuntimeMode.Loose;
            var cut = Context.RenderComponent<AntDesign.Card>(parameters => parameters
                .Add(x => x.TabList, new List<CardTabListItem>
                {
                    new() { Key = "", Title = "Empty key" },
                    new() { Key = "valid", Title = "Valid key" },
                }));

            Assert.Equal(2, cut.FindAll(".ant-card-head-tabs .ant-tabs-tab").Count);
        }

        [Fact]
        public void Tab_props_can_override_the_card_inferred_tab_size_and_type()
        {
            JSInterop.Mode = JSRuntimeMode.Loose;
            var cut = Context.RenderComponent<AntDesign.Card>(parameters => parameters
                .Add(x => x.Size, CardSize.Small)
                .Add(x => x.TabList, new List<CardTabListItem> { new() { Key = "one", Title = "One" } })
                .Add(x => x.TabProps, new Dictionary<string, object>
                {
                    [nameof(AntDesign.Tabs.Size)] = TabSize.Default,
                    [nameof(AntDesign.Tabs.Type)] = TabType.Card,
                }));

            var tabs = cut.FindComponent<AntDesign.Tabs>().Instance;
            Assert.Equal(TabSize.Default, tabs.Size);
            Assert.Equal(TabType.Card, tabs.Type);
        }

        [Fact]
        public void Semantic_style_maps_convert_camel_case_properties()
        {
            var styles = new Dictionary<string, Dictionary<string, string>>
            {
                ["body"] = new() { ["borderTop"] = "2px solid #91caff" },
            };
            var cut = Context.RenderComponent<AntDesign.Card>(parameters => parameters
                .Add(x => x.Styles, (OneOf<Dictionary<string, Dictionary<string, string>>, System.Func<CardSemanticContext, Dictionary<string, Dictionary<string, string>>>>)styles)
                .AddChildContent("Body content"));

            Assert.Equal("border-top: 2px solid #91caff;", cut.Find(".ant-card-body").GetAttribute("style"));
        }

        [Fact]
        public void Card_meta_semantic_nodes_match_react_slots_and_wrap_description()
        {
            var classNames = new Dictionary<string, string>
            {
                ["root"] = "meta-root-custom",
                ["section"] = "meta-section-custom",
                ["avatar"] = "meta-avatar-custom",
                ["title"] = "meta-title-custom",
                ["description"] = "meta-description-custom",
            };
            var styles = new Dictionary<string, Dictionary<string, string>>
            {
                ["description"] = new() { ["color"] = "#888" },
            };

            var cut = Context.RenderComponent<AntDesign.CardMeta>(parameters => parameters
                .Add(x => x.Title, "Meta title")
                .Add(x => x.Description, "Meta description")
                .Add(x => x.Avatar, "/avatar.png")
                .Add(x => x.ClassNames, (OneOf<Dictionary<string, string>, System.Func<CardMetaSemanticContext, Dictionary<string, string>>>)classNames)
                .Add(x => x.Styles, (OneOf<Dictionary<string, Dictionary<string, string>>, System.Func<CardMetaSemanticContext, Dictionary<string, Dictionary<string, string>>>>)styles));

            Assert.Contains("meta-root-custom", cut.Find(".ant-card-meta").ClassName);
            Assert.Contains("meta-section-custom", cut.Find(".ant-card-meta-detail").ClassName);
            Assert.Contains("meta-avatar-custom", cut.Find(".ant-card-meta-avatar").ClassName);
            Assert.Contains("meta-title-custom", cut.Find(".ant-card-meta-title").ClassName);
            Assert.Contains("meta-description-custom", cut.Find(".ant-card-meta-description").ClassName);
            Assert.Equal("color: #888;", cut.Find(".ant-card-meta-description").GetAttribute("style"));
            Assert.Equal("Meta description", cut.Find(".ant-card-meta-description").TextContent.Trim());
        }
    }
}
