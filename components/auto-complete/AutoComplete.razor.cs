// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using AntDesign.Core.Documentation;
using AntDesign.Internal;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using OneOf;

namespace AntDesign
{
    /**
    <summary>
    <para>Autocomplete function of input field.</para>
     
    <h2>When To Use</h2>
    When there is a need for autocomplete functionality.
    </summary>
    <inheritdoc />
    <seealso cref="AutoCompleteOption" />
    <seealso cref="TriggerBoundaryAdjustMode"/>
    */
    [Documentation(DocumentationCategory.Components, DocumentationType.DataEntry, "https://gw.alipayobjects.com/zos/alicdn/qtJm4yt45/AutoComplete.svg", Title = "AutoComplete", SubTitle = "自动完成")]
    public partial class AutoComplete<TOption> : AntInputComponentBase<string>, IAutoCompleteRef
    {
        private TriggerBoundaryAdjustMode _boundaryAdjustMode = TriggerBoundaryAdjustMode.InView;
        private bool _hasBoundaryAdjustMode;

        [CascadingParameter]
        private ConfigProvider ParentConfigProvider { get; set; }

        private TriggerBoundaryAdjustMode ResolvedBoundaryAdjustMode => _hasBoundaryAdjustMode
            ? _boundaryAdjustMode
            : ParentConfigProvider?.ResolvedPopupOverflowBoundaryAdjustMode ?? _boundaryAdjustMode;

        /// <summary>Whether the autocomplete is disabled.</summary>
        [Parameter]
        public override bool Disabled { get => base.Disabled; set => base.Disabled = value; }

        /// <summary>
        /// Input element placeholder
        /// </summary>
        [Parameter]
        public string Placeholder { get; set; }

        /// <summary>
        /// <summary>Content displayed before the built-in input.</summary>
        [Parameter]
        public RenderFragment Prefix { get; set; }

        /// <summary>Invoked when the clear button is pressed.</summary>
        [Parameter]
        public EventCallback OnClear { get; set; }

        /// <summary>Invoked for a user search, including clearing the input.</summary>
        [Parameter]
        public EventCallback<string> OnSearch { get; set; }

        /// <summary>Invoked when the autocomplete input gains focus.</summary>
        [Parameter]
        public EventCallback<FocusEventArgs> OnFocus { get; set; }

        /// <summary>Invoked when the autocomplete input loses focus.</summary>
        [Parameter]
        public EventCallback<FocusEventArgs> OnBlur { get; set; }

        /// <summary>Invoked when a key is pressed in the input.</summary>
        [Parameter]
        public EventCallback<KeyboardEventArgs> OnInputKeyDown { get; set; }

        /// <summary>Show a clear control when the input has a value.</summary>
        [Parameter]
        public bool AllowClear { get; set; }

        private bool _allowClearParameterSpecified;

        /// <summary>Clear-control options equivalent to React's object form of allowClear.</summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public AllowClearConfig AllowClearOptions { get; set; }

        private AllowClearConfig EffectiveAllowClearOptions => AllowClearOptions ?? ConfigProvider?.ResolvedAutoComplete.AllowClearOptions;

        private bool ShowClear => AllowClearOptions != null
            ? AllowClearOptions.Disabled != true
            : _allowClearParameterSpecified
                ? AllowClear
                : EffectiveAllowClearOptions != null
                    ? EffectiveAllowClearOptions.Disabled != true
                    : ConfigProvider?.ResolvedAutoComplete.AllowClear == true;

        private RenderFragment EffectiveClearIcon => EffectiveAllowClearOptions?.ClearIcon
            ?? ClearIconTemplate
            ?? ConfigProvider?.ResolvedAutoComplete.ClearIcon;

        /// <summary>Custom content for the clear control.</summary>
        [Parameter]
        public RenderFragment ClearIconTemplate { get; set; }

        /// <summary>Controls the dropdown visibility when specified; otherwise visibility is managed internally.</summary>
        [Parameter]
        public bool? Open { get; set; }

        /// <summary>Visual input variant: outlined, filled, borderless, or underlined.</summary>
        [Parameter]
        public string Variant { get; set; }

        /// <summary>Validation status shown on the autocomplete control.</summary>
        [Parameter]
        public FormValidateStatus Status { get; set; } = FormValidateStatus.Default;

        /// <summary>Semantic class names for root, prefix, content, placeholder, input, clear and popup elements.</summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> ClassNames { get; set; }

