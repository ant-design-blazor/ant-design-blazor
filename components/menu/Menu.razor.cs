// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AntDesign.Internal;
using Microsoft.AspNetCore.Components;

namespace AntDesign
{
    /**
    <summary>
    <para>A versatile menu for navigation.</para>

    <h2>When To Use</h2>

    <para>
    Navigation is an important part of any website, as a good navigation setup allows users to move around the site quickly and efficiently. 
    Ant Design offers top and side navigation options. 
    Top navigation provides all the categories and functions of the website. 
    Side navigation provides the multi-level structure of the website.
    </para>

    <para>See Layouts for more layouts with navigation.</para>
    </summary>
    <seealso cref="MenuItem" />
    <seealso cref="SubMenu" />
    <seealso cref="MenuItemGroup" />
    <seealso cref="MenuDivider" />
    */
    [Documentation(DocumentationCategory.Components, DocumentationType.Navigation, "https://gw.alipayobjects.com/zos/alicdn/3XZcjGpvK/Menu.svg", Columns = 1, Title = "Menu", SubTitle = "导航菜单")]
    public partial class Menu : AntDomComponentBase
    {
        [CascadingParameter(Name = "PrefixCls")]
        internal string PrefixCls { get; set; } = "ant-menu";

        [CascadingParameter]
        private Sider Parent { get; set; }

        [CascadingParameter(Name = "Overlay")]
        private Overlay Overlay { get; set; }

        /// <summary>
        /// Color theme of the menu
        /// </summary>
        /// <default value="MenuTheme.Light" />
        [Parameter]
        public MenuTheme Theme { get; set; } = MenuTheme.Light;

        internal MenuMode? InitialMode { get; private set; }

        /// <summary>
        /// Type of menu
        /// </summary>
        /// <default value="MenuMode.Vertical" />
        [Parameter]
        public MenuMode Mode
        {
            get => _mode;
            set
            {
                if (_mode != value)
                {
                    _mode = value;
                    UpdateMode();
                }
            }
        }

        /// <summary>
        /// Content of menu. Should contain MenuItem elements.
        /// </summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        /// <summary>
        /// Callback when submenu is clicked
        /// </summary>
        [Parameter]
        public EventCallback<SubMenu> OnSubmenuClicked { get; set; }

        /// <summary>
        /// Callback when a main menu item is clicked
        /// </summary>
        [Parameter]
        public EventCallback<MenuItem> OnMenuItemClicked { get; set; }

        /// <summary>Fires when an enabled item is clicked, including items in a non-selectable menu.</summary>
        [Parameter] public EventCallback<MenuSelectionEventArgs> OnClick { get; set; }
        /// <summary>Fires when a click adds a key to the selection.</summary>
        [Parameter] public EventCallback<MenuSelectionEventArgs> OnSelect { get; set; }
        /// <summary>Fires when a click removes a key in multiple selection mode.</summary>
        [Parameter] public EventCallback<MenuSelectionEventArgs> OnDeselect { get; set; }

        /// <summary>
        /// Accordion mode. When true only one submenu can be open at a time.
        /// </summary>
        /// <default value="false" />
        [Parameter]
        public bool Accordion { get; set; }

        /// <summary>
        /// Allows selecting menu items. When it is false the menu item is not selected after OnClick.
        /// </summary>
        /// <default value="true" />
        [Parameter]
        public bool Selectable { get; set; } = true;

        /// <summary>
        /// Allows selection of multiple items	
        /// </summary>
        /// <default value="false" />
        [Parameter]
        public bool Multiple { get; set; }

        /// <summary>Currently active item key, independent of selection.</summary>
        [Parameter]
        public string ActiveKey { get; set; }

        /// <summary>
        /// Specifies the collapsed status when menu is inline mode	
        /// </summary>
        /// <default value="false" />
        [Parameter]
        public bool InlineCollapsed
        {
            get => Parent?.Collapsed ?? _inlineCollapsed;
            set
            {
                if (_inlineCollapsed != value)
                {
                    _inlineCollapsed = value;
                    UpdateMode();
                }
            }
        }

        /// <summary>
        /// Indent (in pixels) of inline menu items on each level	
        /// </summary>
        /// <default value="24" />
        [Parameter]
        public int InlineIndent { get; set; } = 24;

        /// <summary>
        /// Semantic CSS classes for menu elements.
        /// </summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> ClassNames { get; set; }

        /// <summary>
        /// Semantic inline styles for menu elements, keyed by Semantic DOM path.
        /// </summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> Styles { get; set; }

