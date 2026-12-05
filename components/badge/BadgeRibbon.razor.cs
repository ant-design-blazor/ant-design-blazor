// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using AntDesign.Core.Documentation;
using Microsoft.AspNetCore.Components;
using OneOf;

namespace AntDesign
{
    /// <summary>
    /// Small numerical value or status descriptor for UI elements.
    /// </summary>
    public partial class BadgeRibbon : AntDomComponentBase
    {
        /// <summary>
        /// Customize ribbon color
        /// </summary>
        [Parameter]
        public OneOf<BadgeColor?, string> Color { get; set; }

        /// <summary>
        /// Text string of ribbon.
        /// </summary>
        [Parameter]
        public string Text { get; set; }

        /// <summary>
        /// Text content of the ribbon. Takes priority over <see cref="Text"/>
        /// </summary>
        [Parameter]
        public RenderFragment TextTemplate { get; set; }

        /// <summary>
        /// Set placement of ribbon.
        /// </summary>
        /// <default value="end"/>
        [Parameter]
        public string Placement { get; set; } = "end";

        /// <summary>
        /// Wrapping this item.
        /// </summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        /// <summary>Additional class name applied to the ribbon root.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public string RootClassName { get; set; }

        /// <summary>Semantic class names keyed by root, content, and indicator.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public IReadOnlyDictionary<string, string> ClassNames { get; set; }

        /// <summary>Computes semantic class names from the current ribbon parameters.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public Func<BadgeRibbon, IReadOnlyDictionary<string, string>> ClassNamesFunc { get; set; }

        /// <summary>Semantic inline styles keyed by root, content, and indicator.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public IReadOnlyDictionary<string, string> Styles { get; set; }

        /// <summary>Computes semantic inline styles from the current ribbon parameters.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public Func<BadgeRibbon, IReadOnlyDictionary<string, string>> StylesFunc { get; set; }

        private IReadOnlyDictionary<string, string> _resolvedClassNames;
        private IReadOnlyDictionary<string, string> _resolvedStyles;

        internal string SemanticClass(string slot, string baseClass)
        {
            if (_resolvedClassNames == null || !_resolvedClassNames.TryGetValue(slot, out var customClass) || string.IsNullOrWhiteSpace(customClass)) return baseClass;
            return string.IsNullOrWhiteSpace(baseClass) ? customClass : $"{baseClass} {customClass}";
        }

        internal string SemanticStyle(string slot, string baseStyle = null)
        {
            var semanticStyle = _resolvedStyles != null && _resolvedStyles.TryGetValue(slot, out var value) ? value : null;
            if (baseStyle == null) return semanticStyle;
            if (semanticStyle == null) return string.IsNullOrWhiteSpace(baseStyle) ? string.Empty : baseStyle;
            return $"{baseStyle.Trim().TrimEnd(';')}; {semanticStyle}";
        }

        private string PresetColor => Color.IsT0 && Color.AsT0.HasValue ?
            Enum.GetName(typeof(BadgeColor), Color.AsT0).ToLowerInvariant()
            : Color.IsT1 && Color.AsT1.ToLowerInvariant().IsIn(_badgePresetColors) ?
            Color.AsT1.ToLowerInvariant() : null;

        private string _colorStyle;

        private string _cornerColorStyle;

        /// <summary>
        /// Sets the default CSS classes.
        /// </summary>
        private void SetClassMap()
        {
            var prefixName = "ant-ribbon";
            ClassMapper.Clear()
                .Add(prefixName)
                .GetIf(() => Class, () => !string.IsNullOrWhiteSpace(Class))
                .GetIf(() => RootClassName, () => !string.IsNullOrWhiteSpace(RootClassName))
                .Add($"{prefixName}-placement-{Placement}")
                .If($"{prefixName}-rtl", () => RTL)
                .If($"{prefixName}-color-{PresetColor}", () => PresetColor != null)
                ;
        }

        private void SetStyle()
        {
            if (PresetColor == null && Color.IsT1 && !string.IsNullOrWhiteSpace(Color.AsT1))
            {
                _colorStyle = $"background:{Color.AsT1.ToLowerInvariant()}; {Style}";
                _cornerColorStyle = $"color:{Color.AsT1.ToLowerInvariant()}; {Style}";
            }
            else
            {
                _colorStyle = Style;
                _cornerColorStyle = Style;
            }
        }

        /// <summary>
        /// Startup code
        /// </summary>
        protected override void OnInitialized()
        {
            base.OnInitialized();
            SetClassMap();
            SetStyle();
        }

        /// <summary>
        /// Runs every time a parameter is set.
        /// </summary>
        protected override void OnParametersSet()
        {
            _resolvedClassNames = ClassNamesFunc?.Invoke(this) ?? ClassNames;
            _resolvedStyles = StylesFunc?.Invoke(this) ?? Styles;
            base.OnParametersSet();
            SetClassMap();
            SetStyle();
        }

        private readonly static string[] _badgePresetColors =
        [
            "pink", "red", "yellow", "orange", "cyan", "green", "blue", "purple", "geekblue", "magenta", "volcano",
            "gold", "lime"
        ];
    }
}
