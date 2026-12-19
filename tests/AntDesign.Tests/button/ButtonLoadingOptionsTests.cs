using System;
using System.Threading.Tasks;
using Bunit;
using Microsoft.AspNetCore.Components;
using Xunit;

namespace AntDesign.Tests.Button;

public sealed class ButtonLoadingOptionsTests : AntDesignTestBase
{
    [Fact]
    public void Loading_options_render_custom_icon_and_block_clicks()
    {
        var clicked = false;
        RenderFragment icon = builder =>
        {
            builder.OpenElement(0, "span");
            builder.AddAttribute(1, "class", "custom-loading-icon");
            builder.AddContent(2, "Waiting");
            builder.CloseElement();
        };

        var cut = Context.RenderComponent<AntDesign.Button>(parameters => parameters
            .Add(component => component.LoadingOptions, new ButtonLoadingOptions { Icon = icon })
            .Add(component => component.OnClick, _ => clicked = true));

        Assert.Contains("ant-btn-loading", cut.Markup, StringComparison.Ordinal);
        Assert.Contains("custom-loading-icon", cut.Markup, StringComparison.Ordinal);
        cut.Find("button").Click();
        Assert.False(clicked);
    }

    [Fact]
    public async Task Loading_options_show_spinner_after_delay()
    {
        var cut = Context.RenderComponent<AntDesign.Button>(parameters => parameters
            .Add(component => component.LoadingOptions, new ButtonLoadingOptions { Delay = 20 }));
        Assert.DoesNotContain("ant-btn-loading", cut.Markup, StringComparison.Ordinal);
        await Task.Delay(60);
        cut.WaitForAssertion(() => Assert.Contains("ant-btn-loading", cut.Markup, StringComparison.Ordinal), TimeSpan.FromSeconds(1));
    }

    [Fact]
    public async Task Removing_loading_options_cancels_pending_indicator()
    {
        var cut = Context.RenderComponent<AntDesign.Button>(parameters => parameters
            .Add(component => component.LoadingOptions, new ButtonLoadingOptions { Delay = 80 }));
        cut.SetParametersAndRender(parameters => parameters.Add(component => component.LoadingOptions, null));
        await Task.Delay(120);
        Assert.DoesNotContain("ant-btn-loading", cut.Markup, StringComparison.Ordinal);
    }
}
