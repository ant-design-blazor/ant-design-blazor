// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Threading.Tasks;
using AngleSharp.Dom;
using Bunit;
using FluentAssertions;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace AntDesign.Tests.Modal
{
    public class ModalTests : AntDesignTestBase
    {
        public ModalTests()
        {
            JSInterop.Mode = JSRuntimeMode.Loose;
        }

        [Theory]
        [InlineData("click on the mask", true)]
        [InlineData("click in the dialog, then on the mask", true)]
        [InlineData("scrollbar or right button", false)]
        [InlineData("press in the dialog, release on the mask", false)]
        public async Task ItShouldCloseOnlyOnAClickOnTheMask(string action, bool closes)
        {
            var closeCount = 0;
            var cut = RenderComponent<AntDesign.Modal>(parameters => parameters
                .Add(x => x.Visible, true)
                .Add(x => x.VisibleChanged, () => closeCount++));

            const string Mask = ".ant-modal-wrap";
            const string Dialog = ".ant-modal";
            // The opened modal renders again in the background. The elements are found and used inside the dispatcher,
            // so that no render can replace them in between.
            await cut.InvokeAsync(() =>
            {
                switch (action)
                {
                    case "click on the mask":
                        Raise(cut.Find(Mask), "onmousedown", "onmouseup", "onclick");
                        break;
                    case "click in the dialog, then on the mask":
                        Raise(cut.Find(Dialog), "onmousedown", "onmouseup", "onclick");
                        closeCount.Should().Be(0);
                        Raise(cut.Find(Mask), "onmousedown", "onmouseup", "onclick");
                        break;
                    case "scrollbar or right button":
                        // The browser raises no click event for them
                        Raise(cut.Find(Mask), "onmousedown", "onmouseup");
                        break;
                    case "press in the dialog, release on the mask":
                        // The browser raises the click event on the closest common parent
                        Raise(cut.Find(Dialog), "onmousedown");
                        Raise(cut.Find(Mask), "onmouseup", "onclick");
                        break;
                }
            });

            closeCount.Should().Be(closes ? 1 : 0);
        }

        private static void Raise(IElement element, params string[] eventNames)
        {
            foreach (var eventName in eventNames)
            {
                try
                {
                    element.TriggerEvent(eventName, new MouseEventArgs());
                }
                catch (MissingEventHandlerException)
                {
                    // A browser raises events without a handler, too
                }
            }
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void ItShouldFollowWidthAndStyle(bool reopen)
        {
            var cut = RenderComponent<AntDesign.Modal>(parameters => parameters
                .Add(x => x.Visible, true)
                .Add(x => x.Width, 520d)
                .Add(x => x.Style, "top: 20px"));
            cut.WaitForAssertion(() => cut.Find(".ant-modal").GetAttribute("style").Should().Contain("width:520px").And.Contain("top: 20px"));

            if (reopen)
            {
                cut.SetParametersAndRender(parameters => parameters.Add(x => x.Visible, false));
            }
            cut.SetParametersAndRender(parameters => parameters
                .Add(x => x.Visible, true)
                .Add(x => x.Width, 900d)
                .Add(x => x.Style, "top: 60px"));

            cut.WaitForAssertion(() => cut.Find(".ant-modal").GetAttribute("style").Should().Contain("width:900px").And.Contain("top: 60px"));
        }

        [Fact]
        public async Task ItShouldFollowTheWidthOfTheServiceOptions()
        {
            var cut = RenderComponent<ModalContainer>();
            var service = Services.GetRequiredService<ModalService>();
            var modalRef = await cut.InvokeAsync(() => service.CreateModal(new ModalOptions { Width = 520d }));
            cut.WaitForAssertion(() => cut.Find(".ant-modal").GetAttribute("style").Should().Contain("width:520px"));

            modalRef.Config.Width = 900d;
            await cut.InvokeAsync(() => modalRef.UpdateConfigAsync());

            cut.WaitForAssertion(() => cut.Find(".ant-modal").GetAttribute("style").Should().Contain("width:900px"));
        }

        [Fact]
        public void ItShouldPutTheZIndexOnTheMaskAndTheDialog()
        {
            var cut = RenderComponent<AntDesign.Modal>(parameters => parameters
                .Add(x => x.Visible, true)
                .Add(x => x.ZIndex, 2000)
                .Add(x => x.MaskStyle, "opacity: 0.5"));

            cut.WaitForAssertion(() => cut.Find(".ant-modal-mask").GetAttribute("style").Should().Contain("z-index:2000;").And.Contain("opacity: 0.5"));
            cut.WaitForAssertion(() => cut.Find(".ant-modal-wrap").GetAttribute("style").Should().Contain("z-index:2000;"));
        }

        [Fact]
        public void ItShouldLeaveTheDefaultZIndexToTheStyleSheet()
        {
            var cut = RenderComponent<AntDesign.Modal>(parameters => parameters.Add(x => x.Visible, true));

            cut.Markup.Should().NotContain("z-index");
        }

        [Fact]
        public async Task ItShouldInvokeOnCancelOfTheRef()
        {
            string? canceled = null;
            string? confirmed = null;
            var modalRef = Services.GetRequiredService<ModalService>().CreateModal<string>(new ModalOptions());
            modalRef.OnCancel = result =>
            {
                canceled = result;
                return Task.CompletedTask;
            };
            modalRef.OnOk = result =>
            {
                confirmed = result;
                return Task.CompletedTask;
            };

            await modalRef.CancelAsync("result");

            canceled.Should().Be("result");
            confirmed.Should().BeNull();
        }
    }
}
