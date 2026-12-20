// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Bunit;
using FluentAssertions;
using Microsoft.AspNetCore.Components;
using Xunit;

namespace AntDesign.Tests
{
    public class ComponentPropsTests : AntDesignTestBase
    {
        [Fact]
        public void Generated_button_props_preserve_the_component_default_shape()
        {
            new ButtonProps().Shape.Should().Be(ButtonShape.Rectangle);
        }

        [Fact]
        public void Modal_default_buttons_are_not_rendered_as_circles()
        {
            JSInterop.Mode = JSRuntimeMode.Loose;
            var cut = RenderComponent<AntDesign.Modal>(parameters => parameters
                .Add(p => p.Visible, true));

            cut.FindAll(".ant-modal-footer .ant-btn-circle").Should().BeEmpty();
        }

        [Fact]
        public void Component_props_provider_applies_an_explicit_button_shape()
        {
            var cut = RenderComponent<ComponentPropsProvider>(parameters => parameters
                .Add(p => p.Props, new ComponentPropsCollection(new ButtonProps { Shape = ButtonShape.Circle }))
                .Add(p => p.ChildContent, builder =>
                {
                    builder.OpenComponent<AntDesign.Button>(0);
                    builder.AddAttribute(1, "ChildContent", (RenderFragment)(content => content.AddContent(0, "Action")));
                    builder.CloseComponent();
                }));

            cut.Find(".ant-btn").ClassList.Should().Contain("ant-btn-circle");
        }

        [Fact]
        public void Component_props_provider_applies_an_inherited_parameter()
        {
            var cut = RenderComponent<ComponentPropsProvider>(parameters => parameters
                .Add(p => p.Props, new ComponentPropsCollection(new InputProps<string> { Class = "inherited-class" }))
                .Add(p => p.ChildContent, builder =>
                {
                    builder.OpenComponent<AntDesign.Input<string>>(0);
                    builder.CloseComponent();
                }));

            cut.Find("input").ClassList.Should().Contain("inherited-class");
        }

        [Fact]
        public void Component_props_provider_applies_a_generic_input_parameter()
        {
            var cut = RenderComponent<ComponentPropsProvider>(parameters => parameters
                .Add(p => p.Props, new ComponentPropsCollection(new InputProps<string> { AllowClear = true }))
                .Add(p => p.ChildContent, builder =>
                {
                    builder.OpenComponent<AntDesign.Input<string>>(0);
                    builder.CloseComponent();
                }));

            cut.FindComponent<AntDesign.Input<string>>().Instance.AllowClear.Should().BeTrue();
        }
    }
}
