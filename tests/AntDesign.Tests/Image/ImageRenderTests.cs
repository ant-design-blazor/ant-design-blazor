// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Bunit;
using AntDesign.JsInterop;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Xunit;

namespace AntDesign.Tests.Image
{
    public class ImageRenderTests : AntDesignTestBase
    {
        private void SetupImagePreviewInterop()
        {
            JSInterop.SetupVoid(JSInteropConstants.ImgDragAndDrop, _ => true);
            JSInterop.SetupVoid(JSInteropConstants.ImageComponentHelper.MountPreview, _ => true);
            JSInterop.SetupVoid(JSInteropConstants.ImageComponentHelper.SetupFocusTrap, _ => true);
            JSInterop.SetupVoid(JSInteropConstants.ImageComponentHelper.RestoreFocus, _ => true);
        }

        [Fact]
        public void PreviewableImageMatchesReactV6RootSemantics()
        {
            var image = RenderComponent<AntDesign.Image>(parameters => parameters
                .Add(x => x.Src, "https://example.com/image.png"));

            var root = image.Find(".ant-image");
            Assert.Equal("button", root.GetAttribute("role"));
            Assert.Equal("0", root.GetAttribute("tabindex"));
            Assert.Contains("css-var-root", root.ClassList);
            Assert.Contains("ant-image-css-var", root.ClassList);
            Assert.NotNull(image.Find(".ant-image-cover.ant-image-cover-center"));
        }

        [Fact]
        public void NonPreviewableImageDoesNotExposeButtonSemanticsOrCover()
        {
            var image = RenderComponent<AntDesign.Image>(parameters => parameters
                .Add(x => x.Src, "https://example.com/image.png")
                .Add(x => x.Preview, false));

            var root = image.Find(".ant-image");
            Assert.Null(root.GetAttribute("role"));
            Assert.Null(root.GetAttribute("tabindex"));
            Assert.Empty(image.FindAll(".ant-image-cover"));
        }

        [Fact]
        public void OnError_fires_after_the_fallback_source_is_applied()
        {
            ErrorEventArgs? received = null;
            var image = RenderComponent<AntDesign.Image>(parameters => parameters
                .Add(x => x.Src, "broken.png")
                .Add(x => x.Fallback, "fallback.png")
                .Add(x => x.OnError, EventCallback.Factory.Create<ErrorEventArgs>(this, args => received = args)));

            image.Find("img.ant-image-img").TriggerEvent("onerror", new ErrorEventArgs());

            Assert.NotNull(received);
            Assert.Equal("fallback.png", image.Find("img.ant-image-img").GetAttribute("src"));
            Assert.Contains("ant-image-error", image.Find(".ant-image").ClassList);
        }

