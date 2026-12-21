// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

#region using block

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using AntDesign.Core.Documentation;
using AntDesign.Core.Extensions;
using AntDesign.Core.Helpers.MemberPath;
using AntDesign.Internal;
using AntDesign.Select;
using AntDesign.Select.Internal;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using OneOf;

#endregion using block

namespace AntDesign
{
#if NET6_0_OR_GREATER
    [CascadingTypeParameter(nameof(TItem))]
    [CascadingTypeParameter(nameof(TItemValue))]
#endif
    public abstract partial class SelectBase<TItemValue, TItem> : AntInputComponentBase<TItemValue>, IEqualityComparer<TItem>
    {
        /// <summary>Whether the select control is disabled.</summary>
        [Parameter]
        public override bool Disabled { get => base.Disabled; set => base.Disabled = value; }

        protected virtual string DefaultWidth => string.Empty;
        protected virtual string ImmediatePopupWidthMode => string.Empty;
        protected virtual string ImmediatePopupWidth => string.Empty;
        protected virtual string ImmediatePopupMaxWidth => string.Empty;
        protected virtual bool UseChildContentAsTrigger => true;

        [CascadingParameter]
        protected ConfigProvider ParentConfigProvider { get; set; }

        protected bool ResolvedPopupMatchSelectWidth => ParentConfigProvider?.ResolvedPopupMatchSelectWidth ?? true;

        private TriggerBoundaryAdjustMode _boundaryAdjustMode = TriggerBoundaryAdjustMode.InView;
        private bool _hasBoundaryAdjustMode;
        protected TriggerBoundaryAdjustMode ResolvedBoundaryAdjustMode => _hasBoundaryAdjustMode
            ? _boundaryAdjustMode
            : ParentConfigProvider?.ResolvedPopupOverflowBoundaryAdjustMode ?? _boundaryAdjustMode;

        protected virtual string RenderEmptyComponentName => "Select";

        protected RenderFragment GetRenderEmpty(string componentName = null) => ParentConfigProvider?.ResolvedRenderEmpty?.Invoke(componentName ?? RenderEmptyComponentName);

        /// <summary>
        /// CSS scope classes applied to a custom trigger so its component tokens
        /// are available to portaled overlays.
        /// </summary>
        protected virtual string TriggerClassName => string.Empty;
        protected bool TypeDefaultExistsAsSelectOption { get; set; } = false; //this is to indicate that value was set outside - basically to monitor for scenario when Value is set to default(Value)
        private SelectOptionItem<TItemValue, TItem> _selectOptionEqualToTypeDefault;
        private SelectOptionItem<TItemValue, TItem> _activeOption;

        private bool _waittingFocus;

        protected OverlayTrigger _dropDown;

        internal ElementReference _dropDownRef;

        internal ElementReference _inputRef;
        protected bool _isInitialized;

        protected bool IsRTLDirection => string.IsNullOrWhiteSpace(Direction)
            ? RTL
            : string.Equals(Direction, "rtl", StringComparison.OrdinalIgnoreCase);

        protected bool _isPrimitive;

        protected virtual bool IsSelectFixed() => true;

        /// <summary>
        ///     How long (number of characters) a tag will be.
        ///     Only for Mode = "multiple" or Mode = "tags"
        /// </summary>
        /// <value>
        ///     The maximum length of the tag text.
        /// </value>
        private OneOf<int, ResponsiveTag> _maxTagCount;

        protected int _maxTagCountAsInt;
        protected string _prevSearchValue = string.Empty;

        protected virtual bool ShouldAutoClearSearchValue => AutoClearSearchValue;
        internal virtual RenderFragment SearchIconContent => null;
        internal virtual Func<SelectOptionItem<TItemValue, TItem>, SelectOptionItem<TItemValue, TItem>, string, int> SearchFilterSort => FilterSort;
        protected string _searchValue = string.Empty;

        protected SelectContent<TItemValue, TItem> _selectContent;

        /// <summary>
        /// Request the Select component to refresh its selected-item display.
        /// This is intended to be used by child components (e.g. SelectOption) when
        /// their label template changes at runtime. Internal visibility keeps this
        /// callable within the assembly without exposing it publicly.
        /// </summary>
        internal void RequestSelectedDisplayRefresh()
        {
            // Use InvokeAsync to ensure this runs on the renderer synchronization context.
            _ = InvokeAsync(() => StateHasChanged());
        }

        protected TItemValue[] _selectedValues;

        protected Func<TItem, string> _getLabel;
        protected Action<TItem, string> _setLabel;

        protected Func<TItem, TItemValue> _getValue;
        protected Action<TItem, TItemValue> _setValue;


        private string _labelName;
        private string _valueName;

        internal RenderFragment FeedbackIcon => FormItem?.FeedbackIcon;

        internal ClassMapper CurrentClassMapper => ClassMapper;

        internal string ListboxId => $"{Id}_list";
        internal virtual bool UsesVirtualAccessibility => false;
        internal virtual bool UsesVirtualWindow => false;
        internal string GetOptionId(Guid optionId) => $"{ListboxId}_{optionId:N}";
        internal string ActiveOptionId => ActiveOption is { IsHidden: false, IsDisabled: false }
            ? GetOptionId(ActiveOption.InternalId) : null;

        // The dropdown is rendered outside the Select root element. Give it the
        // Select CSS-variable scope so the v6 popup and option tokens are available
        // when the React-compatible styles are resolved.
        protected virtual string OverlayClassName => string.Join(" ", new[]
        {
            "ant-select-css-var",
            GetSemanticClass("popup.root"),
            PopupClassName,
            DropdownClassName
        }.Where(value => !string.IsNullOrWhiteSpace(value)));

        /// <summary>Additional class applied to the Select root element.</summary>
        [Parameter]
        public string RootClassName { get; set; }

        /// <summary>Overrides the inherited text direction for this Select. Supports <c>ltr</c> and <c>rtl</c>.</summary>
        [Parameter]
        public string Direction { get; set; }

        /// <summary>Accessible label applied to the Select input.</summary>
        [Parameter]
        public string AriaLabel { get; set; }

        /// <summary>Tab order for the Select search input.</summary>
        [Parameter]
        public int? TabIndex { get; set; }

        /// <summary>Maximum number of characters accepted by the Select search input.</summary>
        [Parameter]
        public int? MaxLength { get; set; }

        /// <summary>Callback invoked when the Select root receives a mouse down event.</summary>
        [Parameter]
        public EventCallback<MouseEventArgs> OnMouseDown { get; set; }

        /// <summary>Callback invoked when the Select root is clicked.</summary>
        [Parameter]
        public EventCallback<MouseEventArgs> OnClick { get; set; }

        /// <summary>Title text for the selected value container.</summary>
        [Parameter]
        public string SelectionTitle { get; set; }

        /// <summary>Remove the popup after its close transition completes.</summary>
        [Parameter]
        public bool DestroyPopupOnHidden { get; set; }

        /// <summary>Additional class applied to the popup. React-compatible name.</summary>
        [Parameter]
        public string PopupClassName { get; set; }

        /// <summary>Legacy name for <see cref="PopupClassName"/>.</summary>
        [Parameter]
        public string DropdownClassName { get; set; }

        /// <summary>Custom inline style for the popup. React-compatible legacy name.</summary>
        [Parameter]
        public string DropdownStyle
        {
            get => _dropdownStyle;
            set => _dropdownStyle = value ?? string.Empty;
        }

        /// <summary>Search input debounce interval in milliseconds. React-compatible name.</summary>
        [Parameter]
        public int DebounceTimeout
        {
            get => SearchDebounceMilliseconds;
            set => SearchDebounceMilliseconds = Math.Max(0, value);
        }

        /// <summary>Custom loading indicator rendered in place of the default loading icon.</summary>
        [Parameter]
        public RenderFragment LoadingIcon { get; set; }

        internal string GetRootClass(string baseClass) => string.Join(" ", new[]
        {
            baseClass,
            RootClassName
        }.Where(value => !string.IsNullOrWhiteSpace(value)));

        /// <summary>
        /// CSS classes for semantic parts of the selector. Nested popup slots use dotted keys such as <c>popup.root</c>.
        /// </summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> ClassNames { get; set; }

