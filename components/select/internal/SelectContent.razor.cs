// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using AntDesign.Core.Extensions;
using AntDesign.Core.JsInterop.ObservableApi;
using AntDesign.JsInterop;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

#pragma warning disable 1591 // Disable missing XML comment

namespace AntDesign.Select.Internal
{
    public partial class SelectContent<TItemValue, TItem> : AntDomComponentBase
    {
        [CascadingParameter(Name = "ParentSelect")] internal SelectBase<TItemValue, TItem> ParentSelect { get; set; }
        [CascadingParameter(Name = "ParentLabelTemplate")] internal RenderFragment<TItem> ParentLabelTemplate { get; set; }
        [CascadingParameter(Name = "ParentMaxTagPlaceholerTemplate")] internal RenderFragment<IEnumerable<TItem>> ParentMaxTagPlaceholerTemplate { get; set; }
        [CascadingParameter(Name = "ShowSearchIcon")] internal bool ShowSearchIcon { get; set; }
        [CascadingParameter(Name = "ShowArrowIcon")] internal bool ShowArrowIcon { get; set; }
        [CascadingParameter(Name = "Loading")] internal bool Loading { get; set; }

        [Parameter]
        public string Prefix
        {
            get { return _prefix; }
            set
            {
                _prefix = value;
            }
        }

        [Parameter] public string Placeholder { get; set; }
        [Parameter] public RenderFragment<SelectTagRenderInfo<TItemValue, TItem>> TagRender { get; set; }
        [Parameter] public bool IsOverlayShow { get; set; }

        internal void RefreshActiveDescendant() => _ = InvokeAsync(StateHasChanged);

        [Parameter]
        public int MaxTagCount
        {
            get { return _maxTagCount; }
            set
            {
                if (_maxTagCount != value)
                {
                    _maxTagCount = value;
                    _calculatedMaxCount = _maxTagCount;
                }
            }
        }

        [Parameter] public EventCallback<ChangeEventArgs> OnInput { get; set; }
        [Parameter] public EventCallback<KeyboardEventArgs> OnKeyUp { get; set; }
        [Parameter] public EventCallback<KeyboardEventArgs> OnKeyDown { get; set; }
        [Parameter] public EventCallback<FocusEventArgs> OnFocus { get; set; }
        [Parameter] public EventCallback<FocusEventArgs> OnBlur { get; set; }
        [Parameter] public EventCallback<MouseEventArgs> OnMouseDown { get; set; }
        [Parameter] public EventCallback<MouseEventArgs> OnClick { get; set; }
        [Parameter] public int? TabIndex { get; set; }
        [Parameter] public int? MaxLength { get; set; }
        [Parameter] public EventCallback<MouseEventArgs> OnClearClick { get; set; }
        [Parameter] public EventCallback<SelectOptionItem<TItemValue, TItem>> OnRemoveSelected { get; set; }
        [Parameter] public string SearchValue { get; set; }
        [Parameter] public RenderFragment SearchIcon { get; set; }

        private string _previousSearchValue;
        private bool _hasSearchValue;

        protected override void OnParametersSet()
        {
            if (!_hasSearchValue || !string.Equals(_previousSearchValue, SearchValue, StringComparison.Ordinal))
            {
                _inputString = SearchValue ?? string.Empty;
                _previousSearchValue = SearchValue;
                _hasSearchValue = true;
            }

            base.OnParametersSet();
        }
        [Parameter] public int SearchDebounceMilliseconds { get; set; }
        [Inject] private IDomEventListener DomEventListener { get; set; }

        private const char Ellipse = (char)0x2026;
        private string _inputWidth;
        private bool _isInitialized;
        private string _prefix;
        private int _calculatedMaxCount;
        private decimal? _suffixFixedStart;
        private int _lastInputWidth;

        private ElementReference _ref;
        private ElementReference _overflow;
        private ElementReference _aggregateTag;
        private ElementReference _suffixRef;
        private DomRect _overflowElement;
        private DomRect _aggregateTagElement;
        private DomRect _suffixElement = new();
        private int _currentItemCount;
        private Guid _internalId = Guid.NewGuid();
        private bool _refocus;
        private Timer _debounceTimer;
        private string _inputString;
        private bool _firstRender;

        private bool _compositionInputting;

