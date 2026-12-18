// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.AspNetCore.Components;
using System.Threading.Tasks;

namespace AntDesign
{
    public partial class SegmentedItem<TValue> : AntDomComponentBase
    {
        /// <summary>
        /// Value of the segment item
        /// </summary>
        [Parameter]
        public TValue Value { get; set; }

        /// <summary>
        /// Label for the UI of the segment item
        /// </summary>
        [Parameter]
        public string Label { get; set; }

        /// <summary>
        /// If the segment is disabled
        /// </summary>
        /// <default value="false"/>
        [Parameter]
        public bool Disabled { get; set; }

        /// <summary>
        /// UI content to display in the segment. Takes priority over <see cref="Label"/> and <see cref="Icon"/>
        /// </summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        /// <summary>
        /// Icon to display next to the label of the segment. Only used when <see cref="ChildContent"/> is not provided.
        /// </summary>
        [Parameter]
        public string Icon { get; set; }

        [CascadingParameter]
        private Segmented<TValue> Parent { get; set; }

        protected string PrefixCls => "ant-segmented-item";

        private bool _selected;

        private string ItemClass => Parent?.SemanticClass("item", ClassMapper.Class) ?? ClassMapper.Class;
        private string ItemStyle => Parent?.SemanticStyle("item", Style) ?? Style;
        private string LabelClass => Parent?.SemanticClass("label", "ant-segmented-item-label") ?? "ant-segmented-item-label";
        private string IconClass => Parent?.SemanticClass("icon", "ant-segmented-item-icon") ?? "ant-segmented-item-icon";

        protected override void OnInitialized()
        {
            base.OnInitialized();

            ClassMapper.Add(PrefixCls)
                .If($"{PrefixCls}-selected", () => _selected && !Parent.IsSliding)
                .If($"{PrefixCls}-selected-text", () => _selected)
                .If($"{PrefixCls}-disabled", () => Disabled || Parent?.Disabled == true)
                ;
        }

        protected override void OnParametersSet()
        {
            base.OnParametersSet();
            _selected = Parent.RegisterItem(this);
        }

        private Task OnChange() => Parent.Select(this);

        protected override void Dispose(bool disposing)
        {
            Parent?.RemoveItem(this);
            base.Dispose(disposing);
        }
    }
}
