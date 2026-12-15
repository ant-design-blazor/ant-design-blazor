// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace AntDesign
{
    public partial class MessageItem : AntDomComponentBase
    {
        /// <summary>
        /// The message config
        /// </summary>
        [Parameter]
        public MessageConfig Config { get; set; }

        [Parameter]
        public Dictionary<string, string> GlobalClassNames { get; set; }

        [Parameter]
        public Dictionary<string, string> GlobalStyles { get; set; }

        [Parameter]
        public Func<MessageConfig, IReadOnlyDictionary<string, string>> GlobalClassNamesFunc { get; set; }

        [Parameter]
        public Func<MessageConfig, IReadOnlyDictionary<string, string>> GlobalStylesFunc { get; set; }

        private IReadOnlyDictionary<string, string> _resolvedGlobalClassNames;
        private IReadOnlyDictionary<string, string> _resolvedGlobalStyles;
        private IReadOnlyDictionary<string, string> _resolvedClassNames;
        private IReadOnlyDictionary<string, string> _resolvedStyles;

        protected override void OnParametersSet()
        {
            base.OnParametersSet();
            _resolvedGlobalClassNames = GlobalClassNamesFunc?.Invoke(Config) ?? GlobalClassNames;
            _resolvedGlobalStyles = GlobalStylesFunc?.Invoke(Config) ?? GlobalStyles;
            _resolvedClassNames = Config?.ClassNamesFunc?.Invoke(Config) ?? Config?.ClassNames;
            _resolvedStyles = Config?.StylesFunc?.Invoke(Config) ?? Config?.Styles;
        }

        [Parameter]
        public EventCallback<MessageItem> OnMouseEnter { get; set; }

        [Parameter]
        public EventCallback<MessageItem> OnMouseLeave { get; set; }

        protected const string PrefixCls = "ant-message";

        private string GetNoticeClassName()
        {
            var className = $"{PrefixCls}-notice {PrefixCls}-notice-{Config.Type.ToString().ToLower(CultureInfo.InvariantCulture)}";

            if (RTL)
            {
                className += " ant-message-rtl";
            }
            return string.Join(" ", new[] { className, Config?.ClassName }.Where(value => !string.IsNullOrWhiteSpace(value)));
        }

        private string GetIconClassName() => GetSemanticClass("icon", $"{PrefixCls}-notice-icon {PrefixCls}-notice-icon-{Config.Type.ToString().ToLower(CultureInfo.InvariantCulture)}");

        private string GetSemanticClass(string slot, string baseClass = null)
        {
            var globalClass = _resolvedGlobalClassNames != null && _resolvedGlobalClassNames.TryGetValue(slot, out var globalValue) ? globalValue : null;
            var localClass = _resolvedClassNames != null && _resolvedClassNames.TryGetValue(slot, out var localValue) ? localValue : null;
            return string.Join(" ", new[] { baseClass, globalClass, localClass }.Where(value => !string.IsNullOrWhiteSpace(value)));
        }

        private string GetSemanticStyle(string slot, string baseStyle = null)
        {
            var globalStyle = _resolvedGlobalStyles != null && _resolvedGlobalStyles.TryGetValue(slot, out var globalValue) ? globalValue : null;
            var localStyle = _resolvedStyles != null && _resolvedStyles.TryGetValue(slot, out var localValue) ? localValue : null;
            return string.Join(";", new[] { baseStyle, globalStyle, localStyle }.Where(value => !string.IsNullOrWhiteSpace(value)));
        }

        private void HandleClick(MouseEventArgs args) => Config?.OnClick?.Invoke(args);

        private void HandleMouseEnter()
        {
            OnMouseEnter.InvokeAsync(this);
        }

        private void HandleMouseLeave()
        {
            OnMouseLeave.InvokeAsync(this);
        }
    }
}
