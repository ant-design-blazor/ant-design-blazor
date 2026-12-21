// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using AntDesign.Theming;
using AntDesign.Core.Documentation;

namespace AntDesign
{
    /// <summary>Content Security Policy settings inherited by descendant components.</summary>
    public sealed record CspConfig(string Nonce);

    [Documentation(DocumentationCategory.Components, DocumentationType.Other, "", Title = "ConfigProvider", SubTitle = "全局化配置")]
    public partial class ConfigProvider : AntComponentBase
    {
        /// <summary>Sets a nonce on generated inline style elements for Content Security Policy.</summary>
        [Parameter]
        [PublicApi("6.7.3")]
        public CspConfig Csp { get; set; }

        /// <summary>Sets the Ant Design locale for components in this provider subtree.</summary>
        [Parameter]
        [PublicApi("6.7.3")]
        public AntDesign.Locales.Locale Locale { get; set; }

        [CascadingParameter(Name = "AntDesignLocale")]
        private AntDesign.Locales.Locale ParentLocale { get; set; }

        /// <summary>Resolves the locale through nested ConfigProvider instances and the current circuit culture.</summary>
        public AntDesign.Locales.Locale ResolvedLocale => Locale ?? ParentLocale ?? LocaleProvider.CurrentLocale;

        /// <summary>Sets the CSS class prefix used by descendant icons.</summary>
        [Parameter]
        [PublicApi("6.7.3")]
        public string IconPrefixCls { get; set; }

        /// <summary>Resolves the icon class prefix through nested providers.</summary>
        public string ResolvedIconPrefixCls => IconPrefixCls ?? ParentConfigProvider?.ResolvedIconPrefixCls ?? "anticon";

        /// <summary>Resolves the CSP nonce through nested providers.</summary>
        public string ResolvedCspNonce => Csp?.Nonce ?? ParentConfigProvider?.ResolvedCspNonce;

        /// <summary>Controls automatic spacing for two Chinese characters in text-labeled buttons.</summary>
        [Parameter]
        public bool? AutoInsertSpaceInButton { get; set; }

        /// <summary>Resolves the legacy Chinese button spacing setting through nested providers.</summary>
        public bool ResolvedAutoInsertSpaceInButton => AutoInsertSpaceInButton ?? ParentConfigProvider?.ResolvedAutoInsertSpaceInButton ?? true;

        [Parameter]
        public string Direction
        {
            get => _direction;
            set
            {
                if (_direction != value)
                {
                    _direction = value;
                    _waitingDirectionUpdate = true;
                }
            }
        }

        /// <summary>Sets the default popup width behavior for Select and Cascader descendants.</summary>
        [Parameter]
        [PublicApi("6.7.3")]
        public bool? PopupMatchSelectWidth { get; set; }

        /// <summary>Sets the overflow boundary for Select-like popups. Supported values are viewport and scroll.</summary>
        [Parameter]
        [PublicApi("6.7.3")]
        public string PopupOverflow { get; set; }

        /// <summary>Resolves the inherited popup overflow strategy to the core overlay boundary mode.</summary>
        public TriggerBoundaryAdjustMode ResolvedPopupOverflowBoundaryAdjustMode
        {
            get
            {
                if (PopupOverflow == null)
                    return ParentConfigProvider?.ResolvedPopupOverflowBoundaryAdjustMode ?? TriggerBoundaryAdjustMode.InView;

                var value = PopupOverflow;
                return value.ToLowerInvariant() switch
                {
                    null or "viewport" => TriggerBoundaryAdjustMode.InView,
                    "scroll" => TriggerBoundaryAdjustMode.InScroll,
                    _ => throw new System.ArgumentOutOfRangeException(nameof(PopupOverflow), value, "PopupOverflow must be viewport or scroll.")
                };
            }
        }

        /// <summary>Legacy alias for <see cref="PopupMatchSelectWidth"/>.</summary>
        [Parameter]
        [PublicApi("6.7.3")]
        [System.Obsolete("Use PopupMatchSelectWidth instead.", false)]
        public bool? DropdownMatchSelectWidth { get; set; }

