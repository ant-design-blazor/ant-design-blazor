// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AntDesign.Core.Documentation;
using Microsoft.AspNetCore.Components;
using OneOf;

namespace AntDesign
{
    /**
    <summary>
        <para>A content area which can be collapsed and expanded.</para>

        <h2>When To Use</h2>

        <list type="bullet">
            <item>Can be used to group or hide complex regions to keep the page clean.</item>
            <item><c>Accordion</c> is a special kind of <c>Collapse</c>, which allows only one panel to be expanded at a time.</item>
        </list>
    </summary>
    <seealso cref="Panel"/>
    */
    [Documentation(DocumentationCategory.Components, DocumentationType.DataDisplay, "https://gw.alipayobjects.com/zos/alicdn/IxH16B9RD/Collapse.svg", Columns = 1, Title = "Collapse", SubTitle = "折叠面板")]
    public partial class Collapse : AntDomComponentBase
    {
        #region Parameter

        /// <summary>
        /// Enable/disable accordion mode. When true, only one panel can be open at once. When opening another the rest collapse.
        /// </summary>
        /// <default value="false"/>
        [Parameter]
        public bool Accordion { get; set; }

        /// <summary>
        /// Enable/disable border
        /// </summary>
        /// <default value="true"/>
        [Parameter]
        public bool Bordered { get; set; } = true;

        /// <summary>Use a transparent, borderless Collapse surface.</summary>
        /// <default value="false" />
        [Parameter]
        [PublicApi("4.4.0")]
        public bool Ghost { get; set; }

        /// <summary>Controls the header and content spacing.</summary>
        /// <default value="CollapseSize.Medium" />
        [Parameter]
        [PublicApi("5.2.0")]
        public CollapseSize Size { get; set; } = CollapseSize.Medium;

        /// <summary>
        /// Expand icon position
        /// </summary>
        /// <default value="CollapseExpandIconPosition.Left"/>
        [Parameter]
        public CollapseExpandIconPosition ExpandIconPosition { get; set; } = CollapseExpandIconPosition.Left;

        /// <summary>Sets the expand icon placement at the start or end of the header.</summary>
        /// <default value="CollapseExpandIconPlacement.Start" />
        [Parameter]
        [PublicApi("6.0.0")]
        public CollapseExpandIconPlacement ExpandIconPlacement { get; set; } = CollapseExpandIconPlacement.Start;

        /// <summary>Specifies whether the header, expand icon, or neither can toggle panels.</summary>
        /// <default value="CollapseCollapsible.Header" />
        [Parameter]
        [PublicApi("4.9.0")]
        public CollapseCollapsible Collapsible { get; set; } = CollapseCollapsible.Header;

        /// <summary>Whether to unmount inactive panel content after the collapse transition.</summary>
        /// <default value="false" />
        [Parameter]
        [PublicApi("5.25.0")]
        public bool DestroyOnHidden { get; set; }

        /// <summary>Customize classes for Collapse semantic elements.</summary>
        [Parameter]
        [PublicApi("6.0.0")]
        public OneOf<Dictionary<string, string>, Func<CollapseSemanticContext, Dictionary<string, string>>> ClassNames { get; set; }

        /// <summary>Customize inline styles for Collapse semantic elements.</summary>
        [Parameter]
        [PublicApi("6.0.0")]
        public OneOf<Dictionary<string, Dictionary<string, string>>, Func<CollapseSemanticContext, Dictionary<string, Dictionary<string, string>>>> Styles { get; set; }

        /// <summary>
        /// Default <see cref="Panel"/> element's <see cref="Panel.Key"/>
        /// </summary>
        [Parameter]
        public string[] DefaultActiveKey { get; set; } = Array.Empty<string>();

        /// <summary>
        /// Currently active panel keys with two-way binding support
        /// </summary>
        [Parameter]
        public string[] ActiveKeys { get; set; }

        /// <summary>
        /// Two-way binding parameter callback for ActiveKeys
        /// </summary>
        [Parameter]
        public EventCallback<string[]> ActiveKeysChanged { get; set; }

        /// <summary>
        /// Callback executed when open panels change
        /// </summary>
        [Parameter]
        public EventCallback<string[]> OnChange { get; set; }

        /// <summary>
        /// Icon to display in <see cref="ExpandIconPosition"/>
        /// </summary>
        /// <default value="right"/>
        [Parameter]
        public string ExpandIcon { get; set; } = IconType.Outline.Right;

