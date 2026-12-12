// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Collections.Generic;
using AntDesign.JsInterop;
using Bunit;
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
            var styles = new Dictionary<string, string>
            {
                ["root"] = "background-color: #f6ffed;",
                ["input"] = "color: red;",
            };

            var cut = Context.RenderComponent<AntDesign.Select<string, string>>(parameters => parameters
                .Add(x => x.Placeholder, "Choose")
                .Add(x => x.ClassNames, classNames)
                .Add(x => x.Styles, styles));

            Assert.Contains("custom-root", cut.Find(".ant-select").ClassName);
            Assert.Contains("background-color: #f6ffed;", cut.Find(".ant-select").GetAttribute("style"));
            Assert.Contains("custom-input", cut.Find("input").ClassName);
            Assert.Contains("color: red;", cut.Find("input").GetAttribute("style"));
            Assert.Contains("custom-placeholder", cut.Find(".ant-select-placeholder").ClassName);
            Assert.Contains("custom-suffix", cut.Find(".ant-select-suffix").ClassName);
        }

        [Fact]
        public void Semantic_class_callback_receives_current_select_parameters()
        {
            JSInterop.Mode = JSRuntimeMode.Loose;
            JSInterop.Setup<DomRect>(JSInteropConstants.GetBoundingClientRect, _ => true).SetResult(new DomRect());
            var cut = Context.RenderComponent<AntDesign.Select<string, string>>(parameters => parameters
                .Add(x => x.Placeholder, "Callback placeholder")
                .Add(x => x.ClassNamesFunc, select =>
                {
                    Assert.Equal("Callback placeholder", select.Placeholder);
                    return new Dictionary<string, string> { ["root"] = "callback-root" };
                }));

            Assert.Contains("callback-root", cut.Find(".ant-select").ClassName);
        }
    }
}
