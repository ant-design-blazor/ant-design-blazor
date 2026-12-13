using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using AntDesign.Core.JsInterop.Modules.Components;
using Bunit;
using Xunit;

namespace AntDesign.Tests.Input;

public sealed class InputSemanticTests : AntDesignTestBase
{
    public InputSemanticTests() => JSInterop.Mode = JSRuntimeMode.Loose;

    private static Dictionary<string, string> Classes(params string[] names) =>
        names.ToDictionary(name => name, name => "slot-" + name.Replace('.', '-'));

    [Fact]
    public void Search_routes_button_slots_without_leaking_the_input_root_or_replacing_attributes()
    {
        var cut = RenderComponent<AntDesign.Search>(p => p
            .Add(x => x.Value, "Ant")
            .Add(x => x.AllowClear, true)
            .Add(x => x.ShowCount, true)
            .Add(x => x.Loading, true)
            .Add(x => x.EnterButton, "Searching...")
            .Add(x => x.ClassNames, Classes("root", "input", "clear", "count", "button.root", "button.icon", "button.content"))
            .Add(x => x.Styles, new Dictionary<string, string>
            {
                ["root"] = "--box:1", ["button.root"] = "--button:1", ["button.icon"] = "--icon:1"
            }));
        Assert.Single(cut.FindAll(".slot-root"));
        Assert.Contains("--box:1", cut.Find(".ant-input-group-wrapper.slot-root").GetAttribute("style"));
        Assert.Equal("Ant", cut.Find("input.ant-input.slot-input").GetAttribute("value"));
        Assert.NotNull(cut.Find(".ant-input-clear-icon.slot-clear"));
        Assert.Equal("3", cut.Find(".slot-count").TextContent);
        var button = cut.Find("button.ant-input-search-button.slot-button-root");
        Assert.Equal("--button:1", button.GetAttribute("style"));
        Assert.Equal("--icon:1", button.QuerySelector(".ant-btn-icon.slot-button-icon")!.GetAttribute("style"));
        Assert.Equal("Searching...", button.QuerySelector(".slot-button-content")!.TextContent);
    }

