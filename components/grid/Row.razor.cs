// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using AntDesign.JsInterop;
using Microsoft.AspNetCore.Components;
using OneOf;

namespace AntDesign
{
    /*
     * Possible values and meaning
     * int                                                  - horizontal gutter
     * Dictionary<string, int>                              - horizontal gutters for different screen sizes
     * (int, int)                                           - horizontal gutter, vertical gutter
     * (Dictionary<string, int>, int)                       - horizontal gutters for different screen sizes, vertical gutter
     * (int, Dictionary<string, int>)                       - horizontal gutter, vertical gutter for different screen sizes
     * (Dictionary<string, int>, Dictionary<string, int>)   - horizontal gutters for different screen sizes, vertical gutter for different screen sizes
     */
    using GutterType = OneOf<string, int, Dictionary<string, int>, (int, int), (Dictionary<string, int>, int), (int, Dictionary<string, int>), (Dictionary<string, int>, Dictionary<string, int>)>;
    using ResponsiveAlignType = OneOf<RowAlign, Dictionary<string, RowAlign>>;
    using ResponsiveJustifyType = OneOf<RowJustify, Dictionary<string, RowJustify>>;

    public partial class Row : AntDomComponentBase
    {
        /// <summary>
        /// Content of the row, generally contains <see cref="Col"/> elements.
        /// </summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        /// <summary>
        /// Currently unused
        /// </summary>
        [Parameter]
        public string Type { get; set; }

        /// <summary>
        /// Vertical alignment for the flex layout. Accepts a single value or a responsive map keyed by breakpoint.
        /// </summary>
        /// <default value="RowAlign.Default" />
        [Parameter]
        public ResponsiveAlignType Align { get; set; } = RowAlign.Default;

        /// <summary>
        /// Horizontal alignment for the flex layout. Accepts a single value or a responsive map keyed by breakpoint.
        /// </summary>
        /// <default value="RowJustify.Default" />
        [Parameter]
        public ResponsiveJustifyType Justify { get; set; } = RowJustify.Default;

        /// <summary>
        /// Allow the row's content to wrap or not
        /// </summary>
        /// <default value="true" />
        [Parameter]
        public bool Wrap { get; set; } = true;

        /// <summary>
        /// Spacing between grids, could be a number or a dictionary like 
        /// <c>{ xs: 8, sm: 16, md: 24 }</c>, an array to make horizontal and vertical spacing work at the same time <c>[horizontal, vertical]</c>
        /// </summary>
        [Parameter]
        public GutterType Gutter
        {
            get => _gutter;
            set
            {
                _gutter = value.Match<GutterType>(
                    str => str,
                    @int => @int,
                    dict => new Dictionary<string, int>(dict, StringComparer.OrdinalIgnoreCase),
                    tuple => tuple,
                    tupleDictInt => (new Dictionary<string, int>(tupleDictInt.Item1, StringComparer.OrdinalIgnoreCase), tupleDictInt.Item2),
                    tupleIntDict => (tupleIntDict.Item1, new Dictionary<string, int>(tupleIntDict.Item2, StringComparer.OrdinalIgnoreCase)),
                    tupleDictDict => (new Dictionary<string, int>(tupleDictDict.Item1, StringComparer.OrdinalIgnoreCase), new Dictionary<string, int>(tupleDictDict.Item2, StringComparer.OrdinalIgnoreCase))
                    );

                if (_currentBreakPoint != null)
                {
                    SetGutterStyle(_currentBreakPoint);
                }
            }
        }

        /// <summary>
        /// Callback executed when a screen size breakpoint is triggered
        /// </summary>
        [Parameter]
        public EventCallback<BreakpointType> OnBreakpoint { get; set; }

        /// <summary>
        /// Default screen size breakpoint. Used to set gutter during pre-rendering
        /// </summary>
        [Parameter]
        public BreakpointType? DefaultBreakpoint { get; set; } = BreakpointType.Xxl;

        [Inject]
        private IDomEventListener DomEventListener { get; set; }

        private string _gutterStyle;
        private string _stringGutter;
        private BreakpointType? _currentBreakPoint;
        private GutterType _gutter;

        private RowAlign CurrentAlign => Align.Match(
            value => value,
            values => GetResponsiveValue(values, RowAlign.Default));

        private RowJustify CurrentJustify => Justify.Match(
            value => value,
            values => GetResponsiveValue(values, RowJustify.Default));

        private readonly List<Col> _cols = [];

        private static readonly BreakpointType[] _breakpoints = [
            BreakpointType.Xs,
            BreakpointType.Sm,
            BreakpointType.Md,
            BreakpointType.Lg,
            BreakpointType.Xl,
            BreakpointType.Xxl,
            BreakpointType.Xxxl
        ];

        protected override async Task OnInitializedAsync()
        {
            var prefixCls = "ant-row";
            ClassMapper.Add(prefixCls)
                .If($"{prefixCls}-start", () => CurrentJustify == RowJustify.Start)
                .If($"{prefixCls}-end", () => CurrentJustify == RowJustify.End)
                .If($"{prefixCls}-center", () => CurrentJustify == RowJustify.Center)
                .If($"{prefixCls}-space-around", () => CurrentJustify == RowJustify.SpaceAround)
                .If($"{prefixCls}-space-between", () => CurrentJustify == RowJustify.SpaceBetween)
                .If($"{prefixCls}-space-evenly", () => CurrentJustify == RowJustify.SpaceEvenly)
                .If($"{prefixCls}-top", () => CurrentAlign == RowAlign.Top)
                .If($"{prefixCls}-middle", () => CurrentAlign == RowAlign.Middle)
                .If($"{prefixCls}-bottom", () => CurrentAlign == RowAlign.Bottom)
                .If($"{prefixCls}-stretch", () => CurrentAlign == RowAlign.Stretch)
                .If($"{prefixCls}-no-wrap", () => !Wrap)
                .If($"{prefixCls}-rtl", () => RTL)
                ;

            if (DefaultBreakpoint != null)
            {
                SetGutterStyle(DefaultBreakpoint);
            }

            await base.OnInitializedAsync();
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                var dimensions = await JsInvokeAsync<Window>(JSInteropConstants.GetWindow);
                DomEventListener.AddShared<Window>("window", "resize", OnResize);
                OptimizeSize(dimensions.InnerWidth);
            }

