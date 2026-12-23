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
        public void ItShouldCloseOnlyOnAClickOnTheMask(string action, bool closes)
        {
            var closeCount = 0;
            var cut = RenderComponent<AntDesign.Modal>(parameters => parameters
                .Add(x => x.Visible, true)
                .Add(x => x.VisibleChanged, () => closeCount++));

            const string Mask = ".ant-modal-wrap";
            const string Dialog = ".ant-modal";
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
    }
}
