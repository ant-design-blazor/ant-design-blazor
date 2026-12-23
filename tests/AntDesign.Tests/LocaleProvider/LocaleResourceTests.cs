// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using AntDesign.Locales;
using Bunit;
using Xunit;

namespace AntDesign.Tests.LocaleProvider
{
    [Collection("LocaleProvider tests")]
    public class LocaleResourceTests : AntDesignTestBase
    {
        private static readonly string[] _knownFormPlaceholders = { "label", "enum", "type", "len", "min", "max", "pattern" };

        public static IEnumerable<object[]> LocaleNames => typeof(AntDesign.LocaleProvider).Assembly
            .GetManifestResourceNames()
            .Select(x => Regex.Match(x, @"\.locales\.(.+)\.json$"))
            .Where(x => x.Success)
            .Select(x => new object[] { x.Groups[1].Value });

        [Theory]
        [MemberData(nameof(LocaleNames))]
        public void Locale_file_has_all_texts(string name)
        {
            var locale = AntDesign.LocaleProvider.GetLocale(name);

            Assert.Empty(GetTexts(locale, "").Where(x => x.Text == null).Select(x => x.Path));
        }

        [Theory]
        [MemberData(nameof(LocaleNames))]
        public void Locale_file_uses_known_placeholders(string name)
        {
            var locale = AntDesign.LocaleProvider.GetLocale(name);

            var unknown = GetTexts(locale.Form, "")
                .SelectMany(x => Regex.Matches(x.Text ?? "", @"\$\{(.*?)\}").Select(m => m.Groups[1].Value))
                .Except(_knownFormPlaceholders);

            Assert.Empty(unknown);
            Assert.Contains("{time}", locale.Draft.RecoveryContent);
        }

        private static IEnumerable<(string Path, string? Text)> GetTexts(object locale, string path)
        {
            foreach (var property in locale.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                var propertyPath = $"{path}.{property.Name}";
                var value = property.GetValue(locale);
                if (property.PropertyType == typeof(string))
                {
                    yield return (propertyPath, (string?)value);
                }
                else if (value is not null && property.PropertyType.Assembly == typeof(Locale).Assembly && property.PropertyType.IsClass)
                {
                    foreach (var text in GetTexts(value, propertyPath))
                    {
                        yield return text;
                    }
                }
            }
        }
    }
}
