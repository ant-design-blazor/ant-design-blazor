// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text.Json;
using System.Threading.Tasks;
using AntDesign.Theming;
using AntDesign.Core.JsInterop.Modules.Components;
using AntDesign.JsInterop;
using Microsoft.AspNetCore.Components;

namespace AntDesign.Internal
{
    public sealed partial class Overlay : AntDomComponentBase
    {
        [CascadingParameter(Name = "ArrowPointAtCenter")]
        public bool ArrowPointAtCenter { get; set; }

        /// <summary>
        /// Used in nested overlays (for example menu -> submenu) when
        /// trigger is another overlay.
        /// </summary>
        [CascadingParameter(Name = "ParentTrigger")]
        public OverlayTrigger ParentTrigger { get; set; }

        /// <summary>
        /// Component that will trigger the overlay to show.
        /// </summary>
        [CascadingParameter(Name = "Trigger")]
        public OverlayTrigger Trigger { get; set; }

        [CascadingParameter(Name = "AntDesignThemeConfig")]
        private ThemeConfig CascadedThemeConfig { get; set; }

        [Parameter]
        public RenderFragment ChildContent { get; set; }

        /// <summary>
        /// Optional display override for overlays whose upstream implementation
        /// uses a different formatting context than the shared inline-flex default.
        /// </summary>
        [Parameter]
        public string OverlayDisplayStyle { get; set; }

        /// <summary>
        /// Use the component stylesheet's z-index instead of the shared overlay fallback.
        /// </summary>
        [Parameter]
        public bool UseCssZIndex { get; set; }

        /// <summary>
        /// Lets component CSS resolve its transform origin from runtime arrow variables.
        /// </summary>
        [Parameter]
        public bool UseCssTransformOrigin { get; set; }

        [Parameter]
        public EventCallback OnOverlayMouseEnter { get; set; }

        [Parameter]
        public EventCallback OnOverlayMouseLeave { get; set; }

        [Parameter]
        public EventCallback OnOverlayMouseUp { get; set; }

        [Parameter]
        public EventCallback OnShow { get; set; }

        [Parameter]
        public EventCallback OnHide { get; set; }

        [Parameter]
        public string OverlayChildPrefixCls { get; set; } = "";

        [Parameter]
        public string CssVarClass { get; set; } = "";

        [Parameter]
        public int HideMillisecondsDelay { get; set; } = 100;

        [Parameter]
        public int WaitForHideAnimMilliseconds { get; set; } = 200;

        /// <summary>
        /// vertical offset between Trigger and Overlay, default is 4
        /// </summary>
        [Parameter]
        public int VerticalOffset { get; set; } = 4;

        /// <summary>
        /// horizontal offset between Trigger and Overlay, default is 4
        /// </summary>
        [Parameter]
        public int HorizontalOffset { get; set; } = 4;

        /// <summary>
        /// Optional CSS length expression used to resolve the overlay offsets
        /// against the active theme's CSS variables.
        /// </summary>
        [Parameter]
        public string OffsetCssExpression { get; set; }

        /// <summary>
        /// By default Overlay does not render its content if Overlay hasn't been
        /// activated (shown at least once). Setting HiddenMode = true will
        /// go through rendering process.
        /// Use case: Select component, when using <see cref="SimpleSelectOption"/> or <see cref="SelectOption{TItemValue, TItem}"/>
        /// needs HiddenMode = true, so the select options are initialized and
        /// potential defaults can be rendered properly.
        /// </summary>
        [Parameter]
        public bool HiddenMode { get; set; } = false;

        [Parameter]
        public AntDesign.Placement RequestedPlacement { get; set; }

        // The trigger cascades a fixed reference. Pass the changing visibility
        // explicitly so Blazor can detect an update with unchanged child content.
        [Parameter]
        public bool? RequestedVisible { get; set; }

        [Inject]
        private IDomEventListener DomEventListener { get; set; }

