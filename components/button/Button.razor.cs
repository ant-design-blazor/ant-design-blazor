// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using AntDesign.Theming;

namespace AntDesign
{
    /**
    <summary>
        <para>To trigger an operation.</para>

        <h2>When To Use</h2>

        <para>A button means an operation (or a series of operations). Clicking a button will trigger corresponding business logic.</para>
        <para>In Ant Design we provide 4 types of button.</para>

        <list type="bullet">
            <item>Primary button: indicate the main action, one primary button at most in one section.</item>
            <item>Default button: indicate a series of actions without priority.</item>
            <item>Dashed button: used for adding action commonly.</item>
            <item>Link button: used for external links.</item>
        </list>

        <para>And 4 other properties additionally.</para>

        <list type="bullet">
            <item><c>Danger</c>: used for actions of risk, like deletion or authorization.</item>
            <item><c>Ghost</c>: used in situations with complex background, home pages usually.</item>
            <item><c>Disabled</c>: when actions is not available.</item>
            <item><c>Loading</c>: add loading spinner in button, avoiding multiple submits too.</item>
        </list>
    </summary>
    <seealso cref="DownloadButton" />
    */
    [Documentation(DocumentationCategory.Components, DocumentationType.General, "https://gw.alipayobjects.com/zos/alicdn/fNUKzY1sk/Button.svg", Title = "Button", SubTitle = "按钮")]
    public partial class Button : AntDomComponentBase
    {
        private static readonly StyleSheetResult AutoSpaceStyles = new StyleFactory().CreateStyles(
            "antd-button-auto-space", new ThemeContext(new ThemeConfig()), _ => new
            {
                label = new { letterSpacing = "0.34em", marginInlineEnd = "-0.34em" }
            });

        private FormSize? _formSize;
        private bool _hasExplicitSizeParameter;
        private ButtonSize _size = ButtonSize.Default;
        private CancellationTokenSource _loadingDelayCancellation;
        private ButtonLoadingOptions _previousLoadingOptions;
        private bool _previousLoading;
        private bool _delayedLoading;

        [CascadingParameter]
        private ConfigProvider ParentConfigProvider { get; set; }

        /// <summary>Explicit text content used for text-sensitive button formatting.</summary>
        [Parameter]
        public string Text { get; set; }

        /// <summary>Overrides the inherited legacy auto-space setting for this button.</summary>
        [Parameter]
        public bool? AutoInsertSpaceInButton { get; set; }

        private bool HasTwoChineseTextCharacters => (AutoInsertSpaceInButton
            ?? ParentConfigProvider?.ResolvedAutoInsertSpaceInButton
            ?? true) && ChildContent == null && Text is { Length: 2 } && IsChinese(Text[0]) && IsChinese(Text[1]);

        private static bool IsChinese(char value) => value is >= '\u4e00' and <= '\u9fff';

        [CascadingParameter]
        internal SpaceCompactItemContext CompactItemContext { get; set; }

        private const int RemoveAnimationAfter = 500;

        [CascadingParameter(Name = "FormSize")]
        public FormSize? FormSize
        {
            get
            {
                return _formSize;
            }
            set
            {
                _formSize = value;
            }
        }

        /// <summary>
        /// Sets the value of the aria-label attribute
        /// </summary>
        [Parameter]
        public string AriaLabel { get; set; }

        /// <summary>
        /// Sets the pressed state of a toggle button. Omitted for ordinary buttons.
        /// </summary>
        [Parameter]
        public bool? AriaPressed { get; set; }

        /// <summary>
        /// Set the color of the button.
        /// </summary>
        /// <default value="Color.None" />
        [Parameter]
        public Color Color { get; set; } = Color.None;

        /// <summary>
        /// Set the semantic v6 color of the button.
        /// </summary>
        [Parameter]
        public ButtonColor? ButtonColor { get; set; }

        /// <summary>
        /// Set the visual v6 variant of the button.
        /// </summary>
        [Parameter]
        public ButtonVariant? Variant { get; set; }

        /// <summary>
        /// Option to fit button width to its parent width
        /// </summary>
        /// <default value="false" />
        [Parameter]
        public bool Block { get; set; } = false;

        /// <summary>
        /// Content of the button.
        /// </summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        /// <summary>
        /// Set the danger status of button.
        /// </summary>
        /// <default value="false" />
        [Parameter]
        public bool Danger { get; set; }