        /// <summary>
        /// Expand icon content to display in <see cref="ExpandIconPosition"/>. Takes priority over <see cref="ExpandIcon"/>
        /// </summary>
        [Parameter]
        public RenderFragment<bool> ExpandIconTemplate { get; set; }


        /// <summary>
        /// Whether enable the expand/collapse animation
        /// </summary>
        [Parameter]
        public bool Animation { get; set; }


        #endregion Parameter

        /// <summary>
        /// Content of the collapse. Typically contains <see cref="Panel"/> elements
        /// </summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        /// <summary>Panel definitions. Use this instead of <see cref="ChildContent"/> to build panels from data.</summary>
        [Parameter]
        [PublicApi("5.6.0")]
        public IReadOnlyList<CollapsePanelItem> Items { get; set; }

        private IList<Panel> _panels { get; } = new List<Panel>();

        private string[] _internalActiveKeys;

        /// <summary>
        /// Get the effective active keys, either from external binding or internal state
        /// </summary>
        private string[] EffectiveActiveKeys => ActiveKeys ?? _internalActiveKeys;

        internal static string GetItemKey(CollapsePanelItem item)
            => item?.Key == null ? null : Convert.ToString(item.Key, CultureInfo.InvariantCulture);

        private Dictionary<string, string> ResolvedClassNames => ClassNames.Match(
            map => map,
            callback => callback?.Invoke(new CollapseSemanticContext(this)));

        private Dictionary<string, Dictionary<string, string>> ResolvedStyles => Styles.Match(
            map => map,
            callback => callback?.Invoke(new CollapseSemanticContext(this)));

        internal string SemanticClass(string slot)
            => ResolvedClassNames != null && ResolvedClassNames.TryGetValue(slot, out var value) ? value : null;

        internal string SemanticStyle(string slot, string existing = null)
        {
            var semanticStyle = ResolvedStyles != null && ResolvedStyles.TryGetValue(slot, out var value) ? FormatStyle(value) : null;
            if (string.IsNullOrWhiteSpace(existing)) return semanticStyle;
            if (string.IsNullOrWhiteSpace(semanticStyle)) return existing;
            return $"{existing.Trim().TrimEnd(';')}; {semanticStyle.Trim().TrimStart(';')}";
        }

        private static string FormatStyle(Dictionary<string, string> declarations)
        {
            if (declarations == null || declarations.Count == 0) return null;

            var result = new StringBuilder();
            foreach (var declaration in declarations)
            {
                if (string.IsNullOrWhiteSpace(declaration.Value)) continue;
                if (result.Length > 0) result.Append(' ');
                result.Append(ToCssPropertyName(declaration.Key)).Append(": ").Append(declaration.Value.Trim().TrimEnd(';')).Append(';');
            }
            return result.Length == 0 ? null : result.ToString();
        }

        private static string ToCssPropertyName(string propertyName)
        {
            if (string.IsNullOrEmpty(propertyName) || propertyName.StartsWith("--", StringComparison.Ordinal)) return propertyName;
            var result = new StringBuilder(propertyName.Length + 4);
            foreach (var character in propertyName)
            {
                if (char.IsUpper(character)) result.Append('-').Append(char.ToLowerInvariant(character));
                else result.Append(character);
            }
            return result.ToString();
        }

        private string RootClass
        {
            get
            {
                var semanticClass = SemanticClass("root");
                return string.IsNullOrWhiteSpace(semanticClass) ? ClassMapper.Class : $"{ClassMapper.Class} {semanticClass}";
            }
        }

        private void SetClassMap()
        {
            ClassMapper
                .Add("ant-collapse")
                .If("ant-collapse-icon-position-left", () => ExpandIconPosition == CollapseExpandIconPosition.Left)
                .If("ant-collapse-icon-position-right", () => ExpandIconPosition == CollapseExpandIconPosition.Right)
                .If("ant-collapse-icon-placement-end", () => ExpandIconPlacement == CollapseExpandIconPlacement.End)
                .If("ant-collapse-borderless", () => !this.Bordered)
                .If("ant-collapse-ghost", () => Ghost)
                .If("ant-collapse-small", () => Size == CollapseSize.Small)
                .If("ant-collapse-large", () => Size == CollapseSize.Large)
                .If("ant-collapse-rtl", () => RTL);
        }

