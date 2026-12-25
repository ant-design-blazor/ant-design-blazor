// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Linq;
using System.Reflection;
using Bunit;
using FluentAssertions;
using Microsoft.AspNetCore.Components;
using Xunit;

namespace AntDesign.Tests
{
    public class ComponentPropsTests : AntDesignTestBase
    {
        [Fact]
        public void Legacy_button_props_preserve_the_component_default_shape()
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
            var buttonProps = new ComponentProps("AntDesign.Button");
            buttonProps.SetValue("Shape", ButtonShape.Circle);

            var cut = RenderComponent<ComponentPropsProvider>(parameters => parameters
                .Add(p => p.Props, new ComponentPropsCollection(buttonProps))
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
            var inputProps = new ComponentProps("AntDesign.Input`1");
            inputProps.SetValue("Class", "inherited-class");

            var cut = RenderComponent<ComponentPropsProvider>(parameters => parameters
                .Add(p => p.Props, new ComponentPropsCollection(inputProps))
                .Add(p => p.ChildContent, builder =>
                {
                    builder.OpenComponent<AntDesign.Input<string>>(0);
                    builder.CloseComponent();
                }));

            cut.Find("input").ClassList.Should().Contain("inherited-class");
        }

        [Fact]
        public void Source_generator_runs_on_the_compiler_of_the_first_net6_sdk()
        {
            // An SDK with an older compiler than the one referenced here skips the generator with warning CS9057.
            var compiler = Assembly.Load("AntDesign.SourceGenerators").GetReferencedAssemblies()
                .Single(assembly => assembly.Name == "Microsoft.CodeAnalysis");

            compiler.Version.Should().BeLessOrEqualTo(new Version(4, 0, 0, 0));
        }
    }
}