        internal virtual IReadOnlyDictionary<string, string> ResolvedClassNames => ClassNames;

        /// <summary>
        /// Inline CSS for semantic parts of the selector. Nested popup slots use dotted keys such as <c>popup.root</c>.
        /// </summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> Styles { get; set; }

        internal virtual IReadOnlyDictionary<string, string> ResolvedStyles => Styles;

        internal string GetSemanticClass(string slot, string baseClass = null)
        {
            var classNames = ResolvedClassNames;
            if (classNames == null || !classNames.TryGetValue(slot, out var customClass) || string.IsNullOrWhiteSpace(customClass))
            {
                return baseClass;
            }

            return string.IsNullOrWhiteSpace(baseClass) ? customClass : $"{baseClass} {customClass}";
        }

        internal string GetSemanticStyle(string slot, string baseStyle = null)
        {
            var styles = ResolvedStyles;
            if (styles == null || !styles.TryGetValue(slot, out var semanticStyle) || string.IsNullOrWhiteSpace(semanticStyle))
            {
                return string.IsNullOrWhiteSpace(baseStyle) ? null : baseStyle;
            }

            if (string.IsNullOrWhiteSpace(baseStyle))
            {
                return semanticStyle;
            }

            return $"{baseStyle.Trim().TrimEnd(';')}; {semanticStyle}";
        }

        /// <summary>
        /// Overlay adjustment strategy (when for example browser resize is happening)
        /// </summary>
        [Parameter]
        public TriggerBoundaryAdjustMode BoundaryAdjustMode
        {
            get => _boundaryAdjustMode;
            set { _boundaryAdjustMode = value; _hasBoundaryAdjustMode = true; }
        }

        /// <summary>
        /// The autocomplete attribute applied to the Select input.
        /// </summary>
        [PublicApi("6.7.0")]
        [Parameter]
        public string AutoComplete { get; set; } = "new-password";

        /// <summary>
        /// Show clear button. Has no effect if <see cref="AntInputComponentBase{TValue}.Value"/> type default
        /// is also in the list of <see cref="SelectOption{TItemValue, TItem}"/>,
        /// unless used with <see cref="ValueOnClear"/>.
        /// </summary>
        [Parameter]
        public object AllowClear { get; set; }

        private AllowClearConfig AllowClearOptions => AllowClear as AllowClearConfig;

        internal bool IsAllowClearEnabled => AllowClear switch
        {
            bool enabled => enabled,
            AllowClearConfig options => options.Disabled != true,
            _ => false
        };

        internal RenderFragment EffectiveClearIcon => ClearIcon
            ?? AllowClearOptions?.ClearIcon;

        internal string EffectiveClearLabel => AllowClearOptions?.Label ?? "Clear";

        internal int? EffectiveClearTabIndex => AllowClearOptions?.TabIndex;

        /// <summary>
        /// Custom icon displayed by the clear button when <see cref="AllowClear"/> is enabled.
        /// React's <c>allowClear.clearIcon</c> option is exposed as a separate RenderFragment.
        /// </summary>
        [Parameter]
        public RenderFragment ClearIcon { get; set; }

        /// <summary>
        /// Whether the current search will be cleared on selecting an item.
        /// </summary>
        [Parameter]
        public bool AutoClearSearchValue { get; set; } = true;

        /// <summary>
        /// The controlled search text displayed by the Select.
        /// </summary>
        [Parameter]
        public string SearchValue { get; set; }

        /// <summary>
        /// Callback invoked when the search text changes. Supports two-way binding with <c>@bind-SearchValue</c>.
        /// </summary>
        [Parameter]
        public EventCallback<string> SearchValueChanged { get; set; }

        /// <summary>
        /// <summary>
        /// Set mode of Select - default | multiple | tags
        /// </summary>
        [Parameter]
        public SelectMode Mode { get; set; } = SelectMode.Default;

        /// <summary>
        /// The maximum number of items that can be selected in multiple or tags mode.
        /// </summary>
        [Parameter]
        public int? MaxCount { get; set; }

        /// <summary>
        /// Enables search as an opt-in for single mode. Multiple and tags modes are searchable by default,
        /// matching Ant Design v6.
        /// </summary>
        [Parameter]
        public bool EnableSearch { get; set; }

        /// <summary>
        /// Delays the processing of the search input event until the user has stopped
        /// typing for a predetermined amount of time. Default to 250ms.
        /// </summary>
        [Parameter]
        public int SearchDebounceMilliseconds { get; set; } = 250;

        /// <summary>
        /// Show loading indicator. You have to write the loading logic on your own.
        /// </summary>
        [Parameter]
        public bool Loading { get; set; }

        /// <summary>
        /// Whether the dropdown is open on the first render. Use <see cref="Open"/> to control it.
        /// </summary>
        [Parameter]
        public bool DefaultOpen { get; set; }

        /// <summary>
        /// Actions that open the dropdown. Supported values are <c>click</c> and <c>focus</c>;
        /// defaults to click when no action is specified.
        /// </summary>
        [Parameter]
        public string[] ShowAction { get; set; } = new[] { "click" };

        protected Trigger[] ShowActionTriggers
        {
            get
            {
                // A controlled closed Select must not respond to its native
                // trigger actions. Consumers such as Suggestion own the popup.
                if (Open == false)
                {
                    return new[] { Trigger.None };
                }

                var actions = (ShowAction ?? Array.Empty<string>())
                    .Where(action => !string.IsNullOrWhiteSpace(action))
                    .Select(action => action.Trim().ToLowerInvariant())
                    .Distinct(StringComparer.Ordinal)
                    .Select(action => action switch
                    {
                        "click" => Trigger.Click,
                        "focus" => Trigger.Focus,
                        _ => (Trigger?)null
                    })
                    .Where(trigger => trigger.HasValue)
                    .Select(trigger => trigger.Value)
                    .ToArray();
                return actions.Length == 0 ? new[] { Trigger.None } : actions;
            }
        }

        /// <summary>
        /// Controlled open state of dropdown.
        /// </summary>
        [Parameter]
        public bool? Open { get; set; }

        protected bool _isDropdownVisible;

        protected bool DropdownVisible => Open ?? (!OpenChanged.HasDelegate && _isDropdownVisible);
        // A read-only Open=true has no owner to accept a close request.
        // DefaultOpen and two-way bindings still respond to outside clicks.
        protected bool KeepDropdownOpen => Open == true && !OpenChanged.HasDelegate && !OnOpenChange.HasDelegate;

        /// <summary>
        /// Callback function that is called when open state changes.
        /// </summary>
        [Parameter] public EventCallback<bool> OpenChanged { get; set; }

        /// <summary>
        /// Callback invoked when the dropdown open state changes.
        /// </summary>
        [Parameter] public EventCallback<bool> OnOpenChange { get; set; }

        /// <summary>
        /// Placeholder of select.
        /// </summary>
        [Parameter]
        public string Placeholder { get; set; }

        /// <summary>
        /// Called when the Select input receives focus.
        /// </summary>
        [Parameter]
        public EventCallback<FocusEventArgs> OnFocus { get; set; }

        /// <summary>
        /// Called when the Select input loses focus.
        /// </summary>
        [Parameter]
        public EventCallback<FocusEventArgs> OnBlur { get; set; }

        /// <summary>
        /// Callback invoked when a key is pressed while the Select input is focused.
        /// </summary>
        [Parameter]
        public EventCallback<KeyboardEventArgs> OnInputKeyDown { get; set; }

        /// <summary>
        /// Callback invoked when the option popup is scrolled.
        /// </summary>
        [Parameter]
        public EventCallback<EventArgs> OnPopupScroll { get; set; }

        /// <summary>
        /// Auto focus.
        /// </summary>
        [Parameter] public bool AutoFocus { get; set; }

        /// <summary>
        /// The name of the property to be used as a group indicator.
        /// If the value is set, the entries are displayed in groups.
        /// Use additional SortByGroup and SortByLabel.
        /// </summary>
        [Parameter]
        public SortDirection SortByGroup { get; set; } = SortDirection.None;

        /// <summary>
        /// Sort items by label value. None | Ascending | Descending
        /// </summary>
        [Parameter]
        public SortDirection SortByLabel { get; set; } = SortDirection.None;