        /// <summary>Semantic inline styles for root, prefix, content, placeholder, input, clear and popup elements.</summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> Styles { get; set; }

        /// <summary>
        /// Make first option active by default or not
        /// </summary>
        /// <default value="true" />
        [Parameter]
        public bool DefaultActiveFirstOption { get; set; } = true;

        /// <summary>
        /// Backfill selected item into the input when using keyboard to select items
        /// </summary>
        /// <default value="false" />
        [Parameter]
        public bool Backfill { get; set; } = false;

        /// <summary>
        /// Delays the processing of the KeyUp event until the user has stopped
        /// typing for a predetermined amount of time
        /// </summary>
        /// <default value="250"/>
        [Parameter]
        public int DebounceMilliseconds { get; set; } = 250;

        /// <summary>
        /// List object collection
        /// </summary>
        private List<AutoCompleteOption> AutoCompleteOptions { get; set; } = new List<AutoCompleteOption>();

        /// <summary>
        /// List data collection
        /// </summary>
        private List<AutoCompleteDataItem<TOption>> _optionDataItems = new List<AutoCompleteDataItem<TOption>>();

        /// <summary>
        /// List bound data source collection
        /// </summary>
        private IEnumerable<TOption> _options;

        /// <summary>
        /// Options to display in dropdown
        /// </summary>
        [Parameter]
        public IEnumerable<TOption> Options
        {
            get
            {
                return _options;
            }
            set
            {
                _options = value;
                _optionDataItems = _options?.Select(x => new AutoCompleteDataItem<TOption>(x, x.ToString())).ToList() ?? new List<AutoCompleteDataItem<TOption>>();

                // ensure that if the data source changes while the dropdown is
                // open (for example the caller updates Options in response to
                // OnInput) we immediately recompute and re-render. Previously the
                // new options would only take effect the next time the input
                // value changed or during SetParametersAsync, which could result
                // in stale data being shown.
                UpdateFilteredOptions();
            }
        }

        /// <summary>
        /// Bind the data source of the list data item format
        /// </summary>
        [Parameter]
        public IEnumerable<AutoCompleteDataItem<TOption>> OptionDataItems
        {
            get
            {
                return _optionDataItems;
            }
            set
            {
                _optionDataItems = value.ToList();
                // immediately refresh when the underlying data items change
                UpdateFilteredOptions();
            }
        }

        /// <summary>
        /// Callback executed when selection changes
        /// </summary>
        [Parameter]
        public EventCallback<AutoCompleteOption> OnSelectionChange { get; set; }

        /// <summary>
        /// Callback executed when active item changes
        /// </summary>
        [Parameter]
        public EventCallback<AutoCompleteOption> OnActiveChange { get; set; }

        /// <summary>
        /// Callback executed when input changes
        /// </summary>
        [Parameter]
        public EventCallback<ChangeEventArgs> OnInput { get; set; }

        /// <summary>
        /// Callback executed when panel visibility changes
        /// </summary>
        [Parameter]
        public EventCallback<bool> OnPanelVisibleChange { get; set; }

        /// <summary>Callback invoked when the popup open state changes.</summary>
        [Parameter]
        public EventCallback<bool> OnOpenChange { get; set; }

        /// <summary>
        /// Content for dropdown
        /// </summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        /// <summary>
        /// Option template
        /// </summary>
        [Parameter]
        public RenderFragment<AutoCompleteDataItem<TOption>> OptionTemplate { get; set; }

        /// <summary>
        /// Formatting options, you can customize the display format
        /// </summary>
        [Parameter]
        public Func<AutoCompleteDataItem<TOption>, string> OptionFormat { get; set; }

        /// <summary>
        /// All option templates
        /// </summary>
        [Parameter]
        public RenderFragment OverlayTemplate { get; set; }

        /// <summary>
        /// Contrast, used to compare whether two objects are the same
        /// </summary>
        [Parameter]
        public Func<object, object, bool> CompareWith { get; set; } = (o1, o2) => o1?.ToString() == o2?.ToString();

        /// <summary>
        /// Filter expression
        /// </summary>
        [Parameter]
        public Func<AutoCompleteDataItem<TOption>, string, bool> FilterExpression { get; set; } = (option, value) => string.IsNullOrEmpty(value) ? false : option.Label.Contains(value, StringComparison.InvariantCultureIgnoreCase);

        /// <summary>
        /// Allow filtering
        /// </summary>
        /// <default value="false" />
        [Parameter]
        public bool AllowFilter { get; set; }

