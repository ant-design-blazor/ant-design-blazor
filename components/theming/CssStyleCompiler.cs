using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;

namespace AntDesign.Theming
{
    /// <summary>Internal compiler for anonymous objects passed to <c>CreateStyles</c>.</summary>
    internal static class CssStyleCompiler
    {
        private static readonly HashSet<string> UnitlessProperties = new(StringComparer.Ordinal)
        {
            "animationIterationCount", "aspectRatio", "borderImageOutset", "borderImageSlice", "borderImageWidth",
            "boxFlex", "boxFlexGroup", "boxOrdinalGroup", "columnCount", "columns", "flex", "flexGrow", "flexPositive",
            "flexShrink", "flexNegative", "flexOrder", "gridArea", "gridRow", "gridRowEnd", "gridRowSpan", "gridRowStart",
            "gridColumn", "gridColumnEnd", "gridColumnSpan", "gridColumnStart", "fontWeight", "lineClamp", "lineHeight",
            "opacity", "order", "orphans", "scale", "tabSize", "widows", "zIndex", "zoom", "fillOpacity", "floodOpacity",
            "stopOpacity", "strokeDasharray", "strokeDashoffset", "strokeMiterlimit", "strokeOpacity", "strokeWidth"
        };

        internal static IEnumerable<KeyValuePair<string, object>> ReadObject(object value)
        {
            if (value == null) yield break;
            if (value is IDictionary dictionary)
            {
                foreach (DictionaryEntry entry in dictionary)
                {
                    if (entry.Key is string key) yield return new KeyValuePair<string, object>(key, entry.Value);
                }
                yield break;
            }

            foreach (var property in value.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public))
            {
                if (property.GetIndexParameters().Length == 0 && property.CanRead)
                    yield return new KeyValuePair<string, object>(property.Name, property.GetValue(value));
            }
        }

        internal static string SerializeObject(object value)
        {
            var builder = new StringBuilder();
            foreach (var entry in ReadObject(value))
            {
                builder.Append(entry.Key).Append('=');
                if (entry.Value is CssStyleRule rule)
                {
                    if (rule.IsGroup)
                    {
                        foreach (var child in rule.Rules) builder.Append(child.IsGlobal ? "global:" : "nested:").Append(child.Rule).Append('{').Append(SerializeObject(child.Styles)).Append('}');
                    }
                    else builder.Append(rule.IsGlobal ? "global:" : "nested:").Append(rule.Rule).Append('{').Append(SerializeObject(rule.Styles)).Append('}');
                }
                else if (entry.Value is StyleDeclaration declaration) builder.Append(declaration.Property).Append(':').Append(declaration.Value);
                else if (IsNested(entry.Key) && entry.Value != null) builder.Append('{').Append(SerializeObject(entry.Value)).Append('}');
                else builder.Append(FormatValue(entry.Key, entry.Value) ?? "<null>");
                builder.Append(';');
            }
            return builder.ToString();
        }

        internal static string Compile(object value, string selector)
        {
            var builder = new StringBuilder();
            CompileRules(value, selector, builder);
            return builder.ToString();
        }

        internal static string ToCssIdentifier(string value)
        {
            var builder = new StringBuilder(value.Length);
            for (var i = 0; i < value.Length; i++)
            {
                var character = value[i];
                if (char.IsUpper(character))
                {
                    if (i > 0 && char.IsLetterOrDigit(value[i - 1]) && builder.Length > 0 && builder[builder.Length - 1] != '-') builder.Append('-');
                    builder.Append(char.ToLowerInvariant(character));
                }
                else if (char.IsLetterOrDigit(character) || character == '-' || character == '_') builder.Append(char.ToLowerInvariant(character));
                else if (builder.Length > 0 && builder[builder.Length - 1] != '-') builder.Append('-');
            }
            return builder.ToString().Trim('-');
        }

        internal static string ToCssPropertyName(string property)
        {
            if (property.StartsWith("--", StringComparison.Ordinal)) return property;
            var builder = new StringBuilder(property.Length + 4);
            for (var i = 0; i < property.Length; i++)
            {
                var character = property[i];
                if (char.IsUpper(character))
                {
                    if (i == 0 || !char.IsUpper(property[i - 1])) builder.Append('-');
                    builder.Append(char.ToLowerInvariant(character));
                }
                else builder.Append(character);
            }
            var result = builder.ToString();
            return result.StartsWith("ms-", StringComparison.Ordinal) ? "-" + result : result;
        }