        /// <summary>
        /// Sorts filtered options. The third argument is the current search text.
        /// </summary>
        [Parameter]
        public Func<SelectOptionItem<TItemValue, TItem>, SelectOptionItem<TItemValue, TItem>, string, int> FilterSort { get; set; }

        /// <summary>
        /// Hides the selected items when they are selected.
        /// </summary>
        [Parameter]
        public bool HideSelected { get; set; }

        /// <summary>
        /// Used for the two-way binding.
        /// </summary>
        [Parameter]
        public override EventCallback<TItemValue> ValueChanged { get; set; }

        /// <summary>
        /// Used for the two-way binding.
        /// </summary>
        [Parameter]
        public EventCallback<IEnumerable<TItemValue>> ValuesChanged { get; set; }

        /// <summary>
        /// The custom suffix icon.
        /// </summary>
        [Parameter]
        public RenderFragment SuffixIcon { get; set; }

        /// <summary>
        /// Custom suffix content. React-compatible name for <see cref="SuffixIcon"/>.
        /// </summary>
        [PublicApi("6.7.0")]
        [Parameter]
        public RenderFragment Suffix
        {
            get => SuffixIcon;
            set => SuffixIcon = value;
        }

        /// <summary>
        /// The custom prefix icon.
        /// </summary>
        [Parameter]
        public RenderFragment PrefixIcon { get; set; }

        /// <summary>
        /// The custom prefix content. React-compatible name for <see cref="PrefixIcon"/>.
        /// </summary>
        [Parameter]
        public RenderFragment Prefix
        {
            get => PrefixIcon;
            set => PrefixIcon = value;
        }

        /// <summary>
        /// The custom icon used to remove a selected tag.
        /// </summary>
        [Parameter]
        public RenderFragment RemoveIcon { get; set; }

        /// <summary>
        /// The custom icon shown for selected options in multiple or tags mode.
        /// </summary>
        [Parameter]
        public RenderFragment MenuItemSelectedIcon { get; set; }

        /// <summary>
        /// The accesskey global attribute.
        /// </summary>
        [Parameter] public string AccessKey { get; set; }

        protected IEnumerable<TItemValue> _defaultValues;
        protected bool _defaultValuesHasItems;

        /// <summary>
        /// Used when Mode =  multiple | tags - The values are used during initialization and when pressing the Reset button within Forms.
        /// </summary>
        [Parameter]
        public IEnumerable<TItemValue> DefaultValues
        {
            get => _defaultValues;
            set
            {
                if (value != null && _defaultValues != null)
                {
                    var hasChanged = !value.SequenceEqual(_defaultValues);

                    if (!hasChanged)
                        return;

                    _defaultValuesHasItems = value.Any();
                    _defaultValues = value;
                }
                else if (value != null && _defaultValues == null)
                {
                    _defaultValuesHasItems = value.Any();
                    _defaultValues = value;
                }
                else if (value == null && _defaultValues != null)
                {
                    _defaultValuesHasItems = false;
                    _defaultValues = default;
                }
            }
        }

        /// <summary>
        /// Called when the user clears the selection.
        /// </summary>
        [Parameter]
        public EventCallback OnClearSelected { get; set; }

        /// <summary>
        /// React-compatible callback invoked when the user clears the selection.
        /// </summary>
        [Parameter]
        public EventCallback OnClear { get; set; }

        protected virtual RenderFragment TriggerContent { get; }

        /// <summary>
        /// ChildElement with ElementReference set to avoid wrapping div.
        /// </summary>
        [Parameter]
        [PublicApi("1.2.0")]
        public RenderFragment<ForwardRef> Unbound { get; set; }


        // Only the multiple/tag layout renders the overflow measurement refs.
        private bool _responsiveTags;
        internal bool IsResponsive
        {
            get => Mode != SelectMode.Default && _responsiveTags;
            set => _responsiveTags = value;
        }

        internal List<SelectOptionItem<TItemValue, TItem>> SelectOptionItems { get; } = new();
        internal NullKeyDictionary<TItemValue, SelectOptionItem<TItemValue, TItem>> SelectedOptionItems { get; } = new();

        private List<SelectOptionItem<TItemValue, TItem>> _cachedOrderedSelectedItems = null;

        internal virtual List<SelectOptionItem<TItemValue, TItem>> GetOrderedSelectedItems()
        {
            // Single selection is initialized by child SelectOption components after the
            // Select first renders. Do not cache an empty result before those children have
            // applied the selected state, otherwise the trigger remains visually blank.
            if (Mode == SelectMode.Default)
            {
                var selectedItem = SelectOptionItems.FirstOrDefault(item => item.IsSelected);
                if (selectedItem == null && HasValue)
                {
                    selectedItem = SelectOptionItems.FirstOrDefault(item =>
                        EqualityComparer<TItemValue>.Default.Equals(item.Value, Value));
                }

                return selectedItem == null ? [] : [selectedItem];
            }

            if (_cachedOrderedSelectedItems != null) return _cachedOrderedSelectedItems;
            _cachedOrderedSelectedItems = [];
            if (SelectedOptionItems.Count > 0 && _selectedValues != null)
            {
                foreach (var selectedValue in _selectedValues)
                {
                    if (SelectedOptionItems.TryGetValue(selectedValue, out var item))
                    {
                        _cachedOrderedSelectedItems.Add(item);
                    }
                }
            }
            return _cachedOrderedSelectedItems;
        }

        /// <summary>
        /// Called when the selected item changes.
        /// </summary>
        [Parameter]
        public EventCallback<TItem> OnSelectedItemChanged { get; set; }

        /// <summary>
        /// Called when the selected items changes.
        /// </summary>
        [Parameter]
        public EventCallback<IEnumerable<TItem>> OnSelectedItemsChanged { get; set; }

        /// <summary>
        /// React-compatible callback invoked when an option is selected.
        /// </summary>
        [Parameter]
        public EventCallback<SelectOptionItem<TItemValue, TItem>> OnSelect { get; set; }

        /// <summary>
        /// React-compatible callback invoked when an option is deselected in multiple or tags mode.
        /// </summary>
        [Parameter]
        public EventCallback<SelectOptionItem<TItemValue, TItem>> OnDeselect { get; set; }

        /// <summary>
        /// React-compatible callback invoked when the active option changes while the popup is open.
        /// </summary>
        [Parameter]
        public EventCallback<TItemValue> OnActive { get; set; }

        /// <summary>
        ///     Currently active (highlighted) option.
        ///     It does not have to be equal to selected option.
        /// </summary>
        internal SelectOptionItem<TItemValue, TItem> ActiveOption
        {
            get => _activeOption;
            set
            {
                if (_activeOption != value)
                {
                    if (_activeOption != null && _activeOption.IsActive)
                    {
                        _activeOption.IsActive = false;
                    }

                    _activeOption = value;
                    if (_activeOption != null && !_activeOption.IsActive)
                    {
                        _activeOption.IsActive = true;
                    }
                    if (DropdownVisible && _activeOption != null && OnActive.HasDelegate)
                    {
                        _ = InvokeAsync(() => OnActive.InvokeAsync(_activeOption.Value));
                    }
                    _selectContent?.RefreshActiveDescendant();
                    if (UsesVirtualAccessibility)
                        _dropDown?.GetOverlayComponent()?.RefreshComponentState();
                }
            }
        }

        /// <summary>
        /// Get or set the selected values.
        /// </summary>
        [Parameter]
        public virtual IEnumerable<TItemValue> Values
        {
            get => _selectedValues;
            set
            {
                if (value != null)
                {
                    if (_selectedValues != null)
                    {
                        var hasChanged = !value.SequenceEqual(_selectedValues);

                        if (!hasChanged)
                        {
                            return;
                        }

                        _selectedValues = value.ToArray();
                        _ = OnValuesChangeAsync(value);
                    }
                    else
                    {
                        _selectedValues = value.ToArray();

                        _ = OnValuesChangeAsync(value);
                    }
                }
                else
                {
                    // value is null
                    if (_selectedValues != null)
                    {
                        _selectedValues = null;

                        _ = OnValuesChangeAsync(null);
                    }
                    else
                    {
                        // Don't notify that the field changed (as both values are null)
                        return;
                    }
                }

                if (_isNotifyFieldChanged && Form?.ValidateOnChange == true && FieldIdentifier is { Model: not null, FieldName: not null })
                {
                    EditContext?.NotifyFieldChanged(FieldIdentifier);
                }
            }
        }