        /// <summary>
        /// Indicates whether the IME composition is in progress.
        /// During IME composition (e.g., typing Chinese characters), this property is true.
        /// </summary>
        internal bool IsComposing => _compositionInputting;

        protected override void OnInitialized()
        {
            if (!_isInitialized)
            {
                SetInputWidth();
            }
            _isInitialized = true;
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            // Keep the reflected HTML attribute in sync with the live value.
            // React serializes the current search text (and the empty value) in
            // the input markup; updating only the DOM property leaves outerHTML
            // stale and prevents reliable DOM parity inspection.
            await Js.InvokeVoidAsync(JSInteropConstants.SetDomAttribute, ParentSelect._inputRef,
                new Dictionary<string, string> { ["value"] = _inputString ?? string.Empty });

            if (firstRender)
            {
                _firstRender = true;
                // Readonly single selectors also use arrow-key navigation.
                // Prevent native page scrolling before the server keyup handler
                // runs, or the popup can move under the pointer and change the
                // active option a second time.
                await Js.InvokeVoidAsync(JSInteropConstants.AddPreventKeys, ParentSelect._inputRef, new[] { "ArrowUp", "ArrowDown" });
                await Js.InvokeVoidAsync(JSInteropConstants.AddPreventEnterOnOverlayVisible, ParentSelect._inputRef, ParentSelect._dropDownRef);
                if (ParentSelect.IsSearchEnabled)
                {
                    DomEventListener.AddShared<JsonElement>("window", "beforeunload", Reloading);
                }
                if (ParentSelect.IsResponsive)
                {
                    _currentItemCount = ParentSelect.GetOrderedSelectedItems().Count;
                    // An empty selector displays a placeholder without a rest tag.
                    // Observe the content now and measure the tag when it appears.
                    if (_aggregateTag.Id != null)
                        _aggregateTagElement = await Js.InvokeAsync<DomRect>(JSInteropConstants.GetBoundingClientRect, _aggregateTag, _aggregateTag.Id, true);

                    if (_suffixRef.Id != default)
                    {
                        _suffixElement = await Js.InvokeAsync<DomRect>(JSInteropConstants.GetBoundingClientRect, _suffixRef);
                    }
                    await DomEventListener.AddResizeObserver(_overflow, OnOveralyResize);
                    await CalculateResponsiveTags();
                }

                DomEventListener.AddExclusive<JsonElement>(ParentSelect._inputRef, "compositionstart", OnCompositionStart);
                DomEventListener.AddExclusive<JsonElement>(ParentSelect._inputRef, "compositionend", OnCompositionEndAsync);
                DomEventListener.AddExclusive<JsonElement>(ParentSelect._inputRef, "focusout", OnBlurInternal);
                DomEventListener.AddExclusive<JsonElement>(ParentSelect._inputRef, "focus", OnFocusInternal);
            }
            else if (_firstRender && ParentSelect.IsResponsive && _currentItemCount != ParentSelect.GetOrderedSelectedItems().Count)
            {
                _currentItemCount = ParentSelect.GetOrderedSelectedItems().Count;
                _aggregateTagElement = _currentItemCount == 0 || _aggregateTag.Id == null
                    ? null
                    : await Js.InvokeAsync<DomRect>(JSInteropConstants.GetBoundingClientRect, _aggregateTag);
                await CalculateResponsiveTags(_refocus);
            }

            await base.OnAfterRenderAsync(firstRender);
        }

        protected async Task OnOveralyResize(List<ResizeObserverEntry> entries)
        {
            await CalculateResponsiveTags(false, entries[0].ContentRect);
        }