        /// <summary>
        /// Whether the `Button` is disabled.
        /// </summary>
        /// <default value="false" />
        private bool? _disabled;

        [Parameter]
        public bool Disabled { get => _disabled ?? FormDisabled; set => _disabled = value; }

        /// <summary>
        /// Make background transparent and invert text and border colors
        /// </summary>
        /// <default value="false" />
        [Parameter]
        public bool Ghost { get; set; }

        /// <summary>
        /// Set the original html type of the button element.
        /// </summary>
        /// <default value="button" />
        [Parameter]
        public string HtmlType { get; set; } = "button";

        /// <summary>
        /// The URL to navigate to. When set, the component renders an anchor element.
        /// </summary>
        [Parameter]
        public string Href { get; set; }

        /// <summary>Text shown by the browser as a tooltip for the button.</summary>
        [Parameter]
        public string Title { get; set; }

        /// <summary>
        /// The browsing context for the linked URL.
        /// </summary>
        [Parameter]
        public string Target { get; set; }

        /// <summary>
        /// Set the icon component of button.
        /// </summary>
        [Parameter]
        public string Icon { get; set; }

        /// <summary>
        /// Set custom icon content for the button. Use this when the icon is a component
        /// that cannot be represented by the legacy <see cref="Icon"/> name parameter.
        /// </summary>
        [Parameter]
        public RenderFragment IconContent { get; set; }

        /// <summary>
        /// Set the icon component of button using IconFont.
        /// </summary>
        [Parameter]
        public string IconFont { get; set; }

        /// <summary>
        /// Set the placement of the button icon relative to its content.
        /// </summary>
        /// <default value="ButtonIconPlacement.Start" />
        [Parameter]
        public ButtonIconPlacement IconPlacement { get; set; } = ButtonIconPlacement.Start;

        /// <summary>
        /// Semantic class names keyed by root, icon, and content.
        /// </summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> ClassNames { get; set; }

        /// <summary>
        /// Computes semantic class names from the current Button parameters.
        /// </summary>
        [Parameter]
        public Func<Button, IReadOnlyDictionary<string, string>> ClassNamesFunc { get; set; }

        /// <summary>
        /// Semantic inline styles keyed by root, icon, and content.
        /// </summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> Styles { get; set; }

        /// <summary>
        /// Computes semantic inline styles from the current Button parameters.
        /// </summary>
        [Parameter]
        public Func<Button, IReadOnlyDictionary<string, string>> StylesFunc { get; set; }

        private IReadOnlyDictionary<string, string> _resolvedClassNames;
        private IReadOnlyDictionary<string, string> _resolvedStyles;

        /// <summary>
        /// Show loading indicator. You have to write the loading logic on your own.
        /// </summary>
        /// <default value="false" />
        [Parameter]
        public bool Loading { get; set; }

        /// <summary>Configure a loading indicator with an optional delay and custom icon.</summary>
        [Parameter]
        public ButtonLoadingOptions LoadingOptions { get; set; }

        private bool IsLoading => Loading || _delayedLoading;

        /// <summary>
        /// Set a custom icon to display while the button is loading.
        /// </summary>
        [Parameter]
        public RenderFragment LoadingIcon { get; set; }

        /// <summary>
        /// Whether to trigger and keep the loading state until the event callback is done.
        /// </summary>
        [Parameter]
        public bool AutoLoading { get; set; }

        /// <summary>
        /// Callback when `Button` is clicked
        /// </summary>
        [Parameter]
        public EventCallback<MouseEventArgs> OnClick { get; set; }

        /// <summary>
        /// Do not propagate events when button is clicked.
        /// </summary>
        [Parameter]
        public bool OnClickStopPropagation { get; set; }

        /// <summary>
        /// Can set button shape: `circle` | `round` or `null` (default, which is rectangle).
        /// </summary>
        /// <default value="null" />
        [Parameter]
        public ButtonShape Shape { get; set; } = ButtonShape.Rectangle;

        /// <summary>
        /// Set the size of button.
        /// </summary>
        /// <default value="ButtonSize.Default" />
        [Parameter]
        public ButtonSize Size
        {
            get => _size;
            set => _size = value;
        }

        /// <summary>
        /// Type of the button.
        /// </summary>
        /// <default value="ButtonType.Default" />
        [Parameter]
        public ButtonType? Type { get; set; } = ButtonType.Default;