        /// <summary>Resolves this provider's popup width behavior through its parent providers.</summary>
        public bool ResolvedPopupMatchSelectWidth => PopupMatchSelectWidth
            ?? DropdownMatchSelectWidth
            ?? ParentConfigProvider?.ResolvedPopupMatchSelectWidth
            ?? true;

        /// <summary>Resolves an explicitly configured popup width through nested providers without applying a component default.</summary>
        public bool? ResolvedPopupMatchSelectWidthOverride => PopupMatchSelectWidth
            ?? DropdownMatchSelectWidth
            ?? ParentConfigProvider?.ResolvedPopupMatchSelectWidthOverride;

        /// <summary>Sets whether descendant option lists use virtual rendering by default.</summary>
        [Parameter]
        [PublicApi("6.7.3")]
        public bool? Virtual { get; set; }

        /// <summary>Resolves the virtual rendering default through nested providers.</summary>
        public bool ResolvedVirtual => Virtual ?? ParentConfigProvider?.ResolvedVirtual ?? true;

        /// <summary>Creates the empty-state content for a descendant component by component name.</summary>
        [Parameter]
        [PublicApi("6.7.3")]
        public System.Func<string, RenderFragment> RenderEmpty { get; set; }

        /// <summary>Resolves the empty-state renderer through nested providers.</summary>
        public System.Func<string, RenderFragment> ResolvedRenderEmpty => RenderEmpty ?? ParentConfigProvider?.ResolvedRenderEmpty;

        /// <summary>Sets the default DOM element used to host descendant popups.</summary>
        [Parameter]
        [PublicApi("6.7.3")]
        public System.Func<ElementReference, ElementReference> GetPopupContainer { get; set; }

        /// <summary>Resolves the popup container callback through nested providers.</summary>
        public System.Func<ElementReference, ElementReference> ResolvedGetPopupContainer => GetPopupContainer ?? ParentConfigProvider?.ResolvedGetPopupContainer;

        /// <summary>
        /// Sets the default size of supported components in this subtree.
        /// Nested providers inherit the parent size when this value is omitted.
        /// </summary>
        [Parameter]
        public FormSize? Size { get; set; }

        /// <summary>Sets the default disabled state for supported components in this subtree.</summary>
        [Parameter]
        [PublicApi("5.3.0")]
        public bool? ComponentDisabled { get; set; }

        [CascadingParameter(Name = "FormDisabled")]
        private bool ParentComponentDisabled { get; set; }

        public bool ResolvedComponentDisabled => ComponentDisabled ?? ParentComponentDisabled;

        [CascadingParameter(Name = "FormSize")]
        private FormSize? ParentSize { get; set; }

        public FormSize ResolvedSize => Size ?? ParentSize ?? FormSize.Default;

        [Parameter]
        public GlobalTheme Theme
        {
            get => _globalTheme;
            set
            {
                if (_globalTheme != value)
                {
                    _globalTheme = value;
                    _waitingGlobalThemeUpdate = true;
                }
            }
        }

        [Parameter]
        public ThemeConfig ThemeConfig { get; set; } = new ThemeConfig();

        [CascadingParameter(Name = "AntDesignZeroRuntime")]
        private bool ParentZeroRuntime { get; set; }

        /// <summary>Resolves the zero-runtime style mode through nested theme providers.</summary>
        public bool ResolvedZeroRuntime => ThemeConfig?.ZeroRuntime ?? ParentZeroRuntime;

        [CascadingParameter(Name = "AntDesignThemeHashed")]
        private bool? ParentThemeHashed { get; set; }

        /// <summary>Resolves whether theme hash identifiers are enabled, inheriting across providers even when token inheritance is disabled.</summary>
        [PublicApi("5.0.0")]
        public bool ResolvedHashed => ThemeConfig?.Hashed ?? ParentThemeHashed ?? true;