        /// <summary>
        ///     Converts custom tag (a string) to TItemValue type.
        /// </summary>
        [Parameter]
        public Func<string, TItemValue> CustomTagLabelToValue { get; set; }

        /// <summary>
        ///     Determines if SelectOptions has any selected items
        /// </summary>
        /// <returns>true if SelectOptions has any selected Items, otherwise false</returns>
        internal virtual bool HasValue => SelectOptionItems.Any(x => x.IsSelected);

        internal virtual bool HasValueOrUnmatched => HasValue
            || (Mode == SelectMode.Default
                && CurrentValue is string value
                && !string.IsNullOrEmpty(value)
                && !SelectOptionItems.Any(item => EqualityComparer<TItemValue>.Default.Equals(item.Value, CurrentValue)));

        internal virtual string GetSelectedItemLabel(SelectOptionItem<TItemValue, TItem> option)
        {
            if (!string.IsNullOrEmpty(option.Label))
            {
                return option.Label;
            }

            if (!string.IsNullOrEmpty(option.ChildComponent?.InternalLabel))
            {
                return option.ChildComponent.InternalLabel;
            }

            return option.Value?.ToString() ?? string.Empty;
        }

        /// <summary>
        ///     Returns whether the user can input a pattern to search matched items
        /// </summary>
        /// <returns>true if search is enabled</returns>
        internal virtual bool? SearchEnabledOverride => null;
        internal bool IsSearchEnabled => SearchEnabledOverride ?? (EnableSearch || Mode != SelectMode.Default);

        /// <summary>
        ///     Sorted list of SelectOptionItems
        /// </summary>
        protected internal IEnumerable<SelectOptionItem<TItemValue, TItem>> SortedSelectOptionItems
        {
            get
            {
                var selectOption = SelectOptionItems;
                IEnumerable<SelectOptionItem<TItemValue, TItem>> sortedOptions = selectOption;

                var filterSort = SearchFilterSort;
                if (filterSort != null && !string.IsNullOrEmpty(_searchValue))
                {
                    sortedOptions = selectOption.OrderBy(option => option, Comparer<SelectOptionItem<TItemValue, TItem>>.Create(
                        (left, right) => filterSort(left, right, _searchValue)));
                }
                else if (SortByGroup == SortDirection.Ascending && SortByLabel == SortDirection.None)
                {
                    sortedOptions = selectOption.OrderBy(g => g.GroupName);
                }
                else if (SortByGroup == SortDirection.Descending && SortByLabel == SortDirection.None)
                {
                    sortedOptions = selectOption.OrderByDescending(g => g.GroupName);
                }
                else if (SortByGroup == SortDirection.None && SortByLabel == SortDirection.Ascending)
                {
                    sortedOptions = selectOption.OrderBy(l => l.Label);
                }
                else if (SortByGroup == SortDirection.None && SortByLabel == SortDirection.Descending)
                {
                    sortedOptions = selectOption.OrderByDescending(l => l.Label);
                }
                else if (SortByGroup == SortDirection.Ascending && SortByLabel == SortDirection.Ascending)
                {
                    sortedOptions = selectOption.OrderBy(g => g.GroupName).ThenBy(l => l.Label);
                }
                else if (SortByGroup == SortDirection.Ascending && SortByLabel == SortDirection.Descending)
                {
                    sortedOptions = selectOption.OrderBy(g => g.GroupName).OrderByDescending(l => l.Label);
                }
                else if (SortByGroup == SortDirection.Descending && SortByLabel == SortDirection.Ascending)
                {
                    sortedOptions = selectOption.OrderByDescending(g => g.GroupName).ThenBy(l => l.Label);
                }
                else if (SortByGroup == SortDirection.Descending && SortByLabel == SortDirection.Descending)
                {
                    sortedOptions = selectOption.OrderByDescending(g => g.GroupName).OrderByDescending(l => l.Label);
                }

                return SetOptionRenderIndexes(sortedOptions);
            }
        }

        private static IEnumerable<SelectOptionItem<TItemValue, TItem>> SetOptionRenderIndexes(
            IEnumerable<SelectOptionItem<TItemValue, TItem>> options)
        {
            var index = 0;
            foreach (var option in options)
            {
                option.RenderIndex = option.IsHidden ? -1 : index++;
                yield return option;
            }
        }

        internal List<SelectOptionItem<TItemValue, TItem>> AddedTags { get; } = new();

        internal SelectOptionItem<TItemValue, TItem> CustomTagSelectOptionItem { get; set; }

        internal bool Focused { get; set; }
        internal bool HasTagCount { get; set; }

        internal virtual bool HasSelectOptions => false;

        /// <summary>
        /// How long (number of characters) a tag will be.
        /// Only for Mode = "multiple" or Mode = "tags"
        /// </summary>
        /// <value>
        /// The maximum length of the tag text.
        /// </value>
        [Parameter]
        public int MaxTagTextLength { get; set; }

        /// <summary>
        /// Whether to embed label in value, turn the format of value from TItemValue to string (JSON)
        /// e.g. { "value": TItemValue, "label": "Label value" }
        /// </summary>
        [Parameter]
        public bool LabelInValue { get; set; }

        /// <summary>
        ///     Max tag count to show. responsive will cost render performance.
        /// </summary>
        [Parameter]
        public OneOf<int, ResponsiveTag> MaxTagCount
        {
            get => _maxTagCount;
            set
            {
                _maxTagCount = value;

                value.Switch(intValue =>
                {
                    IsResponsive = false;
                    HasTagCount = intValue > 0;
                    _maxTagCountAsInt = intValue;
                }, enumValue =>
                {
                    IsResponsive = enumValue == ResponsiveTag.Responsive;
                    HasTagCount = false;
                });
            }
        }

        protected bool _hasValueOnClear;
        private TItemValue _valueOnClear;

        /// <summary>
        /// When Clear button is pressed, Value will be set to
        /// whatever is set in ValueOnClear
        /// </summary>
        [Parameter]
        public TItemValue ValueOnClear
        {
            get => _valueOnClear;
            set
            {
                _hasValueOnClear = true;
                _valueOnClear = value;
            }
        }

        /// <summary>
        /// Specifies the label property in the option object. If use this property, should not use <see cref="LabelName"/>
        /// </summary>
        [Parameter] public Func<TItem, string> ItemLabel { get => _getLabel; set => _getLabel = value; }

        /// <summary>
        /// Specifies the value property in the option object. If use this property, should not use <see cref="ValueName"/>
        /// </summary>
        [Parameter] public Func<TItem, TItemValue> ItemValue { get => _getValue; set => _getValue = value; }

        /// <summary>
        /// The name of the property to be used for the label.
        /// </summary>
        [Parameter]
        public string LabelName
        {
            get => _labelName;
            set
            {
                _getLabel = string.IsNullOrWhiteSpace(value) ? null : PathHelper.GetDelegate<TItem, string>(value);
                if (Mode == SelectMode.Tags)
                {
                    _setLabel = string.IsNullOrWhiteSpace(value) ? null : PathHelper.SetDelegate<TItem, string>(value);
                }
                _labelName = value;
            }
        }

        /// <summary>
        /// Legacy React-compatible alias for <see cref="LabelName"/>.
        /// </summary>
        [Obsolete("Use LabelName instead.")]
        [Parameter]
        public string OptionLabelProp
        {
            get => LabelName;
            set => LabelName = value;
        }

        /// <summary>
        /// The name of the property to be used for the value.
        /// </summary>
        [Parameter]
        public string ValueName
        {
            get => _valueName;
            set
            {
                _getValue = string.IsNullOrWhiteSpace(value) ? null : PathHelper.GetDelegate<TItem, TItemValue>(value);
                _setValue = string.IsNullOrWhiteSpace(value) ? null : PathHelper.SetDelegate<TItem, TItemValue>(value);
                _valueName = value;
            }
        }

