// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AntDesign.Core.Documentation;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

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
        /// <summary>
        /// Content for the card's body. Shown below <see cref="Body"/>
        /// </summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        /// <summary>
        /// Decorative content rendered directly inside the card, outside its body.
        /// Use this slot for a <see cref="BorderBeam"/> without adding a layout wrapper.
        /// </summary>
        [Parameter]
        public RenderFragment Decoration { get; set; }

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
        /// Visual style of the card. When omitted, the legacy <see cref="Bordered"/> value is used.
        /// </summary>
        [Parameter]
        public CardVariant? Variant { get; set; }

        /// <summary>Additional class name applied to the Card root.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public string RootClassName { get; set; }

        /// <summary>
        /// Semantic classes keyed by root, header, title, extra, cover, body, and actions.
        /// </summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> ClassNames { get; set; }

        /// <summary>Computes semantic class names from the current Card parameters.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public Func<Card, IReadOnlyDictionary<string, string>> ClassNamesFunc { get; set; }

        /// <summary>
        /// Semantic inline styles keyed by root, header, title, extra, cover, body, and actions.
        /// </summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> Styles { get; set; }

        /// <summary>Computes semantic inline styles from the current Card parameters.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public Func<Card, IReadOnlyDictionary<string, string>> StylesFunc { get; set; }

        /// <summary>
        /// Inline style for the card header. Use <see cref="Styles"/> with the header slot for new code.
        /// </summary>
        [Obsolete("Use Styles with the 'header' semantic slot instead.")]
        [Parameter]
        public string HeadStyle { get; set; }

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

        /// <summary>Tab labels rendered in the Card header, following React Card tabList.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public IReadOnlyList<CardTabListItem> TabList { get; set; }

        /// <summary>Additional content rendered at the end of the Card tab bar.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public RenderFragment TabBarExtraContent { get; set; }

        /// <summary>Called when the active Card tab changes.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public EventCallback<string> OnTabChange { get; set; }

        /// <summary>Controlled active tab key.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public string ActiveTabKey { get; set; }

        /// <summary>Initial active tab key when <see cref="ActiveTabKey"/> is not supplied.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public string DefaultActiveTabKey { get; set; }

        /// <summary>Options forwarded to the Tabs component rendered by <see cref="TabList"/>.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public CardTabsOptions TabProps { get; set; }

        private RenderFragment _cardTabs;
        private RenderFragment _cardTabPanels;
        private bool HasDataTabList => TabList?.Count > 0;
        private RenderFragment DataTabs => builder =>
        {
            var sequence = 0;
            builder.OpenComponent<Tabs>(sequence++);
            builder.AddAttribute(sequence++, nameof(Tabs.Type), TabProps?.Type ?? TabType.Line);
            builder.AddAttribute(sequence++, nameof(Tabs.Size), TabProps?.Size ?? (Size == CardSize.Small ? TabSize.Small : TabSize.Large));
            if (ActiveTabKey != null)
            {
                builder.AddAttribute(sequence++, nameof(Tabs.ActiveKey), ActiveTabKey);
            }
            else if (TabProps?.ActiveKey != null)
            {
                builder.AddAttribute(sequence++, nameof(Tabs.ActiveKey), TabProps.ActiveKey);
            }
            else
            {
                builder.AddAttribute(sequence++, nameof(Tabs.DefaultActiveKey), DefaultActiveTabKey);
            }
            builder.AddAttribute(sequence++, nameof(Tabs.OnChange), EventCallback.Factory.Create<string>(this, HandleDataTabChangeAsync));
            builder.AddAttribute(sequence++, nameof(Tabs.TabBarExtraContent), TabBarExtraContent);
            if (TabProps?.TabBarExtraContentLeft != null)
                builder.AddAttribute(sequence++, nameof(Tabs.TabBarExtraContentLeft), TabProps.TabBarExtraContentLeft);
            if (TabProps?.Animated is bool animated) builder.AddAttribute(sequence++, nameof(Tabs.Animated), animated);
            if (TabProps?.Centered is bool centered) builder.AddAttribute(sequence++, nameof(Tabs.Centered), centered);
            if (TabProps?.TabPosition is TabPosition position) builder.AddAttribute(sequence++, nameof(Tabs.TabPosition), position);
            if (TabProps?.TabPlacement is TabPlacement placement) builder.AddAttribute(sequence++, nameof(Tabs.TabPlacement), placement);
            if (TabProps?.TabBarGutter is int gutter) builder.AddAttribute(sequence++, nameof(Tabs.TabBarGutter), gutter);
            if (TabProps?.TabBarClass is string tabBarClass) builder.AddAttribute(sequence++, nameof(Tabs.TabBarClass), tabBarClass);
            if (TabProps?.TabBarStyle is string tabBarStyle) builder.AddAttribute(sequence++, nameof(Tabs.TabBarStyle), tabBarStyle);
            if (TabProps?.Indicator is TabsIndicator indicator) builder.AddAttribute(sequence++, nameof(Tabs.Indicator), indicator);
            builder.AddAttribute(sequence++, nameof(Tabs.ChildContent), (RenderFragment)(tabsBuilder =>
            {
                if (TabList == null) return;

                var tabSequence = 0;
                foreach (var item in TabList)
                {
                    if (item == null) continue;
                    tabsBuilder.OpenComponent<TabPane>(tabSequence++);
                    tabsBuilder.AddAttribute(tabSequence++, nameof(TabPane.Key), item.Key);
                    tabsBuilder.AddAttribute(tabSequence++, nameof(TabPane.Disabled), item.Disabled);
                    tabsBuilder.AddAttribute(tabSequence++, nameof(TabPane.Closable), item.Closable);
                    tabsBuilder.AddAttribute(tabSequence++, nameof(TabPane.TabTemplate), item.Label ?? item.Tab);
                    tabsBuilder.CloseComponent();
                }
            }));
            builder.CloseComponent();
        };
        private bool _hasGrids;
        internal IList<CardAction> _cardActions;
        private IReadOnlyDictionary<string, string> _resolvedClassNames;
        private IReadOnlyDictionary<string, string> _resolvedStyles;

        private bool IsBordered => Variant.HasValue ? Variant == CardVariant.Outlined : Bordered;

        private async Task HandleDataTabChangeAsync(string key)
        {
            if (OnTabChange.HasDelegate)
            {
                await OnTabChange.InvokeAsync(key);
            }
        }

        internal string GetSemanticClass(string slot, string baseClass = null)
        {
            if (_resolvedClassNames == null || !_resolvedClassNames.TryGetValue(slot, out var semanticClass) || string.IsNullOrWhiteSpace(semanticClass))
                return baseClass;

            return string.IsNullOrWhiteSpace(baseClass) ? semanticClass : $"{baseClass} {semanticClass}";
        }

        internal string GetSemanticStyle(string slot, string baseStyle = null)
        {
            var merged = baseStyle;
            if (_resolvedStyles != null && _resolvedStyles.TryGetValue(slot, out var semanticStyle) && !string.IsNullOrWhiteSpace(semanticStyle))
                merged = string.IsNullOrWhiteSpace(baseStyle) ? semanticStyle : $"{baseStyle.Trim().TrimEnd(';')}; {semanticStyle}";
            return slot == "root" ? GetComponentStyle("Card", merged) : merged;
        }

        protected void SetClassMap()
        {
            this.ClassMapper
                .Get(() => GetSemanticClass("root", "ant-card"))
                .Add(RootClassName)
                .Add("css-var-root")
                .If("ant-card-rtl", () => RTL)
                .If("ant-card-loading", () => Loading)
                .If("ant-card-bordered", () => IsBordered)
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
            ResolveSemanticParameters();
            SetClassMap();
        }

        protected override void OnParametersSet()
        {
            base.OnParametersSet();
            ResolveSemanticParameters();
        }

        private void ResolveSemanticParameters()
        {
            _resolvedClassNames = ClassNamesFunc?.Invoke(this) ?? ClassNames;
            _resolvedStyles = StylesFunc?.Invoke(this) ?? Styles;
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
            this._cardTabs = tabs;
            if (HasDataTabList)
            {
                InvokeAsync(StateHasChanged);
            }
        }
        internal void SetTabPanels(RenderFragment tabPanels)
        {
            this._cardTabPanels = tabPanels;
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