        private static readonly Dictionary<ButtonType, string> _typeMap = new()
        {
            [ButtonType.Default] = "default",
            [ButtonType.Primary] = "primary",
            [ButtonType.Dashed] = "dashed",
            [ButtonType.Link] = "link",
            [ButtonType.Text] = "text",
        };

        private static readonly Dictionary<ButtonType, string> _variantMap = new()
        {
            [ButtonType.Default] = "outlined",
            [ButtonType.Primary] = "solid",
            [ButtonType.Dashed] = "dashed",
            [ButtonType.Link] = "link",
            [ButtonType.Text] = "text",
        };

        private static readonly Dictionary<ButtonColor, string> _colorMap = new()
        {
            [global::AntDesign.ButtonColor.Default] = "default",
            [global::AntDesign.ButtonColor.Primary] = "primary",
            [global::AntDesign.ButtonColor.Danger] = "dangerous",
            [global::AntDesign.ButtonColor.Blue] = "blue",
            [global::AntDesign.ButtonColor.Cyan] = "cyan",
            [global::AntDesign.ButtonColor.Geekblue] = "geekblue",
            [global::AntDesign.ButtonColor.Gold] = "gold",
            [global::AntDesign.ButtonColor.Green] = "green",
            [global::AntDesign.ButtonColor.Lime] = "lime",
            [global::AntDesign.ButtonColor.Magenta] = "magenta",
            [global::AntDesign.ButtonColor.Orange] = "orange",
            [global::AntDesign.ButtonColor.Pink] = "pink",
            [global::AntDesign.ButtonColor.Purple] = "purple",
            [global::AntDesign.ButtonColor.Red] = "red",
            [global::AntDesign.ButtonColor.Volcano] = "volcano",
            [global::AntDesign.ButtonColor.Yellow] = "yellow",
        };

        private static readonly Dictionary<ButtonVariant, string> _buttonVariantMap = new()
        {
            [ButtonVariant.Solid] = "solid",
            [ButtonVariant.Outlined] = "outlined",
            [ButtonVariant.Dashed] = "dashed",
            [ButtonVariant.Filled] = "filled",
            [ButtonVariant.Text] = "text",
            [ButtonVariant.Link] = "link",
        };

        /// <summary>
        /// Do not wrap with &lt;span&gt;
        /// </summary>
        [Parameter]
        public bool NoSpanWrap { get; set; }

        private bool _animating = false;

        internal string SemanticClass(string slot, string baseClass)
        {
            if (_resolvedClassNames == null || !_resolvedClassNames.TryGetValue(slot, out var customClass) || string.IsNullOrWhiteSpace(customClass))
                return baseClass;
            return string.IsNullOrWhiteSpace(baseClass) ? customClass : $"{baseClass} {customClass}";
        }

        internal string SemanticStyle(string slot, string baseStyle = null)
        {
            var semanticStyle = _resolvedStyles != null && _resolvedStyles.TryGetValue(slot, out var value) ? value : null;
            if (string.IsNullOrWhiteSpace(baseStyle)) return semanticStyle;
            if (string.IsNullOrWhiteSpace(semanticStyle)) return baseStyle;
            return $"{baseStyle.TrimEnd().TrimEnd(';')}; {semanticStyle}";
        }

        protected void SetClassMap()
        {
            var prefixName = "ant-btn";
            var buttonType = Type.GetValueOrDefault(ButtonType.Default);
            var color = ButtonColor.HasValue
                ? _colorMap[ButtonColor.Value]
                : Danger ? "dangerous" : buttonType == ButtonType.Link ? "link" : buttonType == ButtonType.Primary ? "primary" : "default";
            var variant = Variant.HasValue ? _buttonVariantMap[Variant.Value] : _variantMap[buttonType];
            if (Ghost && variant == "solid")
            {
                variant = "outlined";
            }
            var hasColorOrVariant = Type.HasValue || ButtonColor.HasValue || Variant.HasValue;

            ClassMapper.Clear()
                .Add(prefixName)
                // Keep the legacy type class while also emitting the v6 color/variant
                // classes consumed by antd-v6.css. This is the same class contract as
                // the React implementation and lets old selectors remain compatible.
                .GetIf(() => $"{prefixName}-{_typeMap[buttonType]}", () => Type.HasValue)
                .If($"{prefixName}-dangerous", () => Danger)
                .GetIf(() => $"{prefixName}-color-{color}", () => hasColorOrVariant)
                .GetIf(() => $"{prefixName}-variant-{variant}", () => hasColorOrVariant)
                .GetIf(() => $"{prefixName}-{Shape.ToString().ToLowerInvariant()}", () => Shape != ButtonShape.Rectangle)
                .If($"{prefixName}-lg", () => Size == ButtonSize.Large || CompactItemContext?.Size == InputSize.Large)
                .If($"{prefixName}-sm", () => Size == ButtonSize.Small || CompactItemContext?.Size == InputSize.Small)
                .Add(CompactItemContext?.ClassFor(prefixName))
                .If($"{prefixName}-icon-only", () => (IconContent != null || !string.IsNullOrEmpty(this.Icon)) && this.ChildContent == null)
                .If($"{prefixName}-two-chinese-chars", () => HasTwoChineseTextCharacters)
                .If($"{prefixName}-loading", () => IsLoading)
                .If($"{prefixName}-icon-end", () => IconPlacement == ButtonIconPlacement.End)
                .If($"{prefixName}-background-ghost", () => Ghost && variant is not "text" and not "link")
                .If($"{prefixName}-block", () => this.Block)
                .If($"{prefixName}-rtl", () => RTL)
                ;
        }

