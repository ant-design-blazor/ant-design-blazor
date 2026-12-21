using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace AntDesign.Theming
{
    public interface IThemeContext
    {
        ThemeConfig Config { get; }
        TokenView Token { get; }
        string ScopeSelector { get; }
        /// <summary>Theme identity exposed to style consumers; empty when hashing is disabled.</summary>
        string HashId { get; }
    }

    public sealed class ThemeContext : IThemeContext
    {
        public ThemeConfig Config { get; }
        public TokenView Token { get; }
        public string ScopeSelector => $":where(.{Config.ThemeScope}[data-theme='{Config.Key}']{(string.IsNullOrEmpty(Config.CssVariableScopeClass) ? string.Empty : "." + Config.CssVariableScopeClass)})";
        public string HashId { get; }

        public ThemeContext(ThemeConfig config, IThemeContext parent = null)
        {
            Config = config ?? new ThemeConfig();
            Token = new TokenView(Config.GetResolvedTokenValues(parent?.Token.Values), Config.CssVar?.Prefix);
            var hashed = Config.Hashed ?? (parent == null || !string.IsNullOrEmpty(parent.HashId));
            HashId = hashed ? "ant-" + Sha256(string.Join(";", Token.Values.OrderBy(item => item.Key, StringComparer.Ordinal).Select(item => $"{item.Key}:{item.Value}"))).Substring(0, 8) : string.Empty;
        }

        private static string Sha256(string value)
        {
            using var hash = SHA256.Create();
            return BitConverter.ToString(hash.ComputeHash(Encoding.UTF8.GetBytes(value))).Replace("-", string.Empty).ToLowerInvariant();
        }
    }

    public sealed class StyleContext
    {
        public IThemeContext Theme { get; }
        public TokenView Token => Theme.Token;
        public string HashId => Theme.HashId;
        public string CssVar(string name) => Token.CssVar(name);

        public StyleContext(IThemeContext theme)
        {
            Theme = theme ?? throw new ArgumentNullException(nameof(theme));
        }
    }

    public sealed class StyleDefinition
    {
        public string Selector { get; set; } = string.Empty;
        public IList<StyleDeclaration> Declarations { get; } = new List<StyleDeclaration>();
        public IList<string> AtRules { get; } = new List<string>();
    }

    public sealed class StyleResult
    {
        public string ClassName { get; internal set; } = string.Empty;
        public string Css { get; internal set; } = string.Empty;
        public string Digest { get; internal set; } = string.Empty;
        public string CacheKey { get; internal set; } = string.Empty;
    }

    /// <summary>The compiled styles returned by <see cref="IStyleFactory.CreateStyles"/>.</summary>
    public sealed class StyleSheetResult
    {
        private readonly IDictionary<string, StyleResult> _styles;

        public IReadOnlyDictionary<string, StyleResult> Styles => (IReadOnlyDictionary<string, StyleResult>)_styles;
        public string Css { get; }
        /// <summary>Compatibility alias for consumers that name the emitted text explicitly.</summary>
        public string CssText => Css;
        public string this[string name] => _styles[name].ClassName;

        internal StyleSheetResult(IDictionary<string, StyleResult> styles)
        {
            _styles = styles;
            Css = string.Join(string.Empty, styles.Values.Select(style => style.Css));
        }

        /// <summary>Combines ordinary classes and style keys from this sheet.</summary>
        public string Cx(params string[] classNames)
        {
            return string.Join(" ", (classNames ?? Array.Empty<string>())
                .Where(value => !string.IsNullOrWhiteSpace(value))
                .SelectMany(value => value.Split(new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
                .Select(value => _styles.TryGetValue(value, out var style) ? style.ClassName : value)
                .Distinct(StringComparer.Ordinal));
        }
    }

    public interface IStyleFactory
    {
        StyleResult Create(string component, string name, IThemeContext theme, Func<StyleContext, StyleDefinition> definition);
        /// <summary>Creates a theme-aware style sheet from a dynamic anonymous object.</summary>
        StyleSheetResult CreateStyles(string component, IThemeContext theme, Func<StyleContext, object> styles);
        string Cx(params string[] classNames);
    }

    public sealed class StyleFactory : IStyleFactory
    {
        private readonly IDictionary<string, StyleResult> _cache = new Dictionary<string, StyleResult>(StringComparer.Ordinal);

        public StyleResult Create(string component, string name, IThemeContext theme, Func<StyleContext, StyleDefinition> definition)
        {
            if (string.IsNullOrWhiteSpace(component)) throw new ArgumentException("Component is required.", nameof(component));
            if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Style name is required.", nameof(name));
            if (definition == null) throw new ArgumentNullException(nameof(definition));
            var context = new StyleContext(theme);
            var style = definition(context) ?? throw new InvalidOperationException("Style definition cannot be null.");
            var source = string.Join("|", component, name, style.Selector, string.Join(";", style.Declarations.Select(x => $"{x.Property}:{x.Value}")), string.Join(";", style.AtRules), theme.ScopeSelector);
            var digest = Sha256(source);
            if (_cache.TryGetValue(digest, out var cached)) return cached;
            var result = new StyleResult
            {
                ClassName = $"{component.ToLowerInvariant()}-{name.ToLowerInvariant()}-{digest.Substring(0, 8)}",
                Css = Serialize(style),
                Digest = digest,
                CacheKey = $"{component}:{name}:{theme.Config.Key}:{digest}"
            };
            _cache[digest] = result;
            return result;
        }

        /// <summary>
        /// Creates theme-aware CSS from an anonymous object, following the antd-style
        /// <c>createStyles(({ token }) =&gt; ({ root: { ... } }))</c> programming model.
        /// </summary>
        public StyleSheetResult CreateStyles(string component, IThemeContext theme, Func<StyleContext, object> styles)
        {
            if (string.IsNullOrWhiteSpace(component)) throw new ArgumentException("Component is required.", nameof(component));
            if (styles == null) throw new ArgumentNullException(nameof(styles));

            var context = new StyleContext(theme ?? throw new ArgumentNullException(nameof(theme)));
            var definitions = styles(context) ?? throw new InvalidOperationException("Style definitions cannot be null.");
            var compiled = new Dictionary<string, StyleResult>(StringComparer.Ordinal);
            foreach (var entry in CssStyleCompiler.ReadObject(definitions))
            {
                if (entry.Value == null) continue;
                var styleInput = CssStyleCompiler.SerializeObject(entry.Value);
                var digest = Sha256(string.Join("|", component, entry.Key, styleInput, theme.ScopeSelector));
                var className = $"{CssStyleCompiler.ToCssIdentifier(component)}-{CssStyleCompiler.ToCssIdentifier(entry.Key)}-{digest.Substring(0, 8)}";
                var css = CssStyleCompiler.Compile(entry.Value, $".{className}");
                var cacheKey = $"{component}:{entry.Key}:{theme.Config.Key}:{digest}";
                if (_cache.TryGetValue(digest, out var cached)) compiled[entry.Key] = cached;
                else
                {
                    var result = new StyleResult { ClassName = className, Css = css, Digest = digest, CacheKey = cacheKey };
                    _cache[digest] = result;
                    compiled[entry.Key] = result;
                }
            }

            return new StyleSheetResult(compiled);
        }

        public string Cx(params string[] classNames)
        {
            return string.Join(" ", (classNames ?? Array.Empty<string>())
                .Where(value => !string.IsNullOrWhiteSpace(value))
                .SelectMany(value => value.Split(new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
                .Distinct(StringComparer.Ordinal));
        }

        private static string Serialize(StyleDefinition style)
        {
            var builder = new StringBuilder();
            builder.Append(style.Selector).Append(" {\n");
            foreach (var declaration in style.Declarations) builder.Append("  ").Append(declaration.Property).Append(": ").Append(declaration.Value).Append(";\n");
            builder.Append("}\n");
            return builder.ToString();
        }

        private static string Sha256(string value)
        {
            using var hash = SHA256.Create();
            return BitConverter.ToString(hash.ComputeHash(Encoding.UTF8.GetBytes(value))).Replace("-", string.Empty).ToLowerInvariant();
        }
    }
}
