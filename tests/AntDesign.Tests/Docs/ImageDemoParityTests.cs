using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using AntDesign.Docs.Services;
using AntDesign.Extensions.Localization;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using Xunit;

namespace AntDesign.Tests.Docs;

public sealed class ImageDemoParityTests : DocumentationTestBase
{
    [Theory]
    [InlineData("en-US")]
    [InlineData("zh-CN")]
    public async Task Image_demos_follow_the_React_v6_example_order_and_document_OnError(string language)
    {
        var locale = new Mock<ILocalizationService>();
        locale.SetupGet(x => x.CurrentCulture).Returns(CultureInfo.GetCultureInfo(language));
        var service = new DemoService(locale.Object, new HttpClient(), Services.GetRequiredService<Microsoft.AspNetCore.Components.NavigationManager>());

        var page = await service.GetComponentAsync("components/image");

        Assert.Equal(new[]
        {
            "basic", "placeholder", "fallback", "previewGroup", "preview-group-visible",
            "previewSrc", "controlled-preview", "actions-render", "image-render", "mask",
            "style-class", "nested", "progress-placeholder", "progress-render"
        }, page.DemoList.OrderBy(demo => demo.Order).Select(demo => demo.Name));
        Assert.All(page.DemoList, demo => Assert.NotNull(demo.Component));
        Assert.Contains("OnError", page.ApiDoc);
    }
}
