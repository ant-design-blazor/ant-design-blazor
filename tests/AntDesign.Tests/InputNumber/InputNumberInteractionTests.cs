using System.Collections.Generic;
using System.Globalization;
using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Xunit;

namespace AntDesign.Tests.InputNumber;

public class InputNumberInteractionTests : AntDesignTestBase
{
    [Fact]
    public void Zero_is_clearable_and_the_value_changes_before_clear()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        var changes = new List<string>();
        var cut = RenderComponent<AntDesign.InputNumber<int?>>(p => p
            .Add(x => x.DefaultValue, 0)
            .Add(x => x.AllowClearOptions, new InputNumberAllowClearOptions { Label = "Erase", TabIndex = 3 })
            .Add(x => x.OnChange, n => changes.Add(n?.ToString() ?? "null"))
            .Add(x => x.OnClear, () => changes.Add("clear")));
        changes.Clear();
        var button = cut.Find("button[aria-label=Erase]");
        Assert.Equal("3", button.GetAttribute("tabindex"));
        button.Click();
        Assert.Equal(new[] { "null", "clear" }, changes);
        Assert.Null(cut.Instance.Value);
        Assert.True(cut.Find("button").HasAttribute("disabled"));
        Assert.Contains("ant-input-number-clear-icon-hidden", cut.Find("button").ClassList);
    }

    [Fact]
    public void Temporary_text_survives_input_and_enter_commits_a_single_clamped_value()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        var log = new List<string>();
        var cut = RenderComponent<AntDesign.InputNumber<decimal>>(p => p
            .Add(x => x.CultureInfo, CultureInfo.InvariantCulture)
            .Add(x => x.DecimalSeparator, ",")
            .Add(x => x.Max, 10m)
            .Add(x => x.OnChange, n => log.Add(n.ToString(CultureInfo.InvariantCulture)))
            .Add(x => x.OnPressEnter, _ => log.Add("enter")));
        var field = cut.Find("input");
        field.Input("1,5");
        Assert.Equal(1.5m, cut.Instance.Value);
        field.Input("-");
        Assert.Equal(1.5m, cut.Instance.Value);
        field.Input("25,");
        Assert.Equal("25,", field.GetAttribute("value"));
        field.KeyDown("Enter");
        field.Change("10");
        field.Blur();
        Assert.Equal(new[] { "1.5", "10", "enter" }, log);
        Assert.Equal(10m, cut.Instance.Value);
    }

    [Fact]
    public void Spinner_reports_keyboard_and_wheel_steps_and_obeys_readonly()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        var steps = new List<InputNumberStepEventArgs<int>>();
        var cut = RenderComponent<AntDesign.InputNumber<int>>(p => p
            .Add(x => x.Mode, "spinner").Add(x => x.Step, 2)
            .Add(x => x.ChangeOnWheel, true).Add(x => x.OnStep, e => steps.Add(e)));
        var input = cut.Find("input");
        Assert.Contains("ant-input-number-action-down", cut.Find(".ant-input-number > :first-child").ClassList);
        input.KeyDown(new KeyboardEventArgs { Key = "ArrowUp", ShiftKey = true });
        Assert.Equal((20, 20, "up", "keydown"), (steps[0].Value, steps[0].Offset, steps[0].Type, steps[0].Emitter));
        input.Focus();
        input.TriggerEvent("onwheel", new WheelEventArgs { DeltaY = 40 });
        Assert.Equal((18, "down", "wheel"), (steps[1].Value, steps[1].Type, steps[1].Emitter));
        cut.SetParametersAndRender(p => p.Add(x => x.ReadOnly, true));
        input.KeyDown("ArrowUp");
        input.Change("30");
        Assert.Equal(18, cut.Instance.Value);
        Assert.Equal(2, steps.Count);
    }

    [Fact]
    public void Keyboard_and_blur_clamping_can_be_disabled_without_disabling_enter()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        var cut = RenderComponent<AntDesign.InputNumber<int>>(p => p
            .Add(x => x.Keyboard, false).Add(x => x.ChangeOnBlur, false).Add(x => x.Max, 10));
        var input = cut.Find("input");
        input.KeyDown("ArrowUp");
        input.Input("25");
        input.Blur();
        Assert.Equal(0, cut.Instance.Value);
        input.Input("25");
        input.KeyDown("Enter");
        Assert.Equal(10, cut.Instance.Value);
    }
}
