// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using AntDesign.Core.Documentation;
using Microsoft.AspNetCore.Components;
using OneOf;

namespace AntDesign
{
    /**
    <summary>
        <para>Small numerical value or status descriptor for UI elements.</para>

        <h2>When To Use</h2>

        <para>Badge normally appears in proximity to notifications or user avatars with eye-catching appeal, typically displaying unread messages count.</para>
    </summary>
    <seealso cref="AntDesign.BadgeRibbon" />
    */
    [Documentation(DocumentationCategory.Components, DocumentationType.DataDisplay, "https://gw.alipayobjects.com/zos/antfincdn/6%26GF9WHwvY/Badge.svg", Title = "Badge", SubTitle = "徽标数")]
    public partial class Badge : AntDomComponentBase
    {
        /// <summary>
        /// Customize the badge indicator color. Without a visible count this renders a status dot;
        /// with a count it colors the count indicator.
        /// </summary>
        [Parameter]
        public OneOf<BadgeColor?, string> Color { get; set; }

        /// <summary>
        /// Set Badge status dot to a preset color. Usage of this parameter will make the badge a status dot.
        /// </summary>
        [Parameter]
        [Obsolete("Use Color instead")]
        public PresetColor? PresetColor { get; set; }

        /// <summary>
        /// Number to show in badge
        /// </summary>
        [Parameter]
        public int? Count
        {
            get => _count;
            set
            {
                if (_count == value)
                {
                    return;
                }

                _count = value;

                if (_count > 0)
                {
                    _countArray = DigitsFromInteger(_count.Value);
                }
            }
        }

        /// <summary>
        /// Template to show in place of Count
        /// </summary>
        [Parameter]
        public RenderFragment CountTemplate { get; set; }

        /// <summary>
        /// Whether to display a dot instead of count
        /// </summary>
        /// <default value="false"/>
        [Parameter]
        public bool Dot { get; set; }

        /// <summary>
        /// Set offset of the badge dot, like (left, top)
        /// </summary>
        [Parameter]
        public (int Left, int Top) Offset { get; set; }

        /// <summary>
        /// Max count to show
        /// </summary>
        /// <default value="99"/>
        [Parameter]
        public int OverflowCount
        {
            get => _overflowCount;
            set
            {
                if (_overflowCount == value)
                {
                    return;
                }

                _overflowCount = value;

                if (_overflowCount > 0)
                {
                    GenerateMaxNumberArray();
                }
            }
        }

        /// <summary>
        /// Whether to show badge when count is zero
        /// </summary>
        /// <default value="false"/>
        [Parameter]
        public bool ShowZero { get; set; } = false;

        /// <summary>
        /// Set the badge indicator to a preset status color. Without a visible count this renders a status dot.
        /// </summary>
        [Parameter]
        public BadgeStatus? Status { get; set; }

        /// <summary>
        /// The display text next to the status dot
        /// </summary>
        [Parameter]
        public string Text { get; set; }

        /// <summary>
        /// Text to show when hovering over the badge. Defaults to the value of Count
        /// </summary>
        [Parameter]
        public string Title { get; set; }

        /// <summary>
        /// Size of the badge
        /// </summary>
        [Parameter]
        public BadgeSize? Size { get; set; }

        /// <summary>
        /// Wrapping this item.
        /// </summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        /// <summary>Additional class name applied to the Badge root.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public string RootClassName { get; set; }

        /// <summary>Semantic class names keyed by root and indicator.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public IReadOnlyDictionary<string, string> ClassNames { get; set; }

        /// <summary>Computes semantic class names from the current Badge parameters.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public Func<Badge, IReadOnlyDictionary<string, string>> ClassNamesFunc { get; set; }

        /// <summary>Semantic inline styles keyed by root and indicator.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public IReadOnlyDictionary<string, string> Styles { get; set; }

        /// <summary>Computes semantic inline styles from the current Badge parameters.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public Func<Badge, IReadOnlyDictionary<string, string>> StylesFunc { get; set; }

        private IReadOnlyDictionary<string, string> _resolvedClassNames;
        private IReadOnlyDictionary<string, string> _resolvedStyles;

        internal string SemanticClass(string slot, string baseClass)
        {
            if (_resolvedClassNames == null || !_resolvedClassNames.TryGetValue(slot, out var customClass) || string.IsNullOrWhiteSpace(customClass))
                return baseClass;
            return string.IsNullOrWhiteSpace(baseClass) ? customClass : $"{baseClass} {customClass}";
        }

        internal string SemanticStyle(string slot, string baseStyle = null)
        {
            var semanticStyle = _resolvedStyles != null && _resolvedStyles.TryGetValue(slot, out var value) ? value : null;
            if (baseStyle == null) return semanticStyle;
            if (semanticStyle == null) return string.IsNullOrWhiteSpace(baseStyle) ? string.Empty : baseStyle;
            return $"{baseStyle.Trim().TrimEnd(';')}; {semanticStyle}";
        }

        private ClassMapper CountClassMapper { get; set; } = new();

        private ClassMapper DotClassMapper { get; set; } = new();

        private int[] _countArray = [];

        private char[] _maxNumberArray = [];

        private static readonly int[] _countSingleArray = [0, 1, 2, 3, 4, 5, 6, 7, 8, 9];

        private static readonly Dictionary<BadgeStatus, string> _statusMap = new()
        {
            [BadgeStatus.Default] = "default",
            [BadgeStatus.Success] = "success",
            [BadgeStatus.Processing] = "processing",
            [BadgeStatus.Error] = "error",
            [BadgeStatus.Warning] = "warning",
        };

