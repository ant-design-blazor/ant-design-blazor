// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using AntDesign.Icons;
using Microsoft.JSInterop;

#pragma warning disable CA1822
#pragma warning disable CA1054
#pragma warning disable CA1062

namespace AntDesign
{
    public class IconService
    {
        private IJSRuntime _js;

        public IconService(IJSRuntime js)
        {
            _js = js;
        }

        internal static string GetIconImg(string type, IconThemeType theme)
        {
            var iconImg = IconStore.GetIcon(type, theme);

            if (string.IsNullOrEmpty(iconImg))
                return null;

            return iconImg;
        }

        internal static string GetStyledSvg(Icon icon)
        {
            if (!string.IsNullOrEmpty(icon.IconFont))
            {
                var rotation = icon.Rotate == 0 ? string.Empty : $" style=\"transform: rotate({icon.Rotate}deg);\"";
                var symbolSvg = $"<svg width=\"{WebUtility.HtmlEncode(icon.Width)}\" height=\"{WebUtility.HtmlEncode(icon.Height)}\" fill=\"{WebUtility.HtmlEncode(icon.Fill)}\" aria-hidden=\"true\" focusable=\"false\" class=\"{(icon.Spin ? "anticon-spin" : string.Empty)}\"{rotation}><use xlink:href=\"#{WebUtility.HtmlEncode(icon.IconFont)}\"></use></svg>";
                if (icon is IconFont iconFont && iconFont.ExtraCommonProps is { Count: > 0 })
                {
                    var extraAttributes = new Dictionary<string, string>();
                    foreach (var (name, value) in iconFont.ExtraCommonProps)
                    {
                        if (string.IsNullOrWhiteSpace(name) || value == null || !Regex.IsMatch(name, "^[a-zA-Z_:][a-zA-Z0-9_.:-]*$", RegexOptions.CultureInvariant))
                        {
                            continue;
                        }

                        var attributeName = string.Equals(name, "className", StringComparison.Ordinal) ? "class" : name;
                        var attributeValue = value is IFormattable formattable
                            ? formattable.ToString(null, System.Globalization.CultureInfo.InvariantCulture)
                            : value.ToString();
                        extraAttributes[attributeName] = attributeValue;
                    }

                    symbolSvg = SetSvgRootAttributes(symbolSvg, extraAttributes);
                }

                return symbolSvg;
            }

            if (string.IsNullOrEmpty(icon.Type)) return null;

            var isCustomSvg = icon.Type.EndsWith("</svg>", StringComparison.OrdinalIgnoreCase);
            var svg = isCustomSvg ? icon.Type :
                GetIconImg(icon.Type.ToLowerInvariant(), icon.Theme);

            if (string.IsNullOrEmpty(svg))
            {
                return null;
            }

            // The v6 catalog ships complete SVG roots, including data-icon and accessibility attributes.
            var iconSvg = svg;
            if (isCustomSvg || icon.Width != "1em" || icon.Height != "1em" || icon.Fill != "currentColor" || icon.Rotate != 0)
            {
                var svgAttributes = new Dictionary<string, string>
                {
                    ["focusable"] = "false",
                    ["width"] = icon.Width,
                    ["height"] = icon.Height,
                    ["fill"] = icon.Fill,
                    ["aria-hidden"] = "true"
                };
                if (!isCustomSvg)
                    svgAttributes["data-icon"] = icon.Type.ToLowerInvariant();
                if (icon.Rotate != 0)
                    svgAttributes["style"] = $"transform: rotate({icon.Rotate}deg);";
                iconSvg = SetSvgRootAttributes(svg, svgAttributes);
            }

            if (icon.Theme == IconThemeType.TwoTone
                && (!string.IsNullOrWhiteSpace(icon.PrimaryColor) || !string.IsNullOrWhiteSpace(icon.SecondaryColor)))
            {
                return GetTwoToneIconSvg(iconSvg, icon.PrimaryColor, icon.SecondaryColor, isCustomSvg);
            }

            return iconSvg;
        }

