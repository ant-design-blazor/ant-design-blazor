// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using OneOf;

namespace AntDesign
{
    public partial class SkeletonElement : AntDomComponentBase
    {
        #region Parameters

        /// <summary>
        /// If the skeleton is active
        /// </summary>
        /// <default value="false" />
        [Parameter]
        public bool Active { get; set; } = false;

        /// <summary>
        /// Type of the element. Possible values include input, avatar, button, image and node
        /// </summary>
        [Parameter]
        public SkeletonElementType Type { get; set; }

        /// <summary>
        /// Size of element. Possible values: large, small, default. If type is avatar then an integer can be provided as well.
        /// </summary>
        [Parameter]
        public OneOf<SkeletonElementSize, string> Size { get; set; } = SkeletonElementSize.Default;

        /// <summary>
        /// Shape of the avatar. Not used for input type.
        /// </summary>
        /// <default value="SkeletonElementShape.Default" />
        [Parameter]
        public SkeletonElementShape Shape { get; set; } = SkeletonElementShape.Default;

        /// <summary>Additional class applied to the skeleton shape element.</summary>
        [Parameter] public string SpanClass { get; set; }

        /// <summary>Additional inline style applied to the skeleton shape element.</summary>
        [Parameter] public string SpanStyle { get; set; }

        [Parameter] public bool Block { get; set; }
        [Parameter] public RenderFragment ChildContent { get; set; }
        [Parameter] public IReadOnlyDictionary<string, string> ClassNames { get; set; }
        [Parameter] public IReadOnlyDictionary<string, string> Styles { get; set; }

        #endregion Parameters

        private string ContentClass => SemanticSlots.Class(ClassNames, "content",
            ShapeClass(Type, Size, Shape) + (string.IsNullOrWhiteSpace(SpanClass) ? "" : " " + SpanClass));
        private string ContentStyle => SemanticSlots.Style(Styles, "content",
            string.IsNullOrEmpty(SpanStyle) ? ShapeStyle(Size) : $"{ShapeStyle(Size)};{SpanStyle}");

        internal static string ShapeClass(SkeletonElementType type, OneOf<SkeletonElementSize, string> size, SkeletonElementShape shape)
        {
            var prefix = "ant-skeleton-" + type.ToString().ToLowerInvariant();
            if (type is SkeletonElementType.Image or SkeletonElementType.Node) return prefix;
            if (type == SkeletonElementType.Avatar && shape == SkeletonElementShape.Default) shape = SkeletonElementShape.Circle;
            var sizeClass = size.IsT0 ? size.AsT0 switch
            {
                SkeletonElementSize.Large => $" {prefix}-lg",
                SkeletonElementSize.Small => $" {prefix}-sm",
                _ => ""
            } : "";
            return prefix + sizeClass + (shape == SkeletonElementShape.Default || type == SkeletonElementType.Input
                ? "" : $" {prefix}-{shape.ToString().ToLowerInvariant()}");
        }

        internal static string ShapeStyle(OneOf<SkeletonElementSize, string> size)
        {
            if (!size.IsT1 || string.IsNullOrWhiteSpace(size.AsT1)) return null;
            var length = StyleHelper.ToCssPixel(size.AsT1);
            return $"width:{length};height:{length};line-height:{length}";
        }

        protected override void OnInitialized()
        {
            ClassMapper.Add("ant-skeleton ant-skeleton-element ant-skeleton-css-var")
                .If("ant-skeleton-active", () => Active)
                .If("ant-skeleton-block", () => Block && Type is SkeletonElementType.Button or SkeletonElementType.Input)
                .If("ant-skeleton-rtl", () => RTL);
            base.OnInitialized();
        }
    }
}
