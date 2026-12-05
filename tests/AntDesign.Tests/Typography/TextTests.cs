// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Bunit;
using FluentAssertions;
using Xunit;

namespace AntDesign.Tests.Typography
{
    public class TextTests : AntDesignTestBase
    {
        [Fact]
        public void ItShouldRenderBasicProperly()
        {
            var systemUnderTest = RenderComponent<Text>(parameters => parameters
                .AddChildContent("Something"));

            systemUnderTest.MarkupMatches($@"<span class=""ant-typography"">Something</span>");
        }

        [Fact]
        public void Shimmer_renders_busy_state_and_animation_variables()
        {
            var systemUnderTest = RenderComponent<Text>(parameters => parameters
                .Add(x => x.Shimmer, true)
                .AddChildContent("Thinking..."));

            var text = systemUnderTest.Find(".ant-typography-shimmer");
            text.GetAttribute("aria-busy").Should().Be("true");
            text.GetAttribute("style").Should().Contain("--ant-typography-shimmer-motion-time: 1")
                .And.Contain("--ant-typography-shimmer-wait-time: 1");
        }

        [Fact]
        public void Shimmer_accepts_custom_motion_and_wait_times()
        {
            var systemUnderTest = RenderComponent<Text>(parameters => parameters
                .Add(x => x.ShimmerConfig, new TypographyShimmerConfig { MotionTime = 2.5, WaitTime = 3 })
                .AddChildContent("Thinking..."));

            systemUnderTest.Find(".ant-typography-shimmer").GetAttribute("style")
                .Should().Contain("--ant-typography-shimmer-motion-time: 2.5")
                .And.Contain("--ant-typography-shimmer-wait-time: 3");
        }

        [Theory]
        [InlineData(TextElementType.Secondary, "ant-typography-secondary")]
        [InlineData(TextElementType.Warning, "ant-typography-warning")]
        [InlineData(TextElementType.Danger, "ant-typography-danger")]
        public void ItShouldRenderTypesProperly(TextElementType type, string expectedClass)
        {
            var systemUnderTest = RenderComponent<Text>(parameters => parameters
                .Add(x => x.Type, type)
                .AddChildContent("Something"));

            systemUnderTest.MarkupMatches($@"<span class=""ant-typography {expectedClass}"">Something</span>");
        }

        [Fact]
        public void ItShouldRenderCustomStyle()
        {
            var systemUnderTest = RenderComponent<Text>(parameters => parameters
                .Add(x => x.Style, "color: red")
                .AddChildContent("Something"));

            systemUnderTest.MarkupMatches($@"<span class=""ant-typography"" style=""color: red"">Something</span>");
        }

        [Fact]
        public void Ellipsis_uses_single_line_class_and_preserves_user_style()
        {
            var systemUnderTest = RenderComponent<Text>(parameters => parameters
                .Add(x => x.Ellipsis, true)
                .Add(x => x.Style, "width: 200px;")
                .AddChildContent("A long inline text that should be truncated."));

            systemUnderTest.Find("span.ant-typography").ClassList.Should().Contain("ant-typography-ellipsis-single-line");
            systemUnderTest.Find("span.ant-typography").GetAttribute("style").Should().Be("width: 200px;");
        }

        [Fact]
        public void ItShouldRenderItalicDecoration()
        {
            var systemUnderTest = RenderComponent<Text>(parameters => parameters
                .Add(x => x.Italic, true)
                .AddChildContent("Italic text"));

            systemUnderTest.MarkupMatches("<span class=\"ant-typography\"><i>Italic text</i></span>");
        }