        [Fact]
        public void PreviewSettings_control_zoom_wheel_mask_close_icon_and_transform_callback()
        {
            SetupImagePreviewInterop();
            var previews = RenderComponent<ImagePreviewContainer>();
            var transforms = new List<ImagePreviewTransformEventArgs>();
            var settings = new ImagePreviewOptions
            {
                MinScale = 0.5,
                MaxScale = 2,
                ScaleStep = 1,
                Wheel = false,
                MaskClosable = false,
                CloseIcon = builder => builder.AddContent(0, "Custom close"),
                OnTransform = EventCallback.Factory.Create<ImagePreviewTransformEventArgs>(this, value => transforms.Add(value))
            };
            var image = RenderComponent<AntDesign.Image>(parameters => parameters
                .Add(x => x.Src, "https://example.com/image.png")
                .Add(x => x.PreviewSettings, settings));

            image.Find(".ant-image-cover").Click();
            var popup = previews.Find(".ant-image-preview");
            Assert.Contains("Custom close", popup.QuerySelector(".ant-image-preview-close")!.TextContent);

            popup.QuerySelector("[aria-label='zoomIn']")!.Click();
            popup.QuerySelector("[aria-label='zoomIn']")!.Click();
            Assert.Contains("scale3d(2, 2, 1)", popup.QuerySelector(".ant-image-preview-img")!.GetAttribute("style"));
            popup.QuerySelector("[aria-label='zoomOut']")!.Click();
            popup.QuerySelector("[aria-label='zoomOut']")!.Click();
            Assert.Contains("scale3d(0.5, 0.5, 1)", popup.QuerySelector(".ant-image-preview-img")!.GetAttribute("style"));

            popup.QuerySelector(".ant-image-preview-body")!.TriggerEvent("onwheel", new WheelEventArgs { DeltaY = -100 });
            Assert.Contains("scale3d(0.5, 0.5, 1)", popup.QuerySelector(".ant-image-preview-img")!.GetAttribute("style"));
            popup.QuerySelector(".ant-image-preview-mask")!.Click();
            Assert.NotEmpty(previews.FindAll(".ant-image-preview"));
            Assert.Contains(transforms, item => item.Action == "zoomIn" && item.Scale == 2);
            Assert.Contains(transforms, item => item.Action == "zoomOut" && item.Scale == 0.5);
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public async Task Items_alone_support_initial_preview_switch_close_and_reopen(bool inline)
        {
            SetupImagePreviewInterop();
            var container = RenderComponent<ImagePreviewContainer>();
            var changes = new List<bool>();
            var visibility = new List<bool>();
            var settings = new ImagePreviewOptions
            {
                GetContainer = inline ? false : "body",
                FocusTrap = !inline,
                OnOpenChange = EventCallback.Factory.Create<bool>(this, value => changes.Add(value))
            };
            var group = RenderComponent<ImagePreviewGroup>(p => p
                .Add(x => x.PreviewVisible, true)
                .Add(x => x.PreviewVisibleChanged, value => visibility.Add(value))
                .Add(x => x.PreviewSettings, settings)
                .Add(x => x.Items, new[]
                {
                    new ImagePreviewItem { Src = "first.png" },
                    new ImagePreviewItem { Src = "second.png", Alt = "Second" }
                })
                .Add(x => x.Styles, new Dictionary<string, string> { ["popup.root"] = "position:absolute" })
                .Add(x => x.ClassNames, new Dictionary<string, string> { ["popup.close"] = "close-test" })
                .Add(x => x.Current, 1));
            IRenderedFragment host = inline ? group : container;
            Assert.Empty(group.FindAll("img.ant-image-img"));
            var mount = Assert.Single(JSInterop.Invocations[JSInteropConstants.ImageComponentHelper.MountPreview]);
            Assert.Null(mount.Arguments[2]);
            if (inline) Assert.Empty(container.FindAll(".ant-image-preview"));
            Assert.Equal("position:absolute", host.Find(".ant-image-preview").GetAttribute("style"));
            Assert.Equal("Second", host.Find(".ant-image-preview-img").GetAttribute("alt"));
            host.Find(".ant-image-preview-switch-prev").Click();
            Assert.Equal("first.png", host.Find(".ant-image-preview-img").GetAttribute("src"));
            await host.Find("button.close-test").ClickAsync(new MouseEventArgs());
            Assert.Empty(host.FindAll(".ant-image-preview"));
            Assert.Equal(new[] { false }, visibility);
            Assert.Equal(new[] { true, false }, changes);
            group.SetParametersAndRender(p => p.Add(x => x.PreviewVisible, true).Add(x => x.Current, 0));
            Assert.Single(host.FindAll(".ant-image-preview"));
            Assert.Equal("first.png", host.Find(".ant-image-preview-img").GetAttribute("src"));
            group.SetParametersAndRender(p => p.Add(x => x.PreviewVisible, false));
            Assert.Empty(host.FindAll(".ant-image-preview"));
            Assert.Equal(new[] { true, false, true, false }, changes);
        }

        [Fact]
        public void Empty_items_do_not_open_and_loading_items_later_preserves_inline_target()
        {
            SetupImagePreviewInterop();
            var group = RenderComponent<ImagePreviewGroup>(p => p
                .Add(x => x.PreviewSettings, new ImagePreviewOptions { GetContainer = false })
                .Add(x => x.PreviewVisible, true)
                .Add(x => x.Items, Array.Empty<ImagePreviewItem>()));
            Assert.Empty(group.FindAll(".ant-image-preview"));
            group.SetParametersAndRender(p => p.Add(x => x.Items, new[] { new ImagePreviewItem { Src = "new.png" } }));
            Assert.Equal("new.png", group.Find(".ant-image-preview-img").GetAttribute("src"));
            group.SetParametersAndRender(p => p.Add(x => x.Items, Array.Empty<ImagePreviewItem>()));
            Assert.Empty(group.FindAll(".ant-image-preview"));
        }

        [Fact]
        public void Group_and_child_styles_merge_when_opened_from_a_thumbnail()
        {
            SetupImagePreviewInterop();
            var group = RenderComponent<ImagePreviewGroup>(p => p
                .Add(x => x.PreviewSettings, new ImagePreviewOptions { GetContainer = false })
                .Add(x => x.ClassNames, new Dictionary<string, string> { ["popup.root"] = "group-root" })
                .Add(x => x.Styles, new Dictionary<string, string> { ["popup.body"] = "color:blue" })
                .AddChildContent<AntDesign.Image>(image => image
                    .Add(i => i.Src, "image.png")
                    .Add(i => i.ClassNames, new Dictionary<string, string> { ["popup.root"] = "child-root" })
                    .Add(i => i.Styles, new Dictionary<string, string> { ["popup.body"] = "color:red" })));
            Assert.Empty(group.FindAll(".ant-image-preview"));
            group.Find(".ant-image-cover").Click();
            Assert.Equal("color:red;color:blue", group.Find(".child-root.group-root .ant-image-preview-body").GetAttribute("style"));
        }

        [Fact]
        public void Items_group_can_customize_both_renderers_without_thumbnail_components()
        {
            SetupImagePreviewInterop();
            RenderFragment<ImagePreviewImageRenderContext> imageRender = info => builder =>
            {
                builder.AddContent(0, "Image " + info.Alt);
                builder.AddContent(1, info.OriginalNode);
            };
            RenderFragment<ImagePreviewActionsRenderContext> actions = info => builder =>
                builder.AddContent(0, $"Buttons for {info.Current}");
            var group = RenderComponent<ImagePreviewGroup>(p => p
                .Add(x => x.Items, new[] { new ImagePreviewItem { Src = "a.png", Alt = "A" } })
                .Add(x => x.PreviewVisible, true)
                .Add(x => x.PreviewSettings, new ImagePreviewOptions { GetContainer = false, Mask = false })
                .Add(x => x.ActionsRender, actions)
                .Add(x => x.ImageRender, imageRender));
            Assert.NotNull(group.Find(".ant-image-preview-mask-hidden"));
            Assert.Equal("Buttons for 1", group.Find(".ant-image-preview-actions").TextContent.Trim());
            Assert.Contains("Image A", group.Find(".ant-image-preview-body").TextContent);
            Assert.Equal("a.png", group.Find(".ant-image-preview-img").GetAttribute("src"));
        }

        [Fact]
        public void Preview_settings_apply_shared_root_class_and_override_legacy_mask_behavior()
        {
            SetupImagePreviewInterop();
            var container = RenderComponent<ImagePreviewContainer>();
            var image = RenderComponent<AntDesign.Image>(p => p
                .Add(x => x.Src, "a.png")
                .Add(x => x.PreviewMaskVisible, false)
                .Add(x => x.PreviewSettings, new ImagePreviewOptions
                {
                    RootClassName = "shared",
                    Mask = new ImagePreviewMask(Blur: true, Closable: false)
                }));
            image.Find(".ant-image.shared .ant-image-cover").Click();
            var mask = container.Find(".ant-image-preview.shared .ant-image-preview-mask-blur");
            Assert.DoesNotContain("ant-image-preview-mask-hidden", mask.ClassList);
            mask.Click();
            Assert.NotEmpty(container.FindAll(".ant-image-preview"));
        }

        [Fact]
        public void PreviewGroup_notifies_when_the_active_image_changes()
        {
            SetupImagePreviewInterop();
            var previews = RenderComponent<ImagePreviewContainer>();
            var changes = new List<ImagePreviewChangeEventArgs>();
            var settings = new ImagePreviewOptions
            {
                OnChange = EventCallback.Factory.Create<ImagePreviewChangeEventArgs>(this, value => changes.Add(value))
            };
            var group = RenderComponent<ImagePreviewGroup>(parameters => parameters
                .Add(x => x.PreviewSettings, settings)
                .AddChildContent<AntDesign.Image>(image => image.Add(item => item.Src, "first.png"))
                .AddChildContent<AntDesign.Image>(image => image.Add(item => item.Src, "second.png")));

            group.Find(".ant-image-cover").Click();
            previews.Find(".ant-image-preview-switch-next").Click();

            Assert.Contains(changes, item => item.Current == 1 && item.Previous == 0);
            Assert.Equal("second.png", previews.Find(".ant-image-preview-img").GetAttribute("src"));
        }

        [Fact]
        public void PreviewGroup_items_can_extend_the_preview_list_beyond_child_images()
        {
            SetupImagePreviewInterop();
            var previews = RenderComponent<ImagePreviewContainer>();
            var currentChanges = new List<int>();
            var group = RenderComponent<ImagePreviewGroup>(parameters => parameters
                .Add(x => x.Items, new[]
                {
                    new ImagePreviewItem { Src = "preview-first.png", Alt = "First" },
                    new ImagePreviewItem { Src = "preview-second.png", Alt = "Second" }
                })
                .Add(x => x.CurrentChanged, EventCallback.Factory.Create<int>(this, current => currentChanges.Add(current)))
                .Add(x => x.PreviewSettings, new ImagePreviewOptions
                {
                    CountRender = context => builder => builder.AddContent(0, $"{context.Current} of {context.Total}")
                })
                .AddChildContent<AntDesign.Image>(image => image.Add(item => item.Src, "thumbnail.png")));

            group.Find(".ant-image-cover").Click();
            Assert.Equal("preview-first.png", previews.Find(".ant-image-preview-img").GetAttribute("src"));
            Assert.Contains("1 of 2", previews.Find(".ant-image-preview-progress").TextContent);
            previews.Find(".ant-image-preview-switch-next").Click();

            Assert.Equal("preview-second.png", previews.Find(".ant-image-preview-img").GetAttribute("src"));
            Assert.Equal(new[] { 1 }, currentChanges);
        }

        [Fact]
        public async Task PreviewSettings_notify_when_the_preview_opens_and_closes()
        {
            SetupImagePreviewInterop();
            var previews = RenderComponent<ImagePreviewContainer>();
            var openStates = new List<bool>();
            var image = RenderComponent<AntDesign.Image>(parameters => parameters
                .Add(x => x.Src, "https://example.com/image.png")
                .Add(x => x.PreviewSettings, new ImagePreviewOptions
                {
                    OnOpenChange = EventCallback.Factory.Create<bool>(this, value => openStates.Add(value))
                }));

            image.Find(".ant-image-cover").Click();
            await previews.Find(".ant-image-preview-close").ClickAsync(new MouseEventArgs());

            Assert.Equal(new[] { true, false }, openStates);
            Assert.Empty(previews.FindAll(".ant-image-preview"));
        }

        [Fact]
        public void CustomThumbnailCoverSupportsV6Placement()
        {
            var cover = new Microsoft.AspNetCore.Components.RenderFragment(builder => builder.AddContent(0, "Custom cover"));
            var image = RenderComponent<AntDesign.Image>(parameters => parameters
                .Add(x => x.Src, "https://example.com/image.png")
                .Add(x => x.PreviewCover, cover)
                .Add(x => x.PreviewCoverPlacement, ImageCoverPlacement.Top));

            image.Find("img").TriggerEvent("onload", new EventArgs());
            Assert.Contains("ant-image-cover-top", image.Find(".ant-image-cover").ClassList);
            Assert.Contains("Custom cover", image.Markup);
        }

        [Fact]
        public void PreviewMaskSupportsHiddenAndBlurredStates()
        {
            SetupImagePreviewInterop();
            var previews = RenderComponent<ImagePreviewContainer>();
            var image = RenderComponent<AntDesign.Image>(parameters => parameters
                .Add(x => x.Src, "https://example.com/image.png")
                .Add(x => x.PreviewMaskVisible, false)
                .Add(x => x.PreviewMaskBlur, true));

            image.Find(".ant-image-cover").Click();

            var mask = previews.Find(".ant-image-preview-mask");
            Assert.Contains("ant-image-preview-mask-hidden", mask.ClassList);
            Assert.Contains("ant-image-preview-mask-blur", mask.ClassList);
        }

        [Fact]
        public void ProgressRenderReceivesNormalizedPercentAndDefaultProgressNodes()
        {
            var image = RenderComponent<AntDesign.Image>(parameters => parameters
                .Add(x => x.ProgressPercent, 62.7)
                .Add(x => x.ProgressRender, context => builder =>
                {
                    builder.OpenElement(0, "section");
                    builder.AddAttribute(1, "class", "custom-image-progress");
                    builder.AddContent(2, $"Custom {context.Percent}%");
                    builder.AddContent(3, context.DefaultProgress);
                    builder.CloseElement();
                }));

            var customProgress = image.Find(".custom-image-progress");
            Assert.Contains("Custom 63%", customProgress.TextContent);
            Assert.Equal("63%", customProgress.QuerySelector(".ant-image-progress-indicator")?.TextContent);
            Assert.Equal("--progress-percent:63%", customProgress.QuerySelector(".ant-image-progress-rail")?.GetAttribute("style"));
        }

        [Fact]
        public void ProgressRenderRunsForIndeterminateProgressWithoutDefaultBar()
        {
            var renderCalled = false;
            var progressPercent = -1;
            var hasPercent = true;
            var image = RenderComponent<AntDesign.Image>(parameters => parameters
                .Add(x => x.PlaceholderProgress, true)
                .Add(x => x.ProgressRender, context =>
                {
                    renderCalled = true;
                    progressPercent = context.Percent;
                    hasPercent = context.HasPercent;
                    return builder => builder.AddContent(0, "Waiting for image");
                }));

            Assert.True(renderCalled);
            Assert.Equal(0, progressPercent);
            Assert.False(hasPercent);
            Assert.Equal("true", image.Find(".ant-image-progress-wrapper").GetAttribute("aria-busy"));
            Assert.Contains("Waiting for image", image.Markup);
            Assert.Empty(image.FindAll(".ant-image-progress-rail"));
        }

        [Fact]
        public void OpeningPreviewRendersReactV6PopupSemanticStructure()
        {
            SetupImagePreviewInterop();
            var previews = RenderComponent<ImagePreviewContainer>();
            var image = RenderComponent<AntDesign.Image>(parameters => parameters
                .Add(x => x.Src, "https://example.com/image.png"));

            image.Find(".ant-image-cover").Click();

            var popup = previews.Find(".ant-image-preview[role='dialog'][aria-modal='true']");
            Assert.NotNull(popup.QuerySelector(".ant-image-preview-mask"));
            Assert.NotNull(popup.QuerySelector(".ant-image-preview-body > .ant-image-preview-img"));
            Assert.NotNull(popup.QuerySelector(".ant-image-preview-close"));
            Assert.NotNull(popup.QuerySelector(".ant-image-preview-footer .ant-image-preview-actions"));
        }

        [Fact]
        public void SemanticClassNamesAndStylesApplyToThumbnailAndPopupParts()
        {
            SetupImagePreviewInterop();
            var previews = RenderComponent<ImagePreviewContainer>();
            var image = RenderComponent<AntDesign.Image>(parameters => parameters
                .Add(x => x.Src, "https://example.com/image.png")
                .Add(x => x.ClassNames, new Dictionary<string, string>
                {
                    ["root"] = "custom-image-root",
                    ["image"] = "custom-image-element",
                    ["cover"] = "custom-image-cover",
                    ["popup.root"] = "custom-preview-root",
                    ["popup.mask"] = "custom-preview-mask",
                    ["popup.body"] = "custom-preview-body",
                    ["popup.footer"] = "custom-preview-footer",
                    ["popup.actions"] = "custom-preview-actions",
                    ["popup.close"] = "custom-preview-close"
                })
                .Add(x => x.Styles, new Dictionary<string, string>
                {
                    ["root"] = "border: 1px solid red",
                    ["image"] = "object-fit: cover",
                    ["cover"] = "color: red",
                    ["popup.mask"] = "background: rgba(0,0,0,.5)",
                    ["popup.actions"] = "gap: 4px"
                }));

            Assert.Contains("custom-image-root", image.Find(".ant-image").ClassList);
            Assert.Contains("border: 1px solid red", image.Find(".ant-image").GetAttribute("style"));
            Assert.Contains("custom-image-element", image.Find("img.ant-image-img").ClassList);
            Assert.Contains("object-fit: cover", image.Find("img.ant-image-img").GetAttribute("style"));
            Assert.Contains("custom-image-cover", image.Find(".ant-image-cover").ClassList);

            image.Find(".ant-image-cover").Click();
            var popup = previews.Find(".custom-preview-root");
            Assert.Contains("custom-preview-mask", popup.QuerySelector(".ant-image-preview-mask")!.ClassList);
            Assert.Contains("background: rgba(0,0,0,.5)", popup.QuerySelector(".ant-image-preview-mask")!.GetAttribute("style"));
            Assert.Contains("custom-preview-body", popup.QuerySelector(".ant-image-preview-body")!.ClassList);
            Assert.Contains("custom-preview-footer", popup.QuerySelector(".ant-image-preview-footer")!.ClassList);
            Assert.Contains("custom-preview-actions", popup.QuerySelector(".ant-image-preview-actions")!.ClassList);
            Assert.Contains("gap: 4px", popup.QuerySelector(".ant-image-preview-actions")!.GetAttribute("style"));
            Assert.Contains("custom-preview-close", popup.QuerySelector(".ant-image-preview-close")!.ClassList);
        }

        [Fact]
        public void PreviewToolbarKeepsZoomAndFlipControlsFunctional()
        {
            SetupImagePreviewInterop();
            var previews = RenderComponent<ImagePreviewContainer>();
            var image = RenderComponent<AntDesign.Image>(parameters => parameters
                .Add(x => x.Src, "https://example.com/image.png"));

            image.Find(".ant-image-cover").Click();
            var popup = previews.Find(".ant-image-preview");
            var previewImage = popup.QuerySelector(".ant-image-preview-img");
            Assert.Contains("scale3d(1, 1, 1)", previewImage!.GetAttribute("style"));

            popup.QuerySelector("[aria-label='zoomIn']")!.Click();
            Assert.Contains("scale3d(1.5, 1.5, 1)", previews.Find(".ant-image-preview-img").GetAttribute("style"));

            popup = previews.Find(".ant-image-preview");
            popup.QuerySelector("[aria-label='flipX']")!.Click();
            Assert.Contains("scaleX(-1)", previews.Find(".ant-image-preview-img").GetAttribute("style"));
        }

        [Fact]
        public void ActionsRenderCanExtendDefaultToolbarAndInvokePreviewActions()
        {
            SetupImagePreviewInterop();
            var previews = RenderComponent<ImagePreviewContainer>();
            var actionsRender = new Microsoft.AspNetCore.Components.RenderFragment<ImagePreviewActionsRenderContext>(context => builder =>
            {
                builder.OpenElement(0, "button");
                builder.AddAttribute(1, "aria-label", "custom-zoom");
                builder.AddAttribute(2, "onclick", context.OnZoomIn);
                builder.AddContent(3, $"Custom zoom {context.Scale}; image {context.Current}/{context.Total}");
                builder.CloseElement();
                builder.AddContent(4, context.OriginalNode);
            });
            var image = RenderComponent<AntDesign.Image>(parameters => parameters
                .Add(x => x.Src, "https://example.com/image.png")
                .Add(x => x.ActionsRender, actionsRender));

            image.Find(".ant-image-cover").Click();
            var actions = previews.Find(".ant-image-preview-actions");
            Assert.Contains("Custom zoom 1; image 1/1", actions.TextContent);
            Assert.NotNull(actions.QuerySelector("[aria-label='zoomIn']"));

            actions.QuerySelector("[aria-label='custom-zoom']")!.Click();
            Assert.Contains("scale3d(1.5, 1.5, 1)", previews.Find(".ant-image-preview-img").GetAttribute("style"));
        }

        [Fact]
        public void ImageRenderCanWrapDefaultImageAndReceivesCurrentTransformInfo()
        {
            SetupImagePreviewInterop();
            var previews = RenderComponent<ImagePreviewContainer>();
            var imageRender = new Microsoft.AspNetCore.Components.RenderFragment<ImagePreviewImageRenderContext>(context => builder =>
            {
                builder.OpenElement(0, "div");
                builder.AddAttribute(1, "class", "custom-preview-image-render");
                builder.AddContent(2, context.OriginalNode);
                builder.OpenElement(3, "span");
                builder.AddAttribute(4, "class", "custom-preview-transform");
                builder.AddContent(5, $"{context.Alt}; scale {context.Scale}");
                builder.CloseElement();
                builder.CloseElement();
            });
            var image = RenderComponent<AntDesign.Image>(parameters => parameters
                .Add(x => x.Src, "https://example.com/image.png")
                .Add(x => x.Alt, "Preview alt")
                .Add(x => x.ImageRender, imageRender));

            image.Find(".ant-image-cover").Click();
            Assert.Contains("Preview alt; scale 1", previews.Find(".custom-preview-transform").TextContent);
            Assert.NotNull(previews.Find(".custom-preview-image-render img.ant-image-preview-img"));

            previews.Find("[aria-label='zoomIn']").Click();
            Assert.Contains("Preview alt; scale 1.5", previews.Find(".custom-preview-transform").TextContent);
        }

        [Fact]
        public void IndeterminatePlaceholderProgressMatchesReactV6ProgressMarkup()
        {
            var image = RenderComponent<AntDesign.Image>(parameters => parameters
                .Add(x => x.PlaceholderProgress, true));

            var progress = image.Find(".ant-image.ant-image-progress-wrapper");
            Assert.Equal("true", progress.GetAttribute("aria-busy"));
            Assert.Equal("status", progress.QuerySelector("[role='status']")?.GetAttribute("role"));
            Assert.NotNull(progress.QuerySelector(".ant-image-progress-ink-1"));
            Assert.NotNull(progress.QuerySelector(".ant-image-progress-ink-2"));
            Assert.NotNull(progress.QuerySelector(".ant-image-progress-content"));
        }

        [Fact]
        public void DeterminatePlaceholderProgressExposesClampedAccessibleValue()
        {
            var image = RenderComponent<AntDesign.Image>(parameters => parameters
                .Add(x => x.ProgressPercent, 52.7)
                .Add(x => x.ClassNames, new Dictionary<string, string>
                {
                    ["placeholder.progress.root"] = "custom-progress-root",
                    ["placeholder.progress.content"] = "custom-progress-content",
                    ["placeholder.progress.rail"] = "custom-progress-rail",
                    ["placeholder.progress.indicator"] = "custom-progress-indicator"
                })
                .Add(x => x.Styles, new Dictionary<string, string>
                {
                    ["placeholder.progress.root"] = "max-width: 320px",
                    ["placeholder.progress.content"] = "color: rebeccapurple",
                    ["placeholder.progress.rail"] = "border-radius: 4px",
                    ["placeholder.progress.indicator"] = "font-weight: 600"
                }));

            var progress = image.Find(".custom-progress-root.ant-image-progress-wrapper");
            Assert.Equal("progressbar", progress.GetAttribute("role"));
            Assert.Equal("53", progress.GetAttribute("aria-valuenow"));
            Assert.Equal("53%", progress.GetAttribute("aria-label"));
            Assert.Contains("max-width: 320px", progress.GetAttribute("style"));
            Assert.Contains("custom-progress-content", progress.QuerySelector(".ant-image-progress-content")!.ClassList);
            Assert.Contains("color: rebeccapurple", progress.QuerySelector(".ant-image-progress-content")!.GetAttribute("style"));
            Assert.Contains("custom-progress-rail", progress.QuerySelector(".ant-image-progress-rail")!.ClassList);
            Assert.Contains("border-radius: 4px", progress.QuerySelector(".ant-image-progress-rail")!.GetAttribute("style"));
            Assert.Contains("--progress-percent:53%", progress.QuerySelector(".ant-image-progress-rail")!.GetAttribute("style"));
            Assert.Contains("custom-progress-indicator", progress.QuerySelector(".ant-image-progress-indicator")!.ClassList);
            Assert.Contains("font-weight: 600", progress.QuerySelector(".ant-image-progress-indicator")!.GetAttribute("style"));
            Assert.Equal("53%", progress.QuerySelector(".ant-image-progress-indicator")?.TextContent);
        }
    }
}
