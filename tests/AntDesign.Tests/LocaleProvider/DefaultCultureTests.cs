// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Globalization;
using System.Threading;
using AntDesign.Extensions.Localization;
using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace AntDesign.Tests.LocaleProvider
{
    [Collection("LocaleProvider tests")]
    public class DefaultCultureTests
    {
        private static readonly CultureInfo _japanese = CultureInfo.GetCultureInfo("ja-JP");

        [Fact]
        public void SetLocale_at_startup_sets_the_language_of_the_application()
        {
            var (_, uiCulture) = GetDefaultCulturesAfter(() => AntDesign.LocaleProvider.SetLocale("ja-JP"), threadPool: false);

            Assert.Equal("ja-JP", uiCulture);
        }

        [Fact]
        public void SetLanguage_at_startup_sets_the_language_of_the_application()
        {
            var (culture, uiCulture) = GetDefaultCulturesAfter(SetLanguage, threadPool: false);

            Assert.Equal("ja-JP", culture);
            Assert.Equal("ja-JP", uiCulture);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void Request_does_not_change_the_language_of_the_application(bool useService)
        {
            var cultures = GetDefaultCulturesAfter(useService ? SetLanguage : () => AntDesign.LocaleProvider.SetLocale("ja-JP"), threadPool: true);

            Assert.Equal(("en-US", "en-US"), cultures);
        }

        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void Circuit_does_not_change_the_language_of_the_application(bool useService)
        {
            // A circuit runs on any thread that calls InvokeAsync, but always with its synchronization context.
            var cultures = GetDefaultCulturesAfter(useService ? SetLanguage : () => AntDesign.LocaleProvider.SetLocale("ja-JP"), threadPool: false, new SynchronizationContext());

            Assert.Equal(("en-US", "en-US"), cultures);
        }

        private static void SetLanguage()
        {
            using var context = new TestContext();
            context.Services.AddInteractiveStringLocalizer();
            context.Services.GetRequiredService<ILocalizationService>().SetLanguage(_japanese);
        }

        private static (string? Culture, string? UICulture) GetDefaultCulturesAfter(Action action, bool threadPool, SynchronizationContext? context = null)
        {
            var defaultCulture = CultureInfo.DefaultThreadCurrentCulture;
            var defaultUICulture = CultureInfo.DefaultThreadCurrentUICulture;
            try
            {
                CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("en-US");
                CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.GetCultureInfo("en-US");

                Run(action, threadPool, context);

                return (CultureInfo.DefaultThreadCurrentCulture?.Name, CultureInfo.DefaultThreadCurrentUICulture?.Name);
            }
            finally
            {
                CultureInfo.DefaultThreadCurrentCulture = defaultCulture;
                CultureInfo.DefaultThreadCurrentUICulture = defaultUICulture;
            }
        }

        private static void Run(Action action, bool threadPool, SynchronizationContext? context)
        {
            Exception? exception = null;
            using var completed = new ManualResetEventSlim();

            void Execute()
            {
                try
                {
                    SynchronizationContext.SetSynchronizationContext(context);
                    action();
                }
                catch (Exception e)
                {
                    exception = e;
                }
                finally
                {
                    completed.Set();
                }
            }

            if (threadPool)
            {
                ThreadPool.UnsafeQueueUserWorkItem(_ => Execute(), null);
            }
            else
            {
                new Thread(Execute).Start();
            }

            completed.Wait();
            Assert.Null(exception);
        }
    }
}
