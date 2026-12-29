// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Bunit;
using FluentAssertions;

namespace AntDesign.Tests
{
    internal static class Wait
    {
        // One second, the default of bUnit, is not enough on a busy build agent. A test that passes does not wait longer.
        private static readonly TimeSpan _timeout = TimeSpan.FromSeconds(30);

        [ModuleInitializer]
        internal static void SetDefaultTimeout() => TestContextBase.DefaultWaitTimeout = _timeout;

        /// <summary>
        /// Waits for a condition that may become true without a render. WaitForState and WaitForAssertion check only after a render.
        /// </summary>
        public static async Task UntilAsync(Func<bool> condition, string because = "")
        {
            var watch = Stopwatch.StartNew();
            while (!condition() && watch.Elapsed < _timeout)
            {
                await Task.Delay(10);
            }

            condition().Should().BeTrue(because);
        }
    }
}
