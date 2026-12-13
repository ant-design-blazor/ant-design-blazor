// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Linq;
using System.Threading.Tasks;
using AntDesign.Internal;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace AntDesign
{
    public partial class SubMenu : AntDomComponentBase
    {
        [CascadingParameter]
        public Menu RootMenu { get; set; }

        [CascadingParameter]
        public SubMenu Parent { get; set; }

        [CascadingParameter] private MenuItemGroup ParentGroup { get; set; }
        internal bool IsOverflowIndicator => Key == RootMenu?.OverflowKey;
        internal bool IsHorizontalRoot => Parent == null && RootMenu.InternalMode == MenuMode.Horizontal;
        internal bool IsOverflowRoot => Parent == null && ParentGroup == null && !IsOverflowIndicator;
        internal bool OverflowHidden => RootMenu?.IsOverflowed(Id) == true || (IsOverflowIndicator && !RootMenu.HasOverflowItems);
        internal string OverflowStyle(string style) => RootMenu.OverflowItemStyle(Id, style, IsOverflowIndicator);

        /// <summary>
        /// Menu placement
        /// </summary>
        [Parameter]
        public Placement? Placement
        {
            get { return _placement?.Placement; }
            set
            {
                if (value is null)
                {
                    _placement = null;
                }
                else
                {
                    _placement = PlacementType.Create(value.Value);
                }
            }
        }

        /// <summary>
        /// class name of the popup
        /// </summary>
        [Parameter]
        public string PopupClassName { get; set; }

        /// <summary>Additional horizontal and vertical popup offsets, in pixels.</summary>
        [Parameter] public (int X, int Y) PopupOffset { get; set; }

        /// <summary>Submenu theme, inherited from the parent when unspecified.</summary>
        [Parameter] public MenuTheme? Theme { get; set; }

        /// <summary>Customize this submenu popup, overriding Menu.PopupRender.</summary>
        [Parameter] public RenderFragment<MenuPopupContext> PopupRender { get; set; }

        internal MenuTheme EffectiveTheme => Theme ?? Parent?.EffectiveTheme ?? RootMenu.Theme;

        private RenderFragment RenderPopup()
        {
            var render = PopupRender ?? RootMenu.PopupRender;
            if (render == null) return DefaultPopup;
            var keys = new System.Collections.Generic.List<string>();
            for (var item = this; item != null; item = item.Parent) keys.Insert(0, item.Key);
            return render(new MenuPopupContext(this, keys, DefaultPopup));
        }

        /// <summary>
        /// Title 
        /// </summary>
        [Parameter]
        public string Title { get; set; }

        /// <summary>
        /// Icon displayed before the submenu title.
        /// </summary>
        [Parameter]
        public string Icon { get; set; }

        /// <summary>
        /// Custom icon content displayed before the submenu title.
        /// </summary>
        [Parameter]
        public RenderFragment IconTemplate { get; set; }

        /// <summary>
        /// Title template
        /// </summary>
        [Parameter]
        public RenderFragment TitleTemplate { get; set; }

        /// <summary>
        /// SubMenus or SubMenu items
        /// </summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        /// <summary>
        /// Unique ID of the SubMenu
        /// </summary>
        /// <default value="Uniquely Generated ID" />
        [Parameter]
        public string Key
        {
            get => _key ?? Id;
            set => _key = value;
        }

        /// <summary>
        /// Whether SubMenu is disabled
        /// </summary>
        /// <default value="false" />
        [Parameter]
        public bool Disabled { get; set; }

        /// <summary>
        /// Open state of the SubMenu
        /// </summary>
        /// <default value="false" />
        [Parameter]
        public bool IsOpen { get; set; }

        /// <summary>
        /// Callback executed when the SubMenu title is clicked
        /// </summary>
        [Parameter]
        public EventCallback<MouseEventArgs> OnTitleClick { get; set; }

        internal int Level => RootMenu?.InternalMode == MenuMode.Inline ? (Parent?.Level ?? 0) + 1 : 0;

        private int Padding => Level * RootMenu?.InlineIndent ?? 0;

        private string PaddingStyle => Padding > 0 ? $"{(RTL ? "padding-right" : "padding-left")}:{Padding}px;" : "";

        private ClassMapper SubMenuMapper { get; } = new ClassMapper();

        private bool _isSelected;
        internal bool IsSelected => _isSelected;

        private string _key;

        private string _popupMinWidthStyle = "";
        private OverlayTrigger _overlayTrigger;

        internal bool _overlayVisible;
        private PlacementType? _placement;

        private ElementReference _inlineMenu;
        private readonly CollapseMotion _motion = new();

        private void SetClass()
        {
            string prefixCls = $"{RootMenu.PrefixCls}-submenu";

            ClassMapper
                .If("ant-menu-overflow-item", () => (IsOverflowRoot || IsOverflowIndicator) && RootMenu?.OverflowEnabled == true)
                .Add(prefixCls)
                .GetIf(() => $"{prefixCls}-horizontal", () => RootMenu?.InternalMode == MenuMode.Horizontal && Parent == null)
                .GetIf(() => $"{prefixCls}-vertical", () => RootMenu?.InternalMode == MenuMode.Vertical || (RootMenu?.InternalMode == MenuMode.Horizontal && Parent != null))
                .GetIf(() => $"{prefixCls}-inline", () => RootMenu?.InternalMode == MenuMode.Inline)
                .If($"{prefixCls}-disabled", () => Disabled || (IsOverflowIndicator && !RootMenu.HasOverflowItems))
                .If($"{prefixCls}-selected", () => _isSelected || RootMenu.HasSelectedSubmenu(Key) || (IsOverflowIndicator && RootMenu.OverflowHasSelected))
                .If($"{prefixCls}-rtl", () => RTL)
                .If($"{prefixCls}-open", () => RootMenu?.InternalMode == MenuMode.Inline ? IsOpen : _overlayVisible)
                ;

            SubMenuMapper
                .Add(RootMenu?.PrefixCls)
                .Add($"{RootMenu?.PrefixCls}-sub")
                .GetIf(() => $"{RootMenu?.PrefixCls}-light", () => EffectiveTheme == MenuTheme.Light)
                .GetIf(() => $"{RootMenu?.PrefixCls}-dark", () => EffectiveTheme == MenuTheme.Dark)
                .GetIf(() => $"{RootMenu?.PrefixCls}-vertical", () => RootMenu?.InternalMode != MenuMode.Inline)
                .GetIf(() => $"{RootMenu?.PrefixCls}-inline", () => RootMenu?.InternalMode == MenuMode.Inline)
                .If($"{RootMenu?.PrefixCls}-hidden", () => RootMenu?.InternalMode == MenuMode.Inline && _motion.Hidden)
                .If($"{RootMenu?.PrefixCls}-rtl", () => RTL)
                .If("ant-motion-collapse", () => _motion.Moving);

            if (RootMenu?.InternalMode != MenuMode.Inline && _overlayTrigger != null)
            {
                Overlay overlay = _overlayTrigger.GetOverlayComponent();

                ClassMapper
                    .If($"{prefixCls}-selected", () => overlay != null && overlay.IsPopup());

                SubMenuMapper
                    .If($"ant-zoom-big ant-zoom-big-enter ant-zoom-big-enter-active", () => overlay != null && RootMenu?.Mode == MenuMode.Vertical && overlay.IsPopup() && !overlay.IsHiding())
                    .If($"ant-zoom-big ant-zoom-big-leave ant-zoom-big-leave-active", () => overlay != null && RootMenu?.Mode == MenuMode.Vertical && overlay.IsHiding())
                    .If($"ant-slide-up ant-slide-up-enter ant-slide-up-enter-active", () => overlay != null && RootMenu?.Mode == MenuMode.Horizontal && overlay.IsPopup() && !overlay.IsHiding())
                    .If($"ant-slide-up ant-slide-up-leave ant-slide-up-leave-active", () => overlay != null && RootMenu?.Mode == MenuMode.Horizontal && overlay.IsHiding())
                    ;
            }
        }

        private async Task HandleOnTitleClick(MouseEventArgs args)
        {
            if (Disabled) return;
            RootMenu?.SelectSubmenu(this, true);
            if (OnTitleClick.HasDelegate)
                await OnTitleClick.InvokeAsync(args);
        }

        internal async Task Collapse()
        {
            if (RootMenu.ControlledOpenKeys && RootMenu.OpenKeys.Contains(Key))
            {
                RootMenu.PopupVisibilityChanged(this, false);
                return;
            }
            if (RootMenu?.InternalMode != MenuMode.Inline && _overlayTrigger != null)
            {
                await _overlayTrigger.Hide(true);
            }
            IsOpen = false;
            StateHasChanged();
        }

        protected override void OnInitialized()
        {
            base.OnInitialized();
            SetClass();

            RootMenu?.AddSubmenu(this);
            if (IsOverflowRoot) RootMenu?.RegisterOverflowItem(Id, OverflowContent, InvokeStateHasChanged);

            if (!Disabled && RootMenu.OpenKeys.Contains(Key))
                IsOpen = true;

            _overlayVisible = IsOpen;
        }

        protected override void OnParametersSet()
        {
            base.OnParametersSet();

            if (RootMenu.ControlledOpenKeys && !IsOverflowIndicator)
                IsOpen = !Disabled && !RootMenu.InlineCollapsed && RootMenu.OpenKeys.Contains(Key);
        }

        protected override void Dispose(bool disposing)
        {
            RootMenu?.RemoveSubmenu(this);
            RootMenu?.UnregisterOverflowItem(Id);
            base.Dispose(disposing);
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender && !IsOverflowIndicator && RootMenu.InternalMode != MenuMode.Inline && _overlayTrigger != null)
            {
                var domInfo = await _overlayTrigger.GetTriggerDomInfo();
                _popupMinWidthStyle = $"min-width:min(max(var(--ant-menu-dropdown-width,160px),{domInfo.ClientWidth}px),calc(100vw - 32px))";
            }

            await base.OnAfterRenderAsync(firstRender);
            if (await _motion.RunAsync(_inlineMenu, $"{RootMenu.PrefixCls}-hidden", JsInvokeAsync) && !IsDisposed)
            {
                StateHasChanged();
            }
        }

        internal void Close()
        {
            IsOpen = false;
        }

        internal void Open()
        {
            if (Disabled)
            {
                return;
            }

            IsOpen = true;

            Parent?.Open();
        }

        private void OnOverlayVisibleChange(bool visible)
        {
            _overlayVisible = visible;
            if (!RootMenu.ControlledOpenKeys) IsOpen = visible;
            RootMenu.PopupVisibilityChanged(this, visible);
        }

        internal void Select(bool isInitializing = false)
        {
            Parent?.Select();
            _isSelected = true;
            if (isInitializing)
            {
                StateHasChanged();
            }
        }

        internal void Deselect()
        {
            if (RootMenu.Multiple && RootMenu.HasSelectionIn(this)) return;
            Parent?.Deselect();
            _isSelected = false;
        }
    }
}
