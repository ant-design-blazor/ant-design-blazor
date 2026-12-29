// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Globalization;
using Bunit;
using Xunit;

namespace AntDesign.Tests.LocaleProvider
{
    public class LocaleFallbackTests : AntDesignTestBase
    {
        private const string Format = "dddd, d MMMM yyyy";

        private static readonly DateTime _date = new(2026, 12, 23);

        // af-ZA and sw-KE do not have a resource file, both use a copy of the default locale.
        [Theory]
        [InlineData("en-US", "af-ZA")]
        [InlineData("af-ZA", "sw-KE")]
        public void DatePicker_keeps_its_language_after_another_culture_used_the_same_resource(string culture, string anotherCulture)
        {
            JSInterop.Mode = JSRuntimeMode.Loose;

            Assert.Equal(GetExpectedText(culture), RenderDate(culture));
            Assert.Equal(GetExpectedText(anotherCulture), RenderDate(anotherCulture));
            Assert.Equal(GetExpectedText(culture), RenderDate(culture));
        }

        private static string GetExpectedText(string culture) => _date.ToString(Format, CultureInfo.GetCultureInfo(culture));

        private string? RenderDate(string culture)
        {
            AntDesign.LocaleProvider.SetLocale(culture);

            return RenderComponent<DatePicker<DateTime?>>(p => p
                .Add(x => x.Value, _date)
                .Add(x => x.Format, Format)).Find("input").GetAttribute("value");
        }
    }
}