        /// <summary>
        ///     Returns a true/false if the placeholder should be displayed or not.
        /// </summary>
        /// <returns>true if SelectOptions has no values and the searchValue is empty; otherwise false </returns>
        //protected bool ShowPlaceholder => !HasValue && string.IsNullOrEmpty(_searchValue);

        /// <summary>
        ///     The Method is called every time if the value of the @bind-Values was changed by the two-way binding.
        /// </summary>
        protected async Task OnValuesChangeAsync(IEnumerable<TItemValue> values)
        {
            if (!_isInitialized) // This is important because otherwise the initial value is overwritten by the EventCallback of ValueChanged and would be NULL.
            {
                return;
            }

            if (values == null)
            {
                await ValuesChanged.InvokeAsync(default);
                await OnSelectedItemsChanged.InvokeAsync(default);
                return;
            }
            // Removing the last user-created tag also removes the final option.
            // Still publish the empty selection to both bindings in that case.
            if (!SelectOptionItems.Any() && values.Any())
            {
                return;
            }
            _cachedOrderedSelectedItems = null;
            EvaluateValuesChangedOutsideComponent(values);

            if (ValuesChanged.HasDelegate)
                await ValuesChanged.InvokeAsync(Values);
            var orderedSelectedItems = GetOrderedSelectedItems();
            if (OnSelectedItemsChanged.HasDelegate)
                await OnSelectedItemsChanged.InvokeAsync(orderedSelectedItems.Select(s => s.Item));

            if (_dropDown != null && _dropDown.IsOverlayShow())
            {
                //A delay forces a refresh better than StateHasChanged().
                //For example when a tag is added that is causing SelectContent to grow,
                //this Task.Delay will actually allow to reposition the Overlay to match
                //new size of SelectContent.
                await Task.Delay(1);
                await UpdateOverlayPositionAsync();
            }
        }

        /// <summary>
        ///     When bind-Values is changed outside of the component, then component
        ///     selected items have to be reselected according to new values passed.
        ///     TODO: (Perf) Consider using hash to identify if the passed values are different from currently selected.
        /// </summary>
        /// <param name="values">The values that need to be selected.</param>
        private void EvaluateValuesChangedOutsideComponent(IEnumerable<TItemValue> values)
        {
            var newSelectedItems = new List<TItem>();
            var deselectList = SelectedOptionItems.ToDictionary(item => item.Key, item => item.Value);
            foreach (var value in values.ToList())
            {
                SelectOptionItem<TItemValue, TItem> result;
                if (Mode == SelectMode.Multiple)
                {
                    result = SelectOptionItems.FirstOrDefault(x =>
                        !x.IsSelected && EqualityComparer<TItemValue>.Default.Equals(x.Value, value));
                    if (result != null && !result.IsDisabled)
                    {
                        result.IsSelected = true;
                        SelectedOptionItems.Add(result.Value, result);
                    }

                    deselectList.Remove(value);
                }
                else
                {
                    result = SelectOptionItems.FirstOrDefault(x =>
                        EqualityComparer<TItemValue>.Default.Equals(x.Value, value));
                    if (result is null) //tag delivered from outside, needs to be added to the list of options
                    {
                        result = CreateSelectOptionItem(value.ToString(), true);
                        result.IsSelected = true;
                        AddedTags.Add(result);
                        SelectOptionItems.Add(result);
                        AddEqualityToNoValue(result);
                        SelectedOptionItems.Add(result.Value, result);
                    }
                    else if (result != null && !result.IsSelected && !result.IsDisabled)
                    {
                        result.IsSelected = true;
                        SelectedOptionItems.Add(result.Value, result);
                    }

                    deselectList.Remove(value);
                }
            }

            if (deselectList.Count > 0)
            {
                foreach (var item in deselectList)
                {
                    item.Value.IsSelected = false;
                    SelectedOptionItems.Remove(item.Key);
                    RemoveEqualityToNoValue(item.Value);
                    if (item.Value.IsAddedTag)
                    {
                        SelectOptionItems.Remove(item.Value);
                        AddedTags.Remove(item.Value);
                    }
                }
            }
        }

        /// <summary>
        ///     Creates the select option item. Mostly meant to create new tags, that is why IsAddedTag is hardcoded to true.
        /// </summary>
        /// <param name="label">Creation based on passed label</param>
        /// <param name="isActive">if set to <c>true</c> [is active].</param>
        /// <returns></returns>
        protected virtual SelectOptionItem<TItemValue, TItem> CreateSelectOptionItem(string label, bool isActive)
        {
            TItemValue value = default;
            TItem item = default;

            try
            {
                if (typeof(TItem) == typeof(string))
                {
                    item = (TItem)(object)label;
                    value = (TItemValue)(object)label;
                }
                else if (Mode == SelectMode.Tags && CustomTagLabelToValue != null)
                {
                    try
                    {
                        value = CustomTagLabelToValue(label);
                    }
                    catch
                    {
                        value = default;
                    }
                }
            }
            catch
            {
                // If any conversion fails, use default values
                value = default;
                item = default;
            }

            return new SelectOptionItem<TItemValue, TItem>
            {
                Label = label,
                Value = value,
                Item = item,
                IsActive = isActive,
                IsSelected = false,
                IsAddedTag = true
            };
        }

        protected bool IsOptionEqualToNoValue(SelectOptionItem<TItemValue, TItem> option)
            => EqualityComparer<TItemValue>.Default.Equals(option.Value, default);

        internal virtual void AddOptionItem(SelectOptionItem<TItemValue, TItem> optionItem)
        {
            SelectOptionItems.Add(optionItem);
#if NET10_0_OR_GREATER
            // .NET 10: Schedule refresh for next render cycle to update overlay after child components change
            // In SelectOptions mode, this automatically handles data source changes without requiring manual RefreshOptionsAsync() call
            if (HasSelectOptions)
            {
                _ = InvokeAsync(() => RefreshComponentState());
            }
#endif
        }

        internal void RemoveOptionItem(SelectOptionItem<TItemValue, TItem> optionItem)
        {
            SelectOptionItems.Remove(optionItem);
            if (optionItem.IsSelected)
            {
                SelectedOptionItems.Remove(optionItem.Value);
            }
            if (optionItem.IsAddedTag)
            {
                AddedTags.Remove(optionItem);
            }
#if NET10_0_OR_GREATER
            // .NET 10: Schedule refresh for next render cycle to update overlay after child components change
            // In SelectOptions mode, this automatically handles data source changes without requiring manual RefreshOptionsAsync() call
            if (HasSelectOptions)
            {
                _ = InvokeAsync(() => RefreshComponentState());
            }
#endif
        }

        /// <summary>
        /// Refresh the state of the component and its overlay
        /// </summary>
        /// <remarks>
        /// Calls StateHasChanged() for both overlay and parent component
        /// </remarks>
        protected void RefreshComponentState()
        {
#if NET10_0_OR_GREATER
            if (_dropDown?.GetOverlayComponent() != null)
            {
                _dropDown.GetOverlayComponent().RefreshComponentState();
            }
#endif
        }

        internal void RemoveEqualityToNoValue(SelectOptionItem<TItemValue, TItem> option)
        {
            if (TypeDefaultExistsAsSelectOption)
            {
                if (IsOptionEqualToNoValue(option))
                {
                    TypeDefaultExistsAsSelectOption = false;
                } // Same as TypeDefaultExistsAsSelectOption = !IsOptionEqualToNoValue(option); since TypeDefaultExistsAsSelectOption is already true
                if (!TypeDefaultExistsAsSelectOption)
                {
                    _selectOptionEqualToTypeDefault = null;
                }
            }
        }

        internal void AddEqualityToNoValue(SelectOptionItem<TItemValue, TItem> option)
        {
            if (!TypeDefaultExistsAsSelectOption)
            {
                TypeDefaultExistsAsSelectOption = IsOptionEqualToNoValue(option);
                if (TypeDefaultExistsAsSelectOption)
                {
                    _selectOptionEqualToTypeDefault = option;
                }
            }
        }

        internal bool IsDropdownShown()
        {
            // Treat the enter phase as open as well. In particular, the
            // SelectContent input switches from the selected label to the
            // search value based on this state; waiting for the popup to
            // finish opening makes the label flash for one render.
            return _isDropdownVisible || _dropDown?.IsOverlayShow() == true || _dropDown?.IsOverlayOpening() == true;
        }

