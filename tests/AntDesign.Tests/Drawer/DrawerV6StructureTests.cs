using Bunit;
using FluentAssertions;
using Microsoft.AspNetCore.Components;
using Xunit;

namespace AntDesign.Tests.Drawer;

public sealed class DrawerV6StructureTests : AntDesignTestBase
{
    public DrawerV6StructureTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    [Fact]
    public void OpenDrawerUsesV6DialogAndHeaderSemanticStructure()
    {
        var drawer = RenderComponent<AntDesign.Drawer>(parameters => parameters
            .Add(component => component.Visible, true)
            .Add(component => component.Title, "Drawer title")
            .Add(component => component.Extra, (RenderFragment)(builder => builder.AddContent(0, "Extra action")))
            .Add(component => component.ChildContent, (RenderFragment)(builder => builder.AddContent(0, "Drawer body")))
            .Add(component => component.Footer, (RenderFragment)(builder => builder.AddContent(0, "Drawer footer"))));

        var dialog = drawer.Find(".ant-drawer-section[role='dialog'][aria-modal='true']");
        dialog.QuerySelector(".ant-drawer-header > .ant-drawer-header-title > .ant-drawer-close").Should().NotBeNull();
        dialog.QuerySelector(".ant-drawer-header-title > .ant-drawer-title")!.TextContent.Trim().Should().Be("Drawer title");
        dialog.QuerySelector(".ant-drawer-body")!.TextContent.Trim().Should().Be("Drawer body");
        dialog.QuerySelector(".ant-drawer-extra")!.TextContent.Trim().Should().Be("Extra action");
        dialog.QuerySelector(".ant-drawer-footer")!.TextContent.Trim().Should().Be("Drawer footer");
        drawer.Find(".ant-drawer-mask").Should().NotBeNull();
        drawer.Find(".ant-drawer-content-wrapper > .ant-drawer-section").Should().NotBeNull();
        drawer.FindAll(".ant-drawer-content").Should().BeEmpty();
    }

    [Fact]
    public void DrawerRendersCustomPanelAndRecalculatesSizeWhenPlacementChanges()
    {
        var drawer = RenderComponent<AntDesign.Drawer>(p => p
            .Add(x => x.Open, true)
            .Add(x => x.Inline, true)
            .Add(x => x.Size, "large")
            .Add(x => x.CloseDisabled, true)
            .Add(x => x.ClosePlacement, DrawerClosePlacement.End)
            .Add(x => x.DrawerRender, panel => builder =>
            {
                builder.OpenElement(0, "article");
                builder.AddContent(1, panel);
                builder.CloseElement();
            }));
        Assert.Contains("width:736px", drawer.Find(".ant-drawer-content-wrapper").GetAttribute("style"));
        Assert.NotNull(drawer.Find(".ant-drawer-inline article > section .ant-drawer-header > .ant-drawer-close-end[disabled]"));
        drawer.SetParametersAndRender(p => p.Add(x => x.Placement, DrawerPlacement.Top).Add(x => x.Size, "40vh"));
        Assert.Contains("height:40vh", drawer.Find(".ant-drawer-content-wrapper").GetAttribute("style"));
    }

    [Fact]
    public void EscapeHonorsKeyboardAndDestroysThePanelOnlyAfterLeaving()
    {
        var changes = new System.Collections.Generic.List<bool>();
        var drawer = RenderComponent<AntDesign.Drawer>(p => p
            .Add(x => x.ForceRender, false)
            .Add(x => x.DestroyOnHidden, true)
            .Add(x => x.Keyboard, false)
            .Add(x => x.AfterOpenChange, changes.Add));
        Assert.Empty(drawer.FindAll("[role=dialog]"));
        drawer.SetParametersAndRender(p => p.Add(x => x.Open, true));
        drawer.WaitForAssertion(() => Assert.Equal(new[] { true }, changes));
        drawer.Find(".ant-drawer").KeyDown("Escape");
        Assert.NotNull(drawer.Find(".ant-drawer-open"));
        drawer.SetParametersAndRender(p => p.Add(x => x.Keyboard, true));
        drawer.Find(".ant-drawer").KeyDown("Escape");
        Assert.NotNull(drawer.Find(".ant-drawer[inert] [role=dialog]"));
        drawer.WaitForAssertion(() => Assert.Empty(drawer.FindAll("[role=dialog]")));
        Assert.Equal(new[] { true, false }, changes);
    }
}
