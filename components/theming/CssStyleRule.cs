using System;
using System.Collections.Generic;
using System.Linq;

namespace AntDesign.Theming
{
    /// <summary>Represents a nested selector or at-rule inside an anonymous CreateStyles object.</summary>
    public sealed class CssStyleRule
    {
        internal string Rule { get; }
        internal object Styles { get; }
        internal IReadOnlyList<CssStyleRule> Rules { get; }
        internal bool IsGlobal { get; }
        internal bool IsGroup => Rules != null;

        private CssStyleRule(string rule, object styles, bool isGlobal = false)
        {
            if (string.IsNullOrWhiteSpace(rule)) throw new ArgumentException("A CSS rule is required.", nameof(rule));
            Rule = rule;
            Styles = styles ?? throw new ArgumentNullException(nameof(styles));
            IsGlobal = isGlobal;
        }

        private CssStyleRule(IEnumerable<CssStyleRule> rules)
        {
            Rules = (rules ?? throw new ArgumentNullException(nameof(rules))).ToArray();
            if (Rules.Any(rule => rule == null)) throw new ArgumentException("A rule group cannot contain null rules.", nameof(rules));
        }

        /// <summary>Creates a nested CSS selector, such as <c>&amp;:hover</c>.</summary>
        public static CssStyleRule Selector(string selector, object styles)
        {
            if (selector?.StartsWith("@", StringComparison.Ordinal) == true)
                throw new ArgumentException("Use AtRule or Media for CSS at-rules.", nameof(selector));
            return new CssStyleRule(selector, styles);
        }

        /// <summary>Creates a selector that is emitted as-is, outside the generated style class.</summary>
        public static CssStyleRule Global(string selector, object styles)
        {
            if (selector?.StartsWith("@", StringComparison.Ordinal) == true)
                throw new ArgumentException("Use AtRule for CSS at-rules.", nameof(selector));
            return new CssStyleRule(selector, styles, isGlobal: true);
        }

        /// <summary>Creates a CSS at-rule from its complete syntax.</summary>
        public static CssStyleRule AtRule(string atRule, object styles)
        {
            if (atRule?.StartsWith("@", StringComparison.Ordinal) != true)
                throw new ArgumentException("An at-rule must start with '@'.", nameof(atRule));
            return new CssStyleRule(atRule, styles);
        }

        /// <summary>Creates a media query nested within the named style.</summary>
        public static CssStyleRule Media(string query, object styles)
        {
            if (string.IsNullOrWhiteSpace(query)) throw new ArgumentException("A media query is required.", nameof(query));
            return AtRule($"@media {query}", styles);
        }

        /// <summary>Groups runtime-generated selectors inside one anonymous style object.</summary>
        public static CssStyleRule Group(IEnumerable<CssStyleRule> rules) => new CssStyleRule(rules);

        /// <summary>Groups runtime-generated selectors inside one anonymous style object.</summary>
        public static CssStyleRule Group(params CssStyleRule[] rules) => new CssStyleRule(rules);
    }
}