        [CascadingParameter(Name = "DropdownClassNames")]
        public IReadOnlyDictionary<string, string> DropdownClassNames { get; set; }

        [CascadingParameter(Name = "DropdownMenuCssVarClass")]
        internal string DropdownMenuCssVarClass { get; set; }

        [CascadingParameter(Name = "DropdownStyles")]
        public IReadOnlyDictionary<string, string> DropdownStyles { get; set; }

        /// <summary>
        /// Close dropdown when clicking an item
        /// </summary>
        /// <default value="true" />
        [Parameter]
        public bool AutoCloseDropdown { get; set; } = true;

        /// <summary>
        /// Array with the keys of default selected menu items	
        /// </summary>
        [Parameter]
        public IEnumerable<string> DefaultSelectedKeys { get; set; } = new List<string>();

        /// <summary>
        /// Array with the keys of default opened sub menus	
        /// </summary>
        [Parameter]
        public IEnumerable<string> DefaultOpenKeys { get; set; } = new List<string>();

        private string[] _openKeysCopy = Array.Empty<string>();

        /// <summary>
        /// Array with the keys of currently opened sub-menus
        /// </summary>
        [Parameter]
        public string[] OpenKeys
        {
            get => _openKeys ?? Array.Empty<string>();
            set
            {
                value ??= Array.Empty<string>();
                if (!_openKeysCopy.SequenceEqual(value))
                {
                    _openKeys = value;
                    _openKeysCopy = value.ToArray();
                    HandleOpenKeySet();
                }
            }
        }

        /// <summary>
        /// Callback when the open sub menus change. Passed the array of open keys.
        /// </summary>
        [Parameter]
        public EventCallback<string[]> OpenKeysChanged { get; set; }

        /// <summary>
        /// Callback when the open sub menus change. Passed the array of open keys.
        /// </summary>
        [Parameter]
        public EventCallback<string[]> OnOpenChange { get; set; }

        /// <summary>
        /// Array with the keys of currently selected menu items, set empty array to clear selection instead of null.
        /// </summary>
        /// <default value="[]" />
        [Parameter]
        public string[] SelectedKeys { get; set; }

        /// <summary>
        /// Callback when the selected items change. Passes all selected keys.
        /// </summary>
        [Parameter]
        public EventCallback<string[]> SelectedKeysChanged { get; set; }

        /// <summary>
        /// Which action can trigger submenu open/close	
        /// </summary>
        /// <default value="Trigger.Hover" />
        [Parameter]
        public Trigger TriggerSubMenuAction { get; set; } = Trigger.Hover;

        /// <summary>Delay in seconds before opening a hovered submenu.</summary>
        [Parameter] public double SubMenuOpenDelay { get; set; }
        /// <summary>Delay in seconds before closing a submenu when the pointer leaves.</summary>
        [Parameter] public double SubMenuCloseDelay { get; set; } = 0.1;
        [Parameter] public bool ForceSubMenuRender { get; set; }
        [Parameter] public RenderFragment<SubMenu> ExpandIcon { get; set; }
        [Parameter] public Func<ElementReference, ElementReference> GetPopupContainer { get; set; }

        internal bool ControlledOpenKeys { get; private set; }

        /// <summary>
        /// Show tooltip on collapsed menu
        /// </summary>
        [Parameter]
        public bool ShowCollapsedTooltip { get; set; } = true;

        /// <summary>Placement of the tooltip shown for collapsed root items.</summary>
        [Parameter] public Placement CollapsedTooltipPlacement { get; set; } = Placement.Right;

        /// <summary>Customize submenu popup content. SubMenu.PopupRender takes precedence.</summary>
        [Parameter] public RenderFragment<MenuPopupContext> PopupRender { get; set; }

        /// <summary>
        /// Enable or disable animation
        /// </summary>
        [Parameter]
        public bool Animation { get; set; } = true;

        [Inject] private MenuService MenusService { get; set; }

        internal MenuMode InternalMode { get; private set; }

        private string[] _openKeys;
        private string[] _selectedKeys = [];
        private bool _inlineCollapsed;
        private MenuMode _mode = MenuMode.Vertical;

        private List<SubMenu> _submenus = [];
        private List<MenuItem> _menuItems = [];

        public override Task SetParametersAsync(ParameterView parameters)
        {
            ControlledOpenKeys = parameters.TryGetValue<string[]>(nameof(OpenKeys), out var keys) && keys != null;
            // if outside doesn't bind this parameter, it would be set to null
            if (parameters.IsParameterChanged(nameof(SelectedKeys), SelectedKeys, out var newSelectedKeys) && newSelectedKeys is not null)
            {
                _selectedKeys = newSelectedKeys;
                _menuItems.ForEach(x => x.UpdateStelected());
            }

            return base.SetParametersAsync(parameters);
        }

