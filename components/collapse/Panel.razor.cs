// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading.Tasks;
using AntDesign.Internal;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace AntDesign
{
    public partial class Panel : AntDomComponentBase
    {
        /// <summary>
        /// If the panel is active or not
        /// </summary>
        /// <default value="false"/>
        [Parameter]
        public bool Active { get; set; }

        /// <summary>
        /// Unique identifier for the panel
        /// </summary>
        [Parameter]
        public string Key { get; set; }

        /// <summary>
        /// If true, the panel cannot be opened or closed.
        /// </summary>
        /// <default value="false" />
        [Parameter]
        public bool Disabled { get; set; }

        /// <summary>Override the parent Collapse trigger behavior for this panel.</summary>
        [Parameter]
        public CollapseCollapsible? Collapsible { get; set; }

        /// <summary>
        /// Display an arrow or not for the panel
        /// </summary>
        /// <default value="true" />
        [Parameter]
        public bool ShowArrow { get; set; } = true;

        /// <summary>
        /// Extra string for the corner of the panel
        /// </summary>
        [Parameter]
        public string Extra { get; set; }

        /// <summary>
        /// Extra content for the corner of the panel. Takes priority over <see cref="Extra"/>
        /// </summary>
        [Parameter]
        public RenderFragment ExtraTemplate { get; set; }

        /// <summary>
        /// Header string for the panel
        /// </summary>
        [Parameter]
        public string Header { get; set; }

        /// <summary>
        /// Header content for the panel. Takes priority over <see cref="Header"/>
        /// </summary>
        [Parameter]
        public RenderFragment HeaderTemplate { get; set; }

        /// <summary>
        /// Callback executed when this panel's active status changes
        /// </summary>
        [Parameter]
        public EventCallback<bool> OnActiveChange { get; set; }

        /// <summary>
        /// Content for the panel.
        /// </summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        [CascadingParameter]
        private Collapse Collapse { get; set; }

        private ElementReference _panel;
        private readonly CollapseMotion _motion = new();
        private bool _hasRendered;

        private ClassMapper _contentClassMapper = new ClassMapper();
        private CollapseCollapsible? EffectiveCollapsible => Disabled ? CollapseCollapsible.Disabled : Collapsible ?? this.Collapse?.Collapsible;
        private bool IsInteractionDisabled => EffectiveCollapsible == CollapseCollapsible.Disabled;
        private bool HeaderOwnsInteraction => EffectiveCollapsible is null or CollapseCollapsible.Disabled;
        private bool IconOwnsInteraction => EffectiveCollapsible is CollapseCollapsible.Header or CollapseCollapsible.Icon;
        private bool TitleOwnsInteraction => EffectiveCollapsible == CollapseCollapsible.Header;
        private string TriggerRole => Collapse.Accordion ? "tab" : "button";
        private string HeaderClass => Collapse.SemanticClass(
            "header",
            EffectiveCollapsible == null
                ? "ant-collapse-header"
                : $"ant-collapse-header ant-collapse-collapsible-{EffectiveCollapsible.ToString().ToLowerInvariant()}");

        private void SetClassMap()
        {
            ClassMapper
                .Add("ant-collapse-item")
                .If("ant-collapse-no-arrow", () => !this.ShowArrow)
                .If("ant-collapse-item-active", () => this.Active)
                .If("ant-collapse-item-disabled", () => IsInteractionDisabled);

            _contentClassMapper
                .Add("ant-collapse-panel")
                .If("ant-collapse-panel-active", () => Active)
                .If("ant-collapse-panel-inactive", () => !Active)
                .If("ant-collapse-panel-hidden", () => _motion.Hidden)
                .If("ant-motion-collapse", () => Collapse.Animation);
        }

        protected override async Task OnInitializedAsync()
        {
            this.Collapse?.AddPanel(this);
            SetClassMap();
            await base.OnInitializedAsync();
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);
            if (_hasRendered && await _motion.RunAsync(_panel, "ant-collapse-panel-hidden", JsInvokeAsync) && !IsDisposed)
            {
                StateHasChanged();
            }
        }

        private void OnHeaderClick()
        {
            if (!IsInteractionDisabled && HeaderOwnsInteraction)
            {
                this.Collapse?.TogglePanelState(this);
            }
        }

        private void OnExpandIconClick()
        {
            if (!IsInteractionDisabled && IconOwnsInteraction)
            {
                this.Collapse?.TogglePanelState(this);
            }
        }

        private void OnExpandIconKeyDown(KeyboardEventArgs args)
        {
            if (args.Key == "Enter")
            {
                OnExpandIconClick();
            }
        }

        private void OnHeaderKeyDown(KeyboardEventArgs args)
        {
            if (args.Key == "Enter" && HeaderOwnsInteraction)
            {
                OnHeaderClick();
            }
        }

        private void OnTitleClick()
        {
            if (!IsInteractionDisabled && TitleOwnsInteraction)
                Collapse.TogglePanelState(this);
        }

        private void OnTitleKeyDown(KeyboardEventArgs args)
        {
            if (args.Key == "Enter") OnTitleClick();
        }

        protected override void Dispose(bool disposing)
        {
            this.Collapse?.RemovePanel(this);
            base.Dispose(disposing);
        }

        internal void SetActiveInt(bool active)
        {
            if (Active == active) return;
            Active = active;
            OnActiveChange.InvokeAsync(active);
            StateHasChanged();
        }

        internal async Task SetActiveFromClientAsync(bool active, bool deferInitialContent = false)
        {
            if (Active == active) return;

            var needsInitialEnter = deferInitialContent && active && !_hasRendered;
            Active = active;
            // The root's delegated listener already started the transition.
            _motion.Reset(active, needsInitialEnter);
            _hasRendered = true;
            StateHasChanged();
            if (OnActiveChange.HasDelegate)
            {
                await OnActiveChange.InvokeAsync(active);
            }
        }

        internal void SetClientHidden(bool hidden)
        {
            _motion.Reset(Active, hidden);
            StateHasChanged();
        }

        /// <summary>
        /// Set the active state of the panel
        /// </summary>
        /// <param name="active"></param>
        public void SetActive(bool active)
        {
            if (!active || this.Collapse is null)
            {
                this.SetActiveInt(active);
            }
            else
            {
                this.Collapse.TogglePanelState(this);
            }
        }

        /// <summary>
        /// Toggle the active state of the panel
        /// </summary>
        public void Toggle() => SetActive(!this.Active);
    }
}
