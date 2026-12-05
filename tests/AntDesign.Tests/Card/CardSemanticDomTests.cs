// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using Bunit;
using OneOf;
using Xunit;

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
    }
}