        private bool _hasAddOverlayToBody = false;
        private bool _isPreventHide = false;
        private List<Overlay> _childrenToShow = new();
        private bool _mouseInOverlay = false;

        private bool _isOverlayFirstRender = true;
        private bool _isWaitForOverlayFirstRender = false;

        private bool _preVisible = false;
        private bool _isOverlayDuringShowing = false;
        private bool _isOverlayShow = false;
        private bool _isOverlayHiding = false;
        private int _visibilityTransitionId;
        private bool _lastDisabledState = false;

        private int? _overlayLeft = null;
        private int? _overlayTop = null;

        //if this style needs to be changed, also change
        //the removal of that style in js interop overlay.ts class (in constructor)
        private string _overlayStyle = "display: none;"; //initial value prevents from screen flickering when adding overlay to dom; it will be overwritten immediately

        // Keep the measured width in the Blazor-rendered style as well as in
        // the DOM. Otherwise the first server render after an immediate open
        // replaces the inline width and causes the popup to grow mid-animation.
        private string _overlayMeasuredWidthStyle = string.Empty;
        private string _overlayInheritedTokenStyle = string.Empty;
        private ThemeConfig _lastThemeConfig;
        private AntDesign.Placement? _lastRequestedPlacement;

        private string _overlayCls = "";

        private bool _shouldRender = true;
        private bool _afterFirstRender = false;

        protected override bool ShouldRender()
        {
            if (_shouldRender)
                return base.ShouldRender();
            _shouldRender = true;
            return false;
        }

        internal void RefreshOverlayContent()
        {
            _shouldRender = true;
            StateHasChanged();
        }

        protected override void OnInitialized()
        {
            _overlayCls = Trigger.GetOverlayHiddenClass();
            base.OnInitialized();
        }

        protected override async Task OnParametersSetAsync()
        {
            var placementChanged = _lastRequestedPlacement.HasValue
                && _lastRequestedPlacement.Value != RequestedPlacement;
            _lastRequestedPlacement = RequestedPlacement;

            if (Trigger is not null && Trigger.Placement != RequestedPlacement)
            {
                Trigger.Placement = RequestedPlacement;
            }

            if (placementChanged)
            {
                Trigger.CheckPlacementChanged();
                Trigger.ChangePlacementForShow(PlacementType.Create(Trigger.PlacementWithRTL));
            }

            if (!ReferenceEquals(_lastThemeConfig, CascadedThemeConfig))
            {
                _lastThemeConfig = CascadedThemeConfig;
                if (_afterFirstRender && _hasAddOverlayToBody && _isOverlayShow
                    && Ref.Id is not null && Trigger?.Ref.Id is not null)
                {
                    // Portaled overlays keep a snapshot of the scoped CSS
                    // variables in their inline style. Refresh that snapshot
                    // when the cascading theme changes so an already-open
                    // popup follows its ConfigProvider.
                    _overlayInheritedTokenStyle = await JsInvokeAsync<string>(
                        JSInteropConstants.OverlayComponentHelper.GetInheritedAntDesignTokenStyle, Trigger.Ref, Ref, Trigger.IsTriggerWrappedInDiv);
                }
            }

            // A controlled overlay can be requested as visible on its first render.
            // Defer opening until after the trigger and overlay have element refs;
            // otherwise AddOverlayToBody exits before positioning and the popup
            // remains hidden even though the trigger thinks it is open.
            var visible = RequestedVisible ?? Trigger.Visible;
            if (_afterFirstRender && !_isOverlayShow && visible && !_preVisible)
            {
                await Show(_overlayLeft, _overlayTop);
            }
            else if (_afterFirstRender && _isOverlayShow && !visible && _preVisible)
            {
                await Hide(true);
            }
            else if (placementChanged && _afterFirstRender && _isOverlayShow
                && _hasAddOverlayToBody && Ref.Id is not null && Trigger?.Ref.Id is not null)
            {
                await UpdatePosition(_overlayLeft, _overlayTop);
            }
            _preVisible = visible;
            await base.OnParametersSetAsync();
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                _afterFirstRender = true;
                DomEventListener.AddShared<JsonElement>("window", "beforeunload", Reloading);

                if ((RequestedVisible ?? Trigger.Visible) && !_isOverlayShow)
                {
                    await Show(_overlayLeft, _overlayTop);
                }
            }

