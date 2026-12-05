// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Bunit;
using FluentAssertions;
using Xunit;

namespace AntDesign.Tests.Typography
{
    public class TitleTests : AntDesignTestBase
    {
        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        [InlineData(3)]
        [InlineData(4)]
        [InlineData(5)]
        public void ItShouldRenderAllLevelsProperly(int level)
        {
            var systemUnderTest = RenderComponent<Title>(parameters => parameters
                .Add(x => x.Level, level)
                .AddChildContent("Something"));

            systemUnderTest.MarkupMatches($@"<h{level} class=""ant-typography"">Something</h{level}>");
        }

        [Theory]
        [InlineData(6)]
        [InlineData(0)]
        [InlineData(-1)]
        public void ItShouldRenderUnsupportedLevelsAsHeadingLevel1(int level)
        {
            var systemUnderTest = RenderComponent<Title>(parameters => parameters
                .Add(x => x.Level, level)
                .AddChildContent("Something"));

            systemUnderTest.MarkupMatches($@"<h1 class=""ant-typography"">Something</h1>");
        }

        [Theory]
        [InlineData(TextElementType.Secondary, "ant-typography-secondary")]
        [InlineData(TextElementType.Warning, "ant-typography-warning")]
        [InlineData(TextElementType.Danger, "ant-typography-danger")]
        public void ItShouldRenderTypesProperly(TextElementType type, string expectedClass)
        {
            var systemUnderTest = RenderComponent<Title>(parameters => parameters
                .Add(x => x.Level, 1)
                .Add(x => x.Type, type)
                .AddChildContent("Something"));

            systemUnderTest.MarkupMatches($@"<h1 class=""ant-typography {expectedClass}"">Something</h1>");
        }

        [Fact]
        public void ItShouldDefaultToHeaderLevel1()
        {
            var systemUnderTest = RenderComponent<Title>(parameters => parameters
                .AddChildContent("Something"));

            systemUnderTest.MarkupMatches("<h1 class:ignore>Something</h1>");
        }

        [Fact]
        public void ItShouldRenderCustomStyle()
        {
            var systemUnderTest = RenderComponent<Title>(parameters => parameters
                .Add(x => x.Level, 1)
                .Add(x => x.Style, "color: red")
                .AddChildContent("Something"));

            systemUnderTest.MarkupMatches($@"<h1 class:ignore style=""color: red"">Something</h1>");
        }

        [Fact]
        public void ItShouldRenderMark()
        {
            var systemUnderTest = RenderComponent<Title>(parameters => parameters
                .Add(x => x.Level, 1)
                .Add(x => x.Mark, true)
                .AddChildContent("Something"));

            systemUnderTest.MarkupMatches($@"<h1 class:ignore><mark>Something</mark></h1>");
        }

        [Fact]
        public void ItShouldRenderDelete()
        {
            var systemUnderTest = RenderComponent<Title>(parameters => parameters
                .Add(x => x.Level, 1)
                .Add(x => x.Delete, true)
                .AddChildContent("Something"));

            systemUnderTest.MarkupMatches($@"<h1 class:ignore><del>Something</del></h1>");
        }

        [Fact]
        public void ItShouldRenderUnderline()
        {
            var systemUnderTest = RenderComponent<Title>(parameters => parameters
                .Add(x => x.Level, 1)
                .Add(x => x.Underline, true)
                .AddChildContent("Something"));

            systemUnderTest.MarkupMatches($@"<h1 class:ignore><u>Something</u></h1>");
        }

        [Fact]
        public void ItShouldRenderDisabled()
        {
            var systemUnderTest = RenderComponent<Title>(parameters => parameters
                .Add(x => x.Level, 1)
                .Add(x => x.Disabled, true)
                .AddChildContent("Something"));

            systemUnderTest.MarkupMatches($@"<h1 class=""ant-typography ant-typography-disabled"">Something</h1>");
        }

        [Fact]
        public void ItShouldRenderCopyIconWhenCopyable()
        {
            var systemUnderTest = RenderComponent<Title>(parameters => parameters
                .Add(x => x.Copyable, true)
                .AddChildContent("Something"));
            var copyButton = systemUnderTest.Find("button.ant-typography-copy");
            copyButton.GetAttribute("type").Should().Be("button");
            copyButton.GetAttribute("aria-label").Should().Be("Copy");
            systemUnderTest.Find(".ant-typography-actions").Contains(copyButton).Should().BeTrue();
        }

        #region Copy functionality

        [Fact]
        public void ItShouldCopyElementByDefault_WhenCopyIconLinkClicked()
        {
            JSInterop.Setup<object>(JSInteropConstants.CopyElement, _ => true).SetResult(new { });

            var systemUnderTest = RenderComponent<Title>(parameters => parameters
                .Add(x => x.Level, 1)
                .Add(x => x.Copyable, true)
                .AddChildContent("Something"));

            systemUnderTest.Find(".ant-typography-copy").Click();

            JSInterop.VerifyInvoke(JSInteropConstants.CopyElement, "Copy JS was not called");
        }

        [Fact]
        public void ItShouldCopyTextWhenCopyConfigSet_WhenCopyIconLinkClicked()
        {
            var copyConfig = new TypographyCopyableConfig
            {
                Text = "Something to copy"
            };

            JSInterop.Setup<object>(JSInteropConstants.Copy, _ => true).SetResult(new { });

            var systemUnderTest = RenderComponent<Title>(parameters => parameters
                .Add(x => x.Level, 1)
                .Add(x => x.CopyConfig, copyConfig)
                .Add(x => x.Copyable, true)
                .AddChildContent("Something"));

            systemUnderTest.Find(".ant-typography-copy").Click();

            JSInterop.VerifyInvoke(JSInteropConstants.Copy, "Copy JS was not called");
        }

        [Fact]
        public void ItShouldCallCopyConfigOnCopy_WhenCopyIconLinkClicked()
        {
            var methodCalled = false;

            var copyConfig = new TypographyCopyableConfig
            {
                OnCopy = () => methodCalled = true,
                Text = "Something to copy"
            };

            JSInterop.Setup<object>(JSInteropConstants.Copy, _ => true).SetResult(new { });

            var systemUnderTest = RenderComponent<Title>(parameters => parameters
                .Add(x => x.Level, 1)
                .Add(x => x.CopyConfig, copyConfig)
                .Add(x => x.Copyable, true)
                .AddChildContent("Something"));

            systemUnderTest.Find(".ant-typography-copy").Click();

            methodCalled.Should().BeTrue();
        }

        #endregion Copy functionality
    }
}