        protected async Task OnOverlayBeforeVisibleChangeAsync(bool visible)
        {
            if (!visible)
            {
                return;
            }

            // Commit the open/focus state after the popup has its final
            // placement but before the browser reveals it. This keeps the
            // selected text and search input from changing in a visible frame.
            if (Open != true && !Focused)
            {
                await SetInputFocusAsync(refreshState: false);
            }

            SetClassMap();
            // Queue the trigger-state render before Overlay.Show invokes the
            // browser reveal. On Blazor Server the renderer sends this batch
            // before the following JS interop call, so the popup can animate
            // immediately without waiting for a full browser acknowledgement.
            await InvokeAsync(StateHasChanged);
        }

        protected override void OnInitialized()
        {
            SetClassMap();

            if (!Open.HasValue && !OpenChanged.HasDelegate)
            {
                _isDropdownVisible = DefaultOpen;
            }

            if (string.IsNullOrWhiteSpace(Style))
            {
                Style = DefaultWidth;
            }

            _isInitialized = true;

            base.OnInitialized();
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);

            if (firstRender)
            {
                if (AutoFocus)
                {
                    await SetInputFocusAsync();
                }
            }
            else
            {
                if (_waittingFocus)
                {
                    _waittingFocus = false;
                    await SetInputFocusAsync();
                }
            }

        }

        protected async Task OnOverlayHide()
        {
            if (!IsSearchEnabled)
            {
                return;
            }

            if (!ShouldAutoClearSearchValue)
            {
                return;
            }

            _selectContent?.ClearInput();

            if (!string.IsNullOrWhiteSpace(_searchValue))
            {
                _searchValue = string.Empty;
                _prevSearchValue = string.Empty;
                await SearchValueChanged.InvokeAsync(_searchValue);
            }

            if (Mode != SelectMode.Default && HideSelected)
            {
                SelectOptionItems.Where(x => !x.IsSelected && x.IsHidden)
                    .ForEach(i => i.IsHidden = false);
            }
            else
            {
                if (CustomTagSelectOptionItem is not null)
                {
                    SelectOptionItems.Remove(CustomTagSelectOptionItem);
                    CustomTagSelectOptionItem = null;
                }

                SelectOptionItems.Where(x => x.IsHidden)
                    .ForEach(i => i.IsHidden = false);
            }
        }

        protected void OnOverlayShow()
        {
            _selectContent?.DiscoverySearch();
        }

        /// <summary>
        ///     A separate method to invoke ValuesChanged and OnSelectedItemsChanged to reduce code duplicates.
        /// </summary>
        protected void InvokeOnSelectedItemChanged(SelectOptionItem<TItemValue, TItem> selectOptionItem = null)
        {
            if (selectOptionItem == null)
            {
                OnSelectedItemsChanged.InvokeAsync(default);
            }
            else
            {
                if (LabelInValue && HasSelectOptions)
                {
                    // Embed the label into the value and return the result as json string.
                    var valueLabel = new ValueLabel<TItemValue>
                    {
                        Value = selectOptionItem.Value,
                        Label = selectOptionItem.Label
                    };

                    var json = JsonSerializer.Serialize(valueLabel);

                    OnSelectedItemChanged.InvokeAsync((TItem)Convert.ChangeType(json, typeof(TItem)));
                }
                else
                {
                    OnSelectedItemChanged.InvokeAsync(selectOptionItem.Item);
                }
                if (TypeDefaultExistsAsSelectOption && IsOptionEqualToNoValue(selectOptionItem))
                {
                    StateHasChanged();
                }
            }
        }

        /// <summary>
        ///     The method is called every time if the user select/de-select a item by mouse or keyboard.
        ///     Don't change the IsSelected property outside of this function.
        /// </summary>
        protected internal async Task SetValueAsync(SelectOptionItem<TItemValue, TItem> selectOption)
        {
            if (selectOption == null)
            {
                throw new ArgumentNullException(nameof(selectOption));
            }

            if (Mode == SelectMode.Default)
            {
                if (SelectedOptionItems.Count > 0)
                {
                    var oldSelectedValue = SelectedOptionItems.Values.First();
                    oldSelectedValue.IsSelected = false;
                    SelectedOptionItems.Remove(oldSelectedValue.Value);
                }
                SelectedOptionItems[selectOption.Value] = selectOption;

                selectOption.IsSelected = true;
                CurrentValue = selectOption.Value;
                InvokeOnSelectedItemChanged(selectOption);
            }
            else
            {
                if (!selectOption.IsSelected && MaxCount is > 0 && SelectedOptionItems.Count >= MaxCount.Value)
                {
                    return;
                }

                selectOption.IsSelected = !selectOption.IsSelected;

                if (selectOption.IsSelected)
                {
                    if (HideSelected && !selectOption.IsHidden)
                    {
                        selectOption.IsHidden = true;
                    }

                    if (selectOption.IsAddedTag)
                    {
                        CustomTagSelectOptionItem = null;
                        AddedTags.Add(selectOption);
                        if (!SelectOptionItems.Any(x => x.Value.AllNullOrEquals(selectOption.Value)))
                        {
                            SelectOptionItems.Add(selectOption);
                        }
                    }
                }
                else
                {
                    if (selectOption.IsHidden)
                    {
                        selectOption.IsHidden = false;
                    }

                    if (selectOption.IsAddedTag)
                    {
                        SelectOptionItems.Remove(selectOption);
                        SelectedOptionItems.Remove(selectOption.Value);
                        AddedTags.Remove(selectOption);
                    }

                    if (IsResponsive)
                    {
                        await _selectContent.RemovedItem();
                    }
                }

                if (IsSearchEnabled)
                {
                    if (ShouldAutoClearSearchValue && !string.IsNullOrWhiteSpace(_searchValue))
                    {
                        await ClearSearch();
                    }
                }

                InvokeValuesChanged(selectOption);
                await UpdateOverlayPositionAsync();
            }

            if (selectOption.IsSelected)
            {
                await OnSelect.InvokeAsync(selectOption);
            }
            else if (Mode != SelectMode.Default)
            {
                await OnDeselect.InvokeAsync(selectOption);
            }

            // The virtual accessibility proxy is rendered by Select rather than by
            // the option component. Refresh its aria-selected state after selection.
            if (UsesVirtualAccessibility)
            {
                RefreshComponentState();
            }
        }

        protected void InvokeValuesChanged(SelectOptionItem<TItemValue, TItem> newSelection = null)
        {
            List<TItemValue> newSelectedValues;
            if (newSelection is null || Values is null)
            {
                newSelectedValues = new List<TItemValue>();
                SelectedOptionItems.Clear();
                SelectOptionItems.Where(x => x.IsSelected)
                    .ForEach(item =>
                    {
                        newSelectedValues.Add(item.Value);
                        SelectedOptionItems.Add(item.Value, item);
                    });
            }
            else
            {
                newSelectedValues = Values.ToList();
                if (newSelection.IsSelected)
                {
                    newSelectedValues.Add(newSelection.Value);
                    SelectedOptionItems.Add(newSelection.Value, newSelection);
                }
                else
                {
                    newSelectedValues.Remove(newSelection.Value);
                    SelectedOptionItems.Remove(newSelection.Value);
                }
            }

            Values = newSelectedValues;
        }

        protected async Task ClearSearch()
        {
            if (Mode != SelectMode.Default)
            {
                foreach (var item in SelectOptionItems)
                {
                    if (item.IsHidden)
                    {
                        if (HideSelected && !item.IsSelected || !HideSelected)
                        {
                            item.IsHidden = false;
                        }
                    }
                }

                foreach (var item in AddedTags)
                {
                    if (item.IsHidden)
                    {
                        if (HideSelected && !item.IsSelected || !HideSelected)
                        {
                            item.IsHidden = false;
                        }
                    }
                }
            }

            _searchValue = string.Empty;
            _prevSearchValue = string.Empty;
            _selectContent?.ClearInput();
            await SearchValueChanged.InvokeAsync(_searchValue);
        }