            if (_lastDisabledState != Trigger.Disabled)
            {
                if (Ref.Id != null)
                {
                    if (Trigger.Disabled)
                    {
                        await JsInvokeAsync(JSInteropConstants.AddClsToFirstChild, Ref, $"disabled");
                    }
                    else
                    {
                        await JsInvokeAsync(JSInteropConstants.RemoveClsFromFirstChild, Ref, $"disabled");
                    }
                }
                _lastDisabledState = Trigger.Disabled;
            }

            if (_isWaitForOverlayFirstRender && _isOverlayFirstRender)
            {
                _isOverlayFirstRender = false;
                //await Show(_overlayLeft, _overlayTop);

                _isWaitForOverlayFirstRender = false;
                _overlayLeft = null;
                _overlayTop = null;
            }
            await base.OnAfterRenderAsync(firstRender);
        }

        protected override void Dispose(bool disposing)
        {
            if (_hasAddOverlayToBody && !_isReloading)
            {
                _ = InvokeAsync(async () =>
                {
                    await Task.Delay(100);
                    await JsInvokeAsync(JSInteropConstants.OverlayComponentHelper.DeleteOverlayFromContainer, Ref.Id);
                });
            }
            DomEventListener?.Dispose();
            base.Dispose(disposing);
        }

        internal async Task Show(int? overlayLeft = null, int? overlayTop = null)
        {
            if ((_isOverlayShow && !_isOverlayHiding) || Trigger.Disabled)
            {
                return;
            }
            // A click during the leave transition is a request to reopen the
            // popup. Cancel the pending Hide completion before positioning it.
            var transitionId = ++_visibilityTransitionId;
            _isOverlayHiding = false;
            _isOverlayDuringShowing = true;

            if (_isOverlayFirstRender && HiddenMode && Ref.Id is not null)
            {
                // HiddenMode keeps the overlay rendered from the initial render,
                // so its element reference is already available. Avoid an extra
                // render round trip on the first open (especially noticeable in
                // Blazor Server) and position the existing element directly.
                _isOverlayFirstRender = false;
            }
            else if (_isOverlayFirstRender)
            {
                Trigger.SetShouldRender(false);
                await Task.Yield();
            }

            _overlayLeft = overlayLeft;
            _overlayTop = overlayTop;

            if (_isOverlayFirstRender)
            {
                _isWaitForOverlayFirstRender = true;

                await InvokeAsync(StateHasChanged);
            }

            await UpdateParentOverlayState(true);
            if (transitionId != _visibilityTransitionId) return;

            await AddOverlayToBody(overlayLeft, overlayTop);
            if (transitionId != _visibilityTransitionId) return;
            // Let components synchronize their trigger state against the final
            // placement while the popup is still hidden. If this render happens
            // after reveal, placement and trigger content can change in a
            // visible frame and flash, especially when the popup flips sides.
            await Trigger.OnBeforeVisibleChange.InvokeAsync(true);
            if (transitionId != _visibilityTransitionId) return;
            if (!string.IsNullOrWhiteSpace(Trigger.EffectivePopupWidthMode) && Ref.Id is not null)
            {
                // Keep the popup hidden until its width has been measured and
                // committed, then start the enter motion from the final box.
                // The JS pointer path uses the same gate.
                await JsInvokeAsync(JSInteropConstants.OverlayComponentHelper.RevealOverlayForShow,
                    Ref, Trigger.GetOverlayHiddenClass(), Trigger.GetOverlayEnterClass(), OverlayDisplayStyle,
                    Trigger.GetPlacementClass());
            }
            if (transitionId != _visibilityTransitionId) return;
            _isOverlayShow = true;
            _isOverlayDuringShowing = false;
            _isOverlayHiding = false;

            _overlayCls = Trigger.GetOverlayEnterClass();
            await Trigger.OnVisibleChange.InvokeAsync(true);

            if (Trigger != null && Trigger.VisibleChanged.HasDelegate)
            {
                await Trigger.VisibleChanged.InvokeAsync(true);
            }
            if (Trigger != null && Trigger.OpenChanged.HasDelegate)
            {
                await Trigger.OpenChanged.InvokeAsync(true);
            }
            if (Trigger != null && Trigger.OnOpenChange.HasDelegate)
            {
                await Trigger.OnOpenChange.InvokeAsync(true);
            }

            await InvokeAsync(StateHasChanged);

            if (OnShow.HasDelegate)
                _ = OnShow.InvokeAsync(null);
        }

