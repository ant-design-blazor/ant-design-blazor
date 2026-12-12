using System.Linq;
using System.Threading.Tasks;
using AntDesign.Docs.Components;
using AntDesign.Docs.Services;
using AntDesign.Core.JsInterop.Modules.Components;
using AntDesign.JsInterop;
using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Xunit;

namespace AntDesign.Tests.Docs;

public sealed class SemanticDomPreviewTests : DocumentationTestBase
{
    [Theory]
    [InlineData("en-US")]
    [InlineData("zh-CN")]
    public void Every_semantic_page_registers_a_real_preview_in_both_languages(string language)
    {
        var pages = AntDesign.Docs.GeneratedDemoIndex.GetComponents(language);
        var registry = AntDesign.Docs.GeneratedDemoIndex.SemanticDemos;
        // QRCode also has a legacy qrcode alias. Card.Meta shares the Card page.
        var keys = SemanticDomCatalog.Components.Select(key => key == "qrcode" ? "qr-code" : key).Distinct();
        foreach (var key in keys.Where(key => key != "card-meta" && SemanticDomCatalog.Get(key).Count > 0))
        {
            var page = pages.Single(page => string.Equals(page.Title, key.Replace("-", ""), System.StringComparison.OrdinalIgnoreCase));
            Assert.True(registry.TryGetValue(key, out var type), key);
            var demo = Assert.Single(page.DemoList, demo => demo.Name == "_semantic");
            Assert.Equal(type, AntDesign.Docs.GeneratedDemoIndex.GetDemoType(demo.SourcePath));
            Assert.True(typeof(Microsoft.AspNetCore.Components.IComponent).IsAssignableFrom(type));
            Assert.DoesNotContain("id=\"semantic-dom\"", page.ApiDoc);
        }
        var list = pages.Single(page => page.Title == "List");
        Assert.Contains(list.DemoList, demo => demo.Name == "vertical");
        Assert.Contains(list.DemoList, demo => demo.Name == "drag-sorting");
    }

    [Fact]
    public async Task Highlights_real_dom_for_hover_focus_and_pinning()
    {
        var cut = Context.RenderComponent<SemanticDomPreview>(parameters => parameters
            .Add(x => x.Component, "button")
            .Add(x => x.Language, "en-US")
            .AddChildContent<AntDesign.Button>(button => button.AddChildContent("Save")));

        var root = cut.Find(".adb-semantic-preview-root");
        var items = cut.FindAll(".adb-semantic-preview-item");
        Assert.Equal(3, items.Count);
        AngleSharp.Dom.IElement Item(string name) => cut.Find($"[data-semantic-node='{name}']");
        AngleSharp.Dom.IElement Pin(string name) => Item(name).QuerySelector("button[aria-pressed]")!;
        Assert.Equal(".ant-btn", Item("root").GetAttribute("data-selector"));
        Assert.Equal(".ant-btn-icon", Item("icon").GetAttribute("data-selector"));
        Assert.Equal(".ant-btn > span:not(.ant-btn-icon)", Item("content").GetAttribute("data-selector"));
        Assert.NotNull(cut.Find(".adb-semantic-preview-content .ant-btn"));
        Assert.Contains(".ant-col-16 .ant-btn", cut.Find("style").TextContent);
        Assert.Equal("Pin highlight icon", Pin("icon").GetAttribute("aria-label"));
        Assert.Equal("false", Pin("icon").GetAttribute("aria-pressed"));

        await Item("root").TriggerEventAsync("onmouseenter", new MouseEventArgs());
        Assert.Equal("button-root", root.GetAttribute("data-active-semantic"));
        Assert.Contains("adb-semantic-preview-active", Item("root").ClassName);

        await Item("icon").TriggerEventAsync("onfocusin", new FocusEventArgs());
        Assert.Equal("button-icon", root.GetAttribute("data-active-semantic"));
        Pin("icon").Click();
        await Item("icon").TriggerEventAsync("onfocusout", new FocusEventArgs());
        await Item("content").TriggerEventAsync("onmouseenter", new MouseEventArgs());
        Assert.Equal("button-icon", root.GetAttribute("data-active-semantic"));
        Assert.Equal("true", Pin("icon").GetAttribute("aria-pressed"));
        Pin("icon").Click();
        Assert.Equal("button-content", root.GetAttribute("data-active-semantic"));
        Assert.Equal("false", Pin("icon").GetAttribute("aria-pressed"));
    }