        /// <summary>Stable non-empty theme identity when <see cref="ResolvedHashed"/> is enabled.</summary>
        public string ResolvedHashId
        {
            get
            {
                if (!ResolvedHashed) return string.Empty;
                var values = ThemeConfig.GetResolvedTokenValues(ParentExplicitThemeTokens, ResolvedAlgorithmSelection);
                using var hash = System.Security.Cryptography.SHA256.Create();
                var source = string.Join(";", values.OrderBy(item => item.Key, StringComparer.Ordinal).Select(item => $"{item.Key}:{item.Value}"));
                return "ant-" + BitConverter.ToString(hash.ComputeHash(System.Text.Encoding.UTF8.GetBytes(source))).Replace("-", string.Empty).Substring(0, 8).ToLowerInvariant();
            }
        }

        /// <summary>
        /// Input appearance variant inherited by components such as Pagination.
        /// Supported values are outlined, filled, borderless, and underlined.
        /// </summary>
        [Parameter]
        public string Variant { get; set; }

        [CascadingParameter(Name = "AntDesignVariant")]
        private string ParentVariant { get; set; }

        public string ResolvedVariant => string.IsNullOrWhiteSpace(Variant)
            ? (string.IsNullOrWhiteSpace(ParentVariant) ? "outlined" : ParentVariant)
            : Variant;

        public bool IsWireframe => ExplicitThemeTokens.TryGetValue("wireframe", out var value) && value == "true";
        public string ThemeCssClass => IsWireframe ? "ant-theme-wireframe" : string.Empty;

        [CascadingParameter(Name = "AntDesignExplicitThemeTokens")]
        private System.Collections.Generic.IReadOnlyDictionary<string, string> ParentExplicitThemeTokens { get; set; }

        [CascadingParameter(Name = "AntDesignThemeAlgorithm")]
        private string ParentThemeAlgorithm { get; set; }

        [CascadingParameter(Name = "AntDesignThemeAlgorithmSelection")]
        private ThemeAlgorithmSelection ParentThemeAlgorithmSelection { get; set; }

        public ThemeAlgorithmSelection ResolvedAlgorithmSelection => ThemeConfig?.HasExplicitAlgorithm == true
            ? ThemeConfig.Algorithm
            : ThemeConfig?.Inherit == false
                ? new ThemeAlgorithmSelection("default")
                : ParentThemeAlgorithmSelection ?? (ParentThemeAlgorithm == null
                    ? ThemeConfig?.Algorithm ?? new ThemeAlgorithmSelection("default")
                    : new ThemeAlgorithmSelection(ParentThemeAlgorithm));

        public string ResolvedAlgorithm => ResolvedAlgorithmSelection?.Name ?? "default";

        public System.Collections.Generic.IReadOnlyDictionary<string, string> ExplicitThemeTokens
        {
            get
            {
                var values = ThemeConfig?.Inherit == false || ParentExplicitThemeTokens == null
                    ? new System.Collections.Generic.Dictionary<string, string>()
                    : new System.Collections.Generic.Dictionary<string, string>(ParentExplicitThemeTokens);
                if (ThemeConfig != null)
                    foreach (var token in ThemeConfig.GetExplicitTokenValues()) values[token.Key] = token.Value;
                return values;
            }
        }

        public System.Collections.Generic.IReadOnlyDictionary<string, System.Collections.Generic.IDictionary<string, string>> ResolvedComponentValues =>
            ThemeConfig.GetResolvedComponentValues(ParentThemeComponents, ParentExplicitThemeTokens, ResolvedAlgorithmSelection);

        [CascadingParameter(Name = "AntDesignThemeComponents")]
        private System.Collections.Generic.IReadOnlyDictionary<string, System.Collections.Generic.IDictionary<string, string>> ParentThemeComponents { get; set; }

        public string ThemeScopeClass => string.IsNullOrWhiteSpace(ThemeConfig?.ThemeScope)
            ? "ant-theme"
            : ThemeConfig.ThemeScope;

