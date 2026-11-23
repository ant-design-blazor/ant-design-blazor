// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading.Tasks;
using AntDesign.JsInterop;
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

        private ElementReference _warpperRef;
        private decimal _warpperHight;
        private string _warpperStyle;

        private bool _isActive = false;
        private bool _hasRendered;
        private bool _initialized;
        private bool _isInactive = true;
        private bool _isHidden = true;
        private bool _isCollapseEnterPrepare;
        private bool _isCollapseEnterStart;
        private bool _isCollapseEnterActive;

        private bool _isCollapseLeavePrepare;
        private bool _isCollapseLeaveStart;
        private bool _isCollapseLeaveActive;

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
                .If("ant-collapse-panel-active", () => _isActive)
                .If("ant-collapse-panel-inactive", () => _isInactive)
                .If("ant-collapse-panel-hidden", () => _isHidden)
                // This stable class lets the client set height inline without a
                // later Blazor render removing the transition declaration.
                .If("ant-motion-collapse", () => Collapse.Animation)
                .If("ant-motion-collapse-enter ant-motion-collapse-enter-prepare", () => _isCollapseEnterPrepare)
                .If("ant-motion-collapse-enter ant-motion-collapse-enter-start", () => _isCollapseEnterStart)
                .If("ant-motion-collapse-enter ant-motion-collapse-enter-active", () => _isCollapseEnterActive)
                .If("ant-motion-collapse-leave ant-motion-collapse-leave-prepare", () => _isCollapseLeavePrepare)
                .If("ant-motion-collapse-leave ant-motion-collapse-leave-start", () => _isCollapseLeaveStart)
                .If("ant-motion-collapse-leave ant-motion-collapse-leave-active", () => _isCollapseLeaveActive)
                ;
        }

        protected override async Task OnInitializedAsync()
        {
            this.Collapse?.AddPanel(this);
            SetClassMap();
            await base.OnInitializedAsync();
            if (Active)
            {
                _hasRendered = true;
                _isActive = true;
                _isHidden = false;
                _isInactive = false;
            }
            _initialized = true;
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
            if (this.Active != active)
            {
                this.Active = active;
                this.OnActiveChange.InvokeAsync(active);

                if (Active)
                {
                    _hasRendered = true;
                    if (_initialized && Collapse.Animation)
                    {
                        HandleExpand();
                    }
                    else
                    {
                        _isActive = true;
                        _isInactive = false;
                        _isHidden = false;
                        StateHasChanged();
                    }
                }
                else
                {
                    if (_initialized && Collapse.Animation)
                    {
                        HandleCollapse();
                    }
                    else
                    {
                        _isActive = false;
                        _isInactive = true;
                        _isHidden = true;
                        StateHasChanged();
                    }
                }
            }
        }

        internal async Task SetActiveFromClientAsync(bool active, bool deferInitialContent = false)
        {
            if (Active == active) return;

            var needsInitialEnter = deferInitialContent && active && !_hasRendered;
            Active = active;
            _isActive = active;
            _isInactive = !active;
            // Match React's lazy panel content mount. The client motion helper
            // removes this hidden state after the server has rendered the body,
            // then animates it locally without a second server round trip.
            _isHidden = needsInitialEnter;
            _hasRendered = true;
            StateHasChanged();
            if (OnActiveChange.HasDelegate)
            {
                await OnActiveChange.InvokeAsync(active);
            }
        }

        internal void SetClientHidden(bool hidden)
        {
            _isHidden = hidden;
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

        private async Task UpdateHeight()
        {
            var rect = await JsInvokeAsync<HtmlElement>(JSInteropConstants.GetDomInfo, _warpperRef);
            _warpperHight = rect.ScrollHeight;
        }

        private void HandleExpand()
        {
            _isActive = true;
            _isInactive = false;
            _isHidden = false;
            _isCollapseEnterPrepare = true;

            CallAfterRender(async () =>
            {
                await UpdateHeight();

                _isCollapseEnterPrepare = false;
                _isCollapseEnterStart = true;
                _warpperStyle = "height: 0px; opacity: 0;";

                CallAfterRender(async () =>
                {
                    _isCollapseEnterStart = false;
                    _isCollapseEnterActive = true;
                    StateHasChanged();
                    await Task.Delay(100);

                    _warpperStyle = FormattableString.Invariant($"height: {_warpperHight}px; opacity: 1;");
                    StateHasChanged();
                    await Task.Delay(450);

                    _isCollapseEnterActive = false;
                    _warpperStyle = "";
                    StateHasChanged();
                });

                StateHasChanged();
            });
        }

        private void HandleCollapse()
        {
            _isActive = false;
            _isInactive = true;
            _isCollapseLeavePrepare = true;

            CallAfterRender(async () =>
            {
                _isCollapseLeavePrepare = false;
                _isCollapseLeaveStart = true;
                _warpperStyle = FormattableString.Invariant($"height: {_warpperHight}px;");

                CallAfterRender(async () =>
                {
                    await Task.Delay(100);
                    _isCollapseLeaveStart = false;
                    _isCollapseLeaveActive = true;

                    _warpperStyle = "height: 0px; opacity: 0;";//still active
                    StateHasChanged();

                    await Task.Delay(450);
                    _isHidden = true; // still height 0
                    _warpperStyle = "";
                    _isCollapseLeaveActive = false;
                    StateHasChanged();
                });

                StateHasChanged();
                await Task.Yield();
            });

            StateHasChanged();
        }
    }
}