        protected override async Task OnInitializedAsync()
        {
            SetClassMap();
            _internalActiveKeys = DefaultActiveKey;
            await base.OnInitializedAsync();
        }

        protected override void OnParametersSet()
        {
            base.OnParametersSet();

            if (ActiveKeys != null)
            {
                foreach (var item in _panels)
                {
                    var shouldBeActive = item.Key.IsIn(ActiveKeys);
                    if (item.Active != shouldBeActive)
                    {
                        item.SetActiveInt(shouldBeActive);
                    }
                }
            }
        }

        internal void AddPanel(Panel panel)
        {
            this._panels.Add(panel);
            if (panel.Key.IsIn(EffectiveActiveKeys))
            {
                panel.SetActiveInt(true);
            }

            StateHasChanged();
        }

        internal void RemovePanel(Panel panel)
        {
            this._panels.Remove(panel);
        }

        internal void TogglePanelState(Panel panel)
        {
            if (panel == null)
            {
                return;
            }

            var newActiveKeys = new List<string>(EffectiveActiveKeys);

            if (this.Accordion && !panel.Active)
            {
                this._panels.Where(item => item != panel && item.Active)
                    .ForEach(item => item.SetActiveInt(false));
                newActiveKeys.Clear();
            }

            var isActive = !panel.Active;
            panel.SetActiveInt(isActive);

            if (isActive)
            {
                if (!newActiveKeys.Contains(panel.Key))
                {
                    newActiveKeys.Add(panel.Key);
                }
            }
            else
            {
                newActiveKeys.Remove(panel.Key);
            }

            var selectedKeys = newActiveKeys.ToArray();

            if (ActiveKeys != null)
            {
                if (ActiveKeysChanged.HasDelegate)
                {
                    ActiveKeysChanged.InvokeAsync(selectedKeys);
                }
            }
            else
            {
                _internalActiveKeys = selectedKeys;
            }

            if (OnChange.HasDelegate)
            {
                OnChange.InvokeAsync(selectedKeys);
            }

            if (panel.OnActiveChange.HasDelegate)
            {
                panel.OnActiveChange.InvokeAsync(panel.Active);
            }
        }

        /// <summary>
        /// Activate the specified panels
        /// </summary>
        /// <param name="activeKeys"></param>
        public void Activate(params string[] activeKeys)
            => Activate(activeKeys.AsSpan());

        private void Activate(params ReadOnlySpan<string> activeKeys)
        {
            var newActiveKeys = new List<string>();

            foreach (var item in _panels)
            {
                if (item.Key.IsIn(activeKeys))
                {
                    newActiveKeys.Add(item.Key);
                    item.SetActiveInt(true);
                }
                else if (this.Accordion)
                {
                    item.SetActiveInt(false);
                }
            }

            var selectedKeys = newActiveKeys.ToArray();

            if (ActiveKeys != null)
            {
                if (ActiveKeysChanged.HasDelegate)
                {
                    ActiveKeysChanged.InvokeAsync(selectedKeys);
                }
            }
            else
            {
                _internalActiveKeys = selectedKeys;
            }

            if (OnChange.HasDelegate)
            {
                OnChange.InvokeAsync(selectedKeys);
            }
        }

        /// <summary>
        /// Deactivate the specified panels
        /// </summary>
        /// <param name="inactiveKeys"></param>
        public void Deactivate(params string[] inactiveKeys)
            => Deactivate(inactiveKeys.AsSpan());

        private void Deactivate(params ReadOnlySpan<string> inactiveKeys)
        {
            var newActiveKeys = new List<string>(EffectiveActiveKeys);

            foreach (var item in _panels)
            {
                if (item.Key.IsIn(inactiveKeys))
                {
                    item.SetActiveInt(false);
                    newActiveKeys.Remove(item.Key);
                }
            }

            var selectedKeys = newActiveKeys.ToArray();

            if (ActiveKeys != null)
            {
                if (ActiveKeysChanged.HasDelegate)
                {
                    ActiveKeysChanged.InvokeAsync(selectedKeys);
                }
            }
            else
            {
                _internalActiveKeys = selectedKeys;
            }

            if (OnChange.HasDelegate)
            {
                OnChange.InvokeAsync(selectedKeys);
            }
        }
    }
}
