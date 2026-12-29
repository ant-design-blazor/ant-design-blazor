// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Bunit;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace AntDesign.Tests.Notification
{
    public class NotificationServiceTests : AntDesignTestBase
    {
        private static readonly TimeSpan _timeout = TimeSpan.FromSeconds(10);

        private readonly INotificationService _service;
        private readonly IRenderedComponent<AntDesign.Notification> _cut;

        public NotificationServiceTests()
        {
            JSInterop.Mode = JSRuntimeMode.Loose;
            _service = Services.GetRequiredService<INotificationService>();
            _cut = RenderComponent<AntDesign.Notification>();
        }

        private IEnumerable<string> Titles => _cut.FindAll(".ant-notification-notice-message").Select(x => x.TextContent.Trim());

        [Fact]
        public async Task ItShouldReturnTheRefOfANotificationThatNeverClosesAutomatically()
        {
            var opening = _cut.InvokeAsync(() => _service.Open(new NotificationConfig { Message = "Test", Duration = 0 }));

            await Task.WhenAny(opening, Task.Delay(_timeout));
            opening.IsCompleted.Should().BeTrue("Open should not wait for a notification that never closes automatically");
            Titles.Should().Equal("Test");

            var notificationRef = await opening;
            await _cut.InvokeAsync(() => notificationRef.CloseAsync());
            _cut.WaitForAssertion(() => Titles.Should().BeEmpty(), _timeout);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task ItShouldReturnTheRefOfAWarning(bool useAlias)
        {
            var config = new NotificationConfig { Message = "Test", Duration = 0.01 };

            var notificationRef = await _cut.InvokeAsync(() => useAlias ? _service.Warn(config) : _service.Warning(config));

            notificationRef.Should().NotBeNull();
            notificationRef.Config.Should().BeSameAs(config);
        }

        [Fact]
        public async Task ItShouldUpdateThePageFromOnClose()
        {
            var page = RenderComponent<CloseCounter>();
            var config = new NotificationConfig { Message = "Test", Duration = 0.01 };
            config.OnClose += page.Instance.OnClose;

            await _cut.InvokeAsync(() => { _ = _service.Open(config); });

            page.WaitForAssertion(() => page.Markup.Should().Be("closed 1"), _timeout);
            _cut.WaitForAssertion(() => Titles.Should().BeEmpty(), _timeout);
        }

        [Fact]
        public async Task ItShouldNotRemoveNotificationsWhileTheRendererIsBusy()
        {
            await _cut.InvokeAsync(() => { _ = _service.Open(new NotificationConfig { Message = "closing", Duration = 0.01 }); });
            _cut.WaitForElement(".ant-notification-fade-leave", _timeout);

            await _cut.InvokeAsync(() =>
            {
                // The leave animation takes 500 ms, so the removal is due before the next notification opens
                Thread.Sleep(600);
                _ = _service.Open(new NotificationConfig { Message = "new", Duration = 0 });

                Titles.Should().Equal("closing", "new");
            });

            _cut.WaitForAssertion(() => Titles.Should().Equal("new"), _timeout);
        }

        [Fact]
        public async Task ItShouldRemoveAllNotificationsOnDestroy()
        {
            await _cut.InvokeAsync(() =>
            {
                _ = _service.Open(new NotificationConfig { Message = "first", Duration = 0 });
                _ = _service.Open(new NotificationConfig { Message = "second", Duration = 0, Placement = NotificationPlacement.BottomLeft });
            });
            Titles.Should().HaveCount(2);

            await _cut.InvokeAsync(() => _service.Destroy());

            Titles.Should().BeEmpty();
        }
    }
}
