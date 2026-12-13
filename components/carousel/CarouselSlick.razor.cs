// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.AspNetCore.Components;

namespace AntDesign
{
    public partial class CarouselSlick : AntDomComponentBase
    {
        private const string PreFixCls = "slick";
        internal bool Active => Parent.IsSlideActive(this);
        private string SlideClass => SemanticSlots.Class(Parent.ClassNames, "slide", ClassMapper.Class);
        private string SlideStyle => SemanticSlots.Style(Parent.Styles, "slide", $"{LayoutStyle}{Style}".TrimEnd(';'));
        private string LayoutStyle
        {
            get
            {
                if (Parent.IsFade)
                {
                    var offset = Parent.IsHorizontal
                        ? $"width: {Parent.SlickWidth}px; left: {-Parent.SlickWidth * Parent.IndexOfSlick(this)}px;"
                        : $"height: {Parent.SlickHeight}px; top: {-Parent.SlickHeight * Parent.IndexOfSlick(this)}px;";
                    return $"outline: none; {offset} position: relative; opacity: {(Active ? 1 : 0)}; z-index: {(Active ? 999 : 998)}; transition: opacity {Parent.TransitionSpeed}ms {Parent.Easing}, visibility {Parent.TransitionSpeed}ms {Parent.Easing};";
                }
                else
                {
                    return Parent.IsHorizontal
                        ? $"outline: none; width: {Parent.SlickWidth}px;"
                        : $"outline: none; height: {Parent.SlickHeight}px;";
                }
            }
        }

        #region Parameters

        [CascadingParameter]
        internal Carousel Parent { get; set; }

        /// <summary>
        /// Content to display when on this part of the carousel
        /// </summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        #endregion Parameters

        protected override void Dispose(bool disposing)
        {
            Parent.RemoveSlick(this);
            base.Dispose(disposing);
        }

        protected override void OnInitialized()
        {
            Parent.AddSlick(this);
            base.OnInitialized();
        }

        protected override void OnParametersSet()
        {
            base.OnParametersSet();

            ClassMapper.Clear()
                .Add($"{PreFixCls}-slide")
                .If($"{PreFixCls}-active", () => Active)
                .If($"{PreFixCls}-current", () => Parent.ActiveSlick == this);
        }
    }
}
