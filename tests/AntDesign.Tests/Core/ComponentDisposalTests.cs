// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Linq;
using System.Reflection;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Xunit;

namespace AntDesign.Tests.Core
{
    public class ComponentDisposalTests : AntDesignTestBase
    {
        // An exception on the finalizer thread ends the process, and Dispose(bool) of any component may throw.
        [Fact]
        public void Components_do_not_have_a_finalizer()
        {
            var finalizable = typeof(AntComponentBase).Assembly.GetTypes()
                .Where(type => typeof(IComponent).IsAssignableFrom(type) && !type.IsInterface)
                .Where(type => type.GetMethod("Finalize", BindingFlags.Instance | BindingFlags.NonPublic)!.DeclaringType != typeof(object))
                .Select(type => type.Name);

            Assert.Empty(finalizable);
        }

        [Fact]
        public void Steps_without_children_can_be_disposed()
        {
            RenderComponent<AntDesign.Steps>();

            Assert.Null(Record.Exception(DisposeComponents));
        }

        [Fact]
        public void Step_outside_of_Steps_can_be_disposed()
        {
            var step = new Step();

            Assert.Null(Record.Exception(step.Dispose));
        }

        // An error boundary does the same when a sibling of AutoComplete throws.
        [Fact]
        public void AutoComplete_can_be_removed_by_the_render_that_created_it()
        {
            var cut = RenderComponent<SelfClosingPage>();

            Assert.Equal("closed", cut.Markup);
        }

        private class SelfClosingPage : ComponentBase
        {
            private bool _closed;

            private void Close()
            {
                _closed = true;
                StateHasChanged();
            }

            protected override void BuildRenderTree(RenderTreeBuilder builder)
            {
                if (_closed)
                {
                    builder.AddContent(0, "closed");
                    return;
                }

                builder.OpenComponent<AutoComplete<string>>(1);
                builder.CloseComponent();
                builder.OpenComponent<InitCallback>(2);
                builder.AddAttribute(3, nameof(InitCallback.OnInit), (Action)Close);
                builder.CloseComponent();
            }
        }

        private class InitCallback : ComponentBase
        {
            [Parameter] public Action? OnInit { get; set; }

            protected override void OnInitialized() => OnInit?.Invoke();
        }
    }
}
