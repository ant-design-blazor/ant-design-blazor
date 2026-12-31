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

        public LocaleResourceTests()
        {
            JSInterop.Mode = JSRuntimeMode.Loose;
        }

        public static IEnumerable<object[]> LocaleNames => typeof(AntDesign.LocaleProvider).Assembly
            .GetManifestResourceNames()
            .Select(x => Regex.Match(x, @"\.locales\.(.+)\.json$"))
            .Where(x => x.Success)
            .Select(x => new object[] { x.Groups[1].Value });

        [Theory]
        [MemberData(nameof(LocaleNames))]
        public void Locale_file_is_named_after_its_culture(string name)
        {
            Assert.Matches("^[a-z]{2,3}-[A-Z]{2}$", name);
        }

        [Theory]
        [MemberData(nameof(LocaleNames))]
        public void Locale_file_has_all_texts(string name)
        {
            var locale = AntDesign.LocaleProvider.GetLocale(name);

            Assert.Empty(GetTexts(locale, "").Where(x => x.Text == null).Select(x => x.Path));
        }

        [Theory]
        [MemberData(nameof(LocaleNames))]
        public void Locale_file_uses_dotnet_date_formats(string name)
        {
            var locale = AntDesign.LocaleProvider.GetLocale(name);
            var date = new DateTime(2024, 12, 31, 13, 45, 59);

            foreach (var lang in new[] { locale.DatePicker.Lang, locale.Calendar.Lang })
            {
                var formats = new[]
                {
                    lang.DateFormat, lang.DateTimeFormat, lang.DateTimeFormat12Hour, lang.YearFormat, lang.YearMonthFormat,
                    lang.MonthFormat, lang.DayFormat, lang.TimeFormat, lang.TimeFormat12Hour,
                };

                // Letters of moment.js formats, such as YYYY and DD, are shown as they are by .NET.
                Assert.All(formats, x => Assert.DoesNotMatch("[A-Za-z-[yMdHhmst]]", x));
                Assert.All(formats, x => Assert.DoesNotMatch(@"([-/.])\1", x));
                Assert.StartsWith(lang.DateFormat, lang.DateTimeFormat);

                Assert.Equal(date.Date, FormatAndParse(date, lang.DateFormat, locale.CurrentCulture));
                Assert.Equal(date, FormatAndParse(date, lang.DateTimeFormat, locale.CurrentCulture));
            }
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

        [Theory]
        [InlineData("be-BY", "4 3 2024")]
        [InlineData("bn-BD", "4 3 2024")]
        [InlineData("fr-CA", "2024 03 04")]
        [InlineData("ga-IE", "4 3 2024")]
        [InlineData("gl-ES", "4 3 2024")]
        [InlineData("kk-KZ", "4 3 2024")]
        [InlineData("km-KH", "2024 3 4")]
        [InlineData("kmr-IQ", "4 3 2024")]
        [InlineData("lt-LT", "2024 03 04")]
        [InlineData("ml-IN", "4 3 2024")]
        [InlineData("si-LK", "2024 3 4")]
        [InlineData("tk-TM", "4 3 2024")]
        [InlineData("ur-PK", "4 3 2024")]
        [InlineData("uz-UZ", "04 03 2024")]
        [InlineData("zh-HK", "2024 3 4")]
        [InlineData("zh-MO", "2024 3 4")]
        public void DatePicker_shows_the_date(string cultureName, string expected)
        {
            WithCulture(cultureName, () =>
            {
                var cut = RenderComponent<DatePicker<DateTime?>>(p => p.Add(x => x.Value, new DateTime(2024, 3, 4)));
                var value = cut.Find("input").GetAttribute("value");

                // The separators depend on the ICU version.
                Assert.Equal(expected, string.Join(" ", Regex.Matches(value!, "[A-Za-z0-9]+").Select(x => x.Value)));
            });
        }

        [Theory]
        [InlineData("es-ES")]
        [InlineData("eu-ES")]
        public void Week_starts_on_Monday_in_Spain(string name)
        {
            Assert.Equal(DayOfWeek.Monday, AntDesign.LocaleProvider.GetLocale(name).DatePicker.FirstDayOfWeek);
        }

        [Theory]
        [InlineData("be-BY", "qaa", "Выберыце дату")]
        [InlineData("by-BY", "qab", "Выберыце дату")]
        [InlineData("lt-LT", "qac", "Pasirinkite datą")]
        [InlineData("lt_LT", "qad", "Pasirinkite datą")]
        public void Locale_is_found_by_the_culture_name_and_by_the_former_file_name(string name, string cultureWithoutLocale, string placeholder)
        {
            // Loaded locales are cached, so every case has a private-use culture that no other test loads.
            var defaultLanguage = AntDesign.LocaleProvider.DefaultLanguage;
            try
            {
                AntDesign.LocaleProvider.DefaultLanguage = name;

                Assert.Equal(placeholder, AntDesign.LocaleProvider.GetLocale(cultureWithoutLocale).DatePicker.Lang.Placeholder);
                Assert.Equal(placeholder, AntDesign.LocaleProvider.GetLocale(name).DatePicker.Lang.Placeholder);
            }
            finally
            {
                AntDesign.LocaleProvider.DefaultLanguage = defaultLanguage;
            }
        }

        [Fact]
        public void Locale_works_when_its_culture_cannot_be_created()
        {
            // With InvariantGlobalization, which cannot be switched on for a single test, "en-US" throws the same exception as this name.
            const string Name = "no culture";
            Assert.Throws<CultureNotFoundException>(() => new CultureInfo(Name));

            var locale = AntDesign.LocaleProvider.GetLocale(Name);

            Assert.Equal("Select date", locale.DatePicker.Lang.Placeholder);
            Assert.Equal(CultureInfo.InvariantCulture, locale.CurrentCulture);
            Assert.False(locale.CurrentCulture.IsReadOnly);
        }

        private static DateTime FormatAndParse(DateTime date, string format, CultureInfo culture)
        {
            return DateTime.ParseExact(date.ToString(format, culture), format, culture);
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

        private static void WithCulture(string cultureName, Action action)
        {
            var culture = CultureInfo.CurrentCulture;
            var uiCulture = CultureInfo.CurrentUICulture;
            try
            {
                CultureInfo.CurrentCulture = CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(cultureName);
                action();
            }
            finally
            {
                CultureInfo.CurrentCulture = culture;
                CultureInfo.CurrentUICulture = uiCulture;
            }
        }
    }
}