        private static void CompileRules(object value, string selector, StringBuilder output)
        {
            var declarations = new List<KeyValuePair<string, string>>();
            var nested = new List<KeyValuePair<string, object>>();
            foreach (var entry in ReadObject(value))
            {
                if (entry.Value is CssStyleRule rule)
                {
                    if (rule.IsGroup)
                    {
                        foreach (var child in rule.Rules)
                        {
                            if (child.IsGlobal) CompileRules(child.Styles, child.Rule, output);
                            else nested.Add(new KeyValuePair<string, object>(child.Rule, child.Styles));
                        }
                    }
                    else if (rule.IsGlobal) CompileRules(rule.Styles, rule.Rule, output);
                    else nested.Add(new KeyValuePair<string, object>(rule.Rule, rule.Styles));
                    continue;
                }
                if (entry.Value is StyleDeclaration declaration)
                {
                    var customFormatted = FormatValue(declaration.Property, declaration.Value);
                    if (customFormatted != null) declarations.Add(new KeyValuePair<string, string>(ToCssPropertyName(declaration.Property), customFormatted));
                    continue;
                }
                if (IsNested(entry.Key))
                {
                    if (entry.Value != null) nested.Add(entry);
                    continue;
                }
                var formatted = FormatValue(entry.Key, entry.Value);
                if (formatted != null) declarations.Add(new KeyValuePair<string, string>(ToCssPropertyName(entry.Key), formatted));
            }

            if (declarations.Count > 0)
            {
                output.Append(selector).Append(" {\n");
                foreach (var declaration in declarations)
                    output.Append("  ").Append(declaration.Key).Append(": ").Append(declaration.Value).Append(";\n");
                output.Append("}\n");
            }

            foreach (var entry in nested)
            {
                if (entry.Key.StartsWith("@", StringComparison.Ordinal))
                {
                    var content = new StringBuilder();
                    CompileRules(entry.Value, selector, content);
                    output.Append(entry.Key).Append(" {\n").Append(Indent(content.ToString())).Append("}\n");
                }
                else
                {
                    var childSelector = ResolveSelector(selector, entry.Key);
                    CompileRules(entry.Value, childSelector, output);
                }
            }
        }

        private static string ResolveSelector(string parent, string nested)
        {
            if (nested.Contains('&')) return nested.Replace("&", parent, StringComparison.Ordinal);
            if (nested.StartsWith(":", StringComparison.Ordinal) || nested.StartsWith(">", StringComparison.Ordinal)
                || nested.StartsWith("+", StringComparison.Ordinal) || nested.StartsWith("~", StringComparison.Ordinal)) return parent + nested;
            return parent + " " + nested;
        }

        private static string Indent(string value) => string.Concat(value.Split('\n').Where(line => line.Length > 0).Select(line => "  " + line + "\n"));

        private static bool IsNested(string key) => key.StartsWith("@", StringComparison.Ordinal)
            || key.Contains('&') || key.StartsWith(":", StringComparison.Ordinal)
            || key.StartsWith(">", StringComparison.Ordinal) || key.StartsWith("+", StringComparison.Ordinal)
            || key.StartsWith("~", StringComparison.Ordinal) || key.StartsWith(".", StringComparison.Ordinal)
            || key.StartsWith("[", StringComparison.Ordinal);

        private static string FormatValue(string property, object value)
        {
            if (value == null || value is bool) return null;
            if (value is string text) return text;
            if (value is Enum enumValue) return enumValue.ToString().ToLowerInvariant();

            if (IsNumber(value))
            {
                var number = Convert.ToString(value, CultureInfo.InvariantCulture);
                if (number == "0" || property.StartsWith("--", StringComparison.Ordinal) || IsUnitlessProperty(property)) return number;
                return number + "px";
            }
            return Convert.ToString(value, CultureInfo.InvariantCulture);
        }

        private static bool IsNumber(object value) => value is byte || value is sbyte || value is short || value is ushort
            || value is int || value is uint || value is long || value is ulong || value is float || value is double || value is decimal;

        private static bool IsUnitlessProperty(string property)
        {
            if (UnitlessProperties.Contains(property)) return true;
            foreach (var prefix in new[] { "Webkit", "Moz", "ms", "O" })
            {
                if (property.StartsWith(prefix, StringComparison.Ordinal) && property.Length > prefix.Length
                    && UnitlessProperties.Contains(char.ToLowerInvariant(property[prefix.Length]) + property.Substring(prefix.Length + 1))) return true;
            }
            return false;
        }
    }
}