        /// <summary>
        /// Width of input, pixels when an int is given, full value given to CSS width property when a string is given
        /// </summary>
        [Parameter]
        public OneOf<int?, string> Width { get; set; }

        /// <summary>
        /// Class name passed to overlay
        /// </summary>
        [Parameter]
        public string OverlayClassName { get; set; }

        /// <summary>
        /// Style passed to overlay
        /// </summary>
        [Parameter]
        public string OverlayStyle { get; set; }

        /// <summary>
        /// Container selector for the popup
        /// </summary>
        /// <default value="body" />
        [Parameter]
        public string PopupContainerSelector { get; set; } = "body";

        /// <summary>Resolve the container for the dropdown relative to its trigger.</summary>
        [Parameter]
        public Func<ElementReference, ElementReference> GetPopupContainer { get; set; }

        /// <summary>Match the trigger width, fit the options (false), set a minimum in pixels, or supply a CSS width.</summary>
        [Parameter]
        public OneOf<bool, double, string> PopupMatchSelectWidth { get; set; } = true;

        /// <summary>
        /// Selected item from dropdown
        /// </summary>
        [Parameter]
        public AutoCompleteOption SelectedItem { get; set; }

        /// <summary>
        /// Overlay adjustment strategy (when for example browser resize is happening). Check 
        /// </summary>
        /// <default value="TriggerBoundaryAdjustMode.InView"/>
        [Parameter]
        public TriggerBoundaryAdjustMode BoundaryAdjustMode
        {
            get => _boundaryAdjustMode;
            set { _boundaryAdjustMode = value; _hasBoundaryAdjustMode = true; }
        }

        /// <summary>
        /// Display options dropdown
        /// </summary>
        /// <default value="false" />
        [Parameter]
        [Obsolete("This property is useless, please remove it.")]
        public bool ShowPanel { get; set; } = false;

        object IAutoCompleteRef.SelectedValue { get => _selectedValue; set => _selectedValue = value; }
        object IAutoCompleteRef.ActiveValue { get => _activeValue; set => _activeValue = value; }

        private bool _isOptionsZero = true;
        private bool CanShowPanel => !Disabled && (!_isOptionsZero || OverlayTemplate != null);

        private IAutoCompleteInput _inputComponent;

        private IList<AutoCompleteDataItem<TOption>> _filteredOptions;
        // cache of the last computed labels to avoid unnecessary UI updates
        private string[] _lastFilteredLabels = Array.Empty<string>();

        private bool _parPanelVisible = false;

        private OverlayTrigger _overlayTrigger;
        private ElementReference _rootReference;

        private object _selectedValue;
        private object _activeValue;
        private bool _isFocused = false;

        private bool _isOpened = false;

        internal string RootClass
        {
            get
            {
                var variant = EffectiveVariant;
                var status = Status != FormValidateStatus.Default ? Status : FormItem?.ValidateStatus ?? FormValidateStatus.Default;
                var classes = $"ant-select ant-select-{variant} ant-select-auto-complete ant-select-css-var";
                if (!string.IsNullOrWhiteSpace(Class)) classes += $" {Class}";
                if (Disabled) classes += " ant-select-disabled";
                if (status != FormValidateStatus.Default) classes += $" ant-select-status-{status.ToString().ToLowerInvariant()}";
                if (ShowClear) classes += " ant-select-allow-clear";
                if (_isFocused) classes += " ant-select-focused";
                classes += " ant-select-single";
                if (_isOpened) classes += " ant-select-open";
                classes += " ant-select-show-search";
                return SemanticClass("root", classes);
            }
        }

