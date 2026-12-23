// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Threading.Tasks;
using Bunit;
using FluentAssertions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.RenderTree;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace AntDesign.Tests.Mentions
{
#pragma warning disable BL0006 // the render tree shows which updates are sent to the browser

    /// <summary>
    /// On Blazor Server the user types on while the server still works on the previous characters.
    /// </summary>
    public class MentionsTypingTests : AntDesignTestBase
    {
        [Fact]
        public async Task Characters_typed_ahead_of_the_server_are_kept()
        {
            JSInterop.Mode = JSRuntimeMode.Loose;
            using var browser = new SlowBrowser(Services);
            await browser.OpenAsync(value => value);

            browser.Type("@ab");
            await browser.ProcessEventAsync();
            browser.Text.Should().Be("@ab");

            browser.Type("c");
            await browser.ProcessEventAsync();
            await browser.ProcessEventAsync();
            await browser.ProcessEventAsync();

            browser.Text.Should().Be("@abc");
            browser.BoundValue.Should().Be("@abc");
        }

        [Fact]
        public async Task Value_changed_by_the_parent_is_shown()
        {
            JSInterop.Mode = JSRuntimeMode.Loose;
            using var browser = new SlowBrowser(Services);
            await browser.OpenAsync(value => value.ToUpperInvariant());

            browser.Type("ab");
            await browser.ProcessEventAsync();
            await browser.ProcessEventAsync();

            browser.Text.Should().Be("AB");
        }

        // bUnit has no text of the textarea that differs from the rendered value
        private sealed class SlowBrowser : Renderer
        {
            private readonly Queue<string> _events = new();
            private EventCallback<string> _valueChanged;
            private ulong _inputHandler;
            private int _inputOwner;

            public SlowBrowser(IServiceProvider services) : base(services, NullLoggerFactory.Instance)
            {
            }

            public override Dispatcher Dispatcher { get; } = Dispatcher.CreateDefault();

            // the text that the user sees
            public string Text { get; private set; } = "";

            public string BoundValue { get; private set; } = "";

            public Task OpenAsync(Func<string, string> onChanged) => Dispatcher.InvokeAsync(() =>
            {
                var page = new Page(builder =>
                {
                    builder.OpenComponent<AntDesign.Mentions>(0);
                    builder.AddAttribute(1, nameof(AntDesign.Mentions.Value), BoundValue);
                    builder.AddAttribute(2, nameof(AntDesign.Mentions.ValueChanged), _valueChanged);
                    builder.CloseComponent();
                });
                _valueChanged = EventCallback.Factory.Create<string>(page, value => BoundValue = onChanged(value));
                return RenderRootComponentAsync(AssignRootComponentId(page));
            });

            public void Type(string characters)
            {
                foreach (var character in characters)
                {
                    Text += character;
                    _events.Enqueue(Text);
                }
            }

            public Task ProcessEventAsync()
            {
                var text = _events.Dequeue();
                var field = new EventFieldInfo { ComponentId = _inputOwner, FieldValue = text };
                return Dispatcher.InvokeAsync(() => DispatchEventAsync(_inputHandler, field, new ChangeEventArgs { Value = text }));
            }

            protected override Task UpdateDisplayAsync(in RenderBatch renderBatch)
            {
                var frames = renderBatch.ReferenceFrames.Array;

                foreach (var diff in renderBatch.UpdatedComponents.Array.Take(renderBatch.UpdatedComponents.Count))
                {
                    foreach (var edit in diff.Edits.Where(x => x.Type is RenderTreeEditType.PrependFrame or RenderTreeEditType.SetAttribute))
                    {
                        var frame = frames[edit.ReferenceFrameIndex];
                        var length = frame.FrameType == RenderTreeFrameType.Element ? frame.ElementSubtreeLength : 1;
                        foreach (var attribute in frames.Skip(edit.ReferenceFrameIndex).Take(length).Where(x => x.FrameType == RenderTreeFrameType.Attribute))
                        {
                            if (attribute.AttributeName == "oninput")
                            {
                                _inputHandler = attribute.AttributeEventHandlerId;
                                _inputOwner = diff.ComponentId;
                            }
                            else if (attribute.AttributeName == "value")
                            {
                                Text = attribute.AttributeValue?.ToString() ?? "";
                            }
                        }
                    }
                }

                return Task.CompletedTask;
            }

            protected override void HandleException(Exception exception) => ExceptionDispatchInfo.Capture(exception).Throw();
        }

        private sealed class Page : ComponentBase
        {
            private readonly RenderFragment _content;

            public Page(RenderFragment content) => _content = content;

            protected override void BuildRenderTree(RenderTreeBuilder builder) => _content(builder);
        }
    }
#pragma warning restore BL0006
}
