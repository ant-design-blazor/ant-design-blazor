// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Components;

namespace AntDesign
{
    public partial class ImagePreviewGroup : IDisposable
    {
        /// <summary>
        /// Content for group. Typically contains <see cref="Image"/> elements.
        /// </summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        /// <summary>Preview behavior shared by all images in this group.</summary>
        [Parameter]
        public ImagePreviewOptions PreviewSettings { get; set; } = new();

        /// <summary>Optional ordered preview sources; when set, these replace the registered child images as preview items.</summary>
        [Parameter]
        public IReadOnlyList<ImagePreviewItem> Items { get; set; }

        /// <summary>Fallback URL used when a preview image fails to load.</summary>
        [Parameter]
        public string Fallback { get; set; }

        /// <summary>Controlled zero-based index of the active preview image.</summary>
        [Parameter]
        public int? Current { get; set; }

        /// <summary>Callback when the active preview image changes.</summary>
        [Parameter]
        public EventCallback<int> CurrentChanged { get; set; }

        /// <summary>CSS classes for popup.root, popup.mask, popup.body, popup.footer, popup.actions and popup.close.</summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> ClassNames { get; set; }

        /// <summary>Inline styles for the same preview slots as ClassNames.</summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> Styles { get; set; }

        /// <summary>Render the preview toolbar for any item, including items without a thumbnail.</summary>
        [Parameter]
        public RenderFragment<ImagePreviewActionsRenderContext> ActionsRender { get; set; }

        /// <summary>Customize the active image using its transform and default image fragment.</summary>
        [Parameter]
        public RenderFragment<ImagePreviewImageRenderContext> ImageRender { get; set; }

        /// <summary>Open the group on initial render or control it with @bind-PreviewVisible.</summary>
        [Parameter]
        public bool PreviewVisible { get; set; }

        /// <summary>
        /// Callback executed when <see cref="PreviewVisible"/> changes
        /// </summary>
        [Parameter]
        public EventCallback<bool> PreviewVisibleChanged { get; set; }

        [Inject]
        private ImageService ImageService { get; set; }

        private readonly List<Image> _images = new();

        private ImageRef _imageRef;
        private int _internalCurrent;

        internal void AddImage(Image image)
        {
            _images.Add(image);
        }

        internal void Remove(Image image)
        {
            _images.Remove(image);
        }

        internal int GetPreviewIndex(Image image)
        {
            if (Current.HasValue)
                return Math.Clamp(Current.Value, 0, Math.Max(0, (Items?.Count ?? _images.Count) - 1));

            if (Items != null)
            {
                var index = -1;
                for (var i = 0; i < Items.Count; i++)
                {
                    if (string.Equals(Items[i]?.Src, image.Src, StringComparison.Ordinal))
                    {
                        index = i;
                        break;
                    }
                }
                return index < 0 ? _internalCurrent : index;
            }

            var childIndex = _images.IndexOf(image);
            return childIndex < 0 ? _internalCurrent : childIndex;
        }

        internal int GetPreviewIndex(Image image, IReadOnlyList<ImagePreviewItem> items)
        {
            if (Current.HasValue)
                return Math.Clamp(Current.Value, 0, Math.Max(0, (items?.Count ?? _images.Count) - 1));
            if (items != null)
            {
                for (var i = 0; i < items.Count; i++)
                {
                    if (string.Equals(items[i]?.Src, image.Src, StringComparison.Ordinal))
                        return i;
                }
                return _internalCurrent;
            }
            return GetPreviewIndex(image);
        }

        internal void NotifyCurrentChanged(int current, int previous)
        {
            if (!Current.HasValue)
                _internalCurrent = current;
            if (CurrentChanged.HasDelegate)
                _ = CurrentChanged.InvokeAsync(current);
        }

        protected override void OnParametersSet()
        {
            if (!PreviewVisible || Items is { Count: 0 })
            {
                _imageRef?.Close();
                return;
            }

            if (_imageRef == null)
                OpenPreview(Current ?? _internalCurrent);
            else if (Current.HasValue)
                _imageRef.SetInitialIndex(Current.Value);
        }

        protected override void OnAfterRender(bool firstRender)
        {
            // Child images register during their own initialization, after group parameters.
            if (PreviewVisible && _imageRef == null && Items == null && _images.Count > 0)
            {
                OpenPreview(Current ?? _internalCurrent);
                if (_imageRef?.Inline == true) StateHasChanged();
            }
        }

        internal ImageRef OpenFrom(Image image, ElementReference trigger)
        {
            if (_imageRef != null) return null;
            OpenPreview(GetPreviewIndex(image), trigger);
            if (_imageRef == null) return null;
            PreviewVisible = true;
            _ = PreviewVisibleChanged.InvokeAsync(true);
            if (_imageRef?.Inline == true) StateHasChanged();
            return _imageRef;
        }

        private void OpenPreview(int index, ElementReference trigger = default)
        {
            _imageRef = ImageService.OpenImages(_images, this, Items, Fallback, index, trigger);
            if (_imageRef == null) return;
            _imageRef.OnClosed += OnPreviewClose;
            _ = _imageRef.NotifyOpenChange(true);
        }

        private void OnPreviewClose()
        {
            _imageRef.OnClosed -= OnPreviewClose;
            _imageRef = null;
            if (!PreviewVisible) return;
            PreviewVisible = false;
            _ = PreviewVisibleChanged.InvokeAsync(false);
            StateHasChanged();
        }

        public void Dispose()
        {
            if (_imageRef != null)
            {
                _imageRef.OnClosed -= OnPreviewClose;
                _imageRef.Close();
            }
        }
    }
}