        /// <summary>
        ///     Method is called via EventCallBack after the user clicked on the Clear icon inside the Input element.
        ///     Set the IsSelected and IsHidden properties for all items to False. It updates the overlay position if
        ///     the SelectMode is Tags or Multiple. Invoke the OnClearSelected Action. Set the Value(s) to default.
        /// </summary>
        protected virtual async Task OnInputClearClickAsync(MouseEventArgs _)
        {
            await ClearInputAsync(_, focusInput: true);
        }

        protected async Task ClearInputAsync(MouseEventArgs args, bool focusInput)
        {
            if (Mode == SelectMode.Default)
            {
                await ClearDefaultMode();
            }
            else
            {
                await ClearMultipleMode();
            }
            await OnClearSelected.InvokeAsync(args);
            await OnClear.InvokeAsync();
            if (Mode == SelectMode.Default
                && !TypeDefaultExistsAsSelectOption
                && !_hasValueOnClear
                && EqualityComparer<TItemValue>.Default.Equals(CurrentValue, default))
            {
                // A value-change callback can re-enter the option synchronization
                // path. Normalize once more after callbacks so a stale option cannot
                // restore the clear icon while the value is already empty.
                foreach (var option in SelectOptionItems.Where(item => item.IsSelected))
                {
                    option.IsSelected = false;
                    option.IsHidden = false;
                }
                SelectedOptionItems.Clear();
                LastValueBeforeReset = default;
            }
            SetClassMap();
            if (focusInput)
            {
                await SetInputFocusAsync();
            }
        }

        private async Task ClearMultipleMode()
        {
            List<SelectOptionItem<TItemValue, TItem>> tagItems = new();
            SelectOptionItems.Where(c => c.IsSelected)
                .ForEach(i =>
                {
                    i.IsSelected = false;
                    i.IsHidden = false;
                    if (i.IsAddedTag)
                    {
                        tagItems.Add(i);
                    }
                });
            //When clearing, also remove all added tags that are kept after adding in SelectOptionItems
            if (tagItems.Count > 0)
            {
                foreach (var item in tagItems)
                {
                    SelectOptionItems.Remove(item);
                }
            }

            await ClearSelectedAsync();

            AddedTags.Clear();
            ActiveOption = SelectOptionItems.FirstOrDefault();
            CustomTagSelectOptionItem = null;
            SelectedOptionItems.Clear();

            await Task.Delay(1); // Todo - Workaround because UI does not refresh
            await UpdateOverlayPositionAsync();
            StateHasChanged(); // Todo - Workaround because UI does not refresh
        }

        private async Task ClearDefaultMode()
        {
            if (SelectedOptionItems.Count == 0)
            {
                // An unmatched controlled value is rendered as plain text and has no
                // SelectOptionItem. It is still a value the user can clear.
                if (HasValueOrUnmatched)
                {
                    if (!TypeDefaultExistsAsSelectOption && !_hasValueOnClear)
                    {
                        // In a few update paths the option is selected without being
                        // present in SelectedOptionItems. Do not leave that stale
                        // selected flag behind when clearing the unmatched value.
                        foreach (var selectedItem in SelectOptionItems.Where(item => item.IsSelected))
                        {
                            selectedItem.IsSelected = false;
                            selectedItem.IsHidden = false;
                        }
                        OnDefaultValueCleared();
                    }
                    CurrentValue = default;
                    await ClearSelectedAsync();
                }
                return;
            }
            if (_hasValueOnClear && EqualityComparer<TItemValue>.Default.Equals(Value, _valueOnClear))
            {
                return; //nothing to do, already cleared; mostly to avoid redoing OnInputClearClickAsync when issued from OnParameterSet() => OnValueChange() => OnInputClearClickAsync()
            }
            if (!TypeDefaultExistsAsSelectOption && !_hasValueOnClear)
            {
                // The selected-item map can lag behind option state when options are
                // refreshed or a clear is initiated by an external value update.
                // Clear every selected option so the rendered label and allow-clear
                // state cannot survive after Value has been reset.
                foreach (var oldSelectedItem in SelectOptionItems.Where(item => item.IsSelected))
                {
                    oldSelectedItem.IsSelected = false;
                    oldSelectedItem.IsHidden = false;
                }

                ActiveOption = SelectOptionItems.FirstOrDefault();
                SelectedOptionItems.Clear();
                CurrentValue = default;
                OnDefaultValueCleared();
                await ClearSelectedAsync();
            }
            else if (_hasValueOnClear)
            {
                var selectOption = SelectOptionItems.Where(o => EqualityComparer<TItemValue>.Default.Equals(o.Value, _valueOnClear)).FirstOrDefault();
                if (selectOption != null)
                {
                    await SetValueAsync(selectOption);
                }
                else
                {
                    var oldSelectedItem = SelectedOptionItems.First().Value;
                    oldSelectedItem.IsSelected = false;
                    oldSelectedItem.IsHidden = false;

                    ActiveOption = SelectOptionItems.FirstOrDefault();
                    SelectedOptionItems.Clear();
                    CurrentValue = _valueOnClear;
                }
            }
            else
            {
                var oldSelectedItem = SelectedOptionItems.First().Value;
                if (oldSelectedItem.InternalId != _selectOptionEqualToTypeDefault.InternalId)
                {
                    oldSelectedItem.IsSelected = false;
                    SelectedOptionItems.Remove(oldSelectedItem.Value);
                    SelectedOptionItems[_selectOptionEqualToTypeDefault.Value] = _selectOptionEqualToTypeDefault;
                    _selectOptionEqualToTypeDefault.IsSelected = true;
                    CurrentValue = _selectOptionEqualToTypeDefault.Value;
                }
                else
                {
                    return; //ValueOnClear already selected, no need to do anything;
                }
            }
            ActiveOption = _selectOptionEqualToTypeDefault;
        }

        /// <summary>
        ///     Set the Focused property to true, change the
        ///     style and set the Focus on the Input element via DOM.
        /// </summary>
        protected virtual async Task SetInputFocusAsync(bool refreshState = true)
        {
            // SetInputBlurAsync may sometimes not be invoked.
            if (!Focused)
            {
                Focused = true;

                // Publish the focused state before awaiting the browser focus
                // interop. On Blazor Server, waiting for that round trip can
                // let the popup render while its trigger still has the stale
                // unfocused class, unlike React's synchronous focus update.
                if (refreshState)
                {
                    SetClassMap();
                    await InvokeAsync(StateHasChanged);
                }

                // The input may already have received native pointer focus
                // while the Blazor Server focus event is still in flight.
                // Re-applying focus must not scroll the trigger after the
                // overlay has measured its position.
                if (UseChildContentAsTrigger && TriggerContent is not null)
                {
                    // A custom trigger replaces the Select input, so _inputRef
                    // is intentionally unset. Focus its first interactive child.
                    await Js.FocusFirstFocusableAsync(RefBack.Current, preventScroll: true);
                }
                else
                {
                    await FocusAsync(_inputRef, preventScroll: true);
                }

            }
        }

        /// <summary>
        /// Sets focus to the Select input. Use a component reference to call this method,
        /// corresponding to React Select's <c>focus()</c> method.
        /// </summary>
        public virtual async Task Focus()
        {
            if (UseChildContentAsTrigger && TriggerContent is not null)
            {
                await Js.FocusFirstFocusableAsync(RefBack.Current);
            }
            else
            {
                await FocusAsync(_inputRef);
            }
        }

        /// <summary>
        /// Removes focus from the Select input. Use a component reference to call this method,
        /// corresponding to React Select's <c>blur()</c> method.
        /// </summary>
        public virtual Task Blur() => BlurAsync(_inputRef);

        /// <summary>
        ///     Inform the Overlay to update the position.
        /// </summary>
        internal async Task UpdateOverlayPositionAsync()
        {
            if (_dropDown.Visible)
            {
                await _dropDown.GetOverlayComponent().UpdatePosition();
            }
        }

        /// <summary>
        ///     Close the overlay
        /// </summary>
        /// <returns></returns>
        internal async Task CloseAsync()
        {
            if (!KeepDropdownOpen)
                await _dropDown.Hide(true);
        }

        protected async Task OpenAsync()
        {
            if (Open != false)
            {
                await _dropDown.Show();
            }
        }

