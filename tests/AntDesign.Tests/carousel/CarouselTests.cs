// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;
using Xunit;

namespace AntDesign.Tests.Carousel
{
    public class CarouselTests : AntDesignTestBase
    {
        [Fact]
        public void Slick_container_uses_the_configured_direction()
        {
            JSInterop.Mode = Bunit.JSRuntimeMode.Loose;
            JSInterop.Setup<AntDesign.JsInterop.DomRect>(AntDesign.JSInteropConstants.GetBoundingClientRect, _ => true)
                .SetResult(new AntDesign.JsInterop.DomRect());

            var cut = RenderComponent<AntDesign.ConfigProvider>(parameters => parameters
                .Add(provider => provider.Direction, "RTL")
                .AddChildContent<AntDesign.Carousel>(carousel => carousel
                    .AddChildContent<AntDesign.CarouselSlick>(slide => slide.AddChildContent("Slide"))));

            Assert.Equal("rtl", cut.Find(".slick-slider").GetAttribute("dir"));
            Assert.Contains("ant-carousel-rtl", cut.Find(".ant-carousel").ClassName);
        }

        [Fact]
        public void Vertical_carousel_does_not_enable_horizontal_rtl_mode()
        {
            JSInterop.Mode = Bunit.JSRuntimeMode.Loose;
            JSInterop.Setup<AntDesign.JsInterop.DomRect>(AntDesign.JSInteropConstants.GetBoundingClientRect, _ => true)
                .SetResult(new AntDesign.JsInterop.DomRect());

            var cut = RenderComponent<AntDesign.ConfigProvider>(parameters => parameters
                .Add(provider => provider.Direction, "RTL")
                .AddChildContent<AntDesign.Carousel>(carousel => carousel
                    .Add(component => component.Vertical, true)
                    .Add(component => component.DotPlacement, AntDesign.CarouselDotPosition.Start)
                    .AddChildContent<AntDesign.CarouselSlick>(slide => slide.AddChildContent("Slide"))));

            Assert.Equal("rtl", cut.Find(".slick-slider").GetAttribute("dir"));
            Assert.DoesNotContain("ant-carousel-rtl", cut.Find(".ant-carousel").ClassName);
            Assert.Contains("slick-dots-start", cut.Markup);
        }

        [Fact]
        public void Accessibility_enables_slick_list_tab_stop_by_default()
        {
            JSInterop.Mode = Bunit.JSRuntimeMode.Loose;
            JSInterop.Setup<AntDesign.JsInterop.DomRect>(AntDesign.JSInteropConstants.GetBoundingClientRect, _ => true)
                .SetResult(new AntDesign.JsInterop.DomRect());

            var accessible = RenderComponent<AntDesign.Carousel>(parameters => parameters
                .AddChildContent<AntDesign.CarouselSlick>(slide => slide.AddChildContent("Slide")));

            Assert.Equal("0", accessible.Find(".slick-list").GetAttribute("tabindex"));
        }

        [Fact]
        public void Left_arrow_advances_in_horizontal_rtl_mode()
        {
            JSInterop.Mode = Bunit.JSRuntimeMode.Loose;
            JSInterop.Setup<AntDesign.JsInterop.DomRect>(AntDesign.JSInteropConstants.GetBoundingClientRect, _ => true)
                .SetResult(new AntDesign.JsInterop.DomRect());

            var cut = RenderComponent<AntDesign.ConfigProvider>(parameters => parameters
                .Add(provider => provider.Direction, "RTL")
                .AddChildContent<AntDesign.Carousel>(carousel => carousel
                    .Add(component => component.Arrows, true)
                    .AddChildContent(builder =>
                    {
                        for (var index = 0; index < 3; index++)
                        {
                            var slideIndex = index;
                            builder.OpenComponent<AntDesign.CarouselSlick>(slideIndex * 2);
                            builder.AddAttribute(slideIndex * 2 + 1, "ChildContent", (Microsoft.AspNetCore.Components.RenderFragment)(content => content.AddContent(0, $"Slide {slideIndex}")));
                            builder.CloseComponent();
                        }
                    })));

            Assert.Equal("Next slide", cut.Find(".slick-prev").GetAttribute("aria-label"));
            cut.Find(".slick-prev").Click();
            Assert.Contains("slick-active", cut.Find(".slick-slide[data-index='1']").ClassName);

            cut.Find(".slick-list").KeyDown(new KeyboardEventArgs { Key = "ArrowLeft" });

            Assert.Contains("slick-active", cut.Find(".slick-slide[data-index='2']").ClassName);
        }

        [Fact]
        public void Slick_go_to_parameter_navigates_when_its_value_changes()
        {
            JSInterop.Mode = Bunit.JSRuntimeMode.Loose;
            JSInterop.Setup<AntDesign.JsInterop.DomRect>(AntDesign.JSInteropConstants.GetBoundingClientRect, _ => true)
                .SetResult(new AntDesign.JsInterop.DomRect());
            RenderFragment slides = builder =>
            {
                for (var index = 0; index < 3; index++)
                {
                    var sequence = index;
                    builder.OpenComponent<AntDesign.CarouselSlick>(sequence * 2);
                    builder.AddAttribute(sequence * 2 + 1, nameof(AntDesign.CarouselSlick.ChildContent), (RenderFragment)(content => content.AddContent(0, $"Slide {sequence}")));
                    builder.CloseComponent();
                }
            };
            var cut = RenderComponent<AntDesign.Carousel>(parameters => parameters
                .Add(x => x.Infinite, false)
                .Add(x => x.SlickGoTo, 1)
                .Add(x => x.ChildContent, slides));

            Assert.Contains("slick-active", cut.Find(".slick-slide[data-index='1']").ClassName);

            cut.SetParametersAndRender(parameters => parameters
                .Add(x => x.Infinite, false)
                .Add(x => x.SlickGoTo, 2)
                .Add(x => x.ChildContent, slides));

            Assert.Contains("slick-active", cut.Find(".slick-slide[data-index='2']").ClassName);
            Assert.DoesNotContain("slick-active", cut.Find(".slick-slide[data-index='1']").ClassName);
        }
    }
}
