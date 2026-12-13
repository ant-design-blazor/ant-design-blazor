// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using OneOf;
using Microsoft.AspNetCore.Components;

namespace AntDesign
{
    /**
    <summary>
        <para>A spinner for displaying loading state of a page or a section.</para>

        <h2>When To Use</h2>

        <para>When part of the page is waiting for asynchronous data or during a rendering process, an appropriate loading animation can effectively alleviate users' inquietude.</para>
    </summary>
    */
    [Documentation(DocumentationCategory.Components, DocumentationType.Feedback, "https://gw.alipayobjects.com/zos/alicdn/LBcJqCPRv/Spin.svg", Title = "Spin", SubTitle = "加载中")]
    public partial class Spin : AntDomComponentBase
    {
        /// <summary>
        /// Size of the spinner. Possible values: small, default, large
        /// </summary>
        /// <default value="SpinSize.Default" />
        [Parameter]
        public SpinSize Size { get; set; } = SpinSize.Default;

        /// <summary>
        /// Customize description content when Spin has children
        /// </summary>
        [Obsolete("Use Description instead.")]
        [Parameter]
        public string Tip { get; set; } = null;

        /// <summary>Customize the loading description.</summary>
        [Parameter]
        public string Description { get; set; }

        /// <summary>CSS classes keyed by Spin semantic DOM parts.</summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> ClassNames { get; set; }

        /// <summary>Inline CSS declarations keyed by Spin semantic DOM parts.</summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> Styles { get; set; }

        /// <summary>
        /// Specifies a delay in milliseconds for loading state (prevent flush)
        /// </summary>
        /// <default value="0" />
        [Parameter]
        public int Delay { get; set; } = 0;

        /// <summary>
        /// Whether spin is active
        /// </summary>
        /// <default value="true" />
        [Parameter]
        public bool Spinning { get; set; } = true;

        /// <summary>
        /// Class name for the wrapper
        /// </summary>
        [Parameter]
        public string WrapperClassName { get; set; }

        /// <summary>
        /// Custom display for the spinning indicator
        /// </summary>
        [Parameter]
        public RenderFragment Indicator { get; set; }

        /// <summary>
        /// Content the spin will indicate loading for
        /// </summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        private ClassMapper WrapperClassMapper { get; set; } = new ClassMapper();

        private const string PrefixCls = "ant-spin";

        /// <summary>Show a backdrop with a centered indicator over the viewport.</summary>
        [Parameter] public bool Fullscreen { get; set; }

        /// <summary>A percentage from 0 to 100, or "auto" for estimated progress.</summary>
        [Parameter] public OneOf<double, string> Percent { get; set; }

        private bool _isLoading;
        private bool _pending;
        private int _delay;
        private double _estimated;
        private bool _showProgress;
        private Timer _timer;
        private bool Simple => ChildContent == null && !Fullscreen;
        private bool Auto => Percent.IsT1 && Percent.AsT1 == "auto";
        private double Progress => Auto ? _estimated : Percent.IsT0 && !double.IsNaN(Percent.AsT0)
            ? Math.Min(100, Math.Max(0, Percent.AsT0)) : 0;

        private string ProgressStyle
        {
            get
            {
                const double circumference = 80 * Math.PI;
                var filled = circumference * (Progress / 100);
                return FormattableString.Invariant($"stroke-dashoffset:{circumference / 4};stroke-dasharray:{filled} {circumference - filled}");
            }
        }

        private string EffectiveDescription => Description ?? Tip;

        private string ContainerClass => _isLoading ? $"{PrefixCls}-blur" : "";

        internal string SemanticClass(string slot, string baseClass = null, string legacySlot = null)
        {
            var classNames = new[]
            {
                baseClass,
                GetSemanticValue(ClassNames, legacySlot),
                GetSemanticValue(ClassNames, slot)
            };
            return string.Join(" ", classNames.Where(value => !string.IsNullOrWhiteSpace(value)));
        }

        internal string SemanticStyle(string slot, string baseStyle = null, string legacySlot = null)
        {
            var styleParts = new[]
            {
                GetSemanticValue(Styles, legacySlot),
                GetSemanticValue(Styles, slot),
                baseStyle
            };
            var declarations = styleParts
                .Where(value => !string.IsNullOrWhiteSpace(value))
                .Select(value => value!.Trim().TrimEnd(';')).ToArray();
            return declarations.Length == 0 ? null : string.Join(";", declarations);
        }

        private static string GetSemanticValue(IReadOnlyDictionary<string, string> values, string key)
        {
            return key != null && values != null && values.TryGetValue(key, out var value) ? value : null;
        }

        private void SetClass()
        {
            WrapperClassMapper
                .If(WrapperClassName, () => !string.IsNullOrWhiteSpace(WrapperClassName));

            ClassMapper
                .Add(PrefixCls)
                .Add("ant-spin-css-var")
                .If($"{PrefixCls}-fullscreen", () => Fullscreen)
                .If($"{PrefixCls}-spinning", () => _isLoading)
                .If($"{PrefixCls}-lg", () => Size == SpinSize.Large)
                .If($"{PrefixCls}-sm", () => Size == SpinSize.Small)
                .If($"{PrefixCls}-show-text", () => !string.IsNullOrWhiteSpace(EffectiveDescription))
                .If($"{PrefixCls}-rtl", () => RTL);
        }

        protected override void OnInitialized()
        {
            SetClass();

            base.OnInitialized();
        }

        protected override void OnParametersSet()
        {
            base.OnParametersSet();
            // Delay only the leading edge. A parent render must not restart the wait.
            var pending = Spinning && !_isLoading && Delay > 0;
            if (pending != _pending || (pending && _delay != Delay) || !Spinning || !Auto && !pending)
            {
                StopTimer();
            }
            _pending = pending;
            _delay = Delay;
            _isLoading = Spinning && !pending;
            if (!_isLoading || !Auto) _estimated = 0;
            _showProgress = _isLoading && (_showProgress || Progress > 0);
        }

        protected override void OnAfterRender(bool firstRender)
        {
            base.OnAfterRender(firstRender);
            if (_timer != null || IsDisposed) return;
            // Start timers only on the interactive renderer, never during SSR.
            if (_pending || (_isLoading && Auto && _estimated <= 96))
            {
                Timer timer = null;
                timer = new Timer(state => _ = InvokeAsync(() => Tick(timer)), null, Timeout.Infinite, Timeout.Infinite);
                _timer = timer;
                timer.Change(_pending ? _delay : 200, Timeout.Infinite);
            }
        }

        private void Tick(Timer timer)
        {
            if (IsDisposed || _timer != timer) return;
            if (_pending)
            {
                StopTimer();
                _pending = false;
                _isLoading = true;
            }
            else
            {
                var step = _estimated <= 30 ? 0.05 : _estimated <= 70 ? 0.03 : 0.01;
                _estimated += (100 - _estimated) * step;
                if (_estimated <= 96) timer.Change(200, Timeout.Infinite);
                else StopTimer();
            }
            _showProgress |= Progress > 0;
            StateHasChanged();
        }

        private void StopTimer()
        {
            _timer?.Dispose();
            _timer = null;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) StopTimer();
            base.Dispose(disposing);
        }
    }
}