        internal string RootStyle => SemanticStyle("root", Style);
        internal string ContentClass => SemanticClass("content", string.IsNullOrEmpty(CurrentValue)
            ? "ant-select-content"
            : "ant-select-content ant-select-content-has-value ant-select-content-has-search-value");
        internal string ContentTitle => string.IsNullOrEmpty(CurrentValue) ? null : CurrentValue;
        internal string ContentStyle => SemanticStyle("content");
        internal string ListboxId => $"{Id}_list";
        internal string GetOptionId(int index) => $"{ListboxId}_{index}";
        internal IEnumerable<int> GetAccessibilityOptionIndexes()
        {
            if (_filteredOptions == null) yield break;
            var activeIndex = _filteredOptions.ToList().FindIndex(option => CompareWith(option.Value, _activeValue));
            var first = Math.Max(0, activeIndex - 1);
            var last = Math.Min(_filteredOptions.Count - 1, activeIndex + 1);
            for (var index = first; index <= last; index++) yield return index;
        }
        internal int ActiveOptionIndex => _filteredOptions?.ToList().FindIndex(option => CompareWith(option.Value, _activeValue)) ?? -1;
        internal bool IsActive(int index)
        {
            var activeIndex = ActiveOptionIndex;
            return activeIndex <= 0 && DefaultActiveFirstOption ? index == 0 : index == activeIndex;
        }
        internal string ActiveOptionId
        {
            get
            {
                var index = ActiveOptionIndex;
                return _isOpened && index >= 0 ? GetOptionId(index) : null;
            }
        }
        internal string PlaceholderClass => SemanticClass("placeholder", "ant-select-placeholder");
        internal string PlaceholderStyle => SemanticStyle("placeholder");
        internal string InputClass => SemanticClass("input", "ant-select-input");
        internal IReadOnlyDictionary<string, object> InputAttributes => new Dictionary<string, object>
        {
            ["autocomplete"] = "new-password",
            ["role"] = "combobox",
            ["aria-expanded"] = _isOpened ? "true" : "false",
            ["aria-haspopup"] = "listbox",
            ["aria-autocomplete"] = "list",
            ["aria-controls"] = _isOpened ? ListboxId : null,
            ["aria-owns"] = _isOpened ? ListboxId : null,
            ["aria-activedescendant"] = ActiveOptionId
        };
        internal string PopupClass => SemanticClass("popup.root", SemanticClass("popup", OverlayClassName));
        internal string PopupStyle => SemanticStyle("popup.root", SemanticStyle("popup", OverlayStyle));
        internal string PopupListClass => SemanticClass("popup.list", "ant-select-dropdown-list");
        internal string PopupListStyle => SemanticStyle("popup.list", "position:relative; max-height:256px; overflow-y:auto; overflow-anchor:none;");

        internal string InputStatusClass
        {
            get
            {
                var status = Status != FormValidateStatus.Default ? Status : FormItem?.ValidateStatus ?? FormValidateStatus.Default;
                var baseClass = status == FormValidateStatus.Default ? null : $"ant-input-status-{status.ToString().ToLowerInvariant()}";
                return SemanticClass("input", baseClass);
            }
        }

        internal string InputStyle => SemanticStyle("input", null);

        private string EffectiveVariant => string.IsNullOrWhiteSpace(Variant) ? (FormVariant ?? InputVariant.Outlined).ToString().ToLowerInvariant() : Variant.ToLowerInvariant();

        internal bool InputBordered => !string.Equals(EffectiveVariant, "borderless", StringComparison.OrdinalIgnoreCase)
            && !string.Equals(EffectiveVariant, "underlined", StringComparison.OrdinalIgnoreCase);

        internal InputVariant InputStyleVariant => EffectiveVariant switch
        {
            "filled" => InputVariant.Filled,
            "borderless" => InputVariant.Borderless,
            "underlined" => InputVariant.Underlined,
            _ => InputVariant.Outlined
        };

        internal string SemanticClass(string slot, string baseClass)
        {
            if (ClassNames == null || !ClassNames.TryGetValue(slot, out var customClass) || string.IsNullOrWhiteSpace(customClass))
                return baseClass;
            return string.IsNullOrWhiteSpace(baseClass) ? customClass : $"{baseClass} {customClass}";
        }

        internal string SemanticStyle(string slot, string baseStyle = null)
        {
            var customStyle = Styles != null && Styles.TryGetValue(slot, out var value) ? value : null;
            if (string.IsNullOrWhiteSpace(baseStyle)) return customStyle;
            if (string.IsNullOrWhiteSpace(customStyle)) return baseStyle;
            return $"{baseStyle.Trim().TrimEnd(';')}; {customStyle}";
        }

        string IAutoCompleteRef.GetSemanticClass(string slot, string baseClass) => SemanticClass(slot, baseClass);

        string IAutoCompleteRef.GetSemanticStyle(string slot, string baseStyle) => SemanticStyle(slot, baseStyle);

        void IAutoCompleteRef.SetInputComponent(IAutoCompleteInput input)
        {
            _inputComponent = input;
        }

        #region 子控件触发事件 / Child controls trigger events

        async Task IAutoCompleteRef.InputFocus(FocusEventArgs e)
        {
            _isFocused = true;
            await OnFocus.InvokeAsync(e);
            InvokeStateHasChanged();
            if (!_isOptionsZero)
            {
                await this.OpenPanel();
            }
        }