        internal async Task Hide(bool force = false)
        {
            if (_isOverlayDuringShowing)
            {
                //If Show() method is processing, wait up to 1000 ms
                //for it to end processing
                await WaitFor(() => _isOverlayShow);
            }
            if (!_isOverlayShow)
            {
                return;
            }
            if (_isOverlayHiding)
            {
                return;
            }
            // Mark the transition before the delay so a trigger click during
            // the close window is interpreted as a reopen request.
            var transitionId = ++_visibilityTransitionId;
            _isOverlayHiding = true;
            await Task.Delay(IsContainTrigger(TriggerType.Click) ? 0 : HideMillisecondsDelay);
            if (transitionId != _visibilityTransitionId || !_isOverlayHiding || !_isOverlayShow)
            {
                return;
            }

            // if mouse is in overlay, don't hide
            // if there are children overlay is showing, don't hide
            // if trigger is set visible by outside and has no visible changed delegate, it means that the user is using visible to control show and hide, show don't hide by itself
            if (!force && ((!IsContainTrigger(TriggerType.Click) && _mouseInOverlay) || _isPreventHide || (_childrenToShow.Count > 0) || (Trigger.Visible && !Trigger.HasVisibilityChangeCallback)))
            {
                _isOverlayHiding = false;
                return;
            }
            _isOverlayFirstRender = true;

            _isWaitForOverlayFirstRender = false;

            // Scrolling can make the client-side overlay flip after it was
            // opened. Recalculate synchronously before building the leave
            // class: the scroll observer updates on animation frames, so its
            // cached placement may still describe the previous direction if
            // the popup is closed immediately after scrolling.
            if (Ref.Id is not null && Trigger is not null)
            {
                await UpdatePosition();
            }

            _overlayCls = Trigger.GetOverlayLeaveClass();

            // Apply the live placement class before the leave render is queued.
            // The position observer may have flipped the popup while the page
            // scrolled, and the close keyframe/origin is selected from this
            // class by Select's placement-specific motion styles.
            if (Ref.Id is not null)
            {
                await JsInvokeAsync(JSInteropConstants.OverlayComponentHelper.SetPlacementClass,
                    Ref, Trigger.GetPlacementClass());
            }

            await Trigger.OnOverlayHiding.InvokeAsync(true);
            if (transitionId != _visibilityTransitionId) return;
            await UpdateParentOverlayState(false);
            if (transitionId != _visibilityTransitionId) return;

            // Commit the leave class before starting the animation delay. In
            // Blazor Server the render can otherwise be queued behind this
            // method's await, so the fixed delay may finish before the browser
            // has even received the leave state. That leaves popup content
            // visible after the panel appears to have collapsed.
            await InvokeAsync(StateHasChanged);

            // wait for leave animation
            await Task.Delay(WaitForHideAnimMilliseconds);
            if (transitionId != _visibilityTransitionId || !_isOverlayHiding || !_isOverlayShow)
            {
                return;
            }
            _isOverlayShow = false;
            _isOverlayHiding = false;

            await Trigger.OnVisibleChange.InvokeAsync(false);

            if (Trigger != null && Trigger.VisibleChanged.HasDelegate)
            {
                await Trigger.VisibleChanged.InvokeAsync(false);
            }
            if (Trigger != null && Trigger.OpenChanged.HasDelegate)
            {
                await Trigger.OpenChanged.InvokeAsync(false);
            }
            if (Trigger != null && Trigger.OnOpenChange.HasDelegate)
            {
                await Trigger.OnOpenChange.InvokeAsync(false);
            }

            // The overlay node is moved out of Blazor's render tree when it is
            // portaled into the popup container. DestroyOnHidden therefore
            // cannot remove it through the normal render diff; explicitly
            // dispose the portal after its leave animation has completed.
            if (Trigger.DestroyOnHidden && _hasAddOverlayToBody && Ref.Id is not null)
            {
                await JsInvokeAsync(JSInteropConstants.OverlayComponentHelper.DeleteOverlayFromContainer, Ref.Id);
                _hasAddOverlayToBody = false;
                _overlayStyle = string.Empty;
                _overlayMeasuredWidthStyle = string.Empty;
                _overlayInheritedTokenStyle = string.Empty;
            }

            await InvokeAsync(StateHasChanged);

            if (OnHide.HasDelegate)
                _ = OnHide.InvokeAsync(null);
        }