        internal void HideOverlay()
        {
            if (Overlay != null && AutoCloseDropdown)
            {
                _ = Overlay.Hide(true);
            }
        }

        internal void SelectItem(MenuItem item)
        {
            HideOverlay();

            if (item == null || item.IsSelected)
            {
                return;
            }

            var selectedKeys = Multiple ? _selectedKeys.ToList() : new List<string>();
            bool skipParentSelection = false;
            if (!Multiple)
            {
                foreach (MenuItem menuitem in _menuItems.Where(x => x != item))
                {
                    if (menuitem.Key == item.Key || (item.RouterLink != null && menuitem.RouterLink != null && menuitem.RouterLink.Equals(item.RouterLink)))
                    {
                        if (!menuitem.IsSelected) menuitem.Select();
                        selectedKeys.Add(menuitem.Key);
                    }
                    else if (menuitem.IsSelected || menuitem.FirstRun)
                    {
                        if (!menuitem.FirstRun)
                            skipParentSelection = item.ParentMenu?.Key == menuitem.ParentMenu?.Key;
                        menuitem.Deselect(skipParentSelection);
                    }
                }
            }

            if (!item.IsSelected)
            {
                item.Select(skipParentSelection);
            }
            selectedKeys.Add(item.Key);
            _selectedKeys = selectedKeys.Distinct().ToArray();

            StateHasChanged();

            if (SelectedKeysChanged.HasDelegate)
                SelectedKeysChanged.InvokeAsync(_selectedKeys);
        }

        internal void DeselectItem(MenuItem item)
        {
            _selectedKeys = _selectedKeys.Where(key => key != item.Key).ToArray();
            foreach (var current in _menuItems.Where(x => x.Key == item.Key && x.IsSelected))
                current.Deselect();
            StateHasChanged();
            _ = SelectedKeysChanged.InvokeAsync(_selectedKeys);
        }

        internal bool HasSelectionIn(SubMenu menu)
        {
            foreach (var item in _menuItems.Where(x => x.IsSelected))
                for (var parent = item.ParentMenu; parent != null; parent = parent.Parent)
                    if (parent == menu) return true;
            return false;
        }

        internal async Task NotifyItemClickAsync(MenuItem item, Microsoft.AspNetCore.Components.Web.MouseEventArgs args, bool wasSelected)
        {
            var selection = wasSelected ? OnDeselect : OnSelect;
            var changed = Selectable && wasSelected != item.IsSelected;
            if (!OnClick.HasDelegate && !(changed && selection.HasDelegate)) return;
            var info = new MenuSelectionEventArgs(item, _selectedKeys, args);
            await OnClick.InvokeAsync(info);
            if (changed) await selection.InvokeAsync(info);
        }

        internal void SelectSubmenu(SubMenu menu, bool isTitleClick = false)
        {
            if (menu == null)
            {
                return;
            }

            if (Accordion)
            {
                foreach (SubMenu item in _submenus.Where(x => x != menu && x != menu.Parent))
                {
                    item.Close();
                }
            }

            if (isTitleClick && menu.IsOpen)
            {
                menu.Close();
            }
            else
            {
                menu.Open();
            }

            if (OnSubmenuClicked.HasDelegate)
                OnSubmenuClicked.InvokeAsync(menu);

            var openKeys = _submenus.Where(x => x.IsOpen).Select(x => x.Key).Distinct().ToArray();
            HandleOpenChange(openKeys);

            StateHasChanged();
        }

        private void SetClass()
        {
            ClassMapper
                .Clear()
                .If($"{PrefixCls}-overflow", () => OverflowEnabled)
                .Add(PrefixCls)
                .Add($"{PrefixCls}-root")
                .If($"{PrefixCls}-horizontal", () => InternalMode == MenuMode.Horizontal)
                .If($"{PrefixCls}-vertical", () => InternalMode == MenuMode.Vertical)
                .If($"{PrefixCls}-inline", () => InternalMode == MenuMode.Inline)
                .If($"{PrefixCls}-dark", () => Theme == MenuTheme.Dark)
                .If($"{PrefixCls}-light", () => Theme == MenuTheme.Light)
                .If($"{PrefixCls}-inline-collapsed", () => _inlineCollapsed)
                .If($"{PrefixCls}-unselectable", () => !Selectable)
                .If($"{PrefixCls}-rtl", () => RTL)
                .Add($"{PrefixCls}-css-var")
                .If(DropdownMenuCssVarClass, () => !string.IsNullOrWhiteSpace(DropdownMenuCssVarClass));
        }

