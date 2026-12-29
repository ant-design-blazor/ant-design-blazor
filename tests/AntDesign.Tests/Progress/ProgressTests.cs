// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Globalization;
using System.Text.RegularExpressions;
using AngleSharp.Dom;
using Bunit;
using FluentAssertions;
using Xunit;

namespace AntDesign.Tests.Progress
{
    public class ProgressTests : AntDesignTestBase
    {
        [Theory]
        [InlineData(ProgressType.Circle, 50, 50)]
        [InlineData(ProgressType.Circle, 60, 40)]
        [InlineData(ProgressType.Circle, 100, 80)]
        [InlineData(ProgressType.Dashboard, 50, 50)]
        [InlineData(ProgressType.Dashboard, 60, 40)]
        [InlineData(ProgressType.Dashboard, 100, 80)]
        public void ItShouldStartWithTheSuccessArcAndContinueWithTheRest(ProgressType type, double percent, double successPercent)
        {
            var cut = RenderComponent<AntDesign.Progress>(parameters => parameters
                .Add(x => x.Type, type)
                .Add(x => x.Percent, percent)
                .Add(x => x.SuccessPercent, successPercent));

            var trail = GetArc(cut.Find(".ant-progress-circle-trail"));
            var paths = cut.FindAll(".ant-progress-circle-path");
            paths.Should().HaveCount(2);
            var success = GetArc(paths[0]);
            var rest = GetArc(paths[1]);

            success.Start.Should().BeApproximately(trail.Start, 0.001);
            success.Length.Should().BeApproximately(trail.Length * successPercent / 100, 0.001);
            rest.Start.Should().BeApproximately(success.Start + success.Length, 0.001);
            rest.Length.Should().BeApproximately(trail.Length * (percent - successPercent) / 100, 0.001);
        }

        private static (double Start, double Length) GetArc(IElement path)
        {
            var style = path.GetAttribute("style")!;

            return (-GetPixels(style, "stroke-dashoffset"), GetPixels(style, "stroke-dasharray"));
        }

        private static double GetPixels(string style, string property)
        {
            var match = Regex.Match(style, $@"{property}: (-?[\d.]+)px");
            match.Success.Should().BeTrue("{0} should be in \"{1}\"", property, style);

            return double.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
        }
    }
}