        internal void PreventHide(bool prevent)
        {
            if (!prevent && _childrenToShow.Count > 0)
            {
                return;
            }
            _isPreventHide = prevent;
        }

        internal void SetMouseInOverlay(bool mouseInOverlay)
        {
            _mouseInOverlay = mouseInOverlay;
        }

        /// <summary>
        /// set if there any child overlay show or hide
        /// overlay would not hide if any child is showing
        /// </summary>
        /// <param name="child"></param>
        /// <param name="isChildOverlayShow"></param>
        internal void UpdateChildState(Overlay child, bool isChildOverlayShow)
        {
            if (isChildOverlayShow)
                AddVisibleChild(child);
            else
                RemoveVisibleChild(child);
        }

        internal void AddVisibleChild(Overlay child)
        {
            if (!_childrenToShow.Contains(child))
                _childrenToShow.Add(child);
        }

        internal void RemoveVisibleChild(Overlay child)
        {
            if (_childrenToShow.Contains(child))
                _childrenToShow.Remove(child);
        }

        internal bool IsPopup()
        {
            return _isOverlayShow && !_isOverlayHiding;
        }

        internal bool IsOpening()
        {
            return _isOverlayDuringShowing && !_isOverlayHiding;
        }

        /// <summary>
        /// Returns true while the popup is stably open. During its leave
        /// transition, it is treated as closed so a click can reopen it.
        /// </summary>
        /// <returns></returns>
        internal bool IsHiding()
        {
            return _isOverlayHiding;
        }

        /// <summary>
        /// Indicates that a page is being refreshed
        /// </summary>
        private bool _isReloading;

        private OverlayPosition _position;

        internal sealed class ImmediateOverlayState
        {
            public ImmediateOverlayState()
            {
            }

            public OverlayPosition Position { get; set; }
            public string Width { get; set; }
            public string InheritedTokenStyle { get; set; }
        }

        private void Reloading(JsonElement jsonElement) => _isReloading = true;

        private int _recurenceGuard = 0;

