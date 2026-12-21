// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.AspNetCore.Components;

namespace AntDesign
{
    /**
    <summary>
        <para>A divider line separates different content.</para>

        <h2>When To Use</h2>

        <list type="bullet">
            <item>Divide sections of article.</item>
            <item>Divide inline text and links such as the operation column of table.</item>
        </list>
    </summary>
    */
    [Documentation(DocumentationCategory.Components, DocumentationType.Layout, "https://gw.alipayobjects.com/zos/alicdn/5swjECahe/Divider.svg", Title = "Divider", SubTitle = "分割线")]
    public partial class Divider : AntDomComponentBase
    {
        /// <summary>
        /// Content to show inside the divider
        /// </summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        /// <summary>
        /// Text to show inside the divider
        /// </summary>
        [Parameter]
        public string Text { get; set; }

        /// <summary>
        /// When false, the text will not be a header style. When true it will be header style.
        /// </summary>
        /// <default value="false" />
        [Parameter]
        public bool Plain { get; set; } = false;

        /// <summary>
        /// Type of divider - `DividerType.Horizontal` | `DividerType.Vertical`
        /// </summary>
        /// <default value="DividerType.Horizontal" />
        [Parameter]
        public DividerType Type { get; set; } = DividerType.Horizontal;

        /// <summary>
        /// Whether to render the divider vertically. When true, this takes precedence over <see cref="Type"/> and <see cref="Orientation"/>.
        /// </summary>
        [Parameter]
        public bool Vertical { get; set; }

        /// <summary>
        /// Divider direction (`Horizontal` or `Vertical`) or legacy title alignment (`Left`, `Right`, or `Center`). Use <see cref="TitlePlacement"/> for React v6 title alignment.
        /// </summary>
        /// <default value="DividerOrientation.Center" />
        [Parameter]
        public DividerOrientation Orientation { get; set; } = DividerOrientation.Center;

        /// <summary>
        /// Position of the title inside a horizontal divider: `start`, `end`, or `center`.
        /// </summary>
        [Parameter]
        public string TitlePlacement { get; set; }

        /// <summary>
        /// Distance between the title and the divider edge. Numeric values are ratios from 0 to 1; CSS lengths or percentages can also be supplied as strings.
        /// </summary>
        [Parameter]
        public object OrientationMargin { get; set; }

        /// <summary>
        /// Whether to style the line as dashed or not.
        /// </summary>
        /// <default value="false" />
        [Parameter]
        public bool Dashed { get; set; } = false;

        /// <summary>
        /// Whether line is dashed, dotted or solid.
        /// </summary>
        /// <default value="solid" />
        [Parameter]
        public string Variant { get; set; } = "solid";

        /// <summary>
        /// Horizontal divider spacing size. Supported values are small, middle, and large.
        /// </summary>
        [Parameter]
        public string Size { get; set; }

        /// <summary>
        /// CSS class prefix for this divider. Defaults to <c>ant-divider</c>.
        /// </summary>
        [Parameter]
        public string PrefixCls { get; set; }

        /// <summary>
        /// Semantic class names keyed by root, rail, and content.
        /// </summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> ClassNames { get; set; }

        /// <summary>
        /// Computes semantic class names from the current Divider parameters.
        /// </summary>
        [Parameter]
        public Func<Divider, IReadOnlyDictionary<string, string>> ClassNamesFunc { get; set; }

        /// <summary>
        /// Semantic inline styles keyed by root, rail, and content.
        /// </summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> Styles { get; set; }

        /// <summary>
        /// Computes semantic inline styles from the current Divider parameters.
        /// </summary>
        [Parameter]
        public Func<Divider, IReadOnlyDictionary<string, string>> StylesFunc { get; set; }

        private IReadOnlyDictionary<string, string> _resolvedClassNames;
        private IReadOnlyDictionary<string, string> _resolvedStyles;

        private string GetPrefixCls() => string.IsNullOrWhiteSpace(PrefixCls) ? "ant-divider" : PrefixCls.Trim();
        private string GetPrefixedClass(string suffix) => $"{GetPrefixCls()}-{suffix}";

