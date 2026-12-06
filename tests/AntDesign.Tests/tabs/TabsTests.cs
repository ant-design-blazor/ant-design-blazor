// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using AntDesign.JsInterop;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using Moq;
using Xunit;

namespace AntDesign.Tests.Tabs
{
    public partial class TabsTests : AntDesignTestBase
    {
        private IRenderedComponent<AntDesign.Tabs> CreateTabs(Action<RenderTreeBuilder> childContent)
        {
            var jsRuntime = new Mock<IJSRuntime>();
            jsRuntime.Setup(u => u.InvokeAsync<HtmlElement>(JSInteropConstants.GetDomInfo, It.IsAny<object[]>()))
                .ReturnsAsync(new HtmlElement());
            jsRuntime.Setup(u => u.InvokeAsync<Dictionary<string, HtmlElement>>(JSInteropConstants.GetElementsDomInfo, It.IsAny<object[]>()))
                .ReturnsAsync(new Dictionary<string, HtmlElement>()
                {
                    ["1-nav-list"] = new HtmlElement() { ClientWidth = 45, ClientHeight = 45, },
                    ["1-nav-wrapper"] = new HtmlElement() { ClientWidth = 45, ClientHeight = 45, },
                    ["rc-tabs-2-tab-2"] = new HtmlElement() { ClientWidth = 45, ClientHeight = 45, },
                });

            Context.Services.AddScoped(_ => jsRuntime.Object);

            var cut = Context.RenderComponent<AntDesign.Tabs>(tabs => tabs
                .Add(x => x.DefaultActiveKey, "2")
                .Add(x => x.Id, "1")
                .Add(b => b.ChildContent, b => childContent(b))
            );

            return cut;
        }

        private static RenderFragment CreateTabPanel(string key, bool forceRender = false) => builder =>
        {
            RenderFragment childContent = contentBuilder => contentBuilder.AddContent(0, $"Content {key}");
            builder.OpenComponent<TabPane>(0);
            builder.AddAttribute(1, nameof(TabPane.Key), key);
            builder.AddAttribute(2, nameof(TabPane.Id), key);
            builder.AddAttribute(3, nameof(TabPane.Tab), $"Tab {key}");
            builder.AddAttribute(4, nameof(TabPane.ChildContent), childContent);
            builder.AddAttribute(5, nameof(TabPane.ForceRender), forceRender);
            builder.CloseComponent();
        };

        [Fact]
        public void Should_render_the_all_panes_when_ForceRender_is_true()
        {
            var cut = CreateTabs(p =>
            {
                var tabPane1 = CreateTabPanel("1", forceRender: true);
                var tabPane2 = CreateTabPanel("2", forceRender: true);

                tabPane1(p);
                tabPane2(p);
            });

            var renderedPanes = cut.FindAll(".ant-tabs-tabpane");

            Assert.Equal(2, renderedPanes.Count);
        }

        [Fact]
        public void Should_handle_missing_dictionary_keys_gracefully()
        {
            // Arrange: Setup JS runtime to return incomplete dictionary (missing required keys)
            var jsRuntime = new Mock<IJSRuntime>();
            jsRuntime.Setup(u => u.InvokeAsync<HtmlElement>(JSInteropConstants.GetDomInfo, It.IsAny<object[]>()))
                .ReturnsAsync(new HtmlElement());
            
            // Return dictionary without the required nav-list and nav-wrapper keys
            jsRuntime.Setup(u => u.InvokeAsync<Dictionary<string, HtmlElement>>(JSInteropConstants.GetElementsDomInfo, It.IsAny<object[]>()))
                .ReturnsAsync(new Dictionary<string, HtmlElement>()
                {
                    ["some-other-key"] = new HtmlElement() { ClientWidth = 45, ClientHeight = 45, },
                    // Missing: "1-nav-list" and "1-nav-wrapper" keys
                });

            Context.Services.AddScoped(_ => jsRuntime.Object);

            // Act: This should not throw an exception even with missing keys
            var cut = Context.RenderComponent<AntDesign.Tabs>(tabs => tabs
                .Add(x => x.DefaultActiveKey, "2")
                .Add(x => x.Id, "1")
                .Add(b => b.ChildContent, b =>
                {
                    var tabPane1 = CreateTabPanel("1");
                    var tabPane2 = CreateTabPanel("2");
                    tabPane1(b);
                    tabPane2(b);
                })
            );

            // Assert: Component should render successfully without throwing
            Assert.NotNull(cut);
            var tabsElement = cut.Find(".ant-tabs");
            Assert.NotNull(tabsElement);
            
            // Verify that tabs are still rendered despite missing dictionary keys
            var tabButtons = cut.FindAll(".ant-tabs-tab");
            Assert.Equal(2, tabButtons.Count);
        }

        [Fact]
        public void Should_handle_null_dictionary_gracefully()
        {
            // Arrange: Setup JS runtime to return null dictionary
            var jsRuntime = new Mock<IJSRuntime>();
            jsRuntime.Setup(u => u.InvokeAsync<HtmlElement>(JSInteropConstants.GetDomInfo, It.IsAny<object[]>()))
                .ReturnsAsync(new HtmlElement());
            
            // Return null dictionary
            jsRuntime.Setup(u => u.InvokeAsync<Dictionary<string, HtmlElement>>(JSInteropConstants.GetElementsDomInfo, It.IsAny<object[]>()))
                .ReturnsAsync((Dictionary<string, HtmlElement>)null);

            Context.Services.AddScoped(_ => jsRuntime.Object);

            // Act: This should not throw an exception even with null dictionary
            var cut = Context.RenderComponent<AntDesign.Tabs>(tabs => tabs
                .Add(x => x.DefaultActiveKey, "2")
                .Add(x => x.Id, "1")
                .Add(b => b.ChildContent, b =>
                {
                    var tabPane1 = CreateTabPanel("1");
                    var tabPane2 = CreateTabPanel("2");
                    tabPane1(b);
                    tabPane2(b);
                })
            );

            // Assert: Component should render successfully without throwing
            Assert.NotNull(cut);
            var tabsElement = cut.Find(".ant-tabs");
            Assert.NotNull(tabsElement);
        }
    }
}