        private async Task AddOverlayToBody(int? overlayLeft = null, int? overlayTop = null)
        {
            if (!_afterFirstRender)
            {
                return;
            }

            if (!string.IsNullOrWhiteSpace(Trigger.EffectivePopupWidthMode)
                && Ref.Id is not null && Trigger.Ref.Id is not null)
            {
                var immediateState = await JsInvokeAsync<ImmediateOverlayState>(
                    JSInteropConstants.OverlayComponentHelper.GetImmediateOverlayState, Ref);
                if (immediateState?.Position is not null)
                {
                    _position = immediateState.Position;
                    _overlayInheritedTokenStyle = immediateState.InheritedTokenStyle ?? string.Empty;
                    if (double.TryParse(immediateState.Width, System.Globalization.NumberStyles.Float,
                        System.Globalization.CultureInfo.InvariantCulture, out var parsedWidth) && parsedWidth > 0)
                    {
                        var maxWidth = string.IsNullOrWhiteSpace(Trigger.EffectivePopupMaxWidth)
                            || Trigger.EffectivePopupMaxWidth.Equals("auto", StringComparison.OrdinalIgnoreCase)
                            ? string.Empty
                            : $";max-width:{Trigger.EffectivePopupMaxWidth}";
                        var minWidth = Trigger.EffectivePopupWidthMode == "content" ? immediateState.Width : "0";
                        _overlayMeasuredWidthStyle = $"box-sizing:border-box;width:{immediateState.Width}px;min-width:{minWidth}px{maxWidth}";
                    }
                    _hasAddOverlayToBody = true;
                    _overlayStyle = (UseCssZIndex ? _position.PositionCssWithoutZIndex : _position.PositionCss)
                                    + GetOverlayTransformOrigin();
                    if (_position.Placement != Trigger.GetPlacementType().Placement)
                    {
                        Trigger.ChangePlacementForShow(PlacementType.Create(_position.Placement));
                    }
                    _recurenceGuard = 0;
                    return;
                }
            }

            if (!string.IsNullOrWhiteSpace(Trigger.EffectivePopupWidthMode) && Ref.Id is not null && Trigger.Ref.Id is not null)
            {
                // Pointer-open popups may already have measured and revealed
                // before the Blazor Server callback arrives. Reuse that
                // locked width instead of measuring during the enter motion.
                // Keep the measured CSS pixel width as a string across JS interop.
                // Returning a JSON number rounds fractional widths (for example
                // 342.65625 to 342.656), which can snap the popup one layout
                // quantum narrower than its trigger after the Blazor render.
                var measuredWidth = await JsInvokeAsync<string>(JSInteropConstants.OverlayComponentHelper.PrepareOverlayWidthForShow,
                    Ref, Trigger.Ref, Trigger.EffectivePopupContainer, Trigger.EffectivePopupWidthMode,
                    Trigger.EffectivePopupWidth, Trigger.EffectivePopupMaxWidth, Trigger.IsTriggerWrappedInDiv);
                if (double.TryParse(measuredWidth, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var parsedWidth) && parsedWidth > 0)
                {
                    var width = measuredWidth;
                    var popupMaxWidth = Trigger.EffectivePopupMaxWidth;
                    var maxWidth = string.IsNullOrWhiteSpace(popupMaxWidth)
                        || popupMaxWidth.Equals("auto", StringComparison.OrdinalIgnoreCase)
                        ? string.Empty
                        : $";max-width:{popupMaxWidth}";
                    // JS measures while the popup is hidden. Keep the measured
                    // width constraints in Blazor's style too, since a later
                    // render replaces the style attribute and would otherwise
                    // discard JS-only min/max-width values during the motion.
                    var minWidth = Trigger.EffectivePopupWidthMode == "content" ? width : "0";
                    _overlayMeasuredWidthStyle = $"box-sizing:border-box;width:{width}px;min-width:{minWidth}px{maxWidth}";
                }
            }

            // Re-read scoped tokens every time positioning runs, including
            // when this popup was portaled previously and is being reopened
            // after the surrounding ConfigProvider changed its theme.
            if (Trigger?.Ref.Id is not null)
            {
                _overlayInheritedTokenStyle = await JsInvokeAsync<string>(
                    JSInteropConstants.OverlayComponentHelper.GetInheritedAntDesignTokenStyle, Trigger.Ref, Ref, Trigger.IsTriggerWrappedInDiv);
            }

            if (Trigger.CheckPlacementChanged() || !_hasAddOverlayToBody)
            {
                bool triggerIsWrappedInDiv = Trigger.IsTriggerWrappedInDiv;
                _recurenceGuard++;

                //In ServerSide it may happen that trigger element reference has not yet been retrieved.
                if (!(await WaitFor(() => Trigger.Ref.Id is not null)))
                {
                    //Place where Error Boundary could be utilized
                    throw new ArgumentNullException("Trigger.Ref.Id cannot be null when attaching overlay to it.");
                }
                if (!(await WaitFor(() => Ref.Id is not null)))
                {
                    Debug.WriteLine("Overlay.Ref.Id is null. Adding overlay stopped.");
                    return;
                }

                _position = await JsInvokeAsync<OverlayPosition>(JSInteropConstants.OverlayComponentHelper.AddOverlayToContainer,
                    Ref.Id, Ref, Trigger.Ref, Trigger.PlacementWithRTL, Trigger.EffectivePopupContainer,
                    Trigger.BoundaryAdjustMode, triggerIsWrappedInDiv, Trigger.PrefixCls,
                    VerticalOffset, HorizontalOffset, OffsetCssExpression, ArrowPointAtCenter, overlayTop, overlayLeft);
                if (_position is null && _recurenceGuard <= 10) //up to 10 attempts
                {
                    //Console.WriteLine($"Failed to add overlay to the container. Container: {Trigger.PopupContainerSelector}, trigger: {Trigger.Ref.Id}, overlay: {Ref.Id}. Awaiting and rerunning.");
                    await Task.Delay(10);
                    await AddOverlayToBody(overlayLeft, overlayTop);
                }
                else if (_position is not null)
                {
                    _hasAddOverlayToBody = true;
                    _overlayStyle = (UseCssZIndex ? _position.PositionCssWithoutZIndex : _position.PositionCss) + GetOverlayTransformOrigin();
                    if (_position.Placement != Trigger.GetPlacementType().Placement)
                    {
                        Trigger.ChangePlacementForShow(PlacementType.Create(_position.Placement));
                    }
                }
            }
            else
            {
                await UpdatePosition(overlayLeft, overlayTop);
            }
            _recurenceGuard = 0;
        }