        private void SetClass()
        {
            var dividerType = GetDividerType();
            ClassMapper.Clear()
                .Add(GetPrefixCls())
                .If(GetPrefixCls(), () => RTL)
                .Get(() => GetPrefixedClass(dividerType.ToString().ToLowerInvariant()))
                .If(GetPrefixedClass("with-text"), () => Text != null || ChildContent != null)
                .GetIf(() => GetPrefixedClass($"with-text-{GetTitlePlacement()}"), () => Text != null || ChildContent != null)
                .If(GetPrefixedClass("plain"), () => Plain && (Text != null || ChildContent != null))
                .If(GetPrefixedClass("dashed"), () => Dashed || string.Equals(Variant, "dashed", StringComparison.OrdinalIgnoreCase))
                .If(GetPrefixedClass("dotted"), () => string.Equals(Variant, "dotted", StringComparison.OrdinalIgnoreCase))
                .If(GetPrefixedClass("sm"), () => string.Equals(Size, "small", StringComparison.OrdinalIgnoreCase))
                .If(GetPrefixedClass("md"), () => string.Equals(Size, "middle", StringComparison.OrdinalIgnoreCase) || string.Equals(Size, "medium", StringComparison.OrdinalIgnoreCase))
                .If(GetPrefixedClass("rail"), () => Text == null && ChildContent == null)
                ;
        }

        private DividerType GetDividerType()
        {
            if (Vertical || Orientation == DividerOrientation.Vertical)
                return DividerType.Vertical;
            if (Orientation == DividerOrientation.Horizontal)
                return DividerType.Horizontal;
            return Type;
        }

        private string GetRootStyle()
        {
            var style = GetComponentStyle("Divider", SemanticStyle("root", Style));
            if (OrientationMargin == null)
                return style;

            var value = OrientationMargin is IFormattable formattable
                ? formattable.ToString(null, CultureInfo.InvariantCulture)
                : Convert.ToString(OrientationMargin, CultureInfo.InvariantCulture);
            if (string.IsNullOrWhiteSpace(value))
                return style;

            var marginStyle = double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var ratio)
                ? $"--ant-divider-orientation-margin-value: calc({ratio.ToString(CultureInfo.InvariantCulture)} * 100%);"
                : $"--ant-divider-orientation-margin-value: {value};";
            return string.IsNullOrWhiteSpace(style) ? marginStyle : $"{style.TrimEnd(';')}; {marginStyle}";
        }

        internal string SemanticClass(string slot, string baseClass)
        {
            if (_resolvedClassNames == null || !_resolvedClassNames.TryGetValue(slot, out var customClass) || string.IsNullOrWhiteSpace(customClass))
                return baseClass;
            return string.IsNullOrWhiteSpace(baseClass) ? customClass : $"{baseClass} {customClass}";
        }

        internal string SemanticStyle(string slot, string baseStyle = null)
        {
            var semanticStyle = _resolvedStyles != null && _resolvedStyles.TryGetValue(slot, out var value) ? value : null;
            if (string.IsNullOrWhiteSpace(baseStyle)) return semanticStyle;
            if (string.IsNullOrWhiteSpace(semanticStyle)) return baseStyle;
            return $"{baseStyle.Trim().TrimEnd(';')}; {semanticStyle}";
        }

        private string GetTitlePlacement()
        {
            if (!string.IsNullOrWhiteSpace(TitlePlacement))
            {
                return TitlePlacement.Trim().ToLowerInvariant() switch
                {
                    "start" => "start",
                    "end" => "end",
                    "left" => RTL ? "end" : "start",
                    "right" => RTL ? "start" : "end",
                    _ => "center",
                };
            }

            return Orientation switch
            {
                DividerOrientation.Left => RTL ? "end" : "start",
                DividerOrientation.Right => RTL ? "start" : "end",
                _ => "center",
            };
        }

        protected override void OnParametersSet()
        {
            _resolvedClassNames = ClassNamesFunc?.Invoke(this) ?? ClassNames;
            _resolvedStyles = StylesFunc?.Invoke(this) ?? Styles;
            SetClass();
            base.OnParametersSet();
        }
    }
}
