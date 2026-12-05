// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Bunit;
using Xunit;

namespace AntDesign.Tests.Carousel
{
    public class CarouselTests : AntDesignTestBase
    {
        [Fact]
        public void Slick_container_uses_the_configured_direction()
        {
            JSInterop.Mode = Bunit.JSRuntimeMode.Loose;

            var cut = RenderComponent<AntDesign.ConfigProvider>(parameters => parameters
                .Add(provider => provider.Direction, "RTL")
                .AddChildContent<AntDesign.Carousel>(carousel => carousel
                    .AddChildContent<AntDesign.CarouselSlick>(slide => slide.AddChildContent("Slide"))));

            Assert.Equal("rtl", cut.Find(".slick-slider").GetAttribute("dir"));
            Assert.Contains("ant-carousel-rtl", cut.Find(".ant-carousel").ClassName);
        }
    }
}