        internal async Task BindImmediateOpenAsync(string clickIgnoreSelector,
            string widthMode, string width, string maxWidth)
        {
            if (Ref.Id is null || Trigger?.Ref.Id is null)
            {
                return;
            }

            await JsInvokeAsync(JSInteropConstants.OverlayComponentHelper.BindImmediateOpen,
                Trigger.Ref,
                Ref,
                Ref.Id,
                Trigger.GetOverlayHiddenClass(),
                Trigger.Disabled,
                clickIgnoreSelector,
                Trigger.PlacementWithRTL,
                Trigger.EffectivePopupContainer,
                Trigger.BoundaryAdjustMode,
                Trigger.IsTriggerWrappedInDiv,
                Trigger.PrefixCls,
                VerticalOffset,
                HorizontalOffset,
                OffsetCssExpression,
                ArrowPointAtCenter,
                widthMode,
                width,
                maxWidth);
        }

        /// <summary>
        /// Refresh the state of the component
        /// </summary>
        /// <remarks>
        /// Call to StateHasChanged()
        /// </remarks>
        internal void RefreshComponentState() => StateHasChanged();

        /// <summary>
        /// Will probe a check predicate every given milliseconds until predicate is true or until
        /// runs out of number of probings.
        /// </summary>
        /// <param name="check">A predicate that will be run every time after waitTimeInMilisecondsPerProbing will pass.</param>
        /// <param name="probings">Maximum number of probings. After this number is reached, the method finishes.</param>
        /// <param name="waitTimeInMilisecondsPerProbing">How long to wait between each probing.</param>
        /// <returns>Task</returns>
        private async Task<bool> WaitFor(Func<bool> check, int probings = 100, int waitTimeInMilisecondsPerProbing = 10)
        {
            if (!check())
            {
                for (int i = 0; i < probings; i++)
                {
                    await Task.Delay(waitTimeInMilisecondsPerProbing);
                    if (check())
                    {
                        return true;
                    }
                }
                return false;
            }
            return true;
        }

