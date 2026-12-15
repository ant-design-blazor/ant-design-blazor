// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using AntDesign.Core.Documentation;
using AntDesign.Internal;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace AntDesign
{
    /**
    <summary>
    <para>Mention component.</para>

    <h2>When To Use</h2>

    <para>When need to mention someone or something.</para>
    </summary>
    <seealso cref="MentionsOption" />
    */
    [Documentation(DocumentationCategory.Components, DocumentationType.DataEntry, "https://gw.alipayobjects.com/zos/alicdn/jPE-itMFM/Mentions.svg", Title = "Mentions", SubTitle = "提及")]
    public partial class Mentions : AntDomComponentBase
    {
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        private bool? _disabled;

        [Parameter]
        public bool Disable { get => _disabled ?? FormDisabled; set => _disabled = value; }

        /// <summary>Disable editing and selection. Alias for Disable.</summary>
        [Parameter] public bool Disabled { get => Disable; set => _disabled = value; }

        /// <summary>Display a button to clear the text.</summary>
        [Parameter] public bool AllowClear { get; set; }

        private bool _allowClearParameterSpecified;

        /// <summary>Clear-control options equivalent to React's object form of allowClear.</summary>
        [Parameter, PublicApi("6.7.0")] public AllowClearConfig AllowClearOptions { get; set; }

        /// <summary>Custom content for the clear button.</summary>
        [Parameter, PublicApi("6.7.0")] public RenderFragment ClearIconTemplate { get; set; }

        internal AllowClearConfig EffectiveAllowClearOptions => AllowClearOptions ?? ConfigProvider?.ResolvedMentions.AllowClearOptions;

        internal bool ShowClear => AllowClearOptions != null
            ? AllowClearOptions.Disabled != true
            : _allowClearParameterSpecified
                ? AllowClear
                : EffectiveAllowClearOptions != null
                    ? EffectiveAllowClearOptions.Disabled != true
                    : ConfigProvider?.ResolvedMentions.AllowClear == true;

        internal RenderFragment EffectiveClearIcon => EffectiveAllowClearOptions?.ClearIcon
            ?? ClearIconTemplate
            ?? ConfigProvider?.ResolvedMentions.ClearIcon;

        public override async Task SetParametersAsync(ParameterView parameters)
        {
            _allowClearParameterSpecified = parameters.TryGetValue<bool>(nameof(AllowClear), out _);
            await base.SetParametersAsync(parameters);
        }

        /// <summary>Called when the clear button is activated.</summary>
        [Parameter] public EventCallback OnClear { get; set; }

        /// <summary>Keep suggestions visible, for example when displaying an initial mention.</summary>
        [Parameter] public bool Open { get; set; }

        /// <summary>Resolve the suggestion popup container from the textarea.</summary>
        [Parameter] public Func<ElementReference, ElementReference> GetPopupContainer { get; set; }

        /// <summary>CSS classes for root, textarea, suffix and popup.</summary>
        [Parameter] public IReadOnlyDictionary<string, string> ClassNames { get; set; }

        /// <summary>Inline styles for the same semantic parts as ClassNames.</summary>
        [Parameter] public IReadOnlyDictionary<string, string> Styles { get; set; }

        private bool CanClear => !Disable && !Readonly && !string.IsNullOrEmpty(Value);

        [Parameter]
        public uint Rows { get; set; } = 3;

        [Parameter]
        public bool Focused { get; set; }

        [Parameter]
        public bool Readonly { get; set; }

        /// <summary>Preferred placement for the mentions suggestion popup.</summary>
        [Parameter]
        public Placement Placement { get; set; } = Placement.BottomLeft;

        [Parameter]
        public bool Loading { get; set; }

        /// <summary>
        /// Visual style of the mentions input. Defaults to outlined.
        /// </summary>
        [Parameter]
        public InputVariant? Variant { get; set; }

        /// <summary>
        /// Validation status of the mentions input.
        /// </summary>
        [Parameter]
        public FormValidateStatus? Status { get; set; }

        [Parameter]
        public Dictionary<string, object> Attributes { get; set; }

        [Inject]
        public IJSRuntime JS { get; set; }

        [Parameter]
        public string Placeholder { get; set; }

        [Parameter]
        public string Value { get; set; } = string.Empty;

        [Parameter]
        public EventCallback<string> ValueChanged { get; set; }

        /// <summary>Fires for edits, selection and clearing.</summary>
        [Parameter] public EventCallback<string> OnChange { get; set; }

        /// <summary>Fires with the selected option and the prefix that started the mention.</summary>
        [Parameter] public EventCallback<(MentionsDynamicOption option, string prefix)> OnSelect { get; set; }

        [Parameter] public EventCallback<FocusEventArgs> OnFocus { get; set; }

        [Parameter] public EventCallback<FocusEventArgs> OnBlur { get; set; }

        /// <summary>
        /// Dynamically load mention options for display when the user types a value after the prefix symbol
        /// </summary>
        [Parameter]
        public Func<string, CancellationToken, Task<IEnumerable<MentionsDynamicOption>>> LoadOptions { get; set; }

        [Parameter]
        public RenderFragment<MentionsTextareaTemplateOptions> TextareaTemplate { get; set; }

        /// <summary>
        /// Gets or sets the prefix used to identify special commands or keywords, split by ',' (e.g. "@,#").
        /// </summary>
        [Parameter]
        public string Prefix { get; set; } = DefaultPrefix;

        /// <summary>
        /// Triggered when searching with prefix
        /// </summary>
        [PublicApi("1.5.0")]
        [Parameter]
        public EventCallback<(string searchValue, string prefix)> OnSearch { get; set; }

        private const string DefaultPrefix = "@";
        private static readonly string[] _defaultPrefixes = [DefaultPrefix];
        private static readonly Regex _defaultPrefixesRegex = new($@"({Regex.Escape(DefaultPrefix)})([^{Regex.Escape(DefaultPrefix)}\s]+)\s", RegexOptions.Compiled | RegexOptions.CultureInvariant);

        private CancellationTokenSource _cancellationTokenSource;
        private string[] _prefixes;
        private string _lastPrefixSetting;
        private string _currentPrefix;
        private Regex _prefixsRegex;

        internal List<MentionsDynamicOption> OriginalOptions { get; set; } = [];
        internal List<MentionsDynamicOption> ShowOptions { get; } = [];

        private OverlayTrigger _overlayTrigger;
        private readonly ForwardRef _editor = new();
        private string _measureText;
        private bool _positionPending;
        private int? _selectionStart;
        private int _revision;
        private List<MentionsDynamicOption> CurrentOptions => ShowOptions.Count > 0 ? ShowOptions : OriginalOptions;
        private DotNetObjectReference<Mentions> _keyHandler;
        internal string ActiveOptionValue { get; set; }
        internal int ActiveOptionIndex => CurrentOptions.FindIndex(x => x.Value == ActiveOptionValue);

        private void SetClassMap()
        {
            var prefixCls = "ant-mentions";
            ClassMapper.Clear()
                .Add(prefixCls)
                .Add($"{prefixCls}-css-var")
                .Add($"{prefixCls}-{(Variant ?? FormVariant ?? InputVariant.Outlined).ToString().ToLowerInvariant()}")
                .If($"{prefixCls}-disable {prefixCls}-disabled", () => Disable)
                .If($"{prefixCls}-has-suffix", () => AllowClear)
                .If($"{prefixCls}-focused", () => Focused)
                .GetIf(() => $"{prefixCls}-status-{Status.Value.ToString().ToLowerInvariant()}", () => Status is FormValidateStatus.Error or FormValidateStatus.Warning)
                .If($"{prefixCls}-rtl", () => RTL);
        }

        protected override void OnParametersSet()
        {
            base.OnParametersSet();
            Value ??= string.Empty;
            SetClassMap();
            InitializePrefixes();
            if (Open && !string.IsNullOrEmpty(Value))
            {
                var last = _prefixes.Select(prefix => (prefix, index: Value.LastIndexOf(prefix, StringComparison.Ordinal)))
                    .OrderByDescending(item => item.index).FirstOrDefault();
                if (last.index >= 0 && last.prefix != null)
                {
                    _currentPrefix = last.prefix;
                    _measureText = Value[..(last.index + last.prefix.Length)];
                }
            }
        }

        private void InitializePrefixes()
        {
            if (_prefixes != null && _lastPrefixSetting == Prefix) return;
            _lastPrefixSetting = Prefix;
            var p = Prefix;
            if (p == DefaultPrefix || string.IsNullOrWhiteSpace(p))
            {
                _prefixes = _defaultPrefixes;
                _prefixsRegex = _defaultPrefixesRegex;
                return;
            }

#if NET5_0_OR_GREATER
            _prefixes = [.. p.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .OrderByDescending(s => s.Length)
                .ThenBy(s => s, StringComparer.InvariantCulture)];
#else
            _prefixes = [.. p.Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Select(s => s.Trim())
                .OrderByDescending(s => s.Length)
                .ThenBy(s => s, StringComparer.InvariantCulture)];
#endif
            if (_prefixes.Length == 0 || _prefixes.SequenceEqual(_defaultPrefixes))
            {
                _prefixes = _defaultPrefixes;
                _prefixsRegex = _defaultPrefixesRegex;
                return;
            }

            var alternation = string.Join('|', _prefixes.Select(Regex.Escape));
            var forbiddenChars = Regex.Escape(string.Concat(_prefixes)); // chars to exclude in name char class
            var pattern = $@"({alternation})([^{forbiddenChars}\s]+)\s";
            // Compile once for reuse. If prefixes change frequently, consider removing Compiled.
            _prefixsRegex = new Regex(pattern, RegexOptions.Compiled | RegexOptions.CultureInvariant);
        }

        internal void AddOption(MentionsOption option)
        {
            if (option == null) return;

            var options = OriginalOptions;
            if (!options.Exists(x => x.Value == option.Value))
            {
                if (Open && options.Count == 0) ActiveOptionValue = option.Value;
                options.Add(new()
                {
                    Value = option.Value,
                    Display = option.ChildContent
                });
            }
        }

        public List<(string name, string prefix)> GetMentionNames()
        {
            var result = new List<(string name, string prefix)>();
            foreach (Match m in _prefixsRegex.Matches(Value))
            {
                // group1 = prefix, group2 = name
                result.Add((m.Groups[2].Value, m.Groups[1].Value));
            }
            return result;
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                try
                {
                    _keyHandler = DotNetObjectReference.Create(this);
                    await JsInvokeAsync(JSInteropConstants.SetEditorKeyHandler, _keyHandler, _editor.Current);
                }
                catch (JSException)
                {
                    // Ignore JS exceptions during test scenarios
                }
            }
            await base.OnAfterRenderAsync(firstRender);
            if (_positionPending)
            {
                _positionPending = false;
                if (_overlayTrigger.IsOverlayShow())
                    await _overlayTrigger.GetOverlayComponent().UpdatePosition();
                else
                    await _overlayTrigger.Show();
            }
            if (_selectionStart is int position)
            {
                _selectionStart = null;
                await JS.InvokeVoidAsync(JSInteropConstants.SetSelectionStart, _editor.Current, position);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _revision++;
                _keyHandler?.Dispose();
                _cancellationTokenSource?.Cancel();
            }
            base.Dispose(disposing);
        }

        [JSInvokable]
        public void PrevOption() => MoveActive(-1);

        [JSInvokable]
        public void NextOption() => MoveActive(1);

        private void MoveActive(int delta)
        {
            var options = CurrentOptions;
            if (options.Count == 0) return;
            var index = (ActiveOptionIndex + delta + options.Count) % options.Count;
            Activate(options[index].Value);
        }

        internal void Activate(string value)
        {
            if (value == ActiveOptionValue) return;
            ActiveOptionValue = value;
            _overlayTrigger?.GetOverlayComponent()?.RefreshOverlayContent();
        }

        [JSInvokable]
        public async Task EnterOption()
        {
            if (!string.IsNullOrEmpty(ActiveOptionValue))
            {
                await ItemClick(ActiveOptionValue);
            }
        }

        private async Task HandlePopupVisibility(bool visible)
        {
            // A closed overlay must release Arrow and Enter even when dismissed by an outside click.
            if (!visible || Open)
                await JS.InvokeVoidAsync(JSInteropConstants.SetPopShowFlag, visible, _editor.Current);
        }

        private async Task HideOverlay()
        {
            _revision++;
            _cancellationTokenSource?.Cancel();
            _positionPending = false;
            _measureText = null;
            await _overlayTrigger.Hide();
        }

        private async Task ShowOverlay(int prefixEnd)
        {
            // Position after Blazor has rendered the new prefix into the measurement element.
            _measureText = Value[..prefixEnd];
            _positionPending = true;
            await JS.InvokeVoidAsync(JSInteropConstants.SetPopShowFlag, true, _editor.Current);
            await InvokeStateHasChangedAsync();
        }

        private async Task OnKeyDown(KeyboardEventArgs args)
        {
            if (args.Key == "Escape")
            {
                await HideOverlay();
                return;
            }
        }

        private async Task NotifyChangeAsync()
        {
            await ValueChanged.InvokeAsync(Value);
            await OnChange.InvokeAsync(Value);
        }

        private async Task ClearAsync()
        {
            if (!CanClear) return;
            ShowOptions.Clear();
            ActiveOptionValue = null;
            Value = string.Empty;
            await HideOverlay();
            await NotifyChangeAsync();
            await OnClear.InvokeAsync();
        }

        private async Task OnInput(ChangeEventArgs args)
        {
            if (Disable || Readonly) return;
            var revision = ++_revision;
            _cancellationTokenSource?.Cancel();
            Value = args.Value?.ToString() ?? string.Empty;
            await NotifyChangeAsync();
            var cursor = await JS.InvokeAsync<int>(JSInteropConstants.GetProp, _editor.Current, "selectionStart");
            if (revision != _revision) return;

            if (cursor <= 0 || cursor > Value.Length)
            {
                await HideOverlay();
                return;
            }
            var last = _prefixes
                .Select(prefix => (prefix, index: Value.AsSpan(0, cursor).LastIndexOf(prefix)))
                .Where(item => item.index >= 0)
                .OrderByDescending(item => item.index)
                .FirstOrDefault();
            if (last.prefix == null)
            {
                await HideOverlay();
                return;
            }

            _currentPrefix = last.prefix;
            var prefixEnd = last.index + last.prefix.Length;
            var search = Value[prefixEnd..cursor];
            if (search.Any(char.IsWhiteSpace))
            {
                await HideOverlay();
                return;
            }

            await OnSearch.InvokeAsync((search, last.prefix));
            if (revision != _revision) return;
            if (LoadOptions == null)
            {
                SetOptionsToShow(OriginalOptions.Where(x => x.Value.Contains(search, StringComparison.OrdinalIgnoreCase)));
            }
            else
            {
                using var request = new CancellationTokenSource();
                _cancellationTokenSource = request;
                try
                {
                    var options = await LoadOptions(search, request.Token);
                    if (revision != _revision || request.IsCancellationRequested) return;
                    SetOptionsToShow(options);
                }
                catch (OperationCanceledException) when (request.IsCancellationRequested)
                {
                    return;
                }
                finally
                {
                    if (_cancellationTokenSource == request) _cancellationTokenSource = null;
                }
            }

            if (ShowOptions.Count > 0)
                await ShowOverlay(prefixEnd);
            else
                await HideOverlay();
        }

        private void SetOptionsToShow(IEnumerable<MentionsDynamicOption> optionsToShow)
        {
            ShowOptions.Clear();
            ShowOptions.AddRange(optionsToShow);

            // Set active option to first option if available
            if (ShowOptions.Count > 0)
            {
                ActiveOptionValue = ShowOptions[0].Value;
            }
            else
            {
                ActiveOptionValue = null;
            }

#if NET10_0_OR_GREATER
            // Refresh the overlay component to detect changes in ShowOptions list (.NET 10 compatibility)
            _overlayTrigger?.GetOverlayComponent()?.RefreshComponentState();
#endif
        }

        internal async Task ItemClick(string optionValue)
        {
            try
            {
                var focusPosition = await JS.InvokeAsync<int>(JSInteropConstants.GetProp, _editor.Current, "selectionStart");
                if (Disable || Readonly) return;
                var prefix = _currentPrefix ?? _prefixes.FirstOrDefault() ?? DefaultPrefix;
                var option = CurrentOptions.FirstOrDefault(item => item.Value == optionValue);
                if (option == null) return;
                if (Open && focusPosition == 0) focusPosition = Value.Length;
                if (focusPosition < 0 || focusPosition > Value.Length) return;
                var lastPrefixIndex = Value.AsSpan(0, focusPosition).LastIndexOf(prefix);
                var preText = lastPrefixIndex >= 0
                    ? Value.AsSpan(0, lastPrefixIndex)
                    : Value.AsSpan(0, focusPosition);
                if (preText.EndsWith([' '])) preText = preText[..^1];
                var nextText = Value.AsSpan(focusPosition);
                if (nextText.StartsWith([' '])) nextText = nextText[1..];
                var tailLength = nextText.Length;

                Value = new StringBuilder()
                    .Append(preText)
                    .Append(preText.Length == 0 ? string.Empty : " ").Append(prefix).Append(optionValue).Append(' ')
                    .Append(nextText)
                    .ToString();
                await NotifyChangeAsync();

                _selectionStart = Value.Length - tailLength;
                await OnSelect.InvokeAsync((option, prefix));
                await HideOverlay();
                await InvokeStateHasChangedAsync();
            }
            catch (JSException)
            {
                // Ignore JS exceptions during test scenarios
            }
        }
    }
}