        public string EffectiveThemeKey => ThemeConfig?.Key;

        public string ThemeVariableScopeClass => ThemeConfig?.CssVariableScopeClass;

        public string ThemeStyle
        {
            get
            {
                if (ThemeConfig == null || !ThemeConfig.CssVar) return string.Empty;
                var declarations = new System.Collections.Generic.List<string>();
                // Inherit explicit config, never the parent's resolved palette:
                // a light parent's derived white background must not become a
                // seed override when this provider selects the dark algorithm.
                foreach (var token in ThemeConfig.GetResolvedTokenValues(ParentExplicitThemeTokens, ResolvedAlgorithmSelection))
                    AddCssVariable(declarations, token.Key, token.Value, ThemeConfig.CssVar.Prefix);
                foreach (var component in ResolvedComponentValues)
                    foreach (var token in component.Value)
                        AddCssVariable(declarations, $"{component.Key}-{token.Key}", token.Value, ThemeConfig.CssVar.Prefix);
                return string.Join(";", declarations);
            }
        }

        private static void AddCssVariable(System.Collections.Generic.ICollection<string> declarations, string name, string value, string prefix)
        {
            // Default generated component tokens can contain an unset OneOf value
            // (serialized as "System.String:") or an empty derived token. Emitting
            // either value shadows the real v6 stylesheet variable and makes the
            // browser discard otherwise valid declarations.
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(value) || value.StartsWith("System.", System.StringComparison.Ordinal))
                return;

            var formattedValue = CssVariableValueFormatter.Format(name, value);
            var normalizedPrefix = string.IsNullOrWhiteSpace(prefix) ? "ant" : TokenView.ToKebabCase(prefix);
            declarations.Add($"--{normalizedPrefix}-{TokenView.ToKebabCase(name)}:{formattedValue}");
        }

        [Parameter]
        public FormConfig Form { get; set; }

        /// <summary>Default clear-control settings for AutoComplete descendants.</summary>
        [Parameter, PublicApi("6.7.0")]
        public ClearableComponentConfig AutoComplete { get; set; }

        /// <summary>Default clear-control settings for Mentions descendants.</summary>
        [Parameter, PublicApi("6.7.0")]
        public ClearableComponentConfig Mentions { get; set; }

        [CascadingParameter]
        private ConfigProvider ParentConfigProvider { get; set; }

        public ClearableComponentConfig ResolvedAutoComplete => (AutoComplete ?? new ClearableComponentConfig())
            .Inherit(ParentConfigProvider?.ResolvedAutoComplete);

        public ClearableComponentConfig ResolvedMentions => (Mentions ?? new ClearableComponentConfig())
            .Inherit(ParentConfigProvider?.ResolvedMentions);

        [Parameter]
        public RenderFragment ChildContent { get; set; }

        [Inject]
        private ConfigService ConfigService { get; set; }

        private string _direction;

        private GlobalTheme _globalTheme;

        private bool _waitingDirectionUpdate;
        private bool _waitingGlobalThemeUpdate;
        private bool _afterFirstRender;

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);

            if (firstRender)
            {
                _afterFirstRender = true;
            }

            if (_afterFirstRender)
            {
                if (_waitingDirectionUpdate)
                {
                    _waitingDirectionUpdate = false;
                    await ChangeDirection(_direction);
                }

                if (_waitingGlobalThemeUpdate)
                {
                    _waitingGlobalThemeUpdate = false;
                    await ChangeGlobalTheme(_globalTheme);
                }
            }
        }

        public async Task ChangeDirection(string direction)
        {
            _direction = direction?.ToUpperInvariant();
            await ConfigService.ChangeDirection(_direction);
            await InvokeAsync(StateHasChanged);
        }

        public async Task ChangeGlobalTheme(GlobalTheme mode)
        {
            _globalTheme = mode;
            await ConfigService.SetTheme(mode);
            await InvokeAsync(StateHasChanged);
        }
    }
}
