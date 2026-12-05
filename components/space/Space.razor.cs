// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using AntDesign.Core.Documentation;
using Microsoft.AspNetCore.Components;
using OneOf;

namespace AntDesign
{
    /**
    <summary>
    <para>Set components spacing.</para>

    <h2>When To Use</h2>

    <para>Avoid components clinging together and set a unified space.</para>
    </summary>
    <seealso cref="SpaceItem"/>
    */
    [Documentation(DocumentationCategory.Components, DocumentationType.Layout, "https://gw.alipayobjects.com/zos/antfincdn/wc6%263gJ0Y8/Space.svg", Columns = 1, Title = "Space", SubTitle = "间距")]
    public partial class Space : AntDomComponentBase
    {
        /// <summary>
        /// Alignment of items - start | end | center | baseline
        /// </summary>
        [Parameter]
        public SpaceAlign Align { get; set; }

        /// <summary>
        /// Item flow direction
        /// </summary>
        /// <default value="SpaceDirection.Horizontal" />
        [PublicApi("6.0.0")]
        [Parameter]
        public SpaceDirection Direction { get; set; } = SpaceDirection.Horizontal;

        /// <summary>Preferred direction API. When set, it takes precedence over Vertical and Direction.</summary>
        [PublicApi("6.0.0")]
        [Parameter]
        public SpaceDirection? Orientation { get; set; }

        /// <summary>Vertical orientation alias; Orientation takes precedence when supplied.</summary>
        [PublicApi("6.0.0")]
        [Parameter]
        public bool Vertical { get; set; }

        /// <summary>
        /// Size of space between items
        /// </summary>
        /// <default value="small" />
        [Parameter]
        public OneOf<SpaceSize, string, (string, string)> Size
        {
            get { return _size; }
            set
            {
                _size = value;
                ChangeSize();
            }
        }

        /// <summary>
        /// Wrap items to multiple lines or not. Ignored when Direction is vertical.
        /// </summary>
        /// <default value="false" />
        [Parameter]
        public bool Wrap { get; set; }

        /// <summary>
        /// Content displayed in the space between items
        /// </summary>
        [Parameter]
        public RenderFragment Split { get; set; }

        /// <summary>Preferred separator API. When set, it takes precedence over Split.</summary>
        [PublicApi("6.0.0")]
        [Parameter]
        public RenderFragment Separator { get; set; }

        /// <summary>
        /// Content of space - should contain SpaceItem elements
        /// </summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        /// <summary>Custom classes keyed by the root, item, and separator semantic slots.</summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> ClassNames { get; set; }

        /// <summary>Custom inline styles keyed by the root, item, and separator semantic slots.</summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> Styles { get; set; }

        internal int SpaceItemCount { get; set; }

        private readonly IList<SpaceItem> _items = new List<SpaceItem>();

        private bool HasAlign => Align.IsIn(SpaceAlign.Start, SpaceAlign.End, SpaceAlign.Center, SpaceAlign.Baseline, SpaceAlign.Stretch);

        private const string PrefixCls = "ant-space";

        private OneOf<SpaceSize, string, (string, string)> _size = SpaceSize.Small;

        private SpaceDirection EffectiveDirection => Orientation ?? (Vertical ? SpaceDirection.Vertical : Direction);

        internal RenderFragment EffectiveSeparator => Separator ?? Split;

        private string InnerStyle => Wrap && EffectiveDirection == SpaceDirection.Horizontal ? "flex-wrap: wrap;" : "";

        private string _gapStyle = "";

        private string RootStyle
        {
            get
            {
                var style = SemanticStyle("root", $"{Style} {InnerStyle} {_gapStyle}");
                return string.IsNullOrWhiteSpace(style) ? null : style.Trim();
            }
        }

        private readonly static Dictionary<SpaceAlign, string> _alignMap = new()
        {
            [SpaceAlign.Start] = "start",
            [SpaceAlign.End] = "end",
            [SpaceAlign.Center] = "center",
            [SpaceAlign.Baseline] = "baseline",
            [SpaceAlign.Stretch] = "stretch"
        };

        private void SetClass()
        {
            ClassMapper.Clear()
                .Add(SemanticClass("root", PrefixCls))
                .Get(() => $"{PrefixCls}-{EffectiveDirection.ToString().ToLowerInvariant()}")
                .GetIf(() => $"{PrefixCls}-align-{_alignMap[Align]}", () => HasAlign)
                .If($"{PrefixCls}-align-center", () => !HasAlign && EffectiveDirection == SpaceDirection.Horizontal)
                .GetIf(() => $"{PrefixCls}-gap-row-{GetGapSizeName(_size.AsT0)}", () => _size.IsT0)
                .GetIf(() => $"{PrefixCls}-gap-col-{GetGapSizeName(_size.AsT0)}", () => _size.IsT0)
                .If($"{PrefixCls}-rtl", () => RTL);
        }

        private static string GetGapSizeName(SpaceSize size) => size switch
        {
            SpaceSize.Small => "small",
            SpaceSize.Middle => "medium",
            SpaceSize.Large => "large",
            _ => size.ToString().ToLowerInvariant()
        };

        internal string SemanticClass(string slot, string baseClass)
        {
            if (ClassNames == null || !ClassNames.TryGetValue(slot, out var customClass) || string.IsNullOrWhiteSpace(customClass))
                return baseClass;
            return $"{baseClass} {customClass}";
        }

        internal string SemanticStyle(string slot, string baseStyle = null)
        {
            var customStyle = Styles != null && Styles.TryGetValue(slot, out var value) ? value : null;
            if (string.IsNullOrWhiteSpace(baseStyle)) return customStyle;
            if (string.IsNullOrWhiteSpace(customStyle)) return baseStyle;
            return $"{baseStyle.TrimEnd().TrimEnd(';')}; {customStyle}";
        }

        private void ChangeSize()
        {
            Size.Switch(
                singleSize =>
                {
                    // Named gaps are token-driven CSS classes, as in React v6.
                    _gapStyle = "";
                },
                singleSize =>
                {
                    _gapStyle = $"column-gap:{GetSize(singleSize)};row-gap:{GetSize(singleSize)}";
                },
                arraySize =>
                {
                    _gapStyle = $"column-gap:{GetSize(arraySize.Item1)};row-gap:{GetSize(arraySize.Item2)};";
                }
            );
        }

        private CssSizeLength GetSize(string size) => size;

        protected override void OnInitialized()
        {
            SetClass();
            ChangeSize();
            base.OnInitialized();
        }

        protected override void OnParametersSet()
        {
            SetClass();
            ChangeSize();
            base.OnParametersSet();
        }
    }
}
