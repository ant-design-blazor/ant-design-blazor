// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Bunit;
using FluentAssertions;
using Xunit;

namespace AntDesign.Tests.Typography
{
    public class ParagraphTests : AntDesignTestBase
    {
        [Fact]
        public void Semantic_actions_share_one_group_and_controlled_editing_initializes_the_text()
        {
            JSInterop.Mode = JSRuntimeMode.Loose;
            var classes = new System.Collections.Generic.Dictionary<string, string>
            {
                ["root"] = "root-slot", ["actions"] = "group-slot", ["action"] = "button-slot", ["textarea"] = "input-slot"
            };
            var config = new TypographyEditableConfig { Text = "Original", Editing = false };
            var cut = RenderComponent<Paragraph>(p => p.Add(x => x.ClassNames, classes)
                .Add(x => x.Styles, new System.Collections.Generic.Dictionary<string, string> { ["textarea"] = "color:red" })
                .Add(x => x.Copyable, true).Add(x => x.Editable, true).Add(x => x.EditConfig, config)
                .Add(x => x.EllipsisConfig, new TypographyEllipsisConfig { Expandable = true, Rows = 2 })
                .AddChildContent("Original"));
            Assert.Single(cut.FindAll(".root-slot > .group-slot"));
            Assert.Equal(3, cut.FindAll(".group-slot > button.button-slot").Count);
            config.Editing = true;
            cut.SetParametersAndRender(p => p.Add(x => x.EditConfig, config));
            Assert.Equal("Original", cut.FindComponent<TextArea>().Instance.Value);
            Assert.Contains("color:red", cut.Find("textarea.input-slot").GetAttribute("style"));
            Assert.Empty(cut.FindAll(".group-slot"));
        }

