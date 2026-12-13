// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using AntDesign.Core.Documentation;
using AntDesign.Core.JsInterop.ObservableApi;
using AntDesign.JsInterop;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace AntDesign
{
    /**
    <summary>
    <para>Basic text writing, including headings, body text, lists, and more.</para>

    <h2>When To Use</h2>

    <list type="bullet">
        <item>When need to display a title or paragraph contents in Articles/Blogs/Notes.</item>
        <item>When you need copyable/editable/ellipsis texts.</item>
    </list>
    </summary>
    <seealso cref="Text"/>
    <seealso cref="Title"/>
    <seealso cref="Paragraph"/>
    */
    [Documentation(DocumentationCategory.Components,
        DocumentationType.General,
        "https://gw.alipayobjects.com/zos/alicdn/GOM1KQ24O/Typography.svg",
        Columns = 1,
        Title = "Typography",
        SubTitle = "排版",
        OutputApi = false)]
    public abstract class TypographyBase : AntDomComponentBase
    {
        /// <summary>
        /// Code style
        /// </summary>
        /// <default value="false"/>
        [Parameter]
        public bool Code { get; set; } = false;

        /// <summary>
        /// If the text can be copied or not. Will add a copy icon to end of text if true.
        /// </summary>
        /// <default value="false"/>
        [Parameter]
        public bool Copyable { get; set; } = false;

        /// <summary>
        /// Configure what happens when copying
        /// </summary>
        [Parameter]
        public TypographyCopyableConfig CopyConfig { get; set; }

        /// <summary>Configure the position of the editable/copy action group.</summary>
        [Parameter]
        public TypographyActionsConfig Actions { get; set; }

        /// <summary>
        /// Strikethrough style
        /// </summary>
        /// <default value="false"/>
        [Parameter]
        public bool Delete { get; set; } = false;

        /// <summary>
        /// Disabled style
        /// </summary>
        /// <default value="false"/>
        [Parameter]
        public bool Disabled { get; set; } = false;

        /// <summary>
        /// Control if editable or not
        /// </summary>
        /// <default value="false"/>
        [Parameter]
        public bool Editable { get; set; } = false;

        /// <summary>
        /// Configure editing
        /// </summary>
        [Parameter]
        public TypographyEditableConfig EditConfig { get; set; }

        /// <summary>
        /// Display ellipsis when text overflows. Should set width when ellipsis needed
        /// </summary>
        /// <default value="false"/>
        [Parameter]
        public bool Ellipsis { get; set; } = false;

        /// <summary>
        /// Configure ellipsis
        /// </summary>
        [Parameter]
        public TypographyEllipsisConfig EllipsisConfig { get; set; }

        /// <summary>
        /// Highlight the text
        /// </summary>
        [Parameter]
        public bool Mark { get; set; } = false;

        /// <summary>
        /// Underline the text
        /// </summary>
        [Parameter]
        public bool Underline { get; set; } = false;

        /// <summary>
        /// Bold the text
        /// </summary>
        [Parameter]
        public bool Strong { get; set; } = false;

        /// <summary>
        /// Show a shimmer effect while the text is being generated.
        /// </summary>
        /// <default value="false" />
        [Parameter]
        [PublicApi("6.7.0")]
        public bool Shimmer { get; set; }

        /// <summary>
        /// Customize the shimmer animation timing.
        /// </summary>
        [Parameter]
        [PublicApi("6.7.0")]
        public TypographyShimmerConfig ShimmerConfig { get; set; }

        /// <summary>
        /// Italic style
        /// </summary>
        [Parameter]
        public bool Italic { get; set; }

        /// <summary>
        /// Native title attribute shown by the browser on hover.
        /// </summary>
        [Parameter]
        public string Title { get; set; }

        /// <summary>
        /// Callback executed when the user edits the content
        /// </summary>
        [Parameter]
        public EventCallback<string> OnChange { get; set; }

        /// <summary>
        /// Content type - styles text. Possible values: secondary, warning, danger
        /// </summary>
        [Parameter]
        public TextElementType? Type { get; set; }

        /// <summary>
        /// Content to wrap
        /// </summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        [Parameter] public IReadOnlyDictionary<string, string> ClassNames { get; set; }
        [Parameter] public IReadOnlyDictionary<string, string> Styles { get; set; }
        [Parameter] public EventCallback<MouseEventArgs> OnClick { get; set; }

        private string ActionClass(string initial) => SemanticSlots.Class(ClassNames, "action", $"{initial} {PrefixName}-action");

        protected bool Editing => _editing;

        private bool _editing = false;
        private bool _ellipsisExpanded;
        private TypographyEllipsisConfig _lastEllipsisConfig;
        private string _editingText;
        private bool _copyCompleted;
        private int _copyFeedbackVersion;
        private string _editingOriginalText;
        private bool _ellipsisMiddleInteractive;
        private IDomEventListener _ellipsisMiddleResizeListener;

        [Inject]
        private DomEventService DomEventService { get; set; }

        protected abstract string HtmlType { get; }

        protected virtual bool IsKeyboard => false;

        protected virtual void AddElementAttributes(RenderTreeBuilder builder, int sequence) { }

        private const string PrefixName = "ant-typography";

        protected override void OnInitialized()
        {
            base.OnInitialized();
            SetClassMap();
        }

        protected override void OnParametersSet()
        {
            base.OnParametersSet();

            if (EditConfig?.Editing is bool editing)
            {
                if (editing && !_editing)
                {
                    _editingOriginalText = _editingText = EditConfig.Text;
                }
                _editing = editing;
            }

            if (!ReferenceEquals(_lastEllipsisConfig, EllipsisConfig))
            {
                _lastEllipsisConfig = EllipsisConfig;
                _ellipsisExpanded = EllipsisConfig?.Expanded ?? EllipsisConfig?.DefaultExpanded ?? false;
            }
            else if (EllipsisConfig?.Expanded is bool expanded)
            {
                _ellipsisExpanded = expanded;
            }
        }

        private void SetClassMap()
        {
            ClassMapper
                .Add(PrefixName)
                .GetIf(() => $"{PrefixName}-{Type.ToString().ToLowerInvariant()}", () => Type.HasValue)
                .GetIf(() => $"{PrefixName}-link", () => HtmlType == "a")
                .GetIf(() => $"{PrefixName}-{HtmlType}", () => Editing)
                .If($"{PrefixName}-disabled", () => Disabled)
                .If($"{PrefixName}-ellipsis", () => IsEllipsisEnabled && !IsEllipsisExpanded)
                .If($"{PrefixName}-ellipsis-single-line", () => IsCssSingleLineEllipsis)
                .If($"{PrefixName}-ellipsis-multiple-line", () => IsCssMultiLineEllipsis)
                .If($"{PrefixName}-edit-content", () => Editing)
                .If($"{PrefixName}-shimmer", () => IsShimmerEnabled)
                .If($"{PrefixName}-rtl", () => RTL);
        }

        private bool IsShimmerEnabled => Shimmer || ShimmerConfig != null;

        private double ShimmerMotionTime => ShimmerConfig?.MotionTime ?? 1;

        private double ShimmerWaitTime => ShimmerConfig?.WaitTime ?? 1;

        private bool IsEllipsisEnabled => Ellipsis || EllipsisConfig != null;

        private bool IsEllipsisExpanded => EllipsisConfig?.Expanded ?? _ellipsisExpanded;

        private int EllipsisRows => Math.Max(1, EllipsisConfig?.Rows ?? 1);

        private bool IsCssSingleLineEllipsis => IsEllipsisEnabled
            && !IsEllipsisExpanded
            && (!HasCustomEllipsisSuffix || HtmlType == "span")
            && EllipsisRows == 1;

        private bool IsCssMultiLineEllipsis => IsEllipsisEnabled
            && !IsEllipsisExpanded
            && !HasCustomEllipsisSuffix
            && !CanToggleEllipsis
            && EllipsisRows > 1;

        private bool HasCustomEllipsisSuffix => !string.IsNullOrWhiteSpace(EllipsisConfig?.Suffix)
            && EllipsisConfig.Suffix != "...";

        private string TypographyStyle
        {
            get
            {
                var style = Style;

                if (IsCssMultiLineEllipsis)
                {
                    style = AppendStyle(style, $"-webkit-line-clamp: {EllipsisRows};");
                }
                else if (HasCustomEllipsisSuffix && HtmlType != "span" && !IsEllipsisExpanded)
                {
                    style = AppendStyle(style, "position: relative;");
                }

                if (IsShimmerEnabled)
                {
                    style = AppendStyle(style, $"--ant-typography-shimmer-motion-time: {ShimmerMotionTime.ToString(CultureInfo.InvariantCulture)}; --ant-typography-shimmer-wait-time: {ShimmerWaitTime.ToString(CultureInfo.InvariantCulture)};");
                }

                // React renders an empty style attribute for expandable
                // ellipsis roots; preserve that DOM detail when no inline
                // typography style is supplied.
                return CanToggleEllipsis && style == null ? string.Empty : style;
            }
        }

        private static string AppendStyle(string current, string addition)
        {
            if (string.IsNullOrWhiteSpace(current)) return addition;

            var normalized = current.TrimEnd();
            return $"{normalized}{(normalized.EndsWith(";", StringComparison.Ordinal) ? "" : ";")} {addition}";
        }

        private RenderFragment CopyIcon()
        {
            return builder =>
            {
                var tooltipTitle = CopyConfig?.TooltipsEnabled == false
                    ? null
                    : CopyConfig?.Tooltips?.ElementAtOrDefault(_copyCompleted ? 1 : 0) ?? (_copyCompleted ? "Copied" : "Copy");
                builder.OpenComponent<Tooltip>(12);
                builder.AddAttribute(13, nameof(Tooltip.Title), tooltipTitle);
                builder.AddAttribute(14, nameof(Tooltip.Disabled), string.IsNullOrWhiteSpace(tooltipTitle));
                builder.AddAttribute(15, nameof(Tooltip.Unbound), (RenderFragment<ForwardRef>)(forwardRef => buttonBuilder =>
                {
                    buttonBuilder.OpenElement(0, "button");
                    buttonBuilder.AddAttribute(1, "type", "button");
                    buttonBuilder.AddAttribute(2, "aria-label", tooltipTitle ?? "Copy");
                    buttonBuilder.AddAttribute(3, "onclick", EventCallback.Factory.Create(this, Copy));
                    buttonBuilder.AddAttribute(4, "class", ActionClass($"{PrefixName}-copy{(_copyCompleted ? $" {PrefixName}-copy-success" : string.Empty)}"));
                    buttonBuilder.AddAttribute(5, "style", SemanticSlots.Style(Styles, "action"));
                    buttonBuilder.AddEventStopPropagationAttribute(6, "onclick", true);
                    if (CopyConfig?.TabIndex is int tabIndex)
                    {
                        buttonBuilder.AddAttribute(7, "tabindex", tabIndex);
                    }
                    buttonBuilder.AddElementReferenceCapture(8, reference => forwardRef.Current = reference);
                    if ((_copyCompleted ? CopyConfig?.CopiedIcon : CopyConfig?.Icon) is RenderFragment customIcon)
                    {
                        buttonBuilder.AddContent(8, customIcon);
                    }
                    else
                    {
                        buttonBuilder.OpenComponent<Icon>(8);
                        buttonBuilder.AddAttribute(9, "Type", _copyCompleted ? "check" : "copy");
                        buttonBuilder.AddAttribute(10, "Theme", IconThemeType.Outline);
                        buttonBuilder.CloseComponent();
                    }
                    buttonBuilder.CloseElement();
                }));
                builder.CloseComponent();
            };
        }

        private RenderFragment EditIcon()
        {
            return builder =>
            {
                var tooltipTitle = EditConfig?.TooltipEnabled == false ? null : EditConfig?.Tooltip ?? "Edit";
                builder.OpenComponent<Tooltip>(20);
                builder.AddAttribute(21, nameof(Tooltip.Title), tooltipTitle);
                builder.AddAttribute(22, nameof(Tooltip.Disabled), string.IsNullOrWhiteSpace(tooltipTitle));
                builder.AddAttribute(23, nameof(Tooltip.Unbound), (RenderFragment<ForwardRef>)(forwardRef => buttonBuilder =>
                {
                    buttonBuilder.OpenElement(0, "button");
                    buttonBuilder.AddAttribute(1, "class", ActionClass($"{PrefixName}-edit"));
                    buttonBuilder.AddAttribute(2, "type", "button");
                    buttonBuilder.AddAttribute(3, "tabindex", EditConfig?.TabIndex ?? 0);
                    buttonBuilder.AddAttribute(4, "aria-label", tooltipTitle ?? "Edit");
                    buttonBuilder.AddAttribute(5, "style", SemanticSlots.Style(Styles, "action"));
                    buttonBuilder.AddAttribute(6, "onclick", EventCallback.Factory.Create(this, ToggleEditing));
                    buttonBuilder.AddEventStopPropagationAttribute(7, "onclick", true);
                    buttonBuilder.AddElementReferenceCapture(11, reference => forwardRef.Current = reference);
                    if (EditConfig?.Icon is RenderFragment customIcon)
                    {
                        buttonBuilder.AddContent(8, customIcon);
                    }
                    else
                    {
                        buttonBuilder.OpenComponent<Icon>(8);
                        buttonBuilder.AddAttribute(9, "Type", "edit");
                        buttonBuilder.AddAttribute(10, "Theme", IconThemeType.Outline);
                        buttonBuilder.CloseComponent();
                    }
                    buttonBuilder.CloseElement();
                }));
                builder.CloseComponent();
            };
        }

        private RenderFragment EditTextArea()
        {
            return builder =>
            {
                builder.OpenComponent<TextArea>(4);
                builder.AddAttribute(5, nameof(TextArea.Class), SemanticSlots.Class(ClassNames, "textarea", $"{PrefixName}-textarea"));
                builder.AddAttribute(6, nameof(TextArea.Rows), (uint)1);
                builder.AddAttribute(7, nameof(TextArea.AutoSize), EditConfig.AutoSize);
                builder.AddAttribute(8, nameof(TextArea.MaxLength), EditConfig.MaxLength);
                builder.AddAttribute(9, nameof(TextArea.AutoFocus), true);
                builder.AddAttribute(10, nameof(TextArea.BindOnInput), true);
                if (EditConfig.MinRows.HasValue)
                {
                    builder.AddAttribute(11, nameof(TextArea.MinRows), EditConfig.MinRows.Value);
                }
                if (EditConfig.MaxRows.HasValue)
                {
                    builder.AddAttribute(12, nameof(TextArea.MaxRows), EditConfig.MaxRows.Value);
                }
                builder.AddAttribute(13, "Value", _editingText);
                builder.AddAttribute(14, nameof(TextArea.OnInput), EventCallback.Factory.Create<ChangeEventArgs>(this, OnEditableInput));
                builder.AddAttribute(15, "ValueChanged", EventCallback.Factory.Create<string>(this, OnEditableValueChange));
                builder.AddAttribute(16, nameof(TextArea.OnBlur), EventCallback.Factory.Create<FocusEventArgs>(this, ConfirmEdit));
                builder.AddAttribute(17, nameof(TextArea.OnKeyUp), EventCallback.Factory.Create<KeyboardEventArgs>(this, OnEditKeyUp));
                if (Styles != null && Styles.TryGetValue("textarea", out var textareaStyle))
                {
                    builder.AddAttribute(18, nameof(TextArea.Styles), new Dictionary<string, string> { ["textarea"] = textareaStyle });
                }
                builder.CloseComponent();

                if (!EditConfig.HideEnterIcon)
                {
                    builder.OpenElement(18, "span");
                    builder.AddAttribute(19, "class", $"{PrefixName}-edit-content-confirm");
                    builder.AddAttribute(20, "onclick", EventCallback.Factory.Create(this, ConfirmEdit));
                    if (EditConfig.EnterIcon is RenderFragment customEnterIcon)
                    {
                        builder.AddContent(21, customEnterIcon);
                    }
                    else
                    {
                        builder.OpenComponent<Icon>(21);
                        builder.AddAttribute(22, "Style", "border: 0px; background: transparent; padding: 0px; line-height: inherit;");
                        builder.AddAttribute(23, "Type", "enter");
                        builder.CloseComponent();
                    }
                    builder.CloseElement();
                }
            };
        }

        private RenderFragment GetContent()
        {
            return builder =>
            {
                if (Italic) builder.OpenElement(3, "i");
                if (IsKeyboard) builder.OpenElement(4, "kbd");
                if (Mark) builder.OpenElement(5, "mark");
                if (Code) builder.OpenElement(6, "code");
                if (Delete) builder.OpenElement(7, "del");
                if (Underline) builder.OpenElement(8, "u");
                if (Strong) builder.OpenElement(9, "strong");

                builder.AddContent(10, ChildContent);

                if (Strong) builder.CloseElement();
                if (Underline) builder.CloseElement();
                if (Delete) builder.CloseElement();
                if (Code) builder.CloseElement();
                if (Mark) builder.CloseElement();
                if (IsKeyboard) builder.CloseElement();
                if (Italic) builder.CloseElement();
            };
        }

        private RenderFragment GetEllipsisContent()
        {
            return builder =>
            {
                if (HasCustomEllipsisSuffix && HtmlType == "span")
                {
                    if (!_ellipsisMiddleInteractive || IsEllipsisExpanded)
                    {
                        builder.AddContent(60, GetContent());
                        builder.AddContent(61, EllipsisConfig.Suffix);
                    }
                    else
                    {
                        builder.OpenElement(62, "span");
                        builder.AddAttribute(63, "aria-hidden", "true");
                        builder.AddContent(64, GetContent());
                        builder.CloseElement();
                        builder.OpenElement(65, "span");
                        builder.AddAttribute(66, "aria-hidden", "true");
                        builder.AddContent(67, "...");
                        builder.CloseElement();
                        builder.AddContent(68, EllipsisConfig.Suffix);
                    }
                    return;
                }

                if (CanToggleEllipsis && !IsEllipsisExpanded)
                {
                    builder.OpenElement(60, "span");
                    builder.AddAttribute(61, "aria-hidden", "true");
                    builder.AddContent(62, GetContent());
                    builder.CloseElement();
                    builder.OpenElement(63, "span");
                    builder.AddAttribute(64, "aria-hidden", "true");
                    builder.AddContent(65, "...");
                    builder.CloseElement();
                }
                else
                {
                    builder.AddContent(60, GetContent());
                }

                if (HasCustomEllipsisSuffix)
                {
                    builder.OpenElement(64, "span");
                    builder.AddAttribute(65, "class", "ant-typography-ellipsis-suffix");
                    if (!IsEllipsisExpanded)
                    {
                        builder.AddAttribute(66, "style", "position: absolute; right: 0; bottom: 0; padding-inline-start: 0.25em; background: var(--ant-color-bg-container, #fff);");
                    }
                    builder.AddContent(67, EllipsisConfig.Suffix);
                    builder.CloseElement();
                }
            };
        }

        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            builder.OpenElement(1, _editing ? "div" : HtmlType);
            AddElementAttributes(builder, 2);
            builder.AddAttribute(3, "aria-busy", IsShimmerEnabled ? "true" : null);
            builder.AddAttribute(4, "class", SemanticSlots.Class(ClassNames, "root", ClassMapper.Class));
            builder.AddAttribute(5, "style", SemanticSlots.Style(Styles, "root", TypographyStyle));
            builder.AddAttribute(6, "title", Title);
            builder.AddMultipleAttributes(7, GetAdditionalAttributes(null));
            var editOnClick = Editable && !Editing && EditConfig?.TriggerType is TypographyEditableTriggerType.Text or TypographyEditableTriggerType.Both;
            if (editOnClick || OnClick.HasDelegate)
            {
                builder.AddAttribute(8, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, args =>
                {
                    if (editOnClick) ToggleEditing();
                    return OnClick.InvokeAsync(args);
                }));
            }
            builder.AddElementReferenceCapture(9, r => Ref = r);

            if (Editing && EditConfig != null)
            {
                builder.AddContent(10, EditTextArea());
            }
            else
            {
                builder.AddContent(11, GetEllipsisContent());
                var showEdit = Editable && (EditConfig == null
                    || EditConfig.TriggerType is TypographyEditableTriggerType.Icon or TypographyEditableTriggerType.Both);
                if (CanToggleEllipsis || showEdit || Copyable)
                {
                    var placement = Actions?.Placement == TypographyActionPlacement.Start ? $" {PrefixName}-actions-start" : "";
                    builder.OpenElement(12, "span");
                    builder.AddAttribute(13, "class", SemanticSlots.Class(ClassNames, "actions", $"{PrefixName}-actions{placement}"));
                    // Unbound tooltips emit whitespace between their triggers. Keep the button margins as the only gap.
                    builder.AddAttribute(14, "style", SemanticSlots.Style(Styles, "actions", showEdit && Copyable ? "display:inline-flex;align-items:baseline" : null));
                    if (CanToggleEllipsis)
                    {
                        builder.OpenElement(15, "button");
                        builder.AddAttribute(16, "type", "button");
                        builder.AddAttribute(17, "class", ActionClass(IsEllipsisExpanded ? "ant-typography-collapse" : "ant-typography-expand"));
                        builder.AddAttribute(18, "style", SemanticSlots.Style(Styles, "action"));
                        builder.AddAttribute(19, "aria-label", IsEllipsisExpanded
                            ? LocaleProvider.CurrentLocale.Text.Collapse
                            : LocaleProvider.CurrentLocale.Text.Expand);
                        builder.AddAttribute(20, "onclick", EventCallback.Factory.Create(this, ToggleEllipsis));
                        builder.AddEventStopPropagationAttribute(21, "onclick", true);
                        builder.AddContent(22, IsEllipsisExpanded ? EllipsisConfig.CollapseSymbol : EllipsisConfig.Symbol);
                        builder.CloseElement();
                    }
                    if (showEdit) builder.AddContent(23, EditIcon());
                    if (Copyable) builder.AddContent(24, CopyIcon());
                    builder.CloseElement();
                }
            }
            builder.CloseElement();
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);

            if (EllipsisConfig?.Expandable == true)
            {
                await Js.InvokeVoidAsync(JSInteropConstants.TypographyComponentHelper.UpdateExpandableEllipsisLabel, Ref, EllipsisRows);
            }

            if (!HasCustomEllipsisSuffix || HtmlType != "span")
            {
                _ellipsisMiddleResizeListener?.Dispose();
                _ellipsisMiddleResizeListener = null;
                return;
            }

            if (IsEllipsisExpanded)
            {
                _ellipsisMiddleResizeListener?.Dispose();
                _ellipsisMiddleResizeListener = null;
                return;
            }

            if (!_ellipsisMiddleInteractive)
            {
                _ellipsisMiddleInteractive = true;
                await InvokeAsync(StateHasChanged);
                return;
            }

            await Js.InvokeVoidAsync(JSInteropConstants.TypographyComponentHelper.UpdateEllipsisMiddle, Ref, EllipsisConfig.Suffix);

            if (_ellipsisMiddleResizeListener == null)
            {
                _ellipsisMiddleResizeListener = DomEventService.CreateDomEventListerner();
                await _ellipsisMiddleResizeListener.AddResizeObserver(Ref, OnEllipsisMiddleResize);
            }
        }

        private Task OnEllipsisMiddleResize(List<ResizeObserverEntry> entries)
        {
            return Js.InvokeVoidAsync(JSInteropConstants.TypographyComponentHelper.UpdateEllipsisMiddle, Ref, EllipsisConfig.Suffix).AsTask();
        }

        protected override void Dispose(bool disposing)
        {
            _ellipsisMiddleResizeListener?.Dispose();
            _ellipsisMiddleResizeListener = null;
            base.Dispose(disposing);
        }

        private async Task Copy()
        {
            if (!Copyable)
            {
                return;
            }
            if (CopyConfig?.TextProvider != null)
            {
                var text = await CopyConfig.TextProvider();
                await this.JsInvokeAsync<object>(JSInteropConstants.Copy, text);
            }
            else if (string.IsNullOrEmpty(CopyConfig?.Text))
            {
                await this.JsInvokeAsync<object>(JSInteropConstants.CopyElement, Ref);
            }
            else
            {
                await this.JsInvokeAsync<object>(JSInteropConstants.Copy, CopyConfig.Text);
            }
            CopyConfig?.OnCopy?.Invoke();
            _copyCompleted = true;
            var feedbackVersion = ++_copyFeedbackVersion;
            await InvokeAsync(StateHasChanged);
            _ = ResetCopyFeedback(feedbackVersion);
        }

        private async Task ResetCopyFeedback(int version)
        {
            await Task.Delay(2000);
            if (version != _copyFeedbackVersion) return;
            _copyCompleted = false;
            await InvokeAsync(StateHasChanged);
        }

        private void ToggleEditing()
        {
            if (_editing || EditConfig == null) return;

            _editingOriginalText = EditConfig.Text;
            _editingText = EditConfig.Text;
            SetEditing(true);
            EditConfig.OnStart?.Invoke();
        }

        private void SetEditing(bool editing)
        {
            _editing = editing;
            EditConfig?.OnEditingChange?.Invoke(editing);
        }

        private bool CanToggleEllipsis => EllipsisConfig?.Expandable == true
            && (!IsEllipsisExpanded || EllipsisConfig.Collapsible);

        private async Task ToggleEllipsis()
        {
            var expanded = !IsEllipsisExpanded;
            if (!EllipsisConfig.Expanded.HasValue)
            {
                _ellipsisExpanded = expanded;
            }

            EllipsisConfig?.OnExpand?.Invoke();
            if (EllipsisConfig?.OnExpandedChange.HasDelegate == true)
            {
                await EllipsisConfig.OnExpandedChange.InvokeAsync(expanded);
            }
        }

        private void OnEditableValueChange(string value)
        {
            _editingText = value?.Replace("\r", string.Empty).Replace("\n", string.Empty);
        }

        private void OnEditableInput(ChangeEventArgs args)
        {
            _editingText = args?.Value?.ToString()?.Replace("\r", string.Empty).Replace("\n", string.Empty);
        }

        private void OnEditKeyUp(KeyboardEventArgs args)
        {
            if (args.Key == "Escape" || args.Key == "Esc")
            {
                CancelEdit();
            }
            else if (args.Key == "Enter")
            {
                ConfirmEdit();
                EditConfig?.OnEnd?.Invoke();
            }
        }

        private void ConfirmEdit()
        {
            if (!_editing || EditConfig == null) return;

            var value = (_editingText ?? string.Empty).Trim();
            EditConfig.Text = value;
            SetEditing(false);
            EditConfig.OnChange?.Invoke(value);

            if (OnChange.HasDelegate)
            {
                OnChange.InvokeAsync(value);
            }
        }

        private void CancelEdit()
        {
            if (!_editing || EditConfig == null) return;

            EditConfig.Text = _editingOriginalText;
            _editingText = _editingOriginalText;
            SetEditing(false);
            EditConfig.OnCancel?.Invoke();
        }
    }

    public class TypographyCopyableConfig
    {
        public string Text { get; set; } = string.Empty;

        public Func<Task<string>> TextProvider { get; set; }

        public RenderFragment Icon { get; set; }

        public RenderFragment CopiedIcon { get; set; }

        public string[] Tooltips { get; set; }

        public bool TooltipsEnabled { get; set; } = true;

        public int? TabIndex { get; set; }

        public Action OnCopy { get; set; } = null;
    }

    public enum TypographyActionPlacement
    {
        End,
        Start
    }

    public class TypographyActionsConfig
    {
        public TypographyActionPlacement Placement { get; set; } = TypographyActionPlacement.End;
    }

    public class TypographyEditableConfig
    {
        public string Text { get; set; }

        public RenderFragment Icon { get; set; }

        public string Tooltip { get; set; } = "Edit";

        public bool TooltipEnabled { get; set; } = true;

        public TypographyEditableTriggerType TriggerType { get; set; } = TypographyEditableTriggerType.Icon;

        public RenderFragment EnterIcon { get; set; }

        public bool HideEnterIcon { get; set; }

        public int? TabIndex { get; set; } = 0;

        /// <summary>Control whether the text is currently being edited.</summary>
        public bool? Editing { get; set; }

        /// <summary>Called when the editing state changes.</summary>
        public Action<bool> OnEditingChange { get; set; }

        public bool AutoSize { get; set; } = true;

        public uint? MinRows { get; set; }

        public uint? MaxRows { get; set; }

        public Action OnStart { get; set; }

        public Action<string> OnChange { get; set; }

        public Action OnCancel { get; set; }

        public Action OnEnd { get; set; }

        public int MaxLength { get; set; } = -1;
    }

    public enum TypographyEditableTriggerType
    {
        Icon,
        Text,
        Both
    }

    public class TypographyEllipsisConfig
    {
        public string Suffix { get; set; } = "...";

        public int Rows { get; set; }

        public bool Expandable { get; set; }

        public bool Collapsible { get; set; }

        public bool DefaultExpanded { get; set; }

        public bool? Expanded { get; set; }

        public string Symbol { get; set; } = "more";

        public string CollapseSymbol { get; set; } = "less";

        public Action OnExpand { get; set; }

        public EventCallback<bool> OnExpandedChange { get; set; }
    }

    public class TypographyShimmerConfig
    {
        /// <summary>Duration in seconds for the moving shimmer gradient.</summary>
        public double MotionTime { get; set; } = 1;

        /// <summary>Duration in seconds to wait before the next shimmer pass.</summary>
        public double WaitTime { get; set; } = 1;
    }
}