        [Fact]
        public void Ellipsis_suffix_keeps_the_text_ending_visible()
        {
            JSInterop.SetupVoid(JSInteropConstants.TypographyComponentHelper.UpdateEllipsisMiddle, _ => true);
            var systemUnderTest = RenderComponent<Text>(parameters => parameters
                .Add(x => x.EllipsisConfig, new TypographyEllipsisConfig { Suffix = "preserved ending" })
                .AddChildContent("A long prefix that should be clipped"));

            systemUnderTest.Find(".ant-typography").ClassList.Should().Contain("ant-typography-ellipsis-single-line");
            var hiddenSpans = systemUnderTest.FindAll(".ant-typography > span[aria-hidden='true']");
            hiddenSpans.Should().HaveCount(2);
            hiddenSpans[0].TextContent.Should().Be("A long prefix that should be clipped");
            hiddenSpans[0].GetAttribute("style").Should().BeNull();
            hiddenSpans[1].TextContent.Should().Be("...");
            systemUnderTest.Find(".ant-typography").TextContent.Should().EndWith("...preserved ending");
        }

        [Fact]
        public void ItShouldForwardAdditionalAttributesToTheRootElement()
        {
            var systemUnderTest = RenderComponent<Text>(parameters => parameters
                .AddUnmatched("aria-label", "accessible text")
                .AddChildContent("Text"));

            systemUnderTest.Find(".ant-typography").GetAttribute("aria-label").Should().Be("accessible text");
        }

        [Fact]
        public void ItShouldRenderMark()
        {
            var systemUnderTest = RenderComponent<Text>(parameters => parameters
                .Add(x => x.Mark, true)
                .AddChildContent("Something"));

            systemUnderTest.MarkupMatches($@"<span class:ignore><mark>Something</mark></span>");
        }

        [Fact]
        public void ItShouldRenderDelete()
        {
            var systemUnderTest = RenderComponent<Text>(parameters => parameters
                .Add(x => x.Delete, true)
                .AddChildContent("Something"));

            systemUnderTest.MarkupMatches($@"<span class:ignore><del>Something</del></span>");
        }

        [Fact]
        public void ItShouldRenderUnderline()
        {
            var systemUnderTest = RenderComponent<Text>(parameters => parameters
                .Add(x => x.Underline, true)
                .AddChildContent("Something"));

            systemUnderTest.MarkupMatches($@"<span class:ignore><u>Something</u></span>");
        }

        [Fact]
        public void ItShouldRenderCode()
        {
            var systemUnderTest = RenderComponent<Text>(parameters => parameters
                .Add(x => x.Code, true)
                .AddChildContent("Something"));

            systemUnderTest.MarkupMatches($@"<span class:ignore><code>Something</code></span>");
        }

        [Fact]
        public void ItShouldRenderKeyboard()
        {
            var systemUnderTest = RenderComponent<Text>(parameters => parameters
                .Add(x => x.Keyboard, true)
                .AddChildContent("Something"));

            systemUnderTest.MarkupMatches($@"<span class:ignore><kbd>Something</kbd></span>");
        }

        [Fact]
        public void ItShouldRenderStrong()
        {
            var systemUnderTest = RenderComponent<Text>(parameters => parameters
                .Add(x => x.Strong, true)
                .AddChildContent("Something"));

            systemUnderTest.MarkupMatches($@"<span class:ignore><strong>Something</strong></span>");
        }

        [Fact]
        public void ItShouldRenderDisabled()
        {
            var systemUnderTest = RenderComponent<Text>(parameters => parameters
                .Add(x => x.Disabled, true)
                .AddChildContent("Something"));

            systemUnderTest.MarkupMatches($@"<span class=""ant-typography ant-typography-disabled"">Something</span>");
        }

        [Fact]
        public void ItShouldRenderCopyIconWhenCopyable()
        {
            var systemUnderTest = RenderComponent<Text>(parameters => parameters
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

            var systemUnderTest = RenderComponent<Text>(parameters => parameters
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

            var systemUnderTest = RenderComponent<Text>(parameters => parameters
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

            var systemUnderTest = RenderComponent<Text>(parameters => parameters
                .Add(x => x.CopyConfig, copyConfig)
                .Add(x => x.Copyable, true)
                .AddChildContent("Something"));

            systemUnderTest.Find(".ant-typography-copy").Click();

            methodCalled.Should().BeTrue();
        }

        #endregion Copy functionality
    }
}
