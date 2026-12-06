// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Collections.Generic;
using AntDesign.JsInterop;
using Bunit;
using OneOf;
using Xunit;

namespace AntDesign.Tests.Select
{
    public class SelectSemanticDomTests : AntDesignTestBase
    {
        [Fact]
        public void Semantic_maps_apply_to_select_root_and_input()
        {
            JSInterop.Mode = JSRuntimeMode.Loose;
            JSInterop.Setup<DomRect>(JSInteropConstants.GetBoundingClientRect, _ => true).SetResult(new DomRect());
            var classNames = new Dictionary<string, string>
            {
                ["root"] = "custom-root",
                ["input"] = "custom-input",
                ["placeholder"] = "custom-placeholder",
                ["suffix"] = "custom-suffix",
            };
            var styles = new Dictionary<string, Dictionary<string, string>>
            {
                ["root"] = new() { ["backgroundColor"] = "#f6ffed" },
                ["input"] = new() { ["color"] = "red" },
            };

            var cut = Context.RenderComponent<AntDesign.Select<string, string>>(parameters => parameters
                .Add(x => x.Placeholder, "Choose")
                .Add(x => x.ClassNames, (OneOf<Dictionary<string, string>, System.Func<SelectSemanticContext<string, string>, Dictionary<string, string>>>)classNames)
                .Add(x => x.Styles, (OneOf<Dictionary<string, Dictionary<string, string>>, System.Func<SelectSemanticContext<string, string>, Dictionary<string, Dictionary<string, string>>>>)styles));

            Assert.Contains("custom-root", cut.Find(".ant-select").ClassName);
            Assert.Contains("background-color: #f6ffed;", cut.Find(".ant-select").GetAttribute("style"));
            Assert.Contains("custom-input", cut.Find("input").ClassName);
            Assert.Contains("color: red;", cut.Find("input").GetAttribute("style"));
            Assert.Contains("custom-placeholder", cut.Find(".ant-select-selection-placeholder").ClassName);
            Assert.Contains("custom-suffix", cut.Find(".ant-select-arrow").ClassName);
        }

        [Fact]
        public void Semantic_class_callback_receives_current_select_parameters()
        {
            JSInterop.Mode = JSRuntimeMode.Loose;
            JSInterop.Setup<DomRect>(JSInteropConstants.GetBoundingClientRect, _ => true).SetResult(new DomRect());
            var cut = Context.RenderComponent<AntDesign.Select<string, string>>(parameters => parameters
                .Add(x => x.Placeholder, "Callback placeholder")
                .Add(x => x.ClassNames, (OneOf<Dictionary<string, string>, System.Func<SelectSemanticContext<string, string>, Dictionary<string, string>>>)((context) =>
                {
                    Assert.Equal("Callback placeholder", context.Props.Placeholder);
                    return new Dictionary<string, string> { ["root"] = "callback-root" };
                })));

            Assert.Contains("callback-root", cut.Find(".ant-select").ClassName);
        }
    }
}
