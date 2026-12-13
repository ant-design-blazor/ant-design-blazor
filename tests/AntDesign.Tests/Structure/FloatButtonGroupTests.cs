using System.Collections.Generic;
using System.Threading.Tasks;
using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Xunit;

namespace AntDesign.Tests.Structure;

public class FloatButtonGroupTests : AntDesignTestBase
{
    [Fact]
    public void Group_and_item_slots_merge_without_leaking_to_the_trigger()
    {
        var cut = RenderComponent<FloatButtonGroup>(p => p
            .Add(x => x.Shape, FloatButtonShape.Square)
            .Add(x => x.Trigger, FloatButtonGroupTrigger.Hover)
            .Add(x => x.Open, true)
            .Add(x => x.TriggerContent, "back")
            .Add(x => x.ClassNames, new Dictionary<string, string>
            {
                ["item"] = "group-item", ["itemContent"] = "item-text", ["triggerContent"] = "trigger-text"
            })
            .Add(x => x.Styles, new Dictionary<string, string> { ["itemContent"] = "color:red" })
            .AddChildContent<FloatButton>(item => item.Add(x => x.Content, "item")
                .Add(x => x.Class, "ant-float-btn-group-trigger-lookalike")
                .Add(x => x.ClassNames, new Dictionary<string, string> { ["root"] = "own-item" })
                .Add(x => x.Styles, new Dictionary<string, string> { ["content"] = "color:green" })));

        Assert.Equal("color:red;color:green", cut.Find(".group-item.own-item .item-text").GetAttribute("style"));
        Assert.Empty(cut.FindAll(".group-item .ant-float-btn-icon"));
        Assert.Equal("back", cut.Find(".ant-float-btn-group-trigger.ant-float-btn-individual .trigger-text").TextContent);
        Assert.Empty(cut.FindAll(".ant-float-btn-group-trigger .item-text, .group-item.ant-float-btn-individual"));
        cut.SetParametersAndRender(p => p.Add(x => x.Placement, FloatButtonGroupPlacement.Left)
            .Add(x => x.Shape, FloatButtonShape.Circle).Add(x => x.Open, true));
        Assert.NotNull(cut.Find(".ant-float-btn-group-left .ant-flex:not(.ant-flex-vertical) .group-item.ant-float-btn-circle.ant-float-btn-individual"));
        Assert.Empty(cut.FindAll(".ant-float-btn-group-top, .ant-float-btn-square"));
    }

    [Fact]
    public void Hover_honors_controlled_and_disabled_state()
    {
        var changes = new List<bool>();
        var cut = RenderComponent<FloatButtonGroup>(p => p
            .Add(x => x.Trigger, FloatButtonGroupTrigger.Hover)
            .Add(x => x.Open, true)
            .Add(x => x.OnOpenChange, changes.Add));
        cut.Find(".ant-float-btn-group").TriggerEvent("onmouseleave", new MouseEventArgs());
        Assert.Equal(new[] { false }, changes);
        Assert.Equal("true", cut.Find("button").GetAttribute("aria-expanded"));
        cut.SetParametersAndRender(p => p.Add(x => x.Disabled, true).Add(x => x.Open, false));
        cut.Find(".ant-float-btn-group").TriggerEvent("onmouseenter", new MouseEventArgs());
        Assert.Single(changes);
        Assert.NotNull(cut.Find(".ant-float-btn-group-list[inert]"));
        Assert.Equal("false", cut.Find("button").GetAttribute("aria-expanded"));
    }

    [Fact]
    public async Task Click_group_releases_document_listener_when_closed()
    {
        var bind = JSInterop.SetupVoid(JSInteropConstants.FloatButtonHelper.WatchOutsideClick, _ => true);
        var unbind = JSInterop.SetupVoid(JSInteropConstants.FloatButtonHelper.UnwatchOutsideClick, _ => true);
        bind.SetVoidResult();
        unbind.SetVoidResult();
        var changes = new List<bool>();
        var cut = RenderComponent<FloatButtonGroup>(p => p
            .Add(x => x.Trigger, FloatButtonGroupTrigger.Click).Add(x => x.OpenChanged, changes.Add));
        cut.Find("button").Click();
        Assert.Single(bind.Invocations);
        Assert.Empty(cut.FindAll("[inert]"));
        await cut.InvokeAsync(cut.Instance.OnOutsideClick);
        await cut.InvokeAsync(cut.Instance.OnOutsideClick);
        Assert.Equal(new[] { true, false }, changes);
        Assert.Equal(Assert.Single(bind.Invocations).Arguments[0], Assert.Single(unbind.Invocations).Arguments[0]);
    }

    [Fact]
    public void Disabled_link_cannot_navigate()
    {
        var cut = RenderComponent<FloatButton>(p => p.Add(x => x.Href, "/other").Add(x => x.Disabled, true));
        Assert.False(cut.Find("a[aria-disabled=true]").HasAttribute("href"));
    }
}