            await base.OnAfterRenderAsync(firstRender);
        }

        internal void AddCol(Col col)
        {
            this._cols.Add(col);
            var gutter = this.GetGutter(_currentBreakPoint ?? DefaultBreakpoint);
            col.RowGutterChanged(gutter);
        }

        internal void RemoveCol(Col col)
        {
            this._cols.Remove(col);
        }

        private void OnResize(Window window)
        {
            OptimizeSize(window.InnerWidth);
        }

        private void OptimizeSize(decimal windowWidth)
        {
            var actualBreakpoint = _breakpoints[0];
            for (var i = 0; i < _breakpoints.Length; i++)
            {
                if (windowWidth >= (int)_breakpoints[i])
                {
                    actualBreakpoint = _breakpoints[i];
                }
            }

            if (this._currentBreakPoint == actualBreakpoint)
            {
                return;
            }

            this._currentBreakPoint = actualBreakpoint;

            SetGutterStyle(actualBreakpoint);

            if (OnBreakpoint.HasDelegate)
            {
                OnBreakpoint.InvokeAsync(actualBreakpoint);
            }

            StateHasChanged();
        }

        private void SetGutterStyle(BreakpointType? breakPoint)
        {
            var gutter = this.GetGutter(breakPoint);
            _stringGutter = _gutter.IsT0 ? _gutter.AsT0 : null;
            if (!string.IsNullOrWhiteSpace(_stringGutter))
            {
                var half = ScaleCssLength(_stringGutter, -0.5m);
                _gutterStyle = $"margin-inline: {half};";
                _cols.ForEach(x => x.RowGutterChanged(_stringGutter));
                StateHasChanged();
                return;
            }
            _cols.ForEach(x => x.RowGutterChanged(gutter));

            _gutterStyle = "";
            if (gutter.horizontalGutter > 0)
            {
                _gutterStyle = $"margin-inline: {FormatCssNumber(-gutter.horizontalGutter / 2m)}px;";
            }
            if (gutter.verticalGutter > 0)
            {
                _gutterStyle = string.IsNullOrEmpty(_gutterStyle) ? $"row-gap: {gutter.verticalGutter}px;" : $"{_gutterStyle} row-gap: {gutter.verticalGutter}px;";
            }
            if (string.IsNullOrEmpty(_gutterStyle))
            {
                _gutterStyle = null;
            }

            StateHasChanged();
        }

        private (int horizontalGutter, int verticalGutter) GetGutter(BreakpointType? breakPoint)
        {
            var activeIndex = Array.IndexOf(_breakpoints, breakPoint ?? DefaultBreakpoint ?? BreakpointType.Xxl);
            if (activeIndex < 0)
            {
                activeIndex = _breakpoints.Length - 1;
            }

            int GetResponsiveValue(Dictionary<string, int> values)
            {
                for (var i = activeIndex; i >= 0; i--)
                {
                    var breakpointName = Enum.GetName(typeof(BreakpointType), _breakpoints[i]);
                    if (values.TryGetValue(breakpointName, out var value))
                    {
                        return value;
                    }
                }

                return 0;
            }

            return _gutter.Match(
                str => (0, 0),
                num => (num, 0),
                dic => (GetResponsiveValue(dic), 0),
                tuple => tuple,
                tupleDicInt => (GetResponsiveValue(tupleDicInt.Item1), tupleDicInt.Item2),
                tupleIntDic => (tupleIntDic.Item1, GetResponsiveValue(tupleIntDic.Item2)),
                tupleDicDic => (GetResponsiveValue(tupleDicDic.Item1), GetResponsiveValue(tupleDicDic.Item2))
            );
        }

        private T GetResponsiveValue<T>(Dictionary<string, T> values, T fallback)
        {
            if (values == null)
            {
                return fallback;
            }

            var activeIndex = Array.IndexOf(_breakpoints, _currentBreakPoint ?? DefaultBreakpoint ?? BreakpointType.Xxl);
            if (activeIndex < 0)
            {
                activeIndex = _breakpoints.Length - 1;
            }

            for (var i = activeIndex; i >= 0; i--)
            {
                var breakpointName = Enum.GetName(typeof(BreakpointType), _breakpoints[i]);
                foreach (var pair in values)
                {
                    if (string.Equals(pair.Key, breakpointName, StringComparison.OrdinalIgnoreCase))
                    {
                        return pair.Value;
                    }
                }
            }

            return fallback;
        }

        private static string ScaleCssLength(string value, decimal factor)
        {
            var match = Regex.Match(value.Trim(), @"^(-?\d+(?:\.\d+)?)([a-zA-Z%]+)$");
            if (match.Success && decimal.TryParse(match.Groups[1].Value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var number))
            {
                return $"calc({FormatCssNumber(number * factor)}{match.Groups[2].Value})";
            }

            return $"calc(({value.Trim()}) * {FormatCssNumber(factor)})";
        }

        private static string FormatCssNumber(decimal value) => value.ToString("0.############################", System.Globalization.CultureInfo.InvariantCulture);

        protected override void Dispose(bool disposing)
        {
            DomEventListener?.Dispose();
            base.Dispose(disposing);
        }
    }
}
