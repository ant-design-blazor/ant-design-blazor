// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Threading.Tasks;
using System;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace AntDesign
{
    public partial class ImagePreview
    {
        [Parameter]
        public ImageRef ImageRef { get; set; }

        [Inject]
        protected IJSRuntime Js { get; set; }

        private ElementReference _previewBody;
        private ElementReference _previewRoot;
        private double _zoomOutTimes = 1;
        private int _rotateTimes;
        private bool _visible = true;
        private bool _flipX;
        private bool _flipY;
        private string _fallbackPreviewSrc;

        private async Task HandleClose()
        {
            _ = Js.InvokeVoidAsync(JSInteropConstants.ImageComponentHelper.RestoreFocus, _previewRoot);
            _visible = false;
            StateHasChanged();
            // Blocking DOM removal
            await Task.Delay(200);

            ImageRef.Close();
        }

        private Task HandleZoomIn()
        {
            _zoomOutTimes = Math.Min(GetMaxScale(), _zoomOutTimes * GetZoomRatio());
            return NotifyTransform("zoomIn");
        }

        private Task HandleZoomOut()
        {
            _zoomOutTimes = Math.Max(GetMinScale(), _zoomOutTimes / GetZoomRatio());
            return NotifyTransform("zoomOut");
        }

        private Task HandleRotateRight()
        {
            _rotateTimes++;
            return NotifyTransform("rotateRight");
        }

        private Task HandleRotateLeft()
        {
            _rotateTimes--;
            return NotifyTransform("rotateLeft");
        }

        private Task HandleFlipX()
        {
            _flipX = !_flipX;
            return NotifyTransform("flipX");
        }

        private Task HandleFlipY()
        {
            _flipY = !_flipY;
            return NotifyTransform("flipY");
        }

        private Task HandleReset()
        {
            _zoomOutTimes = GetMinScale();
            _rotateTimes = 0;
            _flipX = false;
            _flipY = false;
            return NotifyTransform("reset");
        }

        private double GetMinScale() => Math.Max(0.1, ImageRef.PreviewSettings.MinScale);

        private double GetMaxScale() => Math.Max(GetMinScale(), ImageRef.PreviewSettings.MaxScale);

        private double GetZoomRatio() => Math.Max(1, 1 + ImageRef.PreviewSettings.ScaleStep);

        private Task NotifyTransform(string action) => ImageRef.PreviewSettings.OnTransform.InvokeAsync(
            new ImagePreviewTransformEventArgs(_zoomOutTimes, _rotateTimes * 90, _flipX, _flipY, action));

        private void HandleMaskClick()
        {
            if (ImageRef.PreviewSettings.Mask?.Closable ?? ImageRef.PreviewSettings.MaskClosable)
                _ = HandleClose();
        }

        private void SwitchPrevious()
        {
            _fallbackPreviewSrc = null;
            ImageRef.SwitchTo(ImageRef.CurrentIndex - 1);
        }

        private void SwitchNext()
        {
            _fallbackPreviewSrc = null;
            ImageRef.SwitchTo(ImageRef.CurrentIndex + 1);
        }

        private void HandlePreviewImageError(ErrorEventArgs args)
        {
            if (!string.IsNullOrWhiteSpace(ImageRef.ImageFallback) && ImageRef.ImageFallback != ImageRef.ImageSrc)
                _fallbackPreviewSrc = ImageRef.ImageFallback;
        }

        private async Task HandleKeyDown(KeyboardEventArgs args)
        {
            if (args.Key == "Escape")
            {
                await HandleClose();
            }
        }

        private async Task WeelHandZoom(WheelEventArgs wheelEventArgs)
        {
            if (!ImageRef.PreviewSettings.Wheel || wheelEventArgs.DeltaY == 0)
                return;

            var wheelRatio = 1 + Math.Min(Math.Abs(wheelEventArgs.DeltaY / 100d), 1.5) * (GetZoomRatio() - 1);
            if (wheelEventArgs.DeltaY < 0)
            {
                _zoomOutTimes = Math.Min(GetMaxScale(), _zoomOutTimes * wheelRatio);
                await NotifyTransform("wheel");
            }
            else
            {
                _zoomOutTimes = Math.Max(GetMinScale(), _zoomOutTimes / wheelRatio);
                await NotifyTransform("wheel");
            }
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                var getContainer = ImageRef.PreviewSettings.GetContainer;
                if (getContainer is Func<ElementReference, ElementReference> containerResolver)
                    getContainer = containerResolver(ImageRef.TriggerElement);
                // A gallery opened from Items has no thumbnail. A default ElementReference
                // would serialize as an object rather than a DOM element.
                ElementReference? trigger = string.IsNullOrEmpty(ImageRef.TriggerElement.Id) ? null : ImageRef.TriggerElement;
                await Js.InvokeVoidAsync(JSInteropConstants.ImageComponentHelper.MountPreview, _previewRoot, getContainer, trigger);
                await Js.InvokeVoidAsync(JSInteropConstants.ImgDragAndDrop, _previewBody, ImageRef.PreviewSettings.Movable);
                await Js.InvokeVoidAsync(JSInteropConstants.ImageComponentHelper.SetupFocusTrap, _previewRoot, ImageRef.PreviewSettings.FocusTrap);
            }
        }
    }
}
