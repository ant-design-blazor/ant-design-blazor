// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using OneOf;

namespace AntDesign
{
    /**
    <summary>
    <para>Provide a placeholder while you wait for content to load, or to visualise content that doesn't exist yet.</para>

    <h2>When To Use</h2>

    <list type="bullet">
        <item>When resource need long time loading, like low network speed.</item>
        <item>The component contains much information, such as List or Card.</item>
        <item>Only works when loading data for the first time.</item>
        <item>Could be replaced by Spin in any situation, but can provide a better user experience.</item>
    </list>
    </summary>
    <seealso cref="SkeletonElement"/>
    */
    [Documentation(DocumentationCategory.Components, DocumentationType.Feedback, "https://gw.alipayobjects.com/zos/alicdn/KpcciCJgv/Skeleton.svg", Columns = 1, Title = "Skeleton", SubTitle = "骨架屏")]
    public partial class Skeleton : AntDomComponentBase
    {
        #region Parameters

        /// <summary>
        /// Display active animation or not
        /// </summary>
        [Parameter]
        public bool Active { get; set; }

        /// <summary>
        /// Display skeleton when true
        /// </summary>
        [Parameter]
        public bool Loading { get; set; } = true;

        /// <summary>
        /// Show title placeholder
        /// </summary>
        [Parameter]
        public bool Title { get; set; } = true;

        /// <summary>
        /// Width of the title placeholder
        /// </summary>
        [Parameter]
        public OneOf<int?, string> TitleWidth { get; set; }

        /// <summary>
        /// Show avatar in placeholder
        /// </summary>
        [Parameter]
        public bool Avatar { get; set; }

        /// <summary>
        /// Avatar size
        /// </summary>
        [Parameter]
        public OneOf<SkeletonElementSize, string> AvatarSize { get; set; } = SkeletonElementSize.Large;

        /// <summary>
        /// Avatar shape
        /// </summary>
        [Parameter]
        public SkeletonElementShape AvatarShape { get; set; }

        /// <summary>
        /// Show paragraph skeleton
        /// </summary>
        [Parameter]
        public bool Paragraph { get; set; } = true;

        /// <summary>
        /// Number of rows for paragraph skeleton
        /// </summary>
        [Parameter]
        public int? ParagraphRows { get; set; }

        /// <summary>
        /// Width of paragraph skeleton
        /// </summary>
        [Parameter]
        public OneOf<int?, string, IList<OneOf<int?, string>>> ParagraphWidth { get; set; }

        #endregion Parameters

        /// <summary>
        /// Content to display when skeleton is not active
        /// </summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        /// <summary>
        /// Semantic class names keyed by root, header, section, avatar, title, paragraph, and paragraphLi.
        /// </summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> ClassNames { get; set; }

        /// <summary>
        /// Semantic inline styles keyed by root, header, section, avatar, title, paragraph, and paragraphLi.
        /// </summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> Styles { get; set; }

        internal string SemanticClass(string slot, string baseClass = null)
        {
            if (ClassNames == null || !ClassNames.TryGetValue(slot, out var customClass) || string.IsNullOrWhiteSpace(customClass))
                return baseClass;
            return string.IsNullOrWhiteSpace(baseClass) ? customClass : $"{baseClass} {customClass}";
        }

        internal string SemanticStyle(string slot, string baseStyle = null)
        {
            var semanticStyle = Styles != null && Styles.TryGetValue(slot, out var value) ? value : null;
            if (string.IsNullOrWhiteSpace(baseStyle)) return semanticStyle;
            if (string.IsNullOrWhiteSpace(semanticStyle)) return baseStyle;
            return $"{baseStyle.Trim().TrimEnd(';')}; {semanticStyle}";
        }

        /// <summary>Use rounded title and paragraph placeholders.</summary>
        [Parameter] public bool Round { get; set; }

        private SkeletonElementShape Shape => AvatarShape != SkeletonElementShape.Default
            ? AvatarShape : Title && !Paragraph ? SkeletonElementShape.Square : SkeletonElementShape.Circle;

        private int Rows => ParagraphRows ?? (ParagraphWidth.IsT2 && ParagraphWidth.AsT2 != null
            ? ParagraphWidth.AsT2.Count : !Avatar && Title ? 3 : 2);

        private static string WidthStyle(OneOf<int?, string> width, string fallback = null)
        {
            var raw = width.Value?.ToString() ?? fallback;
            return string.IsNullOrWhiteSpace(raw) ? null : $"width:{StyleHelper.ToCssPixel(raw)}";
        }

        private string ParagraphStyle(int index)
        {
            if (ParagraphWidth.IsT2 && ParagraphWidth.AsT2 is { } widths)
                return index < widths.Count ? WidthStyle(widths[index]) : null;
            if (index != Rows - 1) return null;
            return WidthStyle(ParagraphWidth.IsT1 ? (OneOf<int?, string>)ParagraphWidth.AsT1 : ParagraphWidth.AsT0,
                Avatar && Title ? null : "61%");
        }

        protected override void OnInitialized()
        {
            ClassMapper.Add("ant-skeleton ant-skeleton-css-var")
                .If("ant-skeleton-with-avatar", () => Avatar)
                .If("ant-skeleton-active", () => Active)
                .If("ant-skeleton-round", () => Round)
                .If("ant-skeleton-rtl", () => RTL);
            base.OnInitialized();
        }
    }
}