        private static string SetSvgRootAttributes(string svg, IDictionary<string, string> attributes)
        {
            var svgStart = svg.IndexOf("<svg", StringComparison.OrdinalIgnoreCase);
            if (svgStart < 0) return svg;
            var svgEnd = svg.IndexOf('>', svgStart + 4);
            if (svgEnd < 0) return svg;

            var root = svg.Substring(svgStart, svgEnd - svgStart + 1);
            foreach (var attribute in attributes)
            {
                var value = WebUtility.HtmlEncode(attribute.Value ?? string.Empty);
                var pattern = $"(?<![\\w:-]){Regex.Escape(attribute.Key)}\\s*=\\s*(?:\"[^\"]*\"|'[^']*')";
                // Use the bounded Regex cache for the attributes shared by all icons.
                var match = Regex.Match(root, pattern, RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);
                var replacement = $"{attribute.Key}=\"{value}\"";
                root = match.Success
                    ? root.Remove(match.Index, match.Length).Insert(match.Index, replacement)
                    : root.Insert(root.Length - 1, $" {replacement}");
            }

            return svg.Substring(0, svgStart) + root + svg.Substring(svgEnd + 1);
        }

        public async ValueTask CreateFromIconfontCN(string scriptUrl)
        {
            if (string.IsNullOrEmpty(scriptUrl))
            {
                return;
            }

            await _js.InvokeVoidAsync(JSInteropConstants.CreateIconFromfontCN, scriptUrl);
        }

        /// <summary>Loads iconfont resources in React's order, sharing requests across icon instances.</summary>
        public async ValueTask CreateFromIconfontCN(string[] scriptUrls)
        {
            if (scriptUrls == null || scriptUrls.Length == 0) return;
            await _js.InvokeVoidAsync(JSInteropConstants.CreateIconFromfontCN, (object)scriptUrls);
        }

        /// <summary>Associates resources with their demo element so duplicate sprite precedence matches React.</summary>
        public async ValueTask CreateFromIconfontCN(string[] scriptUrls, Microsoft.AspNetCore.Components.ElementReference element)
        {
            if (scriptUrls == null || scriptUrls.Length == 0) return;
            await _js.InvokeVoidAsync(JSInteropConstants.CreateIconFromfontCN, (object)scriptUrls, element);
        }

        public static IDictionary<IconThemeType, string[]> GetAllIcons()
            => IconStore.AllIconsByTheme.Value;

        public static bool IconExists(IconThemeType iconTheme = IconThemeType.Outline, string iconName = "")
        {
            var icon = IconStore.GetIcon(iconName, iconTheme);

            return !string.IsNullOrEmpty(icon);
        }

        /// <summary>Computes the first light palette color without JavaScript.</summary>
        public Task<string> GetSecondaryColor(string primaryColor)
            => Task.FromResult(Colors.ColorPalette.Generate(string.IsNullOrWhiteSpace(primaryColor) ? "#1677ff" : primaryColor)[0]);

        private static string GetTwoToneIconSvg(string iconSvg, string primaryColor, string secondaryColor, bool isCustomSvg)
        {
            // Only replace the catalog's color slots; preserve nested groups,
            // explicit fill="none", and all unrelated SVG attributes.
            var result = iconSvg;
            if (!string.IsNullOrWhiteSpace(primaryColor))
            {
                var primary = WebUtility.HtmlEncode(primaryColor);
                result = result.Replace("fill=\"#333\"", $"fill=\"{primary}\"");

                // Some icon catalog entries omit fill on primary paths and rely
                // on SVG inheritance. React's two-tone icon data emits the
                // primary fill explicitly, so make those paths match when the
                // caller supplied a primary color. Leave custom SVGs untouched.
                if (!isCustomSvg)
                {
                    result = Regex.Replace(result, "<path\\b[^>]*>", match =>
                    {
                        if (Regex.IsMatch(match.Value, "(?<![\\w:-])fill\\s*=", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant))
                        {
                            return match.Value;
                        }

                        var insertAt = match.Value.EndsWith("/>", StringComparison.Ordinal) ? match.Value.Length - 2 : match.Value.Length - 1;
                        return match.Value.Insert(insertAt, $" fill=\"{primary}\"");
                    }, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
                }
            }

            if (!string.IsNullOrWhiteSpace(secondaryColor))
            {
                var secondary = WebUtility.HtmlEncode(secondaryColor);
                result = result.Replace("fill=\"#E6E6E6\"", $"fill=\"{secondary}\"")
                    .Replace("fill=\"#D9D9D9\"", $"fill=\"{secondary}\"")
                    .Replace("fill=\"#D8D8D8\"", $"fill=\"{secondary}\"");
            }

            return result;
        }
    }
}