        private bool HasStatusOrColor => Status.HasValue || ((Color.IsT0 && Color.AsT0.HasValue) || (Color.IsT1 && !string.IsNullOrWhiteSpace(Color.AsT1)));

        private bool IsZero => Count == 0 || string.Equals(Text, "0", StringComparison.Ordinal);

        private bool IgnoreCount => !Count.HasValue || (IsZero && !ShowZero);

        private bool IsStandaloneStatus => ChildContent == null && HasStatusOrColor && IgnoreCount
            && (!string.IsNullOrEmpty(Text) || Status.HasValue || !IsZero);

        private bool IsDotIndicator => Dot && !IsZero;

        private string IndicatorColorClass => Status.HasValue
            ? $"ant-badge-status-{_statusMap[Status.Value]}"
            : Color.IsT0 && Color.AsT0.HasValue
                ? $"ant-badge-color-{Enum.GetName(typeof(BadgeColor), Color.AsT0).ToLowerInvariant()}"
                : string.Empty;

        private string CountStyle => Offset == default ? string.Empty : $"{$"right:{-Offset.Left}px"};{$"margin-top:{Offset.Top}px"};";

        private string DotColorStyle => Color.IsT1 ? $"background:{Color.AsT1};" : string.Empty;

        private bool RealShowSup => IsDotIndicator || (Count.HasValue && (!IsZero || ShowZero));

        private bool _dotEnter;

        private bool _dotLeave;

        private bool _finalShowSup;

        private int? _count;

        private int _overflowCount = 99;

        private bool _showOverflowCount = false;

        /// <summary>
        /// Sets the default CSS classes.
        /// </summary>
        private void SetClassMap()
        {
            var prefixName = "ant-badge";
            ClassMapper.Clear()
                .Add(prefixName)
                .GetIf(() => Class, () => !string.IsNullOrWhiteSpace(Class))
                .GetIf(() => RootClassName, () => !string.IsNullOrWhiteSpace(RootClassName))
                .If($"{prefixName}-status", () => IsStandaloneStatus)
                .If($"{prefixName}-not-a-wrapper", () => ChildContent == null)
                .If($"{prefixName}-rtl", () => RTL)
                ;

            CountClassMapper.Clear()
                .Add("ant-scroll-number")
                .If($"{prefixName}-count", () => !IsDotIndicator)
                .If($"{prefixName}-dot", () => IsDotIndicator)
                .If($"{prefixName}-count-sm", () => Size == BadgeSize.Small)
                .GetIf(() => IndicatorColorClass, () => !string.IsNullOrWhiteSpace(IndicatorColorClass))
                .If($"{prefixName}-multiple-words", () => _countArray.Length >= 2)
                .If($"{prefixName}-zoom-enter {prefixName}-zoom-enter-active", () => _dotEnter)
                .If($"{prefixName}-zoom-leave {prefixName}-zoom-leave-active", () => _dotLeave)
                .If($"{prefixName}-count-overflow", () => _showOverflowCount)
                ;

            DotClassMapper.Clear()
                .Add("ant-badge-status-dot")
                .GetIf(() => IndicatorColorClass, () => !string.IsNullOrWhiteSpace(IndicatorColorClass))
                ;
        }

        /// <summary>
        /// Startup code
        /// </summary>
        protected override void OnInitialized()
        {
            base.OnInitialized();

            _finalShowSup = RealShowSup;

            GenerateMaxNumberArray();

            SetClassMap();
        }

        protected override void OnParametersSet()
        {
            _resolvedClassNames = ClassNamesFunc?.Invoke(this) ?? ClassNames;
            _resolvedStyles = StylesFunc?.Invoke(this) ?? Styles;
            base.OnParametersSet();
        }

        public override async Task SetParametersAsync(ParameterView parameters)
        {
            var showSupBefore = RealShowSup;
            var beforeDot = Dot;
            var delayDot = false;
            var beforeCount = _count;

            await base.SetParametersAsync(parameters);

            // if count is changing to 0 and it was overflow, hold the overflow display.
            if (_count == 0 && beforeCount > _overflowCount)
            {
                _showOverflowCount = true;
            }
            else
            {
                _showOverflowCount = _count > _overflowCount;
            }

            if (showSupBefore == RealShowSup)
            {
                return;
            }

            if (RealShowSup)
            {
                _dotEnter = true;

                if (!beforeDot && Dot)
                {
                    Dot = true;
                }

                _finalShowSup = true;

                await Task.Delay(200);
                _dotEnter = false;
            }
            else
            {
                _dotLeave = true;

                if (beforeDot && !Dot)
                {
                    delayDot = true;
                    Dot = true;
                }

                await Task.Delay(200);
                _dotLeave = false;
                _finalShowSup = false;

                if (delayDot)
                {
                    Dot = false;
                }
            }

            StateHasChanged();
        }

        private void GenerateMaxNumberArray()
        {
            _maxNumberArray = _overflowCount.ToString(CultureInfo.InvariantCulture).ToCharArray();
        }

        private static int[] DigitsFromInteger(int number)
        {
            var n = Math.Abs(number);
            var length = (int)Math.Log10(n > 0 ? n : 1) + 1;
            var digits = new int[length];
            for (var i = 0; i < length; i++)
            {
                digits[length - i - 1] = n % 10;
                n /= 10;
            }

            if (n < 0)
            {
                digits[0] *= -1;
            }

            return digits;
        }
    }
}