        internal async Task CalculateResponsiveTags(bool forceInputFocus = false, DomRect entry = null)
        {
            if (!ParentSelect.IsResponsive || _aggregateTagElement == null)
                return;

            if (entry is null)
                _overflowElement = await Js.InvokeAsync<DomRect>(JSInteropConstants.GetBoundingClientRect, _overflow);
            else
                _overflowElement = entry;

            if (_overflowElement == null) return;
            var selectedItems = ParentSelect.GetOrderedSelectedItems();
            foreach (var item in selectedItems)
            {
                if (item.Width == 0)
                {
                    var itemElement = await Js.InvokeAsync<DomRect>(JSInteropConstants.GetBoundingClientRect, item.SelectedTagRef);
                    if (itemElement == null) return;
                    item.Width = itemElement.Width;
                }
            }

            // The prefix and arrow are siblings of the measured content, so only
            // the input shares this width with the tags and overflow indicator.
            var inputWidth = Math.Max(4m, _suffixElement?.Width ?? 0m) + (_inputString?.Length ?? 0) * 8;
            var (count, start) = MeasureTags(selectedItems, _overflowElement.Width, inputWidth, _aggregateTagElement.Width);
            if (_calculatedMaxCount != count || _suffixFixedStart != start)
            {
                _calculatedMaxCount = count;
                _suffixFixedStart = start;
                StateHasChanged();
            }

            //force focus on cursor
            if ((ParentSelect.IsDropdownShown() && ParentSelect.Open != true) || forceInputFocus)
            {
                var isFocused = await Js.InvokeAsync<bool>(JSInteropConstants.HasFocus, ParentSelect._inputRef);
                if (!isFocused)
                {
                    // Focus restoration runs after the popup has been positioned.
                    // Scrolling the trigger here would leave the overlay at its
                    // old viewport coordinates for the rest of the entrance.
                    await Js.FocusAsync(ParentSelect._inputRef, preventScroll: true);
                }
            }
        }

        internal static (int Count, decimal? SuffixStart) MeasureTags(
            IReadOnlyList<SelectOptionItem<TItemValue, TItem>> items, decimal width, decimal inputWidth, decimal restWidth)
        {
            decimal used = 0;
            var count = 0;
            while (count < items.Count && used + items[count].Width + inputWidth <= width)
            {
                used += items[count++].Width;
            }

            if (count == items.Count)
                return (count, null);

            // A wide overflow indicator may need the space of more than one tag.
            while (count > 0 && used + restWidth + inputWidth > width)
            {
                used -= items[--count].Width;
            }
            return (count, used + restWidth + inputWidth <= width ? used + restWidth : null);
        }

        private async Task OnInputChange(ChangeEventArgs e)
        {
            _inputString = e.Value.ToString();
            SetInputWidth();

            if (_compositionInputting)
            {
                return; // Don't trigger search during IME composition
            }

            if (SearchDebounceMilliseconds == 0)
            {
                await InvokeOnInput(e);
                return;
            }

            await DebounceInputChange(e);
        }

        private async Task DebounceInputChange(ChangeEventArgs e, bool ignoreDebounce = false)
        {
            if (ignoreDebounce is false)
            {
                DebounceInput(e);
                return;
            }

            if (_debounceTimer != null)
            {
                await _debounceTimer.DisposeAsync();
                _debounceTimer = null;
            }

            await InvokeOnInput(e);
        }

        private async Task InvokeOnInput(ChangeEventArgs e)
        {
            if (_compositionInputting)
            {
                return; // Double check to prevent search during IME composition
            }

            await OnInput.InvokeAsync(e);
        }

        private void DebounceInput(ChangeEventArgs e)
        {
            _debounceTimer?.Dispose();
            _debounceTimer = new Timer(DebounceTimerIntervalOnTick, e, SearchDebounceMilliseconds, SearchDebounceMilliseconds);
        }

        private void DebounceTimerIntervalOnTick(object state)
        {
            if (_compositionInputting)
            {
                return; // Don't trigger search if still in IME composition
            }

            InvokeAsync(async () => await DebounceInputChange((ChangeEventArgs)state, true));
        }

        internal virtual void OnCompositionStart(JsonElement e)
        {
            _compositionInputting = true;
        }

        internal virtual Task OnCompositionEndAsync(JsonElement e)
        {
            _compositionInputting = false;

            // Trigger search with current input value after IME composition ends
            if (!string.IsNullOrEmpty(_inputString))
            {
                var changeArgs = new ChangeEventArgs { Value = _inputString };
                return OnInputChange(changeArgs);
            }

            return Task.CompletedTask;
        }

        /// <summary>
        /// clear input value after the dropdown is closed if AutoClearSearchValue=true
        /// </summary>
        internal void ClearInput()
        {
            _inputString = string.Empty;
        }

        /// <summary>
        /// discovery search value after the dropdown is opened
        /// </summary>
        internal void DiscoverySearch()
        {
            _inputString = SearchValue;
        }

