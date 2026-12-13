using AntDesign.JsInterop;
using Bunit;
using FluentAssertions;
using Xunit;

namespace AntDesign.Tests.CarouselComponent
{
    public class CarouselDotsTests : AntDesignTestBase
    {
        public CarouselDotsTests()
        {
            JSInterop.Setup<DomRect>(JSInteropConstants.GetBoundingClientRect, _ => true)
                .SetResult(new DomRect { Width = 640, Height = 160 });
            JSInterop.SetupVoid("AntDesign.interop.carouselDragHelper.initialize", _ => true).SetVoidResult();
            JSInterop.SetupVoid("AntDesign.interop.carouselDragHelper.dispose", _ => true).SetVoidResult();
        }

        [Fact]
        public void Dots_options_object_applies_class_name_to_navigation()
        {
            var component = RenderComponent<AntDesign.Carousel>(parameters => parameters
                .Add(x => x.Dots, new CarouselDotsOptions { ClassName = "react-dots-class" }));

            component.Find("ul.slick-dots").ClassList.Should().Contain("react-dots-class");
        }

        [Fact]
        public void Dots_boolean_false_hides_navigation()
        {
            var component = RenderComponent<AntDesign.Carousel>(parameters => parameters
                .Add(x => x.Dots, false));

            component.FindAll("ul.slick-dots").Should().BeEmpty();
        }
    }
}