        private string GetTransformOrigin()
        {
            return $"transform-origin: {Trigger.GetPlacementType().TranformOrigin}";
        }

        private string GetOverlayTransformOrigin() => UseCssTransformOrigin ? string.Empty : GetTransformOrigin();

        private bool IsContainTrigger(TriggerType triggerType)
        {
            foreach (TriggerType trigger in Trigger.GetTriggerType())
            {
                if (trigger == triggerType)
                {
                    return true;
                }
            }

            return false;
        }

        private async Task UpdateParentOverlayState(bool visible)
        {
            if (ParentTrigger == null)
            {
                return;
            }
            var parentOverlay = ParentTrigger.GetOverlayComponent();
            parentOverlay.UpdateChildState(this, visible);

            if (!visible)
            {
                if (parentOverlay.IsContainTrigger(TriggerType.Click) || parentOverlay.IsContainTrigger(TriggerType.ContextMenu))
                {
                    parentOverlay.PreventHide(true);
                    return;
                }
                await ParentTrigger.Hide();
            }
        }

        private string GetOverlayCls()
        {
            string overlayCls;

            if (!_isOverlayShow && !_isWaitForOverlayFirstRender)
            {
                overlayCls = Trigger.GetOverlayHiddenClass();
                _overlayCls = Trigger.GetOverlayEnterClass();
            }
            else
            {
                overlayCls = _overlayCls;
            }

            return overlayCls;
        }

        private string GetDisplayStyle()
        {
            if (!_isOverlayShow && !_isWaitForOverlayFirstRender)
            {
                // Keep the box measurable for the next open. Descendants with
                // transition:all can retain visibility for another frame (or
                // longer), so also hide the entire composited popup.
                return _hasAddOverlayToBody ? "display: inline-flex; visibility: hidden; opacity: 0; pointer-events: none;" : "";
            }

            if (_isOverlayShow && _hasAddOverlayToBody)
                return "display: inline-flex;";

            if (_hasAddOverlayToBody)
                return "visibility: hidden;";

            return "display: inline-flex; visibility: hidden;";
        }

        private string GetOverlayDisplayStyle()
        {
            var display = GetDisplayStyle();
            if (!string.IsNullOrWhiteSpace(OverlayDisplayStyle))
            {
                display = display.Replace("display: inline-flex;", $"display: {OverlayDisplayStyle};");
            }
            return display;
        }

        internal async Task UpdatePosition(int? overlayLeft = null, int? overlayTop = null)
        {
            bool triggerIsWrappedInDiv = Trigger.IsTriggerWrappedInDiv;

            for (var attempt = 0; attempt < 10; attempt++)
            {
                _position = await JsInvokeAsync<OverlayPosition>(JSInteropConstants.OverlayComponentHelper.UpdateOverlayPosition,
                    Ref.Id, Ref, Trigger.Ref, Trigger.PlacementWithRTL, Trigger.EffectivePopupContainer,
                    Trigger.BoundaryAdjustMode, triggerIsWrappedInDiv, Trigger.PrefixCls,
                    VerticalOffset, HorizontalOffset, OffsetCssExpression, ArrowPointAtCenter, overlayTop, overlayLeft);
                if (_position != null)
                {
                    break;
                }
                await Task.Delay(10);
            }
            if (_position is not null)
            {
                if (_position.Placement != Trigger.GetPlacementType().Placement)
                {
                    Trigger.ChangePlacementForShow(PlacementType.Create(_position.Placement));
                }
                _overlayStyle = (UseCssZIndex ? _position.PositionCssWithoutZIndex : _position.PositionCss) + GetOverlayTransformOrigin();
            }
        }

        private decimal ChangeOverlayLeftToRight(int left, HtmlElement overlay, HtmlElement container)
        {
            return container.ClientWidth - left - overlay.OffsetWidth;
        }
    }
}
