// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Linq;
using System.Threading.Tasks;
using AngleSharp.Dom;
using Bunit;
using FluentAssertions;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace AntDesign.Tests.Modal
{
    public class ConfirmTests : AntDesignTestBase
    {
        private static readonly TimeSpan _timeout = TimeSpan.FromSeconds(10);

        private readonly ModalService _service;
        private readonly IRenderedComponent<ComfirmContainer> _cut;

        public ConfirmTests()
        {
            JSInterop.Mode = JSRuntimeMode.Loose;
            _service = Services.GetRequiredService<ModalService>();
            _cut = RenderComponent<ComfirmContainer>();
        }

        private IElement[] Buttons => _cut.FindAll(".ant-modal-confirm-btns button").ToArray();

        private async Task<Task<T>> OpenAsync<T>(Func<Task<T>> open)
        {
            Task<T> result = null!;
            await _cut.InvokeAsync(() => { result = open(); });
            return result;
        }

        private static async Task<T> ResultOf<T>(Task<T> task)
        {
            await Task.WhenAny(task, Task.Delay(_timeout));
            task.IsCompleted.Should().BeTrue("a closed dialog should complete the awaited task");
            return await task;
        }

        private void ShouldBeRemoved()
        {
            _cut.WaitForAssertion(() => _cut.FindComponents<Confirm>().Should().BeEmpty(), _timeout);
        }

        [Theory]
        [InlineData(ConfirmButtons.OK, "OK")]
        [InlineData(ConfirmButtons.OKCancel, "OK", "Cancel")]
        [InlineData(ConfirmButtons.YesNo, "Yes", "No")]
        [InlineData(ConfirmButtons.YesNoCancel, "Yes", "No", "Cancel")]
        [InlineData(ConfirmButtons.RetryCancel, "Retry", "Cancel")]
        [InlineData(ConfirmButtons.AbortRetryIgnore, "Abort", "Retry", "Ignore")]
        public async Task ItShouldShowTheTextsOfTheButtons(ConfirmButtons buttons, params string[] texts)
        {
            await OpenAsync(() => Services.GetRequiredService<IConfirmService>().Show("content", "title", buttons));

            Buttons.Select(x => x.TextContent.Trim()).Should().Equal(texts);
        }

        [Fact]
        public void ItShouldNotUseLatinLettersInTheUkrainianNo()
        {
            AntDesign.LocaleProvider.GetLocale("uk-UA").Confirm.NoText.Should().Be("\u041d\u0456");
        }

        [Fact]
        public async Task ItShouldCompleteWhenAllDialogsAreDestroyed()
        {
            var first = await OpenAsync(() => _service.ConfirmAsync(new ConfirmOptions()));
            var second = await OpenAsync(() => _service.ConfirmAsync(new ConfirmOptions()));

            await _cut.InvokeAsync(() => _service.DestroyAllConfirmAsync());

            (await ResultOf(first)).Should().BeFalse();
            (await ResultOf(second)).Should().BeFalse();
            ShouldBeRemoved();
        }

        [Fact]
        public async Task ItShouldCompleteWhenTheRouteChanges()
        {
            var result = await OpenAsync(() => _service.ConfirmAsync(new ConfirmOptions()));
            var kept = await OpenAsync(() => _service.ConfirmAsync(new ConfirmOptions { KeepOnRouteChange = true }));

            await _cut.InvokeAsync(() => NavigationManager.NavigateTo("next"));

            (await ResultOf(result)).Should().BeFalse();
            kept.IsCompleted.Should().BeFalse();
        }

        [Theory]
        [InlineData("CloseFeedbackAsync", ConfirmResult.Cancel)]
        [InlineData("ConfirmRef.CloseAsync", ConfirmResult.Cancel)]
        [InlineData("OkCancelRef.CancelAsync", ConfirmResult.Cancel)]
        [InlineData("OkCancelRef.OkAsync", ConfirmResult.OK)]
        public async Task ItShouldCompleteWhenTheTemplateClosesTheDialog(string method, ConfirmResult expected)
        {
            var result = await OpenAsync(() => _service.CreateConfirmAsync<Feedback, Action, string>(new ConfirmOptions(), () => { }));
            var feedback = _cut.FindComponent<Feedback>().Instance;

            await _cut.InvokeAsync(() => method switch
            {
                "CloseFeedbackAsync" => feedback.CloseFeedbackAsync(),
                "ConfirmRef.CloseAsync" => ((ConfirmRef)feedback.FeedbackRef).CloseAsync(),
                "OkCancelRef.CancelAsync" => feedback.OkCancelRef.CancelAsync(new ModalClosingEventArgs()),
                _ => feedback.OkCancelRef.OkAsync(new ModalClosingEventArgs()),
            });

            (await ResultOf(result)).Should().Be(expected);
            ShouldBeRemoved();
        }

        [Theory]
        [InlineData(false, false, true)]
        [InlineData(false, true, false)]
        [InlineData(true, false, true)]
        [InlineData(true, true, false)]
        public async Task ItShouldKeepTheResultOfTheButtonWhoseCallbackClosesTheDialog(bool navigate, bool cancel, bool expected)
        {
            var options = new ConfirmOptions
            {
                OnOk = async args =>
                {
                    args.Cancel = cancel;
                    if (navigate)
                    {
                        NavigationManager.NavigateTo("next");
                    }
                    else
                    {
                        await _service.DestroyAllConfirmAsync();
                    }
                }
            };
            var result = await OpenAsync(() => _service.ConfirmAsync(options));

            await Buttons[0].ClickAsync(new MouseEventArgs());

            (await ResultOf(result)).Should().Be(expected);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(1)]
        public async Task ItShouldNotBeLoadingWhenTheSameOptionsAreShownAgain(int button)
        {
            var clicks = 0;
            Task OnClick(ModalClosingEventArgs args)
            {
                clicks++;
                return Task.CompletedTask;
            }
            var options = new ConfirmOptions { OnOk = OnClick, OnCancel = OnClick };

            for (var i = 1; i <= 2; i++)
            {
                var result = await OpenAsync(() => _service.ConfirmAsync(options));
                _cut.FindAll(".ant-btn-loading").Should().BeEmpty();
                await Buttons[button].ClickAsync(new MouseEventArgs());
                (await ResultOf(result)).Should().Be(button == 0);
                clicks.Should().Be(i);
            }
        }

        [Fact]
        public async Task ItShouldUseTheClassNameAndZIndexOfTheOptions()
        {
            await OpenAsync(() => _service.InfoAsync(new ConfirmOptions { ClassName = "my-confirm", ZIndex = 2000 }));

            _cut.FindAll(".ant-modal-confirm.ant-modal-confirm-info.my-confirm").Should().HaveCount(1);
            _cut.Find(".ant-modal-mask").GetAttribute("style").Should().Contain("z-index:2000;");
            _cut.Find(".ant-modal-wrap").GetAttribute("style").Should().Contain("z-index:2000;");
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task ItShouldCallTheCurrentTemplateAfterReopening(bool closeByRef)
        {
            var created = 0;
            var confirmed = 0;
            var confirmRef = await _cut.InvokeAsync(() => _service.CreateConfirm<Feedback, Action, string>(new ConfirmOptions(), () => created++));
            await _cut.InvokeAsync(() => confirmRef.UpdateConfigAsync());
            _cut.FindComponent<Feedback>().Instance.OnOk = () => confirmed = 1;

            await (closeByRef ? _cut.InvokeAsync(() => confirmRef.CloseAsync()) : Buttons[0].ClickAsync(new MouseEventArgs()));
            ShouldBeRemoved();
            confirmed = 0;
            await _cut.InvokeAsync(() => confirmRef.OpenAsync());
            created.Should().Be(2);
            _cut.FindComponent<Feedback>().Instance.OnOk = () => confirmed = 2;
            await Buttons[0].ClickAsync(new MouseEventArgs());

            confirmed.Should().Be(2);
        }

        [Fact]
        public async Task ItShouldCallTheCurrentTemplateAfterReopeningAModal()
        {
            var cut = RenderComponent<ModalContainer>();
            var confirmed = 0;
            var options = new ModalOptions { DestroyOnClose = true };
            var modalRef = await cut.InvokeAsync(() => _service.CreateModal<Feedback, Action, string>(options, () => { }));
            cut.FindComponent<Feedback>().Instance.OnOk = () => confirmed = 1;

            await cut.Find(".ant-btn-primary").ClickAsync(new MouseEventArgs());
            confirmed.Should().Be(1);
            cut.WaitForAssertion(() => cut.FindComponents<Feedback>().Should().BeEmpty(), _timeout);
            await cut.InvokeAsync(() => modalRef.OpenAsync());
            cut.FindComponent<Feedback>().Instance.OnOk = () => confirmed = 2;
            await cut.Find(".ant-btn-primary").ClickAsync(new MouseEventArgs());

            confirmed.Should().Be(2);
        }

        public class Feedback : FeedbackComponent<Action, string>
        {
            public Action OnOk { get; set; } = () => { };

            protected override void OnInitialized()
            {
                Options();
                base.OnInitialized();
            }

            public override Task OnFeedbackOkAsync(ModalClosingEventArgs args)
            {
                OnOk();
                return Task.CompletedTask;
            }
        }
    }
}