        [Fact]
        public void ItShouldRenderBasicProperly()
        {
            var systemUnderTest = RenderComponent<Paragraph>(parameters => parameters
                .AddChildContent("Something"));

            systemUnderTest.MarkupMatches($@"
                <div class=""ant-typography"">
                    Something
                </div>");
        }

        [Theory]
        [InlineData(TextElementType.Secondary, "ant-typography-secondary")]
        [InlineData(TextElementType.Warning, "ant-typography-warning")]
        [InlineData(TextElementType.Danger, "ant-typography-danger")]
        public void ItShouldRenderTypesProperly(TextElementType type, string expectedClass)
        {
            var systemUnderTest = RenderComponent<Paragraph>(parameters => parameters
                .Add(x => x.Type, type)
                .AddChildContent("Something"));

            systemUnderTest.MarkupMatches($@"<div class=""ant-typography {expectedClass}"">
                Something
            </div>");
        }

        [Fact]
        public void Single_line_ellipsis_uses_the_react_css_class_without_inline_clamp_styles()
        {
            var systemUnderTest = RenderComponent<Paragraph>(parameters => parameters
                .Add(x => x.Ellipsis, true)
                .AddChildContent("A long paragraph that should display a single-line ellipsis."));

            var paragraph = systemUnderTest.Find(".ant-typography");
            paragraph.ClassList.Should().Contain("ant-typography-ellipsis-single-line");
            paragraph.ClassList.Should().NotContain("ant-typography-ellipsis-multiple-line");
            paragraph.HasAttribute("style").Should().BeFalse();
        }

        [Fact]
        public void ItShouldRenderCustomStyleOnDiv()
        {
            var systemUnderTest = RenderComponent<Paragraph>(parameters => parameters
                .Add(x => x.Style, "color: red")
                .AddChildContent("Something"));

            systemUnderTest.MarkupMatches($@"<div class=""ant-typography"" style=""color: red"">
                Something
            </div>");
        }

        [Fact]
        public void Expandable_ellipsis_marks_content_and_indicator_as_hidden_from_accessibility()
        {
            JSInterop.SetupVoid(JSInteropConstants.TypographyComponentHelper.UpdateExpandableEllipsisLabel, _ => true);
            var expandedCount = 0;
            var config = new TypographyEllipsisConfig
            {
                Rows = 2,
                Expandable = true,
                OnExpand = () => expandedCount++
            };
            var systemUnderTest = RenderComponent<Paragraph>(parameters => parameters
                .Add(x => x.EllipsisConfig, config)
                .AddChildContent("A long paragraph that should be clamped to two rows."));

            var paragraph = systemUnderTest.Find(".ant-typography");
            paragraph.ClassList.Should().Contain("ant-typography-ellipsis");
            paragraph.ClassList.Should().NotContain("ant-typography-ellipsis-multiple-line");
            paragraph.GetAttribute("style").Should().BeNullOrEmpty();
            var content = paragraph.QuerySelector(":scope > span[aria-hidden='true']");
            content.Should().NotBeNull();
            content!.TextContent.Should().Be("A long paragraph that should be clamped to two rows.");
            paragraph.QuerySelector(":scope > span[aria-hidden='true'] + span[aria-hidden='true']")!.TextContent
                .Should().Be("...");
            var actions = paragraph.QuerySelector(":scope > .ant-typography-actions");
            actions.Should().NotBeNull();
            actions!.QuerySelector(".ant-typography-expand")!.GetAttribute("aria-label").Should().Be("Expand");
            actions.QuerySelector(".ant-typography-expand")!.TextContent.Should().Be("more");

            systemUnderTest.Find(".ant-typography-expand").Click();

            systemUnderTest.FindAll(".ant-typography-collapse").Should().BeEmpty();
            systemUnderTest.Find(".ant-typography").GetAttribute("style").Should().BeNullOrEmpty();
            systemUnderTest.Find(".ant-typography").ClassList.Should().NotContain("ant-typography-ellipsis-multiple-line");
            expandedCount.Should().Be(1);
        }

        [Fact]
        public void Ellipsis_supports_controlled_expansion_and_collapsing()
        {
            JSInterop.SetupVoid(JSInteropConstants.TypographyComponentHelper.UpdateExpandableEllipsisLabel, _ => true);
            var config = new TypographyEllipsisConfig { Rows = 2, Expandable = true, Collapsible = true, Expanded = false };
            config.OnExpandedChange = Microsoft.AspNetCore.Components.EventCallback.Factory.Create<bool>(this, expanded => config.Expanded = expanded);
            var systemUnderTest = RenderComponent<Paragraph>(parameters => parameters
                .Add(x => x.EllipsisConfig, config)
                .AddChildContent("A long paragraph with controlled expandable content."));

            systemUnderTest.Find(".ant-typography-expand").Click();

            config.Expanded.Should().BeTrue();
            systemUnderTest.Find(".ant-typography-collapse").TextContent.Should().Be("less");
            systemUnderTest.Find(".ant-typography").ClassList.Should().NotContain("ant-typography-ellipsis-multiple-line");

            systemUnderTest.Find(".ant-typography-collapse").Click();

            config.Expanded.Should().BeFalse();
            systemUnderTest.Find(".ant-typography-expand").TextContent.Should().Be("more");
            systemUnderTest.Find(".ant-typography").ClassList.Should().NotContain("ant-typography-ellipsis-multiple-line");
            systemUnderTest.Find(".ant-typography > span[aria-hidden='true']").TextContent
                .Should().Be("A long paragraph with controlled expandable content.");
        }

        [Fact]
        public void Ellipsis_suffix_renders_at_the_clamped_paragraph_end_and_title_preserves_full_text()
        {
            var systemUnderTest = RenderComponent<Paragraph>(parameters => parameters
                .Add(x => x.EllipsisConfig, new TypographyEllipsisConfig { Rows = 2, Suffix = "— Author" })
                .Add(x => x.Title, "Full text — Author")
                .AddChildContent("A long paragraph that should be clamped while retaining an attribution."));

            systemUnderTest.Find(".ant-typography").GetAttribute("style").Should().Contain("position: relative");
            systemUnderTest.Find(".ant-typography").GetAttribute("title").Should().Be("Full text — Author");
            systemUnderTest.Find(".ant-typography-ellipsis-suffix").GetAttribute("style").Should().Contain("position: absolute");
            systemUnderTest.Find(".ant-typography-ellipsis-suffix").TextContent.Should().Be("— Author");
        }

        [Fact]
        public void Editable_supports_start_enter_commit_and_escape_cancel()
        {
            JSInterop.Setup<AntDesign.Internal.TextAreaInfo>(JSInteropConstants.InputComponentHelper.RegisterResizeTextArea, _ => true);
            var started = 0;
            var changed = 0;
            var cancelled = 0;
            var ended = 0;
            var config = new TypographyEditableConfig
            {
                Text = "Original",
                OnStart = () => started++,
                OnChange = _ => changed++,
                OnCancel = () => cancelled++,
                OnEnd = () => ended++
            };
            var systemUnderTest = RenderComponent<Paragraph>(parameters => parameters
                .Add(x => x.Editable, true)
                .Add(x => x.EditConfig, config)
                .AddChildContent(builder => builder.AddContent(0, config.Text)));

            systemUnderTest.Find(".ant-typography-edit").Click();
            systemUnderTest.Find("textarea").Input("Discard this draft");
            systemUnderTest.Find("textarea").KeyUp(new Microsoft.AspNetCore.Components.Web.KeyboardEventArgs { Key = "Escape" });

            config.Text.Should().Be("Original");
            started.Should().Be(1);
            cancelled.Should().Be(1);
            changed.Should().Be(0);

            systemUnderTest.Find(".ant-typography-edit").Click();
            systemUnderTest.Find("textarea").Input("  Saved draft  ");
            systemUnderTest.Find("textarea").KeyUp(new Microsoft.AspNetCore.Components.Web.KeyboardEventArgs { Key = "Enter" });

            ended.Should().Be(1);
            config.Text.Should().Be("Saved draft");
            started.Should().Be(2);
            changed.Should().Be(1);
            systemUnderTest.Find(".ant-typography").TextContent.Should().Contain("Saved draft");
        }

        [Fact]
        public void Editable_supports_custom_icons_tooltip_tab_index_and_auto_size_rows()
        {
            JSInterop.Setup<AntDesign.Internal.TextAreaInfo>(JSInteropConstants.InputComponentHelper.RegisterResizeTextArea, _ => true);
            var config = new TypographyEditableConfig
            {
                Text = "Edit me",
                Tooltip = "Start editing",
                TabIndex = 4,
                MaxLength = 20,
                MinRows = 2,
                MaxRows = 4,
                Icon = builder => builder.AddMarkupContent(0, "<i class='custom-edit-icon'>edit</i>"),
                EnterIcon = builder => builder.AddMarkupContent(0, "<i class='custom-enter-icon'>save</i>")
            };
            var systemUnderTest = RenderComponent<Paragraph>(parameters => parameters
                .Add(x => x.Editable, true)
                .Add(x => x.EditConfig, config)
                .AddChildContent("Edit me"));

            var editAction = systemUnderTest.Find(".ant-typography-edit");
            editAction.GetAttribute("aria-label").Should().Be("Start editing");
            editAction.GetAttribute("tabindex").Should().Be("4");
            systemUnderTest.Find(".custom-edit-icon").Should().NotBeNull();

            editAction.Click();

            systemUnderTest.FindComponent<TextArea>().Instance.MaxLength.Should().Be(20);
            systemUnderTest.FindComponent<TextArea>().Instance.MinRows.Should().Be(2);
            systemUnderTest.FindComponent<TextArea>().Instance.MaxRows.Should().Be(4);
            systemUnderTest.Find(".custom-enter-icon").Should().NotBeNull();
        }

        [Fact]
        public void Editable_supports_text_trigger_and_hiding_the_enter_icon()
        {
            JSInterop.Setup<AntDesign.Internal.TextAreaInfo>(JSInteropConstants.InputComponentHelper.RegisterResizeTextArea, _ => true);
            var config = new TypographyEditableConfig
            {
                Text = "Click text to edit",
                TriggerType = TypographyEditableTriggerType.Text,
                HideEnterIcon = true
            };
            var systemUnderTest = RenderComponent<Paragraph>(parameters => parameters
                .Add(x => x.Editable, true)
                .Add(x => x.EditConfig, config)
                .AddChildContent("Click text to edit"));

            systemUnderTest.FindAll(".ant-typography-edit").Should().BeEmpty();
            systemUnderTest.Find(".ant-typography").Click();

            systemUnderTest.Find("textarea").Should().NotBeNull();
            systemUnderTest.FindAll(".ant-typography-edit-content-confirm").Should().BeEmpty();
        }

        [Fact]
        public void ItShouldRenderMark()
        {
            var systemUnderTest = RenderComponent<Paragraph>(parameters => parameters
                .Add(x => x.Mark, true)
                .AddChildContent("Something"));

            systemUnderTest.MarkupMatches($@"<div class:ignore>
                <mark>Something</mark>
            </div>");
        }

        [Fact]
        public void ItShouldRenderDelete()
        {
            var systemUnderTest = RenderComponent<Paragraph>(parameters => parameters
                .Add(x => x.Delete, true)
                .AddChildContent("Something"));

            systemUnderTest.MarkupMatches($@"<div class:ignore>
                <del>Something</del>
            </div>");
        }

        [Fact]
        public void ItShouldRenderUnderline()
        {
            var systemUnderTest = RenderComponent<Paragraph>(parameters => parameters
                .Add(x => x.Underline, true)
                .AddChildContent("Something"));

            systemUnderTest.MarkupMatches($@"<div class:ignore>
                <u>Something</u>
            </div>");
        }

        [Fact]
        public void ItShouldRenderCode()
        {
            var systemUnderTest = RenderComponent<Paragraph>(parameters => parameters
                .Add(x => x.Code, true)
                .AddChildContent("Something"));

            systemUnderTest.MarkupMatches($@"<div class:ignore>
                <code>Something</code>
            </div>");
        }

        [Fact]
        public void ItShouldRenderKeyboard()
        {
            var systemUnderTest = RenderComponent<Text>(parameters => parameters
                .Add(x => x.Keyboard, true)
                .AddChildContent("Something"));

            systemUnderTest.MarkupMatches($@"<span class:ignore>
                <kbd>Something</kbd>
            </span>");
        }

        [Fact]
        public void ItShouldRenderStrong()
        {
            var systemUnderTest = RenderComponent<Paragraph>(parameters => parameters
                .Add(x => x.Strong, true)
                .AddChildContent("Something"));

            systemUnderTest.MarkupMatches($@"<div class:ignore>
                <strong>Something</strong>
            </div>");
        }

        [Fact]
        public void ItShouldRenderDisabled()
        {
            var systemUnderTest = RenderComponent<Paragraph>(parameters => parameters
                .Add(x => x.Disabled, true)
                .AddChildContent("Something"));

            systemUnderTest.MarkupMatches($@"<div class=""ant-typography ant-typography-disabled"">
                Something
            </div>");
        }

        [Fact]
        public void ItShouldRenderCopyIconWhenCopyable()
        {
            var systemUnderTest = RenderComponent<Paragraph>(parameters => parameters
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

            var systemUnderTest = RenderComponent<Paragraph>(parameters => parameters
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

            var systemUnderTest = RenderComponent<Paragraph>(parameters => parameters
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

            var systemUnderTest = RenderComponent<Paragraph>(parameters => parameters
                .Add(x => x.CopyConfig, copyConfig)
                .Add(x => x.Copyable, true)
                .AddChildContent("Something"));

            systemUnderTest.Find(".ant-typography-copy").Click();

            methodCalled.Should().BeTrue();
        }

        #endregion Copy functionality
    }
}
