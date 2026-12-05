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

        /// <summary>
        /// Whether to open the preview image. Two-way binding.	
        /// </summary>
        /// <default value="true" />
        [Parameter]
        public bool PreviewVisible
        {
            get => _previewVisible;
            set
            {
                if (_previewVisible != value)
                {
                    _previewVisible = value;
                    HandleVisibleChange(_previewVisible);
                }
            }
        }

        /// <summary>
        /// Callback executed when <see cref="PreviewVisible"/> changes
        /// </summary>
        [Parameter]
        public EventCallback<bool> PreviewVisibleChanged { get; set; }

        [Inject]
        private ImageService ImageService { get; set; }

        internal IList<Image> Images => _images;

        private IList<Image> _images;

        private ImageRef _imageRef;
        private bool _previewVisible = true;
        private int _internalCurrent;

        internal void AddImage(Image image)
        {
            _images ??= new List<Image>();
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

        internal void HandleVisibleChange(bool visible)
        {
            if (visible)
            {
                _imageRef = ImageService.OpenImages(_images, this, Items, Fallback);
                if (_imageRef == null)
                {
                    return;
                }
                _imageRef.SetInitialIndex(Current ?? _internalCurrent);
                _imageRef.OnClosed += OnPreviewClose;
                _ = _imageRef.NotifyOpenChange(true);
            }
            else
            {
                if (_imageRef != null)
                {
                    _imageRef.OnClosed -= OnPreviewClose;
                    ImageService.CloseImage(_imageRef);
                }
            }

            if (PreviewVisibleChanged.HasDelegate)
            {
                PreviewVisibleChanged.InvokeAsync(visible);
            }
        }

        private void OnPreviewClose()
        {
            PreviewVisible = false;
        }

        public void Dispose()
        {
            if (_imageRef != null)
            {
                _imageRef.OnClosed -= OnPreviewClose;
            }
        }
    }
}