        /// <summary>
        ///     Called by the Form reset method
        /// </summary>
        internal override void ResetValue()
        {
            _ = ClearSelectedAsync();
        }

        protected TItemValue GetItemValueFromLabel(string label)
        {
            try
            {
                CustomTagLabelToValue ??= label => (TItemValue)TypeDescriptor.GetConverter(typeof(TItemValue)).ConvertFromInvariantString(label);
                return CustomTagLabelToValue.Invoke(label);
            }
            catch (NotSupportedException ex)
            {
                throw new InvalidOperationException("Please set the correct CustomTagLabelToValue parameter to convert the label to the Value type. See https://github.com/ant-design-blazor/ant-design-blazor/issues/2126", ex);
            }

        }

        /// <summary>
        ///     Clears the selectValue(s) property and send the null(default) value back through the two-way binding.
        /// </summary>
        protected virtual async Task ClearSelectedAsync()
        {
            if (Mode == SelectMode.Default)
            {
                await OnSelectedItemChanged.InvokeAsync(default);
                await ValueChanged.InvokeAsync(default);
            }
            else
            {
                await OnSelectedItemsChanged.InvokeAsync(default);
                await ValuesChanged.InvokeAsync(default);
            }
        }

        /// <summary>
        /// Unhide all select options, except any that are selected in the case that <see cref="HideSelected"/> is true
        /// </summary>
        protected void UnhideSelectOptions()
        {
            var hiddenOptions = SelectOptionItems.Where(x => x.IsHidden);

            foreach (var option in hiddenOptions)
            {
                option.IsHidden = HideSelected && option.IsSelected;
            }
        }

        protected abstract void SetClassMap();

        protected virtual void OnDefaultValueCleared()
        {
        }


        bool IEqualityComparer<TItem>.Equals(TItem x, TItem y)
        {
            if (_getLabel is null)
            {
                if (_getValue is null)
                {
                    return x.ToString() == y.ToString();
                }
                return x.ToString() == y.ToString()
                    && EqualityComparer<TItemValue>.Default.Equals(_getValue(x), _getValue(y));
            }
            if (_getValue is null)
            {
                return _getLabel(x) == _getLabel(y);
            }
            return _getLabel(x) == _getLabel(y)
                && EqualityComparer<TItemValue>.Default.Equals(_getValue(x), _getValue(y));
        }

        int IEqualityComparer<TItem>.GetHashCode(TItem obj)
        {
            return obj.GetHashCode();
        }

        #region Move from Select/TreeSelect

        /// <summary>
        /// Called when mouse enter.
        /// </summary>
        [Parameter] public Action OnMouseEnter { get; set; }

        /// <summary>
        /// Called when mouse leave.
        /// </summary>
        [Parameter] public Action OnMouseLeave { get; set; }

        /// <summary>
        /// Use this to fix overlay problems e.g. #area
        /// </summary>
        [Parameter] public string PopupContainerSelector { get; set; } = "body";

        /// <summary>
        /// Gets the element that hosts the dropdown overlay, matching React's getPopupContainer.
        /// </summary>
        [Parameter] public Func<ElementReference, ElementReference> GetPopupContainer { get; set; }

        /// <summary>
        /// Customize dropdown content. The context is the original content.
        /// </summary>
        [Parameter] public RenderFragment<RenderFragment> DropdownRender { get; set; }

        /// <summary>
        /// Customize dropdown content. React-compatible name for <c>DropdownRender</c>.
        /// </summary>
        [Parameter]
        public RenderFragment<RenderFragment> PopupRender
        {
            get => DropdownRender;
            set => DropdownRender = value;
        }

        /// <summary>
        /// Is used to customize the label style.
        /// </summary>
        [Parameter] public RenderFragment<TItem> LabelTemplate { get; set; }

        /// <summary>
        /// Customize the currently selected label. React-compatible name for <see cref="LabelTemplate"/>.
        /// The template receives the selected source item.
        /// </summary>
        [Parameter]
        public RenderFragment<TItem> LabelRender
        {
            get => LabelTemplate;
            set => LabelTemplate = value;
        }

        /// <summary>
        /// Customizes the rendered tag for a selected option in multiple or tags mode.
        /// This is the Blazor equivalent of React Select's <c>tagRender</c> prop.
        /// </summary>
        [Parameter] public RenderFragment<SelectTagRenderInfo<TItemValue, TItem>> TagRender { get; set; }

        /// <summary>
        /// Placeholder for hidden tags. If used with ResponsiveTag.Responsive, implement your own handling logic.
        /// </summary>
        [Parameter] public RenderFragment<IEnumerable<TItem>> MaxTagPlaceholder { get; set; }

        /// <summary>
        /// Whether show search input in single mode.
        /// </summary>
        [Parameter] public bool ShowSearchIcon { get; set; } = true;

        [Parameter] public virtual bool ShowArrowIcon { get; set; } = true;

        /// <summary>
        /// Placement of the overlay. Defaults to <see cref="Placement.BottomLeft"/>.
        /// </summary>
        /// <default value="Placement.BottomLeft" />
        [Parameter]
        [PublicApi("1.2.0")]
        public Placement Placement { get; set; } = Placement.BottomLeft;

        /// <summary>
        /// Keys whose browser default action is prevented while this component's
        /// overlay is visible. Useful when the trigger content implements its own
        /// keyboard navigation.
        /// </summary>
        [Parameter]
        public IReadOnlyCollection<string> PreventDefaultKeysWhenVisible { get; set; }

        /// <summary>
        /// When newly set Value is not found in SelectOptionItems, it is reset to
        /// default. This property holds the value before reset. It may be needed
        /// to be reaplied (for example when new Value is set at the same time
        /// as new SelectOption is added, but Value in the component is set
        /// before new SelectOptionItem has been created).
        /// </summary>
        internal TItemValue LastValueBeforeReset { get; set; }

        protected string _dropdownStyle = string.Empty;

        protected const string ClassPrefix = "ant-select";

        protected abstract Task OnOverlayVisibleChangeAsync(bool visible);

        protected abstract Task OnInputAsync(ChangeEventArgs e);

        protected virtual async Task OnKeyUpAsync(KeyboardEventArgs e)
        {
            await Task.CompletedTask;
        }

        protected virtual async Task OnKeyDownAsync(KeyboardEventArgs e)
        {
            await Task.CompletedTask;
        }

        /// <summary>
        /// Method is called via EventCallBack if the Input element get the focus
        /// </summary>
        protected async Task OnInputFocusAsync(FocusEventArgs args)
        {
            if (!Focused)
            {
                Focused = true;
                SetClassMap();
            }
            await OnFocus.InvokeAsync(args);
            await SetInputFocusAsync();
        }

        /// <summary>
        /// Method is called via EventCallBack if the Input element loses the focus
        /// </summary>
        protected async Task OnInputBlurAsync(FocusEventArgs args)
        {
            if (Focused)
            {
                Focused = false;
                SetClassMap();
            }
            await OnBlur.InvokeAsync(args);
            await SetInputBlurAsync();
        }

        /// <summary>
        /// Check if Focused property is true;  Set the Focused property to false, change the
        /// style and blures the Input element via DOM.
        /// </summary>
        /// <returns></returns>
        protected virtual async Task SetInputBlurAsync()
        {
            await Task.CompletedTask;
        }

        /// <summary>
        /// Method is called via EventCallBack if the user clicked on the Close icon of a Tag.
        /// </summary>
        protected virtual async Task OnRemoveSelectedAsync(SelectOptionItem<TItemValue, TItem> selectOption)
        {
            await Task.CompletedTask;
        }

        internal virtual async Task ProcessSelectedSelectOptions()
        {
            await Task.CompletedTask;
        }

        /// <summary>
        /// used to focus again the input box if it still during the search process 
        /// but lost the focus by clicking on the dropdown or closing tags.
        /// </summary>
        internal void FocusIfInSearch()
        {
            if (IsSearchEnabled && IsDropdownShown())
            {
                if (Focused) // if it's still focused, then wait for blur and then focus again
                {
                    _waittingFocus = true;
                }
                else
                {
                    _ = SetInputFocusAsync();
                }
            }
        }

        #endregion
    }
}