        Task IAutoCompleteRef.InputBlur(FocusEventArgs e)
        {
            _isFocused = false;
            InvokeStateHasChanged();
            return OnBlur.InvokeAsync(e);
        }

        async Task IAutoCompleteRef.InputInput(ChangeEventArgs args)
        {
            if (OnInput.HasDelegate) await OnInput.InvokeAsync(args);
            await OnSearch.InvokeAsync(args.Value?.ToString() ?? string.Empty);
        }

        private async Task ClearAsync()
        {
            SelectedItem = null;
            _selectedValue = null;
            CurrentValue = string.Empty;
            await OnClear.InvokeAsync();
            await OnSearch.InvokeAsync(string.Empty);
        }

        async Task IAutoCompleteRef.InputValueChange(string value)
        {
            UpdateFilteredOptions();
            await ResetActiveItem();
        }

        async Task IAutoCompleteRef.InputKeyDown(KeyboardEventArgs args)
        {
            await OnInputKeyDown.InvokeAsync(args);
            var key = args.Key;

            if (this._isOpened)
            {
                if (key == "Escape" || key == "Tab")
                {
                    await this.ClosePanel();
                }
                else if (key == "Enter" && this._activeValue != null)
                {
                    await SetSelectedItem(GetActiveItem());
                }
            }
            else if (!_isOptionsZero)
            {
                await this.OpenPanel();
            }

            if (key == "ArrowUp")
            {
                this.SetPreviousItemActive();
            }
            else if (key == "ArrowDown")
            {
                this.SetNextItemActive();
            }
        }

        #endregion 子控件触发事件 / Child controls trigger events

        protected override void OnInitialized()
        {
            _isOptionsZero = _filteredOptions?.Any() != true;
            base.OnInitialized();
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);
            if (_overlayTrigger == null || !Open.HasValue) return;
            var shouldOpen = Open.Value && CanShowPanel;
            if (shouldOpen == _isOpened) return;
            if (shouldOpen) await OpenPanel();
            else await ClosePanel();
        }

        public override async Task SetParametersAsync(ParameterView parameters)
        {
            _allowClearParameterSpecified = parameters.TryGetValue<bool>(nameof(AllowClear), out _);
            var optionsChanged = parameters.IsParameterChanged(nameof(Options), Options)
                || parameters.IsParameterChanged(nameof(OptionDataItems), OptionDataItems);

            await base.SetParametersAsync(parameters);

            if (optionsChanged)
            {
                UpdateFilteredOptions();
            }
        }

        void IAutoCompleteRef.AddOption(AutoCompleteOption option)
        {
            AutoCompleteOptions.Add(option);
        }

        void IAutoCompleteRef.RemoveOption(AutoCompleteOption option)
        {
            if (AutoCompleteOptions?.Contains(option) == true)
                AutoCompleteOptions?.Remove(option);
        }

        private IList<AutoCompleteDataItem<TOption>> GetOptionItems()
        {
            if (_optionDataItems != null)
            {
                if (FilterExpression != null && AllowFilter == true && !string.IsNullOrEmpty(_selectedValue?.ToString()))
                    return _optionDataItems.Where(x => FilterExpression(x, _selectedValue?.ToString())).ToList();
                else
                    return _optionDataItems;
            }
            else
            {
                return new List<AutoCompleteDataItem<TOption>>();
            }
        }

        /// <summary>
        /// Open panel
        /// </summary>
        private async Task OpenPanel()
        {
            if (!_isOpened && Open != false && CanShowPanel)
            {
                this._isOpened = true;

                await _overlayTrigger.Show();

                await ResetActiveItem();
                StateHasChanged();
            }
        }

        /// <summary>
        /// Close panel
        /// </summary>
        private async Task ClosePanel()
        {
            if (this._isOpened == true)
            {
                this._isOpened = false;

                await _overlayTrigger.Close();

                StateHasChanged();
            }
        }

        private AutoCompleteOption GetActiveItem()
        {
            return AutoCompleteOptions.FirstOrDefault(x => CompareWith(x.Value, this._activeValue));
        }

        //设置高亮的对象
        //Set the highlighted object
        private void SetActiveItem(AutoCompleteOption item)
        {
            this._activeValue = item == null ? default(TOption) : item.Value;
            if (OnActiveChange.HasDelegate) OnActiveChange.InvokeAsync(item);
            StateHasChanged();
        }

