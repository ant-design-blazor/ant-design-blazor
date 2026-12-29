// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AntDesign.Tests.Notification;
using Bunit;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace AntDesign.Tests.Message
{
    public class MessageServiceTests : AntDesignTestBase
    {
        private static readonly TimeSpan _timeout = TimeSpan.FromSeconds(10);

        private readonly IMessageService _service;
        private readonly IRenderedComponent<AntDesign.Message> _cut;
        private readonly IRenderedComponent<CloseCounter> _page;

        public MessageServiceTests()
        {
            JSInterop.Mode = JSRuntimeMode.Loose;
            _service = Services.GetRequiredService<IMessageService>();
            _cut = RenderComponent<AntDesign.Message>();
            _page = RenderComponent<CloseCounter>();
        }

        private IEnumerable<string> Messages => _cut.FindAll(".ant-message-notice").Select(x => x.TextContent.Trim());

        private void ShouldBeClosedOnce()
        {
            _page.WaitForAssertion(() => _page.Markup.Should().Be("closed 1"), _timeout);
            _cut.WaitForAssertion(() => Messages.Should().BeEmpty(), _timeout);
        }

        [Fact]
        public async Task ItShouldUpdateThePageFromOnCloseAfterTheDuration()
        {
            await _cut.InvokeAsync(() => _service.Info("Test", 0.01, _page.Instance.OnClose));

            ShouldBeClosedOnce();
        }

        [Fact]
        public async Task ItShouldUpdateThePageFromOnCloseWhenTheTaskIsStarted()
        {
            var config = new MessageConfig { Content = "Test", Duration = 0 };
            config.OnClose += _page.Instance.OnClose;
            Task closing = null!;
            await _cut.InvokeAsync(() => { closing = _service.LoadingAsync(config); });
            Messages.Should().Equal("Test");

            closing.Start();

            ShouldBeClosedOnce();
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task ItShouldUpdateThePageFromOnCloseOfLoadingWhen(bool useConfig)
        {
            await _cut.InvokeAsync(() => useConfig
                ? _service.LoadingWhen(() => Task.CompletedTask, new MessageConfig { Content = "Test" }, _page.Instance.OnClose)
                : _service.LoadingWhen(() => Task.CompletedTask, "Test", _page.Instance.OnClose));

            ShouldBeClosedOnce();
        }

        [Fact]
        public async Task ItShouldUseDurationAndOnCloseTogetherWithAConfig()
        {
            await _cut.InvokeAsync(() => _service.Success(new MessageConfig { Content = "Test", Duration = 0 }, 0.01, _page.Instance.OnClose));

            ShouldBeClosedOnce();
        }

        [Fact]
        public async Task ItShouldKeepTheDurationOfTheConfig()
        {
            await _cut.InvokeAsync(() => _service.Success(new MessageConfig { Content = "Test", Duration = 0.01 }, onClose: _page.Instance.OnClose));

            ShouldBeClosedOnce();
        }

        [Fact]
        public async Task ItShouldReplaceAMessageThatNeverClosesAutomaticallyAboveMaxCount()
        {
            await _cut.InvokeAsync(() =>
            {
                _service.Config(new MessageGlobalConfig { MaxCount = 1 });
                _service.Loading("loading", 0);
                _service.Success("done", 0);
            });

            Messages.Should().Equal("done");
        }

        [Fact]
        public async Task ItShouldRemoveTheOldestMessagesAboveMaxCount()
        {
            await _cut.InvokeAsync(() =>
            {
                _service.Config(new MessageGlobalConfig { MaxCount = 3 });
                for (var i = 1; i <= 20; i++)
                {
                    _service.Info($"{i}", 60);
                }
            });

            Messages.Should().Equal("18", "19", "20");
        }

        [Fact]
        public async Task ItShouldUpdateAMessageByKeyWithoutRemovingOthersAtMaxCount()
        {
            await _cut.InvokeAsync(() =>
            {
                _service.Config(new MessageGlobalConfig { MaxCount = 2 });
                _service.Info(new MessageConfig { Key = "a", Content = "a1", Duration = 60 });
                _service.Info(new MessageConfig { Key = "b", Content = "b1", Duration = 60 });
                _service.Info(new MessageConfig { Key = "a", Content = "a2", Duration = 60 });
            });

            Messages.Should().Equal("a2", "b1");
        }
    }
}
