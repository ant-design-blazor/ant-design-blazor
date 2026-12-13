// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Components;

namespace AntDesign
{
    public class ImageService
    {
        public event Action<ImageRef> ImagePreviewOpened;

        public event Action<ImageRef> ImagePreviewClosed;

        public ImageRef OpenImages(IList<Image> images)
            => OpenImages(images, null, null, null);

        internal ImageRef OpenImages(IList<Image> images, ImagePreviewGroup group, IReadOnlyList<ImagePreviewItem> items, string fallback,
            int index = 0, ElementReference trigger = default)
        {
            if ((items?.Count ?? images?.Count ?? 0) == 0)
                return null;

            var imageRef = new ImageRef(images, this, group, items, fallback);

            imageRef.SetInitialIndex(index);
            imageRef.SetTriggerElement(trigger);
            if (!imageRef.Inline) ImagePreviewOpened?.Invoke(imageRef);

            return imageRef;
        }

        public void CloseImage(ImageRef iamgeRef)
        {
            ImagePreviewClosed?.Invoke(iamgeRef);
        }
    }
}
