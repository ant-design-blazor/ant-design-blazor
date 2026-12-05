// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using AntDesign.Core.Documentation;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using OneOf;

namespace AntDesign
{
    /**
    <summary>
        <para>Simple rectangular container.</para>

        <h2>When To Use</h2>
        
        <list type="bullet">
            <item>A card can be used to display content related to a single subject. The content can consist of multiple elements of varying types and sizes.</item>
        </list>
    </summary>
    <seealso cref="CardGrid"/>
    <seealso cref="CardMeta"/>
    <seealso cref="CardAction"/>
     */
    [Documentation(DocumentationCategory.Components, DocumentationType.DataDisplay, "https://gw.alipayobjects.com/zos/antfincdn/NqXt8DJhky/Card.svg", Columns = 1, Title = "Card", SubTitle = "卡片")]
    public partial class Card : AntDomComponentBase
    {
        /// <summary>Customize classes on Card semantic DOM nodes with a map or a callback.</summary>
        [Parameter]
        [PublicApi("5.14.0")]
        public OneOf<Dictionary<string, string>, Func<CardSemanticContext, Dictionary<string, string>>> ClassNames { get; set; }

        /// <summary>Customize styles on Card semantic DOM nodes with a map or a callback. Values are CSS declarations.</summary>
        [Parameter]
        [PublicApi("5.14.0")]
        public OneOf<Dictionary<string, Dictionary<string, string>>, Func<CardSemanticContext, Dictionary<string, Dictionary<string, string>>>> Styles { get; set; }

        /// <summary>Specifies a custom root class name.</summary>
        [Parameter]
        [PublicApi("5.14.0")]
        public string RootClassName { get; set; }

        /// <summary>Visual variant of the Card.</summary>
        [Parameter]
        [PublicApi("5.24.0")]
        public CardVariant Variant { get; set; } = CardVariant.Outlined;

        /// <summary>List of tab headers displayed in the Card header.</summary>
        [Parameter]
        public IList<CardTabListItem> TabList { get; set; }

        /// <summary>Currently selected tab key. When set, the selected tab is controlled by the parent.</summary>
        [Parameter]
        public string ActiveTabKey { get; set; }

        /// <summary>Initial selected tab key when <see cref="ActiveTabKey"/> is not set.</summary>
        [Parameter]
        public string DefaultActiveTabKey { get; set; }

        /// <summary>Additional content displayed in the tab bar.</summary>
        [Parameter]
        public RenderFragment TabBarExtraContent { get; set; }

        /// <summary>Additional parameters passed to the embedded <see cref="Tabs"/> component.</summary>
        [Parameter]
        public IDictionary<string, object> TabProps { get; set; }

        /// <summary>Callback invoked when the active tab changes.</summary>
        [Parameter]
        public EventCallback<string> OnTabChange { get; set; }

        /// <summary>
        /// Content for the card's body. Shown below <see cref="Body"/>
        /// </summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        /// <summary>
        /// Content for the card's body. Shown above <see cref="ChildContent"/>
        /// </summary>
        [Obsolete("Use ChildContent instead")]
        [Parameter]
        public RenderFragment Body { get; set; }

        /// <summary>
        /// Content to put in the actions section of the card. Takes priority over <see cref="Actions"/>
        /// </summary>
        [Parameter]
        public RenderFragment ActionTemplate { get; set; }

        /// <summary>
        /// Toggles rendering of the border around the card
        /// </summary>
        /// <default value="true" />
        [Parameter]
        public bool Bordered { get; set; } = true;

        /// <summary>
        /// Make card hoverable
        /// </summary>
        /// <default value="false" />
        [Parameter]
        public bool Hoverable { get; set; } = false;

        /// <summary>
        /// Shows a loading indicator while the contents of the card are being fetched
        /// </summary>
        /// <default value="false" />
        [Parameter]
        public bool Loading { get; set; } = false;

        /// <summary>
        /// Style string for body section
        /// </summary>
        [Parameter]
        public string BodyStyle { get; set; }

        /// <summary>Legacy inline styles for the header. Prefer <see cref="Styles"/>.</summary>
        [Parameter]
        public string HeadStyle { get; set; }

        /// <summary>
        /// Cover content for card. Displayed below header and above body
        /// </summary>
        [Parameter]
        public RenderFragment Cover { get; set; }

        /// <summary>
        /// Actions for the card
        /// </summary>
        [Parameter]
        public IList<RenderFragment> Actions { get; set; } = new List<RenderFragment>();

        /// <summary>
        /// Card style type, can be set to inner or not set
        /// </summary>
        [Parameter]
        public CardType Type { get; set; }

        /// <summary>
        /// Size of the card
        /// </summary>
        [Parameter]
        public CardSize Size { get; set; }

        /// <summary>
        /// Title string for header
        /// </summary>
        [Parameter]
        public string Title { get; set; }

        /// <summary>
        /// Title content for header. Takes priority over <see cref="Title"/>
        /// </summary>
        [Parameter]
        public RenderFragment TitleTemplate { get; set; }

        /// <summary>
        /// Content to render in the top-right corner of the card
        /// </summary>
        [Parameter]
        public RenderFragment Extra { get; set; }

        private RenderFragment _cardTabs;
        private RenderFragment _cardTabPanels;
        private bool _hasGrids;
        internal IList<CardAction> _cardActions;

        private Dictionary<string, string> ResolvedClassNames => ClassNames.Match(
            map => map,
            callback => callback?.Invoke(new CardSemanticContext(this)));

