// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Globalization;
using AntDesign.Core.Helpers;
using Xunit;

namespace AntDesign.Tests.Core
{
    public class FormatterTests
    {
        [Theory]
        [MemberData(nameof(Format_values_seeds))]
        public void Format_values<T>(T value, string format, string expected)
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            var result = Formatter<T>.Format(value, format);

            Assert.Equal(expected, result);
        }

        [Fact]
        public void Format_uses_the_culture_of_every_caller()
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
            Assert.Equal("1,234.50", Formatter<decimal>.Format(1234.5m, "N2"));
            Assert.Equal("23 December", Formatter<DateTime>.Format(new DateTime(2026, 12, 23), "d MMMM"));

            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");
            Assert.Equal("1.234,50", Formatter<decimal>.Format(1234.5m, "N2"));
            Assert.Equal("23 Dezember", Formatter<DateTime>.Format(new DateTime(2026, 12, 23), "d MMMM"));
        }

        public static IEnumerable<object[]> Format_values_seeds => new List<object[]>
        {
            new object[] { 1234567, "###,###", "1,234,567" },
            new object[] { DateTime.Parse("2020-09-06 12:10:10"), "yyyy-MM-dd hh:mm:ss", "2020-09-06 12:10:10" },
            new object[] { 1.32111F, "N02", "1.32" },
            new object[] { TimeSpan.FromDays(1), "d 'd'ay", "1 day" },
            new object[] { TimeSpan.FromMinutes(1), " mm 分", " 01 分" }
        };
    }
}