        //设置下一个激活
        //Set the next activation
        private void SetNextItemActive()
        {
            var opts = AutoCompleteOptions.Where(x => x.Disabled == false).ToList();
            var nextItem = opts.IndexOf(GetActiveItem());
            if (nextItem == -1 || nextItem == opts.Count - 1)
                SetActiveItem(opts.FirstOrDefault());
            else
                SetActiveItem(opts[nextItem + 1]);

            if (Backfill)
                _inputComponent.SetValue(this._activeValue);
        }

        //设置上一个激活
        //Set last activation
        private void SetPreviousItemActive()
        {
            var opts = AutoCompleteOptions.Where(x => x.Disabled == false).ToList();
            var nextItem = opts.IndexOf(GetActiveItem());
            if (nextItem == -1 || nextItem == 0)
                SetActiveItem(opts.LastOrDefault());
            else
                SetActiveItem(opts[nextItem - 1]);

            if (Backfill)
                _inputComponent.SetValue(this._activeValue);
        }

        private void UpdateFilteredOptions()
        {
            var newList = GetOptionItems();

            // quick equality check by comparing labels; ensures we only update
            // UI when actual contents change. avoids unnecessary renders when the
            // data source is reassigned with the same items, or when input value
            // is set programmatically to the same string.
            var newLabels = newList.Select(x => x.Label).ToArray();
            if (_lastFilteredLabels.SequenceEqual(newLabels))
            {
                // still update state flags in case IsOptionsZero changed
                _isOptionsZero = newLabels.Length == 0;
                return;
            }

            _filteredOptions = newList;
            _isOptionsZero = _filteredOptions.Count == 0;
            _lastFilteredLabels = newLabels;

            if (_isFocused && !_isOptionsZero)
            {
                _ = OpenPanel();
            }

            // only render when content actually changed
            StateHasChanged();

            // refresh overlay component so the DOM reflects the new items
            _overlayTrigger?.GetOverlayComponent()?.RefreshComponentState();
        }

        private async Task ResetActiveItem()
        {
            if (_overlayTrigger != null)
            {
                // if options count == 0 then close overlay
                if (!CanShowPanel && _overlayTrigger.IsOverlayShow())
                {
                    await ClosePanel();
                }
                // if options count > 0 then open overlay
                else if (!_isOptionsZero && !_overlayTrigger.IsOverlayShow())
                {
                    await OpenPanel();
                }
            }

            var items = _filteredOptions;
            if (items == null) return;

            if (items.Any(x => CompareWith(x.Value, this._activeValue)) == false)
            {
                // 如果当前激活项找在列表中不存在，那么我们需要做一些处理
                // If the current activation item does not exist in the list, then we need to do some processing
                if (items.Any(x => CompareWith(x.Value, this._selectedValue)))
                {
                    this._activeValue = this._selectedValue;
                }
                else if (DefaultActiveFirstOption == true && items.Count > 0)
                {
                    this._activeValue = items.FirstOrDefault()?.Value.ToString();
                }
                else
                {
                    this._activeValue = null;
                }
            }

        }

        private async Task SetSelectedItem(AutoCompleteOption item)
        {
            if (item != null)
            {
                this._selectedValue = item.Value;
                this.SelectedItem = item;
                _inputComponent?.SetValue(this.SelectedItem.Label);

                if (OnSelectionChange.HasDelegate) await OnSelectionChange.InvokeAsync(this.SelectedItem);
            }
            this.ClosePanel();
        }

        private async Task OnOverlayTriggerVisibleChange(bool visible)
        {
            if (_parPanelVisible != visible)
            {
                _parPanelVisible = visible;
                if (OnPanelVisibleChange.HasDelegate) await OnPanelVisibleChange.InvokeAsync(visible);
                if (OnOpenChange.HasDelegate) await OnOpenChange.InvokeAsync(visible);
            }

            if (this._isOpened != visible)
            {
                this._isOpened = visible;
            }
        }

        void IAutoCompleteRef.SetActiveItem(AutoCompleteOption item)
        {
            SetActiveItem(item);
        }

        async Task IAutoCompleteRef.SetSelectedItem(AutoCompleteOption item)
        {
            await SetSelectedItem(item);
        }
    }

    public class AutoCompleteDataItem<TOption>
    {
        public AutoCompleteDataItem()
        {
        }

        public AutoCompleteDataItem(TOption value, string label)
        {
            Value = value;
            Label = label;
        }

        public TOption Value { get; set; }
        public string Label { get; set; }

        public bool IsDisabled { get; set; }
    }
}