    [Fact]
    public void Exposes_keyboard_focus_contract_and_selector_mapping()
    {
        var cut = Context.RenderComponent<SemanticDomPreview>(parameters => parameters
            .Add(x => x.Component, "alert")
            .AddChildContent<AntDesign.Alert>(alert => alert.Add(x => x.Message, "Saved")));

        var items = cut.FindAll(".adb-semantic-preview-item");
        Assert.Equal(7, items.Count);
        Assert.All(items, item =>
        {
            Assert.NotNull(item.QuerySelector("button[aria-label][aria-pressed=false]"));
            Assert.NotNull(item.GetAttribute("data-selector"));
            Assert.Contains("v6.0.0", item.TextContent);
        });
        Assert.Equal(new[]
        {
            ".ant-alert", ".ant-alert-icon", ".ant-alert-section", ".ant-alert-title",
            ".ant-alert-description", ".ant-alert-actions", ".ant-alert-close-icon"
        }.OrderBy(selector => selector), items.Select(item => item.GetAttribute("data-selector")).OrderBy(selector => selector));
        Assert.NotNull(cut.Find(".ant-alert"));
        Assert.NotNull(cut.Find(".ant-alert-section"));
    }

    [Theory]
    [InlineData("dropdown", "dropdown-root", ".ant-dropdown")]
    [InlineData("modal", "modal-root", ".ant-modal")]
    [InlineData("notification", "notification-root", ".ant-notification")]
    [InlineData("popconfirm", "popconfirm-root", ".ant-popover")]
    [InlineData("popover", "popover-root", ".ant-popover")]
    [InlineData("tooltip", "tooltip-root", ".ant-tooltip")]
    [InlineData("select", "select-popup.list", ".ant-select-dropdown-list")]
    [InlineData("select", "select-popup.listItem", ".ant-select-item")]
    public void Emits_component_scoped_global_highlight_rules_for_portals(string component, string activeKey, string portalSelector)
    {
        var cut = Context.RenderComponent<SemanticDomPreview>(parameters => parameters
            .Add(x => x.Component, component));

        var css = cut.Find("style").TextContent;
        var expectedSelector = $"body:has(.adb-semantic-preview-root[data-active-semantic=\"{activeKey}\"]) {portalSelector}";

        Assert.Contains(expectedSelector, css);
        Assert.Contains("outline:2px solid var(--ant-color-warning, #faad14)", css);
        Assert.DoesNotContain($"body {portalSelector}", css);
    }

    [Fact]
    public async Task Local_popup_previews_can_show_a_conditional_slot_without_highlighting_other_examples()
    {
        var cut = Context.RenderComponent<SemanticDomPreview>(parameters => parameters
            .Add(x => x.Component, "select")
            .Add(x => x.LocalPopup, true)
            .Add(x => x.ActiveContent, slot => builder => builder.AddContent(0, slot ?? "selected")));
        var content = cut.Find(".adb-semantic-preview-content");
        var slot = cut.Find("[data-semantic-node='placeholder']");
        var pin = slot.QuerySelector("button[aria-pressed]")!;
        Assert.Equal("selected", content.TextContent.Trim());
        await slot.TriggerEventAsync("onmouseenter", new MouseEventArgs());
        Assert.Equal("placeholder", content.TextContent.Trim());
        pin.Click();
        await slot.TriggerEventAsync("onmouseleave", new MouseEventArgs());
        Assert.Equal("placeholder", content.TextContent.Trim());
        pin.Click();
        Assert.Equal("selected", content.TextContent.Trim());
        var css = cut.Find("style").TextContent;
        Assert.DoesNotContain("body:has(", css);
        Assert.Contains("[data-active-semantic=\"select-popup.list\"] > .ant-row > .ant-col-16 .ant-select-dropdown-list", css);
    }

    [Fact]
    public void Keeps_message_highlight_inside_its_semantic_preview()
    {
        var cut = Context.RenderComponent<SemanticDomPreview>(parameters => parameters
            .Add(x => x.Component, "message")
            .AddChildContent("message preview"));

        var css = cut.Find("style").TextContent;

        Assert.DoesNotContain("body:has(", css);
        Assert.Contains("[data-active-semantic=\"message-root\"] > .ant-row > .ant-col-16 .ant-message", css);
        Assert.Contains("[data-active-semantic=\"message-list\"] > .ant-row > .ant-col-16 .ant-message-list", css);
    }

