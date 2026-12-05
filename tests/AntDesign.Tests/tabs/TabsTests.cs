// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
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
        private IRenderedComponent<AntDesign.Tabs> CreateTabs(
            Action<RenderTreeBuilder> childContent,
            int listWidth = 45,
            int wrapperWidth = 45,
            int listHeight = 45,
            int wrapperHeight = 45,
            TabPosition tabPosition = TabPosition.Top,
            Action<TabsScrollInfo>? onTabScroll = null)
        {
            var jsRuntime = new Mock<IJSRuntime>();
            jsRuntime.Setup(u => u.InvokeAsync<HtmlElement>(JSInteropConstants.GetDomInfo, It.IsAny<object[]>()))
                .ReturnsAsync(new HtmlElement());
            jsRuntime.Setup(u => u.InvokeAsync<Dictionary<string, HtmlElement>>(JSInteropConstants.GetElementsDomInfo, It.IsAny<object[]>()))
                .ReturnsAsync(new Dictionary<string, HtmlElement>()
                {
                    ["1-nav-list"] = new HtmlElement() { ClientWidth = listWidth, ClientHeight = listHeight, },
                    ["1-nav-wrapper"] = new HtmlElement() { ClientWidth = wrapperWidth, ClientHeight = wrapperHeight, },
                    ["rc-tabs-2-tab-2"] = new HtmlElement() { ClientWidth = 45, ClientHeight = 45, },
                });

            Context.Services.AddScoped(_ => jsRuntime.Object);

            var cut = Context.RenderComponent<AntDesign.Tabs>(tabs => tabs
                .Add(x => x.DefaultActiveKey, "2")
                .Add(x => x.Id, "1")
                .Add(x => x.TabPosition, tabPosition)
                .Add(b => b.ChildContent, b => childContent(b))
            );

            if (onTabScroll != null)
            {
                cut.SetParametersAndRender(parameters => parameters
                    .Add(x => x.OnTabScroll, EventCallback.Factory.Create<TabsScrollInfo>(this, onTabScroll)));
            }

            return cut;
        }

        private static RenderFragment CreateTabPanel(string key, Action<ComponentParameterCollectionBuilder<TabPane>>? configure = null)
        {
            var tabPane1Builder = new ComponentParameterCollectionBuilder<TabPane>()
                .Add(x => x.Key, key)
                .Add(x => x.Id, key)
                .Add(x => x.Tab, $"Tab {key}")
                .Add(x => x.ChildContent, $"Content {key}".ToRenderFragment());

            configure?.Invoke(tabPane1Builder);

            return tabPane1Builder.Build().ToRenderFragment<TabPane>();
        }

        [Fact]
        public void Should_render_the_all_panes_when_ForceRender_is_true()
        {
            var cut = CreateTabs(p =>
            {
                var tabPane1 = CreateTabPanel("1", x => x.Add(y => y.ForceRender, true));
                var tabPane2 = CreateTabPanel("2", x => x.Add(y => y.ForceRender, true));

                tabPane1(p);
                tabPane2(p);
            });

            var renderedPanes = cut.FindAll(".ant-tabs-tabpane");

            Assert.Equal(2, renderedPanes.Count);
        }

        [Fact]
        public void Should_not_activate_a_disabled_tab()
        {
            var cut = CreateTabs(p =>
            {
                CreateTabPanel("2")(p);
                CreateTabPanel("3", x => x.Add(y => y.Disabled, true))(p);
            });

            cut.Find(".ant-tabs-tab-disabled").Click();

            Assert.Equal(1, cut.FindAll(".ant-tabs-tab-active").Count);
            Assert.Contains("ant-tabs-tab-disabled", cut.Find(".ant-tabs-tab-disabled").ClassList);
        }

        [Fact]
        public void Overflow_trigger_keeps_dropdown_class_after_tabs_rerender()
        {
            var cut = CreateTabs(p =>
            {
                CreateTabPanel("1")(p);
                CreateTabPanel("2")(p);
            });

            Assert.Contains("ant-dropdown-trigger", cut.Find(".ant-tabs-nav-operations").ClassList);

            cut.Render();

            Assert.Contains("ant-dropdown-trigger", cut.Find(".ant-tabs-nav-operations").ClassList);
        }

        [Theory]
        [InlineData(TabPosition.Top, "left", "right")]
        [InlineData(TabPosition.Left, "top", "bottom")]
        public async Task OnTabScroll_reports_scroll_direction_only_when_offset_changes(
            TabPosition placement,
            string forwardDirection,
            string backwardDirection)
        {
            var directions = new List<string>();
            var cut = CreateTabs(p =>
            {
                CreateTabPanel("1")(p);
                CreateTabPanel("2")(p);
            }, listWidth: 200, wrapperWidth: 100, listHeight: 200, wrapperHeight: 100,
                tabPosition: placement, onTabScroll: info => directions.Add(info.Direction));

            await cut.InvokeAsync(() => cut.Instance.OnWheel("{\"wheelDelta\":-1}"));
            await cut.InvokeAsync(() => cut.Instance.OnWheel("{\"wheelDelta\":1}"));
            await cut.InvokeAsync(() => cut.Instance.OnWheel("{\"wheelDelta\":1}"));

            Assert.Equal(new[] { forwardDirection, backwardDirection }, directions);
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