        protected override void OnInitialized()
        {
            base.OnInitialized();
            SetClassMap();
            SetButtonColorStyle();
        }

        protected override void OnParametersSet()
        {
            base.OnParametersSet();

            if (_previousLoading != Loading || !Equals(_previousLoadingOptions, LoadingOptions))
            {
                _previousLoading = Loading;
                _previousLoadingOptions = LoadingOptions;
                _loadingDelayCancellation?.Cancel();
                _loadingDelayCancellation?.Dispose();
                _loadingDelayCancellation = null;
                _delayedLoading = false;
                if (!Loading && LoadingOptions != null)
                {
                    var delay = LoadingOptions.Delay.GetValueOrDefault();
                    if (delay <= 0) _delayedLoading = true;
                    else
                    {
                        _loadingDelayCancellation = new CancellationTokenSource();
                        _ = ShowDelayedLoadingAsync(delay, _loadingDelayCancellation.Token);
                    }
                }
            }

            if (!_hasExplicitSizeParameter)
            {
                Size = FormSize switch
                {
                    AntDesign.FormSize.Large => ButtonSize.Large,
                    AntDesign.FormSize.Small => ButtonSize.Small,
                    _ => ButtonSize.Default,
                };
            }

            _resolvedClassNames = ClassNamesFunc?.Invoke(this) ?? ClassNames;
            _resolvedStyles = StylesFunc?.Invoke(this) ?? Styles;
            SetClassMap();
        }

        public override Task SetParametersAsync(ParameterView parameters)
        {
            _hasExplicitSizeParameter = parameters.TryGetValue<ButtonSize>(nameof(Size), out _);
            return base.SetParametersAsync(parameters);
        }

        private async Task ShowDelayedLoadingAsync(double delay, CancellationToken cancellationToken)
        {
            try
            {
                await Task.Delay(TimeSpan.FromMilliseconds(Math.Min(delay, int.MaxValue)), cancellationToken);
                if (!cancellationToken.IsCancellationRequested && !IsDisposed)
                {
                    _delayedLoading = true;
                    await InvokeAsync(StateHasChanged);
                }
            }
            catch (OperationCanceledException)
            {
                // Parameter changes and disposal cancel a pending loading delay.
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _loadingDelayCancellation?.Cancel();
                _loadingDelayCancellation?.Dispose();
                _loadingDelayCancellation = null;
            }
            base.Dispose(disposing);
        }

        private async Task HandleOnClick(MouseEventArgs args)
        {
            if (Disabled || IsLoading)
                return;

            if (OnClick.HasDelegate)
            {
                if (AutoLoading)
                {
                    Loading = true;
                    StateHasChanged();
                    await OnClick.InvokeAsync(args);
                    Loading = false;
                }
                else
                {
                    await OnClick.InvokeAsync(args);
                }
            }
        }

        private async Task OnMouseUp(MouseEventArgs args)
        {
            if (args.Button != 0 || this.Type == ButtonType.Link) return; //remove animating from Link Button
            this._animating = true;

            await Task.Delay(RemoveAnimationAfter);
            this._animating = false;

            await InvokeAsync(StateHasChanged);
        }

        private void SetButtonColorStyle()
        {
            if (Color != Color.None)
            {
                Style += ColorHelper.GetBackgroundStyle(Color);
            }
        }
    }
}
