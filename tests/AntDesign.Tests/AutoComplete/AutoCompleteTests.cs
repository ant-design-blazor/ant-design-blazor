// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using AntDesign.JsInterop;
using Bunit;
using FluentAssertions;
using Microsoft.AspNetCore.Components;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace AntDesign.Tests.AutoComplete
{
    public class AutoCompleteTests : AntDesignTestBase
    {
        [Fact]
        public void AutoComplete_apply_class()
        {
            JSInterop.Setup<HtmlElement>("AntDesign.interop.domInfoHelper.getInfo", _ => true);
            var component = RenderComponent<AutoComplete<string>>(parameters => parameters
                .Add(x => x.Class, "test")
                .Add(x => x.ClassNames, new Dictionary<string, string> { ["input"] = "custom-input" }));

            component.Find(".ant-select-auto-complete").ClassList.Should().Contain("test");
            component.Find("input.ant-select-input").ClassList.Should().Contain("custom-input");
        }

        [Fact]
        public void AutoComplete_renders_the_v6_semantic_root_around_its_input()
        {
            JSInterop.Setup<HtmlElement>("AntDesign.interop.domInfoHelper.getInfo", _ => true);

            var component = RenderComponent<AutoComplete<string>>();

            component.Find(".ant-select-auto-complete").QuerySelector("input").Should().NotBeNull();
        }

        [Fact]
        public void Built_in_input_renders_prefix_and_clear_as_select_slots_and_clears_once()
        {
            JSInterop.Setup<HtmlElement>("AntDesign.interop.domInfoHelper.getInfo", _ => true);
            var events = new List<string>();
            var cut = RenderComponent<AutoComplete<string>>(parameters => parameters
                .Add(x => x.Prefix, "prefix")
                .Add(x => x.Value, "Ada")
                .Add(x => x.AllowClear, true)
                .Add(x => x.ClearIconTemplate, "reset")
                .Add(x => x.ValueChanged, value => events.Add("value:" + value))
                .Add(x => x.OnSearch, value => events.Add("search:" + value))
                .Add(x => x.OnClear, () => events.Add("clear"))
                .Add(x => x.ClassNames, new Dictionary<string, string> { ["prefix"] = "pre", ["clear"] = "erase" })
                .Add(x => x.Styles, new Dictionary<string, string> { ["prefix"] = "color:red", ["clear"] = "opacity:1" }));

            var prefix = cut.Find(".ant-select > .ant-select-prefix.pre");
            prefix.TextContent.Should().Be("prefix");
            prefix.GetAttribute("style").Should().Contain("color:red");
            cut.FindAll(".ant-input-affix-wrapper").Should().BeEmpty();
            var button = cut.Find(".ant-select > button.ant-select-clear.erase");
            button.GetAttribute("style").Should().Contain("opacity:1");
            button.TextContent.Trim().Should().Be("reset");
            button.Click();
            events.Should().Equal("value:", "clear", "search:");
            cut.Instance.Value.Should().BeEmpty();
            cut.FindAll(".ant-select-clear").Should().BeEmpty();
        }

        [Fact]
        public void AllowClear_options_customize_the_button_and_can_disable_it()
        {
            JSInterop.Setup<HtmlElement>("AntDesign.interop.domInfoHelper.getInfo", _ => true);
            RenderFragment icon = builder => builder.AddContent(0, "custom clear");
            var options = new AllowClearConfig { ClearIcon = icon, Label = "Clear autocomplete", TabIndex = -1 };
            var cut = RenderComponent<AutoComplete<string>>(parameters => parameters
                .Add(x => x.Value, "Ada")
                .Add(x => x.AllowClearOptions, options));

            var clear = cut.Find("button.ant-select-clear");
            clear.TextContent.Trim().Should().Be("custom clear");
            clear.GetAttribute("aria-label").Should().Be("Clear autocomplete");
            clear.GetAttribute("tabindex").Should().Be("-1");

            cut.SetParametersAndRender(parameters => parameters.Add(x => x.AllowClearOptions, new AllowClearConfig { Disabled = true }));
            cut.FindAll(".ant-select-clear").Should().BeEmpty();
        }

        [Fact]
        public void ConfigProvider_allow_clear_is_inherited_and_explicit_component_value_wins()
        {
            JSInterop.Setup<HtmlElement>("AntDesign.interop.domInfoHelper.getInfo", _ => true);
            var providerConfig = new ClearableComponentConfig { AllowClear = true };
            var cut = RenderComponent<ConfigProvider>(parameters => parameters
                .Add(x => x.AutoComplete, providerConfig)
                .AddChildContent<AutoComplete<string>>(child => child.Add(x => x.Value, "Ada")));

            cut.Find("button.ant-select-clear").GetAttribute("aria-label").Should().Be("Clear");
            cut.SetParametersAndRender(parameters => parameters
                .Add(x => x.AutoComplete, providerConfig)
                .AddChildContent<AutoComplete<string>>(child => child.Add(x => x.Value, "Ada").Add(x => x.AllowClear, false)));
            cut.FindAll(".ant-select-clear").Should().BeEmpty();
        }

        [Fact]
        public void ConfigProvider_popup_overflow_flows_to_autocomplete_and_local_value_wins()
        {
            var inherited = RenderComponent<ConfigProvider>(parameters => parameters
                .Add(config => config.PopupOverflow, "scroll")
                .AddChildContent<AutoComplete<string>>());

            inherited.FindComponent<AntDesign.Internal.OverlayTrigger>().Instance.BoundaryAdjustMode
                .Should().Be(TriggerBoundaryAdjustMode.InScroll);

            var local = RenderComponent<ConfigProvider>(parameters => parameters
                .Add(config => config.PopupOverflow, "scroll")
                .AddChildContent<AutoComplete<string>>(child => child
                    .Add(component => component.BoundaryAdjustMode, TriggerBoundaryAdjustMode.InView)));

            local.FindComponent<AntDesign.Internal.OverlayTrigger>().Instance.BoundaryAdjustMode
                .Should().Be(TriggerBoundaryAdjustMode.InView);
        }

        [Fact]
        public async Task Controlled_empty_suggestions_stay_closed_and_input_events_are_forwarded()
        {
            JSInterop.Setup<HtmlElement>("AntDesign.interop.domInfoHelper.getInfo", _ => true);
            var events = new List<string>();
            var cut = RenderComponent<AutoComplete<string>>(parameters => parameters
                .Add(x => x.Open, true)
                .Add(x => x.Options, new string[0])
                .Add(x => x.DebounceMilliseconds, 0)
                .Add(x => x.OnFocus, _ => events.Add("focus"))
                .Add(x => x.OnInputKeyDown, e => events.Add(e.Key))
                .Add(x => x.OnSearch, text => events.Add("search:" + text))
                .Add(x => x.OnBlur, _ => events.Add("blur")));

            var input = cut.Find("input");
            // Input registers focus through its JS listener.
            await cut.InvokeAsync(() => ((IAutoCompleteRef)cut.Instance).InputFocus(new()));
            input.KeyDown("a");
            input.Input("a");
            input.Blur();
            events.Should().Equal("focus", "a", "search:a", "blur");
            cut.FindAll(".ant-select-open").Should().BeEmpty();
            cut.Find("input").GetAttribute("aria-expanded").Should().Be("false");
        }

        [Fact]
        public void Overlay_owns_popup_width_instead_of_widening_the_padded_inner_list()
        {
            var cut = RenderComponent<AutoComplete<string>>(parameters => parameters
                .Add(x => x.PopupMatchSelectWidth, 320d)
                .Add(x => x.Value, "text"));
            var overlay = cut.FindComponent<AntDesign.Internal.OverlayTrigger>().Instance;
            overlay.PopupWidthMode.Should().Be("min-width");
            overlay.PopupWidth.Should().Be("320px");
            cut.Find(".ant-select-content").ClassList.Should().Contain("ant-select-content-has-search-value");
            cut.Instance.PopupListStyle.Should().NotContain("min-width");
            cut.SetParametersAndRender(p => p.Add(x => x.PopupMatchSelectWidth, false));
            overlay.PopupWidthMode.Should().Be("content");
        }

        [Fact]
        public void Semantic_popup_list_slots_apply_to_parent_and_option_nodes()
        {
            var autocomplete = new AntDesign.AutoComplete<string>
            {
                ClassNames = new Dictionary<string, string>
                {
                    ["popup.list"] = "custom-list",
                    ["popup.listItem"] = "custom-option"
                },
                Styles = new Dictionary<string, string>
                {
                    ["popup.list"] = "background-color: rgb(245, 250, 255)",
                    ["popup.listItem"] = "padding-inline-start: 20px"
                }
            };

            var autocompleteRef = (IAutoCompleteRef)autocomplete;
            autocompleteRef.GetSemanticClass("popup.list", null).Should().Be("custom-list");
            autocompleteRef.GetSemanticStyle("popup.list", "max-height:256px").Should()
                .Contain("max-height:256px").And.Contain("background-color: rgb(245, 250, 255)");

            var option = RenderComponent<AutoCompleteOption>(parameters => parameters
                .AddCascadingValue(autocompleteRef)
                .Add(x => x.Value, "Seattle")
                .Add(x => x.Class, "option-base")
                .Add(x => x.Style, "color: navy"));

            option.Find(".custom-option").ClassList.Should().Contain("ant-select-item").And.Contain("option-base");
            option.Find(".custom-option").GetAttribute("style").Should()
                .Contain("color: navy").And.Contain("padding-inline-start: 20px");
        }

        [Fact]
        public async Task Dropdown_refreshes_when_Options_change()
        {
            // Arrange: DOM info interop required by the component during render
            JSInterop.Setup<HtmlElement>("AntDesign.interop.domInfoHelper.getInfo", _ => true);
            JSInterop.Setup<AntDesign.JsInterop.DomRect>(JSInteropConstants.GetBoundingClientRect, _ => true)
                .SetResult(new AntDesign.JsInterop.DomRect());
            // overlay helper is invoked when showing dropdowns; just return a dummy position
            JSInterop.Setup<object>("AntDesign.interop.overlayHelper.addOverlayToContainer", _ => true);


            var options = new List<string> { "one", "two", "three" };
            var cut = RenderComponent<AutoComplete<string>>(parameters => parameters
                .Add(p => p.Options, options)
                .Add(p => p.AllowFilter, false));

            // we don't need to open the overlay; just verify internal state updates
            // initial internal list should reflect the provided options
            var field0 = cut.Instance.GetType().GetField("_filteredOptions", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var list0 = field0?.GetValue(cut.Instance) as System.Collections.IEnumerable;
            var initStrings = new List<string>();
            if (list0 != null)
            {
                foreach (var o in list0)
                {
                    if (o != null)
                    {
                        var prop = o.GetType().GetProperty("Label");
                        initStrings.Add(prop?.GetValue(o)?.ToString());
                    }
                }
            }
            initStrings.Should().Equal(new[] { "one", "two", "three" });

            // update the options collection while panel is open
            options = new List<string> { "alpha", "beta" };
            cut.SetParametersAndRender(parameters => parameters.Add(p => p.Options, options));

            // inspect internal _filteredOptions field to make sure it's updated
            var inst = cut.Instance;
            var field = inst.GetType().GetField("_filteredOptions", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            var internalList = field?.GetValue(inst) as System.Collections.IEnumerable;
            var internalStrings = new List<string>();
            if (internalList != null)
            {
                foreach (var o in internalList)
                {
                    if (o != null)
                    {
                        var prop = o.GetType().GetProperty("Label");
                        var val = prop?.GetValue(o)?.ToString();
                        internalStrings.Add(val);
                    }
                }
            }
            internalStrings.Should().Equal(new[] { "alpha", "beta" }, "internal options should update");

        }
    }
}
