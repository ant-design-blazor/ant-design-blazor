// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;

namespace AntDesign
{
    public class ImageRef
    {
        public event Action OnClosed;

        internal string ImageSrc => _showingImageSrc;

        internal int CurrentIndex => _currentIndex;

        internal int ImageCount => _items.Count;

        internal bool PreviewMaskVisible => PreviewSettings.Mask?.Enabled ?? SettingsImage?.PreviewMaskVisible ?? true;

        internal bool PreviewMaskBlur => PreviewSettings.Mask?.Blur ?? SettingsImage?.PreviewMaskBlur ?? false;

        internal ImagePreviewOptions PreviewSettings => _group?.PreviewSettings ?? SettingsImage?.CurrentPreviewSettings ?? _settings;

        internal RenderFragment<ImagePreviewActionsRenderContext> ActionsRender => _group?.ActionsRender ?? SettingsImage?.ActionsRender;

        internal RenderFragment<ImagePreviewImageRenderContext> ImageRender => _group?.ImageRender ?? SettingsImage?.ImageRender;

        internal string ImageAlt => CurrentItem?.Alt ?? SettingsImage?.Alt;

        internal string ImageWidth => CurrentItem?.Width ?? SettingsImage?.Width;

        internal string ImageHeight => CurrentItem?.Height ?? SettingsImage?.Height;

        internal string ImageFallback => _groupFallback ?? SettingsImage?.Fallback;

        internal ImagePreviewItem CurrentItem => _items.Count > _currentIndex ? _items[_currentIndex] : null;

        internal ElementReference TriggerElement { get; private set; }

        internal string SemanticClass(string slot, string baseClass)
        {
            if (slot == "popup.root" && !string.IsNullOrWhiteSpace(PreviewSettings.RootClassName))
                baseClass += " " + PreviewSettings.RootClassName;
            return SemanticSlots.Class(_group?.ClassNames, slot, SettingsImage?.SemanticClass(slot, baseClass) ?? baseClass);
        }

        internal string SemanticStyle(string slot, string baseStyle = null) =>
            SemanticSlots.Style(_group?.Styles, slot, SettingsImage?.SemanticStyle(slot, baseStyle) ?? baseStyle);

        private readonly IList<Image> _images;
        private readonly IReadOnlyList<ImagePreviewItem> _items;
        private readonly ImagePreviewGroup _group;
        private readonly string _groupFallback;
        private string _showingImageSrc;
        private readonly ImageService _imageService;
        private readonly ImagePreviewOptions _settings;
        private bool _closed;
        internal bool Inline { get; }
        private int _currentIndex;

        public ImageRef(IList<Image> images, ImageService imageService, ImagePreviewGroup group = null, IReadOnlyList<ImagePreviewItem> items = null, string fallback = null)
        {
            _images = images ?? Array.Empty<Image>();
            _imageService = imageService;
            _group = group;
            _groupFallback = fallback;
            _items = items != null
                ? new List<ImagePreviewItem>(items)
                : _images.Select(image => new ImagePreviewItem
                {
                    Src = image.PreviewSrc,
                    Alt = image.Alt,
                    Width = image.Width,
                    Height = image.Height
                }).ToList();
            _settings = group?.PreviewSettings ?? SettingsImage?.CurrentPreviewSettings ?? new();
            Inline = group != null && _settings.GetContainer is false;
        }

        private Image SettingsImage => _images.Count == 0 ? null : _images[Math.Min(_currentIndex, _images.Count - 1)];

        internal void SetInitialIndex(int index)
        {
            if (_items.Count == 0)
                return;
            _currentIndex = Math.Clamp(index, 0, _items.Count - 1);
            _showingImageSrc = _items[_currentIndex]?.Src ?? SettingsImage?.PreviewSrc;
        }

        internal void SetTriggerElement(ElementReference element) => TriggerElement = element;

        public void SwitchTo(int index)
        {
            if (index < 0 || index >= _items.Count)
            {
                return;
            }

            var previousIndex = _currentIndex;
            _currentIndex = index;
            _showingImageSrc = _items[index]?.Src ?? SettingsImage?.PreviewSrc;
            if (previousIndex != index)
            {
                _ = PreviewSettings.OnChange.InvokeAsync(new ImagePreviewChangeEventArgs(index, previousIndex));
                _group?.NotifyCurrentChanged(index, previousIndex);
            }
        }

        internal int GetIndexFor(Image image)
        {
            if (_group == null)
                return Math.Max(0, _images.IndexOf(image));
            return _group.GetPreviewIndex(image, _items);
        }

        internal Task NotifyOpenChange(bool open) => PreviewSettings.OnOpenChange.InvokeAsync(open);

        public void Close()
        {
            if (_closed) return;
            _closed = true;
            OnClosed?.Invoke();
            _ = NotifyOpenChange(false);
            if (!Inline) _imageService.CloseImage(this);
        }
    }
}
