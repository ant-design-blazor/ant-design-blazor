// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Bunit;
using FluentAssertions;
using Xunit;

namespace AntDesign.Tests.Typography
{
    public class LinkTests : AntDesignTestBase
    {
        [Fact]
        public void Link_renders_href_and_target_attributes()
        {
            var systemUnderTest = RenderComponent<Link>(parameters => parameters
                .Add(x => x.Href, "https://ant.design")
                .Add(x => x.Target, "_blank")
                .AddChildContent("Ant Design"));

            systemUnderTest.Find("a.ant-typography").GetAttribute("href").Should().Be("https://ant.design");
            systemUnderTest.Find("a.ant-typography").GetAttribute("target").Should().Be("_blank");
        }

        [Fact]
        public void ItShouldRenderBasicProperly()
        {
            var systemUnderTest = RenderComponent<Link>(parameters => parameters.AddChildContent("Something"));
            systemUnderTest.Find("a.ant-typography-link").TextContent.Should().Be("Something");
        }

        [Theory]
        [InlineData(TextElementType.Secondary, "ant-typography-secondary")]
        [InlineData(TextElementType.Warning, "ant-typography-warning")]
        [InlineData(TextElementType.Danger, "ant-typography-danger")]
        public void ItShouldRenderTypesProperly(TextElementType type, string expectedClass)
        {
            var systemUnderTest = RenderComponent<Link>(parameters => parameters
                .Add(x => x.Type, type)
                .AddChildContent("Something"));
            systemUnderTest.Find("a.ant-typography-link").ClassList.Should().Contain(expectedClass);
        }

        [Fact]
        public void ItShouldRenderCustomStyle()
        {
            var systemUnderTest = RenderComponent<Link>(parameters => parameters
                .Add(x => x.Style, "color: red")
                .AddChildContent("Something"));
            systemUnderTest.Find("a.ant-typography-link").GetAttribute("style").Should().Be("color: red;");
        }

        [Fact]
        public void ItShouldRenderMark()
        {
            var systemUnderTest = RenderComponent<Link>(parameters => parameters
                .Add(x => x.Mark, true)
                .AddChildContent("Something"));

            systemUnderTest.MarkupMatches($@"<a class:ignore><mark>Something</mark></a>");
        }

        [Fact]
        public void ItShouldRenderDelete()
        {
            var systemUnderTest = RenderComponent<Link>(parameters => parameters
                .Add(x => x.Delete, true)
                .AddChildContent("Something"));

            systemUnderTest.MarkupMatches($@"<a class:ignore><del>Something</del></a>");
        }

        [Fact]
        public void ItShouldRenderUnderline()
        {
            var systemUnderTest = RenderComponent<Link>(parameters => parameters
                .Add(x => x.Underline, true)
                .AddChildContent("Something"));

            systemUnderTest.MarkupMatches($@"<a class:ignore><u>Something</u></a>");
        }

        [Fact]
        public void ItShouldRenderCode()
        {
            var systemUnderTest = RenderComponent<Link>(parameters => parameters
                .Add(x => x.Code, true)
                .AddChildContent("Something"));

            systemUnderTest.MarkupMatches($@"<a class:ignore><code>Something</code></a>");
        }

        [Fact]
        public void ItShouldRenderKeyboard()
        {
            var systemUnderTest = RenderComponent<Link>(parameters => parameters
                .Add(x => x.Keyboard, true)
                .AddChildContent("Something"));

            systemUnderTest.MarkupMatches($@"<a class:ignore><kbd>Something</kbd></a>");
        }

        [Fact]
        public void ItShouldRenderStrong()
        {
            var systemUnderTest = RenderComponent<Link>(parameters => parameters
                .Add(x => x.Strong, true)
                .AddChildContent("Something"));

            systemUnderTest.MarkupMatches($@"<a class:ignore><strong>Something</strong></a>");
        }

        [Fact]
        public void ItShouldRenderDisabled()
        {
            var systemUnderTest = RenderComponent<Link>(parameters => parameters
                .Add(x => x.Disabled, true)
                .AddChildContent("Something"));
            systemUnderTest.Find("a.ant-typography-link").ClassList.Should().Contain("ant-typography-disabled");
        }

        [Fact]
        public void ItShouldRenderCopyIconWhenCopyable()
        {
            var systemUnderTest = RenderComponent<Link>(parameters => parameters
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

            var systemUnderTest = RenderComponent<Link>(parameters => parameters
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

            var systemUnderTest = RenderComponent<Link>(parameters => parameters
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

            var systemUnderTest = RenderComponent<Link>(parameters => parameters
                .Add(x => x.CopyConfig, copyConfig)
                .Add(x => x.Copyable, true)
                .AddChildContent("Something"));

            systemUnderTest.Find(".ant-typography-copy").Click();

            methodCalled.Should().BeTrue();
        }

        #endregion Copy functionality
    }
}