    [Fact]
    public void Gives_masonry_a_stretching_preview_host_for_its_absolutely_positioned_items()
    {
        var cut = Context.RenderComponent<SemanticDomPreview>(parameters => parameters
            .Add(x => x.Component, "masonry"));

        var css = cut.Find("style").TextContent;
        var contentClass = cut.Find(".adb-semantic-preview-content").ClassList[0];

        Assert.Contains($".{contentClass}", css);
        Assert.Contains("flex-direction:column", css);
        Assert.Contains("align-items:stretch", css);
    }

    [Fact]
    public void Exposes_cascader_slots_and_scopes_highlights_to_its_local_popup()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        JSInterop.Setup<OverlayPosition>(JSInteropConstants.OverlayComponentHelper.AddOverlayToContainer, _ => true)
            .SetResult(new OverlayPosition { Placement = Placement.BottomLeft, ZIndex = 5000 });
        var cut = Context.RenderComponent<Microsoft.AspNetCore.Components.DynamicComponent>(parameters => parameters
            .Add(x => x.Type, AntDesign.Docs.GeneratedDemoIndex.SemanticDemos["cascader"]));

        var items = cut.FindAll(".adb-semantic-preview-item");
        Assert.Equal(new[]
        {
            "root", "prefix", "content", "placeholder", "clear", "input", "suffix", "popup.root", "popup.list", "popup.listItem"
        }, items.Select(item => item.GetAttribute("data-semantic-node")).ToArray());
        Assert.Equal(new[]
        {
            ".ant-select", ".ant-select-prefix", ".ant-select-content", ".ant-select-placeholder", ".ant-select-clear",
            ".ant-select-input", ".ant-select-suffix", ".ant-select-dropdown", ".ant-cascader-menu", ".ant-cascader-menu-item"
        }, items.Select(item => item.GetAttribute("data-selector")).ToArray());
        Assert.DoesNotContain("ant-select-focused", cut.Find(".ant-select.ant-cascader").ClassList);
        Assert.Equal("prefix", cut.Find(".ant-select-prefix").TextContent.Trim());
        Assert.Equal("DIV", cut.Find(".ant-select > .ant-select-prefix").TagName);
        Assert.DoesNotContain("padding-left", cut.Find(".ant-select-content").GetAttribute("style") ?? "");
        Assert.NotNull(cut.Find(".ant-select-input"));
        Assert.NotNull(cut.Find(".ant-cascader-menu-item"));
        Assert.NotNull(cut.Find(".ant-cascader-menu-item-content"));
        Assert.NotNull(cut.Find(".ant-select-clear"));

        var css = cut.Find("style").TextContent;
        Assert.Contains("data-active-semantic=\"cascader-popup.root\"", css);
        Assert.Contains(".ant-select-dropdown", css);
        Assert.DoesNotContain("body:has(", css);
        cut.FindAll(".ant-segmented-item-input")[1].Change(true);
        Assert.Equal(13, cut.FindAll(".adb-semantic-preview-item").Count);
        Assert.NotNull(cut.Find(".ant-select-selection-item-remove"));
    }

    [Fact]
    public void Does_not_emit_global_highlight_rules_for_non_portaled_components()
    {
        var cut = Context.RenderComponent<SemanticDomPreview>(parameters => parameters
            .Add(x => x.Component, "button"));

        Assert.DoesNotContain(":has(", cut.Find("style").TextContent);
    }

    [Theory]
    [InlineData("qrcode")]
    [InlineData("qr-code")]
    public void Qrcode_cover_highlight_stays_inside_the_clipped_root(string component)
    {
        var cut = Context.RenderComponent<SemanticDomPreview>(parameters => parameters
            .Add(x => x.Component, component));
        var css = cut.Find("style").TextContent;
        Assert.Contains(".ant-qrcode-cover{outline:2px solid", css);
        Assert.Contains("outline-offset:-2px;box-shadow:inset 0 0 0 2px", css);
        Assert.DoesNotContain("body:has(", css);
    }
}