        internal string GetSemanticClass(string slot, string baseClass = null)
        {
            var result = baseClass;
            if (slot != "root" && DropdownClassNames != null && DropdownClassNames.TryGetValue(slot, out var dropdownClass)
                && !string.IsNullOrWhiteSpace(dropdownClass))
                result = string.IsNullOrWhiteSpace(result) ? dropdownClass : $"{result} {dropdownClass}";
            if (ClassNames != null && ClassNames.TryGetValue(slot, out var customClass)
                && !string.IsNullOrWhiteSpace(customClass))
                result = string.IsNullOrWhiteSpace(result) ? customClass : $"{result} {customClass}";
            return result;
        }

        internal string GetSemanticStyle(string slot, string baseStyle = null)
        {
            var result = baseStyle;
            if (slot != "root" && DropdownStyles != null && DropdownStyles.TryGetValue(slot, out var dropdownStyle)
                && !string.IsNullOrWhiteSpace(dropdownStyle))
                result = string.IsNullOrWhiteSpace(result) ? dropdownStyle : $"{result.TrimEnd(';')};{dropdownStyle}";
            if (Styles != null && Styles.TryGetValue(slot, out var semanticStyle)
                && !string.IsNullOrWhiteSpace(semanticStyle))
                result = string.IsNullOrWhiteSpace(result) ? semanticStyle : $"{result.TrimEnd(';')};{semanticStyle}";
            return result;
        }

        protected override void OnInitialized()
        {
            base.OnInitialized();

            if (Mode != MenuMode.Inline && _inlineCollapsed)
                throw new ArgumentException($"{nameof(Menu)} in the {Mode} mode cannot be {nameof(InlineCollapsed)}");

            InternalMode = Mode;
            InitialMode = Mode;
            if (SelectedKeys == null) _selectedKeys = DefaultSelectedKeys?.ToArray() ?? Array.Empty<string>();
            Parent?.AddMenu(this);

            if (!ControlledOpenKeys) OpenKeys = DefaultOpenKeys?.ToArray() ?? OpenKeys;

            SetClass();
        }

        internal void AddSubmenu(SubMenu menu)
        {
            _submenus.Add(menu);
        }

        internal void AddMenuItem(MenuItem item)
        {
            _menuItems.Add(item);
            RememberMenuPath(item);
            MenusService.SetMenuItem(item);
        }

        internal void RemoveSubmenu(SubMenu menu)
        {
            _submenus.Remove(menu);
        }

        internal void RemoveMenuItem(MenuItem item)
        {
            _menuItems.Remove(item);
            MenusService.RemoveMenuItem(item);
        }

        internal void CollapseUpdated(bool collapsed)
        {
            _inlineCollapsed = collapsed;

            UpdateMode();
        }

        private void UpdateMode()
        {
            if (_inlineCollapsed)
            {
                InternalMode = MenuMode.Vertical;
                foreach (SubMenu item in _submenus)
                {
                    item.Close();
                }
            }
            else
            {
                InternalMode = Mode;
            }

            StateHasChanged();
        }

        internal void PopupVisibilityChanged(SubMenu menu, bool visible)
        {
            if (menu.IsOverflowIndicator || OpenKeys.Contains(menu.Key) == visible) return;
            HandleOpenChange(visible ? OpenKeys.Append(menu.Key).ToArray() : OpenKeys.Where(k => k != menu.Key).ToArray());
        }

        private void HandleOpenChange(string[] openKeys)
        {
            if (!ControlledOpenKeys) _openKeys = openKeys;
            else HandleOpenKeySet();

            if (OnOpenChange.HasDelegate)
                OnOpenChange.InvokeAsync(openKeys);

            if (OpenKeysChanged.HasDelegate)
                OpenKeysChanged.InvokeAsync(openKeys);
        }

        private void HandleOpenKeySet()
        {
            foreach (SubMenu item in _submenus.Where(x => x.Key.IsIn(this.OpenKeys)))
            {
                item.Open();
            }

            foreach (SubMenu item in _submenus.Where(x => !x.Key.IsIn(this.OpenKeys)))
            {
                item.Close();
            }

            StateHasChanged();
        }

        internal void MarkStateHasChanged()
        {
            if (!IsDisposed)
            {
                StateHasChanged();
            }
        }

        internal bool SelectedKey(string key)
        {
            return _selectedKeys.Contains(key);
        }
    }
}