        private Dictionary<string, Dictionary<string, string>> ResolvedStyles => Styles.Match(
            map => map,
            callback => callback?.Invoke(new CardSemanticContext(this)));

        internal string SemanticClass(string slot)
            => ResolvedClassNames != null && ResolvedClassNames.TryGetValue(slot, out var value) ? value : null;

        internal string SemanticStyle(string slot, string existing = null)
        {
            var semanticStyle = ResolvedStyles != null && ResolvedStyles.TryGetValue(slot, out var value) ? FormatStyle(value) : null;
            if (string.IsNullOrWhiteSpace(existing)) return semanticStyle;
            if (string.IsNullOrWhiteSpace(semanticStyle)) return existing;
            return $"{existing.Trim().TrimEnd(';')}; {semanticStyle.Trim().TrimStart(';')}";
        }

        private RenderFragment CardTabBarRegistration => builder =>
        {
            var sequence = 0;
            builder.OpenComponent<Tabs>(sequence++);

            var tabParameters = TabProps == null
                ? new Dictionary<string, object>()
                : new Dictionary<string, object>(TabProps);

            tabParameters[nameof(Tabs.Class)] = "ant-card-head-tabs";
            if (!tabParameters.ContainsKey(nameof(Tabs.Size)))
            {
                tabParameters[nameof(Tabs.Size)] = Size == CardSize.Small ? TabSize.Small : TabSize.Large;
            }
            tabParameters[nameof(Tabs.TabBarExtraContent)] = TabBarExtraContent;
            tabParameters[nameof(Tabs.OnChange)] = EventCallback.Factory.Create<string>(this, HandleCardTabChangeAsync);
            if (ActiveTabKey != null)
            {
                tabParameters[nameof(Tabs.ActiveKey)] = ActiveTabKey;
            }
            else if (DefaultActiveTabKey != null)
            {
                tabParameters[nameof(Tabs.DefaultActiveKey)] = DefaultActiveTabKey;
            }

            builder.AddMultipleAttributes(sequence++, tabParameters);
            builder.AddAttribute(sequence++, nameof(Tabs.ChildContent), (RenderFragment)(tabBuilder =>
            {
                var tabSequence = 0;
                foreach (var tab in TabList)
                {
                    if (tab == null) continue;

                    tabBuilder.OpenComponent<TabPane>(tabSequence++);
                    tabBuilder.AddAttribute(tabSequence++, nameof(TabPane.Key), tab.Key);
                    if (tab.Label != null)
                    {
                        tabBuilder.AddAttribute(tabSequence++, nameof(TabPane.TabTemplate), tab.Label);
                    }
                    else if (tab.Title != null)
                    {
                        tabBuilder.AddAttribute(tabSequence++, nameof(TabPane.Tab), tab.Title);
                    }
                    tabBuilder.AddAttribute(tabSequence++, nameof(TabPane.Disabled), tab.Disabled);
                    tabBuilder.AddAttribute(tabSequence++, nameof(TabPane.Closable), tab.Closable);
                    tabBuilder.AddAttribute(tabSequence++, nameof(TabPane.ForceRender), tab.ForceRender);
                    tabBuilder.CloseComponent();
                }
            }));
            builder.CloseComponent();
        };

        private async Task HandleCardTabChangeAsync(string key)
        {
            if (TabProps != null && TabProps.TryGetValue(nameof(Tabs.OnChange), out var tabChange))
            {
                switch (tabChange)
                {
                    case EventCallback<string> callback when callback.HasDelegate:
                        await callback.InvokeAsync(key);
                        break;
                    case Func<string, Task> callback:
                        await callback(key);
                        break;
                    case Action<string> callback:
                        callback(key);
                        break;
                }
            }

            await OnTabChange.InvokeAsync(key);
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

        internal static string MergeClass(string baseClass, string semanticClass)
            => string.IsNullOrWhiteSpace(semanticClass) ? baseClass : $"{baseClass} {semanticClass}";

        private string RootClass => MergeClass(MergeClass(ClassMapper.Class, RootClassName), SemanticClass("root"));

        protected void SetClassMap()
        {
            this.ClassMapper
                .Add("ant-card")
                .If("ant-card-rtl", () => RTL)
                .If("ant-card-loading", () => Loading)
                .If("ant-card-bordered", () => Bordered && Variant == CardVariant.Outlined)
                .If("ant-card-hoverable", () => Hoverable)
                .If("ant-card-small", () => Size == CardSize.Small)
                .If("ant-card-contain-grid", () => _hasGrids)
                .If("ant-card-type-inner", () => Type == CardType.Inner)
                .If("ant-card-contain-tabs", () => _cardTabs != null)
                ;
        }

        protected override void OnInitialized()
        {
            base.OnInitialized();
            SetClassMap();
        }

        internal void MarkHasGrid()
        {
            _hasGrids = true;
            StateHasChanged();
        }

        internal void Refresh()
        {
            StateHasChanged();
        }

        internal void SetTabs(RenderFragment tabs)
        {
            if (Equals(_cardTabs, tabs)) return;
            this._cardTabs = tabs;
            _ = InvokeAsync(StateHasChanged);
        }
        internal void SetTabPanels(RenderFragment tabPanels)
        {
            if (Equals(_cardTabPanels, tabPanels)) return;
            this._cardTabPanels = tabPanels;
            _ = InvokeAsync(StateHasChanged);
        }
        internal void SetBody(RenderFragment body)
        {
            this.Body = body;
            InvokeAsync(StateHasChanged);
        }

        internal void AddCardAction(CardAction action)
        {
            _cardActions ??= new List<CardAction>();
            _cardActions.Add(action);
        }
    }
}
