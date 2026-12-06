// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using AntDesign.JsInterop;
using Bunit;
using FluentAssertions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using OneOf;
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
                .Add(x => x.Class, "test"));

            component.Find("input").ClassList.Contains("test").Should().BeTrue();
        }

        [Fact]
        public void AutoComplete_renders_custom_suffix()
        {
            JSInterop.Setup<HtmlElement>("AntDesign.interop.domInfoHelper.getInfo", _ => true);
            RenderFragment suffix = builder =>
            {
                builder.OpenElement(0, "span");
                builder.AddAttribute(1, "class", "custom-autocomplete-suffix");
                builder.AddContent(2, "suffix");
                builder.CloseElement();
            };

            var component = RenderComponent<AutoComplete<string>>(parameters => parameters
                .Add(x => x.Suffix, suffix));

            component.Find(".custom-autocomplete-suffix").TextContent.Should().Be("suffix");
        }

        [Fact]
        public void AutoComplete_applies_error_status_to_input()
        {
            JSInterop.Setup<HtmlElement>("AntDesign.interop.domInfoHelper.getInfo", _ => true);

            var component = RenderComponent<AutoComplete<string>>(parameters => parameters
                .Add(x => x.Status, "error"));

            component.Find("input").ClassList.Contains("ant-input-status-error").Should().BeTrue();
        }

        [Fact]
        public void AutoComplete_applies_semantic_classes_and_styles()
        {
            JSInterop.Setup<HtmlElement>("AntDesign.interop.domInfoHelper.getInfo", _ => true);
            var classes = new Dictionary<string, string>
            {
                ["root"] = "semantic-root",
                ["input"] = "semantic-input",
                ["prefix"] = "semantic-prefix",
                ["clear"] = "semantic-clear",
            };
            var styles = new Dictionary<string, Dictionary<string, string>>
            {
                ["input"] = new Dictionary<string, string> { ["backgroundColor"] = "pink" },
                ["clear"] = new Dictionary<string, string> { ["color"] = "red" },
            };
            RenderFragment prefix = builder => builder.AddContent(0, "City");

            var component = RenderComponent<AutoComplete<string>>(parameters => parameters
                .Add(x => x.Value, "Paris")
                .Add(x => x.Prefix, prefix)
                .Add(x => x.AllowClear, true)
                .Add(x => x.ClassNames, OneOf<Dictionary<string, string>, Func<AutoCompleteSemanticContext<string>, Dictionary<string, string>>>.FromT0(classes))
                .Add(x => x.Styles, OneOf<Dictionary<string, Dictionary<string, string>>, Func<AutoCompleteSemanticContext<string>, Dictionary<string, Dictionary<string, string>>>>.FromT0(styles)));

            component.Find(".semantic-root").Should().NotBeNull();
            component.Find("input.semantic-input").GetAttribute("style").Should().Contain("background-color: pink");
            component.Find(".ant-input-prefix.semantic-prefix").TextContent.Should().Be("City");
            component.Find(".ant-input-clear-icon.semantic-clear").GetAttribute("style").Should().Contain("color: red");
        }

        [Fact]
        public void AutoComplete_supports_custom_clear_icon()
        {
            JSInterop.Setup<HtmlElement>("AntDesign.interop.domInfoHelper.getInfo", _ => true);
            var cleared = false;
            RenderFragment clearIcon = builder =>
            {
                builder.OpenElement(0, "span");
                builder.AddAttribute(1, "class", "custom-clear-icon");
                builder.AddContent(2, "clear");
                builder.CloseElement();
            };

            var component = RenderComponent<AutoComplete<string>>(parameters => parameters
                .Add(x => x.Value, "Paris")
                .Add(x => x.AllowClear, true)
                .Add(x => x.ClearIcon, clearIcon)
                .Add(x => x.OnClear, _ => cleared = true));

            component.Find(".custom-clear-icon").TextContent.Should().Be("clear");
            component.Find(".ant-input-clear-icon").Click();

            cleared.Should().BeTrue();
            component.Find("input").GetAttribute("value").Should().BeNullOrEmpty();
        }

        [Fact]
        public void AutoComplete_allow_clear_options_configure_accessibility()
        {
            JSInterop.Setup<HtmlElement>("AntDesign.interop.domInfoHelper.getInfo", _ => true);
            var options = new AutoCompleteAllowClearConfig
            {
                Label = "Clear city",
                TabIndex = -1,
            };

            var component = RenderComponent<AutoComplete<string>>(parameters => parameters
                .Add(x => x.Value, "Paris")
                .Add(x => x.AllowClearOptions, options));

            var clear = component.Find(".ant-input-clear-icon");
            clear.GetAttribute("role").Should().Be("button");
            clear.GetAttribute("aria-label").Should().Be("Clear city");
            clear.GetAttribute("tabindex").Should().Be("-1");
        }

        [Fact]
        public void AutoComplete_allow_clear_options_can_hide_the_clear_control()
        {
            JSInterop.Setup<HtmlElement>("AntDesign.interop.domInfoHelper.getInfo", _ => true);
            var component = RenderComponent<AutoComplete<string>>(parameters => parameters
                .Add(x => x.Value, "Paris")
                .Add(x => x.AllowClear, true)
                .Add(x => x.AllowClearOptions, new AutoCompleteAllowClearConfig { Disabled = true }));

            component.FindAll(".ant-input-clear-icon").Should().BeEmpty();
        }

        [Fact]
        public void AutoComplete_inherits_global_allow_clear_options()
        {
            JSInterop.Setup<HtmlElement>("AntDesign.interop.domInfoHelper.getInfo", _ => true);
            var config = new AutoCompleteConfig
            {
                AllowClear = new AutoCompleteAllowClearConfig { Label = "Clear globally", TabIndex = 2 },
            };

            var component = RenderComponent<ConfigProvider>(parameters => parameters
                .Add(x => x.AutoComplete, config)
                .AddChildContent<AutoComplete<string>>(child => child
                    .Add(x => x.Value, "Paris")
                    .Add(x => x.AllowClear, true)));

            var clear = component.Find(".ant-input-clear-icon");
            clear.GetAttribute("aria-label").Should().Be("Clear globally");
            clear.GetAttribute("tabindex").Should().Be("2");
        }

        [Theory]
        [InlineData("outlined")]
        [InlineData("filled")]
        [InlineData("borderless")]
        [InlineData("underlined")]
        public void AutoComplete_applies_input_variant(string variant)
        {
            JSInterop.Setup<HtmlElement>("AntDesign.interop.domInfoHelper.getInfo", _ => true);

            var component = RenderComponent<AutoComplete<string>>(parameters => parameters
                .Add(x => x.Variant, variant));

            component.Find("input").ClassList.Contains($"ant-input-{variant}").Should().BeTrue();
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
