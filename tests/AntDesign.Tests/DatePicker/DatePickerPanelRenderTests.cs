// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading.Tasks;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Xunit;

namespace AntDesign.Tests.DatePicker
{
    public class DatePickerPanelRenderTests : AntDesignTestBase
    {
        [Fact]
        public async Task Panel_render_wraps_the_default_date_picker_panel()
        {
            JSInterop.Mode = JSRuntimeMode.Loose;
            var panelRender = (RenderFragment<RenderFragment>)(panel => builder =>
            {
                builder.OpenElement(0, "section");
                builder.AddAttribute(1, "class", "custom-picker-panel");
                builder.AddContent(2, panel);
                builder.CloseElement();
            });

            var cut = Context.RenderComponent<AntDesign.DatePicker<DateTime>>(parameters => parameters
                .Add(x => x.PanelRender, panelRender));

            cut.Find("input").Click();
            await Task.Delay(1);
            cut.WaitForAssertion(() => Assert.NotNull(cut.Find(".custom-picker-panel .ant-picker-date-panel")));
        }

        [Fact]
        public async Task Components_can_replace_a_picker_mode_panel()
        {
            JSInterop.Mode = JSRuntimeMode.Loose;
            var components = new DatePickerComponents<DateTime>();
            components.Panels[DatePickerType.Year] = context => builder =>
            {
                builder.OpenElement(0, "section");
                builder.AddAttribute(1, "class", "custom-year-panel");
                builder.AddContent(2, context.PanelType.ToString());
                builder.CloseElement();
            };

            var cut = Context.RenderComponent<AntDesign.DatePicker<DateTime>>(parameters => parameters
                .Add(x => x.Picker, DatePickerType.Year)
                .Add(x => x.Components, components));

            cut.Find("input").Click();
            await Task.Delay(1);

            cut.WaitForAssertion(() =>
            {
                Assert.Equal("Year", cut.Find(".custom-year-panel").TextContent);
                Assert.Empty(cut.FindAll(".ant-picker-year-panel"));
            });
        }


    }
}