    [Fact]
    public void Removing_the_clear_affix_keeps_the_original_class_and_root_slot_on_the_input()
    {
        var cut = RenderComponent<AntDesign.Input<string>>(p => p
            .Add(x => x.Class, "custom")
            .Add(x => x.ClassNames, Classes("root", "input"))
            .Add(x => x.AllowClear, true));
        Assert.NotNull(cut.Find("span.custom.slot-root input.slot-input"));
        cut.SetParametersAndRender(p => p.Add(x => x.AllowClear, false));
        Assert.NotNull(cut.Find("input.custom.slot-root.slot-input"));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Textarea_routes_bare_and_wrapped_slots_and_preserves_style(bool wrap)
    {
        JSInterop.Setup<AntDesign.Internal.TextAreaInfo>(JSInteropConstants.InputComponentHelper.GetTextAreaInfo, _ => true)
            .SetResult(new AntDesign.Internal.TextAreaInfo { LineHeight = 22 });
        var cut = RenderComponent<TextArea>(p => p
            .Add(x => x.Style, "width:180px")
            .Add(x => x.Value, "Ant")
            .Add(x => x.AllowClear, wrap)
            .Add(x => x.ClassNames, Classes("root", "textarea"))
            .Add(x => x.Styles, new Dictionary<string, string> { ["root"] = "--root:1", ["textarea"] = "--text:1" }));
        Assert.Contains("--root:1", cut.Find(".slot-root").GetAttribute("style"));
        var textarea = cut.Find("textarea.slot-textarea");
        Assert.Equal(!wrap, textarea.ClassList.Contains("slot-root"));
        Assert.Contains("width:180px", textarea.GetAttribute("style"));
        Assert.Contains("--text:1", textarea.GetAttribute("style"));
    }

    [Fact]
    public void Mentions_clear_updates_the_binding_once_and_hides_the_control()
    {
        var events = new List<string>();
        var cut = RenderComponent<AntDesign.Mentions>(p => p
            .Add(x => x.Value, "Hi, @")
            .Add(x => x.AllowClear, true)
            .Add(x => x.ClassNames, Classes("root", "textarea", "suffix", "popup"))
            .Add(x => x.ValueChanged, value => events.Add(value))
            .Add(x => x.OnClear, () => events.Add("cleared")));
        Assert.NotNull(cut.Find(".ant-mentions-dropdown.slot-popup"));
        Assert.NotNull(cut.Find(".ant-mentions.slot-root textarea.slot-textarea"));
        cut.Find(".ant-mentions-suffix.slot-suffix button").Click();
        Assert.Equal(new[] { "", "cleared" }, events);
        Assert.Equal("", cut.Instance.Value);
        Assert.True(cut.Find("button.ant-mentions-clear-icon-hidden").HasAttribute("disabled"));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Mentions_respects_disabled_and_readonly(bool disabled)
    {
        var cut = RenderComponent<AntDesign.Mentions>(p => p
            .Add(x => x.Value, "Hi, @")
            .Add(x => x.AllowClear, true)
            .Add(x => x.Disabled, disabled)
            .Add(x => x.Readonly, !disabled));
        Assert.True(cut.Find("textarea").HasAttribute(disabled ? "disabled" : "readonly"));
        Assert.True(cut.Find("button.ant-mentions-clear-icon").HasAttribute("disabled"));
    }

    [Fact]
    public void Password_visibility_reports_each_keyboard_toggle_once()
    {
        var changes = new List<bool>();
        var cut = RenderComponent<InputPassword>(p => p
            .Add(x => x.Value, "secret")
            .Add(x => x.ShowPasswordChanged, value => changes.Add(value)));
        cut.Find(".ant-input-password-icon").KeyDown(new KeyboardEventArgs { Key = "Enter" });
        Assert.Equal("text", cut.Find("input").GetAttribute("type"));
        cut.Find(".ant-input-password-icon").KeyDown(new KeyboardEventArgs { Key = " " });
        Assert.Equal("password", cut.Find("input").GetAttribute("type"));
        Assert.Equal(new[] { true, false }, changes);
    }

    [Fact]
    public async Task Mentions_keyboard_selection_reports_the_active_option_and_prefix_without_leading_spaces()
    {
        JSInterop.Setup<int>(JSInteropConstants.GetProp, _ => true).SetResult(1);
        JSInterop.Setup<OverlayPosition>(JSInteropConstants.OverlayComponentHelper.AddOverlayToContainer, _ => true)
            .SetResult(new OverlayPosition { Placement = Placement.BottomLeft });
        var events = new List<string>();
        var cut = RenderComponent<AntDesign.Mentions>(p => p
            .Add(x => x.Prefix, "@,#")
            .Add(x => x.OnChange, value => events.Add(value))
            .Add(x => x.OnSelect, item => events.Add(item.prefix + item.option.Value))
            .AddChildContent<MentionsOption>(o => o.Add(x => x.Value, "one").AddChildContent("First"))
            .AddChildContent<MentionsOption>(o => o.Add(x => x.Value, "two").AddChildContent("Second")));
        await cut.Find("textarea").InputAsync(new ChangeEventArgs { Value = "#" });
        await cut.InvokeAsync(cut.Instance.NextOption);
        Assert.Equal("Second", cut.Find(".ant-mentions-dropdown-menu-item-active").TextContent.Trim());
        await cut.InvokeAsync(cut.Instance.EnterOption);
        Assert.Equal("#two ", cut.Instance.Value);
        Assert.Equal(new[] { "#", "#two ", "#two" }, events);
    }

    [Fact]
    public async Task Mentions_ignores_late_suggestions_after_clearing()
    {
        JSInterop.Setup<int>(JSInteropConstants.GetProp, _ => true).SetResult(1);
        var request = new TaskCompletionSource<IEnumerable<MentionsDynamicOption>>(TaskCreationOptions.RunContinuationsAsynchronously);
        var cut = RenderComponent<AntDesign.Mentions>(p => p
            .Add(x => x.AllowClear, true)
            .Add(x => x.LoadOptions, (_, _) => request.Task));
        var pending = cut.Find("textarea").InputAsync(new ChangeEventArgs { Value = "@" });
        cut.WaitForAssertion(() => Assert.False(cut.Find("button").HasAttribute("disabled")));
        await cut.Find("button").ClickAsync(new MouseEventArgs());
        request.SetResult(new[] { new MentionsDynamicOption { Value = "stale" } });
        await pending;
        Assert.Empty(cut.Instance.ShowOptions);
        Assert.Empty(cut.Instance.Value);
    }

    [Fact]
    public void ColorPicker_forwards_popup_slots_to_the_actual_popover()
    {
        var cut = RenderComponent<AntDesign.ColorPicker>(p => p
            .Add(x => x.Open, true)
            .Add(x => x.ShowText, true)
            .Add(x => x.Value, "#1677ff")
            .Add(x => x.ClassNames, Classes("root", "body", "content", "description", "popup.root", "popup.container"))
            .Add(x => x.Styles, new Dictionary<string, string> { ["content"] = "--test:1", ["popup.container"] = "padding:20px" }));
        Assert.Equal("#1677FF", cut.Find(".slot-root .slot-description").TextContent);
        var style = cut.Find(".slot-body .slot-content").GetAttribute("style");
        Assert.Contains("background:#1677ff", style);
        Assert.Contains("--test:1", style);
        Assert.Equal("padding:20px", cut.Find(".ant-popover.slot-popup-root .ant-popover-container.slot-popup-container").GetAttribute("style"));
    }
}
