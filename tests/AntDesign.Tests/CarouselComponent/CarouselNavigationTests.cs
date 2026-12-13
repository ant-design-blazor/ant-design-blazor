using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AntDesign.Core.JsInterop.ObservableApi;
using AntDesign.JsInterop;
using Bunit;
using Microsoft.AspNetCore.Components;
using Moq;
using Xunit;

namespace AntDesign.Tests.CarouselComponent;

public class CarouselNavigationTests : AntDesignTestBase
{
    public CarouselNavigationTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        JSInterop.Setup<DomRect>(JSInteropConstants.GetBoundingClientRect, _ => true)
            .SetResult(new DomRect { Width = 578.6m, Height = 160 });
    }

    [Fact]
    public void Fade_uses_one_slide_and_go_to_can_skip_a_single_transition()
    {
        var changes = new List<int>();
        var cut = RenderComponent<AntDesign.Carousel>(p => p
            .Add(x => x.Fade, true).Add(x => x.SlidesToShow, 2).Add(x => x.SlidesToScroll, 2)
            .Add(x => x.AfterChange, changes.Add).Add(x => x.Speed, 350)
            .AddChildContent<CarouselSlick>(s => s.AddChildContent("A"))
            .AddChildContent<CarouselSlick>(s => s.AddChildContent("B"))
            .AddChildContent<CarouselSlick>(s => s.AddChildContent("C")));

        cut.Instance.GoTo(1, dontAnimate: true);
        Assert.Equal(new[] { 1 }, changes);
        Assert.Empty(cut.FindAll(".slick-cloned"));
        Assert.Equal("B", cut.Find(".slick-current[aria-hidden=false]").TextContent.Trim());
        Assert.Contains("transition: opacity 0ms", cut.Find(".slick-current").GetAttribute("style"));
        cut.Instance.Next();
        Assert.Equal("C", cut.Find(".slick-active").TextContent.Trim());
        Assert.Contains("transition: opacity 350ms", cut.Find(".slick-current").GetAttribute("style"));
    }

    [Fact]
    public void Slides_keep_custom_styles_and_clones_receive_semantic_attributes()
    {
        var cut = RenderComponent<AntDesign.Carousel>(p => p
            .Add(x => x.ClassNames, new Dictionary<string, string> { ["slide"] = "custom" })
            .Add(x => x.Styles, new Dictionary<string, string> { ["slide"] = "color:red" })
            .Add(x => x.SlidesToShow, 2).Add(x => x.Arrows, true)
            .AddChildContent<CarouselSlick>(s => s.Add(x => x.Style, "padding:4px").AddChildContent("A"))
            .AddChildContent<CarouselSlick>(s => s.AddChildContent("B"))
            .AddChildContent<CarouselSlick>(s => s.AddChildContent("C")));

        Assert.Equal(4, cut.FindAll(".slick-cloned.custom").Count);
        Assert.Contains("width: 290px", cut.Find(".slick-current").GetAttribute("style"));
        Assert.All(cut.FindAll(".slick-slide"), node => Assert.Contains("color:red", node.GetAttribute("style")));
        Assert.Contains("padding:4px", cut.Find(".slick-current").GetAttribute("style"));
        Assert.Equal(2, cut.FindAll(".slick-slide.slick-active").Count);
        Assert.Single(cut.FindAll(".slick-current"));
        cut.SetParametersAndRender(p => p.Add(x => x.Infinite, false));
        Assert.True(cut.Find(".slick-prev").HasAttribute("disabled"));
        cut.Find(".slick-next").Click();
        Assert.True(cut.Find(".slick-next").HasAttribute("disabled"));
        Assert.Equal("2", cut.Find(".slick-dots button[type=button][aria-current=true]").TextContent);
    }

    [Fact]
    public async Task Resizing_the_container_preserves_the_active_slide_and_releases_observer()
    {
        Func<List<ResizeObserverEntry>, Task> resize = null;
        MockedDomEventListener.Setup(listener => listener.AddResizeObserver(
            It.IsAny<ElementReference>(), It.IsAny<Func<List<ResizeObserverEntry>, Task>>()))
            .Callback<ElementReference, Func<List<ResizeObserverEntry>, Task>>((_, callback) => resize = callback);
        var cut = RenderComponent<AntDesign.Carousel>(p => p.Add(x => x.Infinite, false)
            .AddChildContent<CarouselSlick>(s => s.AddChildContent("A"))
            .AddChildContent<CarouselSlick>(s => s.AddChildContent("B")));
        cut.Instance.Next();
        Assert.NotNull(resize);
        await cut.InvokeAsync(() => resize(new List<ResizeObserverEntry>
        {
            new() { ContentRect = new DomRect { Width = 586, Height = 160 } }
        }));
        Assert.Equal("B", cut.Find(".slick-current").TextContent.Trim());
        Assert.Contains("width: 586px", cut.Find(".slick-current").GetAttribute("style"));
        Assert.Contains("translate3d(-586px", cut.Find(".slick-track").GetAttribute("style"));
        DisposeComponents();
        MockedDomEventListener.Verify(listener => listener.DisposeResizeObserver(It.IsAny<ElementReference>()), Times.Once);
    }

    [Fact]
    public void Finite_autoplay_stops_at_the_last_full_page_when_a_step_would_overshoot()
    {
        var cut = RenderComponent<AntDesign.Carousel>(p => p
            .Add(x => x.Infinite, false).Add(x => x.Autoplay, true).Add(x => x.AutoplaySpeed, 80)
            .Add(x => x.SlidesToShow, 2).Add(x => x.SlidesToScroll, 2)
            .AddChildContent<CarouselSlick>(s => s.AddChildContent("A"))
            .AddChildContent<CarouselSlick>(s => s.AddChildContent("B"))
            .AddChildContent<CarouselSlick>(s => s.AddChildContent("C")));
        cut.WaitForAssertion(() => Assert.Equal("B", cut.Find(".slick-current").TextContent.Trim()),
            TimeSpan.FromSeconds(3));
        Assert.Equal("C", cut.FindAll(".slick-slide.slick-active")[1].TextContent.Trim());
    }
}