        private void SetInputWidth()
        {
            _inputWidth = string.Empty;
            if (ParentSelect.Mode != SelectMode.Default)
            {
                if (!string.IsNullOrWhiteSpace(_inputString))
                {
                    _inputWidth = $"width: {_inputString.Length}em;";
                    if (ParentSelect.IsResponsive && _lastInputWidth != _inputString.Length)
                    {
                        _lastInputWidth = _inputString.Length;
                        InvokeAsync(async () => await CalculateResponsiveTags());
                    }
                }
                else
                {
                    // rc-select measures the empty input's intrinsic 4px width
                    // and exposes it through this v6 CSS variable.
                    _inputWidth = "--select-input-width: 4;";
                }
            }
        }

        private string OverflowStyle(int order)
        {
            if (ParentSelect.HasTagCount || ParentSelect.IsResponsive)
            {
                if (_calculatedMaxCount < order + 1)
                {
                    return $"opacity: 0; height: 0px; overflow-y: hidden; order: {order}; pointer-events: none; position: absolute;";
                }
                return $"opacity: 1; order: {order};";
            }
            return "opacity: 1;";
        }

        private bool IsOverflowed(int order) =>
            (ParentSelect.HasTagCount || ParentSelect.IsResponsive) && _calculatedMaxCount < order + 1;

        private string FormatLabel(string label)
        {
            if (ParentSelect.MaxTagTextLength > 0)
            {
                return label.Length <= ParentSelect.MaxTagTextLength ? label : label.Substring(0, ParentSelect.MaxTagTextLength) + Ellipse;
            }
            return label;
        }

        /// <summary>
        /// Indicates that a page is being refreshed
        /// </summary>
        private bool _isReloading;

        private int _maxTagCount;

        private void Reloading(JsonElement jsonElement) => _isReloading = true;

        internal async Task RemovedItem()
        {
            if (ParentSelect.IsResponsive)
            {
                _refocus = true;
                await CalculateResponsiveTags();
            }
        }

        private string GetTagClass(SelectOptionItem<TItemValue, TItem> option) => ParentSelect.GetSemanticClass("item",
            $"{Prefix}-selection-item{(option.IsDisabled ? $" {Prefix}-selection-item-disabled" : string.Empty)}");

        private async Task RemoveClicked(MouseEventArgs e, SelectOptionItem<TItemValue, TItem> selectedOption)
        {
            if (e.Button == 0 && !ParentSelect.Disabled && !selectedOption.IsDisabled)
            {
                await OnRemoveSelected.InvokeAsync(selectedOption);
            }
        }

        private SelectTagRenderInfo<TItemValue, TItem> CreateTagRenderInfo(SelectOptionItem<TItemValue, TItem> selectedOption)
        {
            return new SelectTagRenderInfo<TItemValue, TItem>
            {
                Item = selectedOption.Item,
                Value = selectedOption.Value,
                Label = selectedOption.Label,
                Closable = !ParentSelect.Disabled && !selectedOption.IsDisabled,
                OnClose = EventCallback.Factory.Create<MouseEventArgs>(this, e => RemoveClicked(e, selectedOption))
            };
        }

        //TODO: Use built in @onfocus once https://github.com/dotnet/aspnetcore/issues/30070 is solved
        private async Task OnFocusInternal(JsonElement e) => await OnFocus.InvokeAsync(new());

        //TODO: Use built in @onblur once https://github.com/dotnet/aspnetcore/issues/30070 is solved
        private async Task OnBlurInternal(JsonElement e)
        {
            if (_compositionInputting)
            {
                _compositionInputting = false;
            }
            await OnBlur.InvokeAsync(new());
        }

        protected override void Dispose(bool disposing)
        {
            if (!_isReloading)
            {
                _ = InvokeAsync(async () =>
                {
                    await Task.Delay(100);
                    if (ParentSelect.IsResponsive)
                        await DomEventListener.DisposeResizeObserver(_overflow);
                    await Js.InvokeVoidAsync(JSInteropConstants.RemovePreventKeys, ParentSelect._inputRef);
                    await Js.InvokeVoidAsync(JSInteropConstants.RemovePreventEnterOnOverlayVisible, ParentSelect._inputRef);
                });
            }
            DomEventListener?.Dispose();
        }
    }
}
