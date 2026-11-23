// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using AntDesign.Internal;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace AntDesign
{
    /**
    <summary>
    <para>A simple text popup tip.</para>

    <h2>When To Use</h2>

    <list type="bullet">
        <item>The tip is shown on mouse enter, and is hidden on mouse leave. The <c>Tooltip</c> doesn't support complex text or operations.</item>
        <item>To provide an explanation of a button/text/operation. It's often used instead of the html <c>title</c> attribute.</item>
    </list>

    <h2>Two types</h2>

    <para>There are 2 rendering approaches for <c>Tooltip</c>:</para>
    <list type="number">
        <item>Wraps child element (content of the <c>Tooltip</c>) with a <c>div</c> (default approach).</item>
        <item>
            Child element is not wrapped with anything. This approach requires usage of <c>Unbound</c> tag inside <c>Tooltip</c> and depending on the child element type (please refer to the first example):
            <list type="bullet">
                <item>html tag: has to have its <c>@ref</c> set to <c>@context.Current</c> </item>
                <item><c>Ant Design Blazor</c> component: has to have its <c>RefBack</c> attribute set to <c>@context</c>.</item>
            </list>
        </item>
    </list>

    <para>Please ensure that the child node of <c>Tooltip</c> accepts <c>onMouseEnter</c>, <c>onMouseLeave</c>, <c>onFocus</c>, <c>onClick</c> events.</para>
    </summary>
    */
    [Documentation(DocumentationCategory.Components, DocumentationType.DataDisplay, "https://gw.alipayobjects.com/zos/alicdn/Vyyeu8jq2/Tooltp.svg", Title= "Tooltip",SubTitle = "文字提示")]
    public partial class Tooltip : OverlayTrigger
    {
        private readonly string _tooltipId = $"ant-blazor-tooltip-{System.Guid.NewGuid():N}";
        private RenderFragment TooltipContent => builder =>
        {
            if (TitleTemplate != null)
                builder.AddContent(0, TitleTemplate);
            else
                builder.AddContent(1, Title);
        };

        private bool IsPresetColor => Color is "pink" or "magenta" or "red" or "volcano" or "orange" or "yellow" or "gold" or "cyan" or "lime" or "green" or "blue" or "geekblue" or "purple";

        internal override string GetOverlayAdditionalClass() => string.Join(" ", new[]
        {
            IsPresetColor ? $"ant-tooltip-{Color}" : null,
            GetSemanticClass("root")
        }.Where(x => !string.IsNullOrWhiteSpace(x)));

        internal override string GetOverlayAdditionalStyle() => MergeStyles(
            string.IsNullOrWhiteSpace(Color) || IsPresetColor ? null : $"--ant-tooltip-overlay-color: {GetColorText()}; --ant-tooltip-arrow-background-color: {Color};",
            GetSemanticStyle("root"));

        /// <summary>Semantic classes keyed by root, container, and arrow.</summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> ClassNames { get; set; }

        /// <summary>Semantic inline styles keyed by root, container, and arrow.</summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> Styles { get; set; }

        private string GetSemanticClass(string slot)
        {
            return ClassNames != null && ClassNames.TryGetValue(slot, out var value) ? value : null;
        }

        private string GetSemanticStyle(string slot, string baseStyle = null)
        {
            var semanticStyle = Styles != null && Styles.TryGetValue(slot, out var value) ? value : null;
            return MergeStyles(baseStyle, semanticStyle);
        }

        private static string MergeStyles(string baseStyle, string additionalStyle)
        {
            if (string.IsNullOrWhiteSpace(baseStyle)) return additionalStyle;
            if (string.IsNullOrWhiteSpace(additionalStyle)) return baseStyle;
            return $"{baseStyle.Trim().TrimEnd(';')}; {additionalStyle}";
        }

        private string GetTooltipContainerStyle() => string.IsNullOrWhiteSpace(Color) || IsPresetColor ? null : $"background-color: {Color}; color: {GetColorText()};";

        private string GetTooltipArrowContentStyle() => string.IsNullOrWhiteSpace(Color) || IsPresetColor ? null : $"--ant-tooltip-arrow-background-color: {Color};";

        private TriggerBoundaryAdjustMode? _boundaryAdjustModeBeforeAutoAdjust;

        protected override void OnParametersSet()
        {
            // Overlay content can cascade its own PrefixCls (for example,
            // Dropdown cascades ant-dropdown-menu). A Tooltip must keep its
            // own prefix so its placement and arrow styles continue to match.
            PrefixCls = "ant-tooltip";
            base.OnParametersSet();

            if (AutoAdjustOverflow.HasValue)
            {
                _boundaryAdjustModeBeforeAutoAdjust ??= BoundaryAdjustMode;
                BoundaryAdjustMode = AutoAdjustOverflow.Value
                    ? TriggerBoundaryAdjustMode.InView
                    : TriggerBoundaryAdjustMode.None;
            }
            else if (_boundaryAdjustModeBeforeAutoAdjust.HasValue)
            {
                BoundaryAdjustMode = _boundaryAdjustModeBeforeAutoAdjust.Value;
                _boundaryAdjustModeBeforeAutoAdjust = null;
            }

        }

        private string GetColorText()
        {
            if (Color.Length == 4 && Color[0] == '#'
                && int.TryParse(new string(Color[1], 2), System.Globalization.NumberStyles.HexNumber, null, out var r3)
                && int.TryParse(new string(Color[2], 2), System.Globalization.NumberStyles.HexNumber, null, out var g3)
                && int.TryParse(new string(Color[3], 2), System.Globalization.NumberStyles.HexNumber, null, out var b3))
            {
                return (0.299 * r3 + 0.587 * g3 + 0.114 * b3) / 255 < 0.5 ? "#fff" : "#000";
            }

            if (Color.Length == 7 && Color[0] == '#'
                && int.TryParse(Color.Substring(1, 2), System.Globalization.NumberStyles.HexNumber, null, out var r6)
                && int.TryParse(Color.Substring(3, 2), System.Globalization.NumberStyles.HexNumber, null, out var g6)
                && int.TryParse(Color.Substring(5, 2), System.Globalization.NumberStyles.HexNumber, null, out var b6))
            {
                return (0.299 * r6 + 0.587 * g6 + 0.114 * b6) / 255 < 0.5 ? "#fff" : "#000";
            }

            return "#fff";
        }

        /// <summary>
        /// The text shown in the tooltip
        /// </summary>
        [Parameter]
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Content shown in the tooltip
        /// </summary>
        [Parameter]
        public RenderFragment TitleTemplate { get; set; }

        /// <summary>
        /// Whether the arrow is pointed at the center of target
        /// </summary>
        /// <default value="false" />
        [Parameter]
        public bool ArrowPointAtCenter { get; set; } = false;

        /// <summary>
        /// Whether to show the tooltip arrow.
        /// </summary>
        /// <default value="true" />
        [Parameter]
        public bool Arrow { get; set; } = true;

        /// <summary>
        /// Preset color name or custom CSS color for the tooltip.
        /// </summary>
        [Parameter]
        public string Color { get; set; }

        /// <summary>
        /// Whether to adjust the tooltip placement automatically when it is
        /// outside the viewport. Defaults to the shared Overlay in-view behavior.
        /// </summary>
        /// <default value="true" />
        [Parameter]
        public bool? AutoAdjustOverflow { get; set; }

        /// <summary>
        /// Tab index of the tooltip
        /// </summary>
        /// <default value="0" />
        [Parameter]
        public int TabIndex { get; set; } = 0;

        public Tooltip()
        {
            PrefixCls = "ant-tooltip";
            Placement = Placement.Top;
            MouseEnterDelay = 0.1;
            MouseLeaveDelay = 0.1;
        }

        internal override string GetOverlayEnterClass()
        {
            // React removes its motion classes after the enter transition. The
            // shared Blazor Overlay keeps the returned class for its lifetime,
            // so Tooltip should not leave a completed-motion transform behind.
            return string.Empty;
        }

        internal override string GetOverlayLeaveClass()
        {
            return "ant-zoom-big-fast-leave ant-zoom-big-fast-leave-active ant-zoom-big-fast";
        }

        internal override async Task Show(int? overlayLeft = null, int? overlayTop = null)
        {
            // Tooltip's v6 popup sizes to its content; the generic overlay
            // trigger-width default makes short tooltip text fill the trigger.
            if (PopupWidthMode == "match-trigger")
            {
                PopupWidthMode = "content-only";
            }

            if (Trigger.Contains(AntDesign.Trigger.Hover))
            {
                await Task.Delay((int)(MouseEnterDelay * 1000));
            }

            await base.Show(overlayLeft, overlayTop);
            if (IsOverlayShow())
            {
                await SetTriggerOpenState(true);
            }
        }

        internal override async Task Hide(bool force = false)
        {
            if (Trigger.Contains(AntDesign.Trigger.Hover))
            {
                await Task.Delay((int)(MouseLeaveDelay * 1000));
            }

            await base.Hide(force);
            if (!IsOverlayShow())
            {
                await SetTriggerOpenState(false);
            }
        }

        private async Task SetTriggerOpenState(bool open)
        {
            var module = await Js.InvokeAsync<Microsoft.JSInterop.IJSObjectReference>(
                "import", "./_content/AntDesign/js/tooltipTriggerHelper.js");
            try
            {
                await module.InvokeVoidAsync("setTooltipTriggerState", Ref, "ant-tooltip-open", _tooltipId, open, Unbound is null);
            }
            finally
            {
                await module.DisposeAsync();
            }
        }
    }
}
