// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Globalization;
using System.Runtime.InteropServices;

namespace AntDesign.Extensions.Localization
{
    internal sealed class LocalizationService : ILocalizationService
    {
        private CultureInfo? _currentCulture;

        public CultureInfo CurrentCulture => _currentCulture ?? CultureInfo.CurrentCulture;

        public event EventHandler<CultureInfo> LanguageChanged = default!;

        public void SetLanguage(CultureInfo culture)
        {
            if (!culture.Equals(CultureInfo.CurrentCulture))
            {
                CultureInfo.CurrentCulture = culture;
            }

            _currentCulture = culture;
            CultureInfo.CurrentUICulture = culture;

            // The current culture lasts until the end of the current event, request or startup code.
            if (CanSetDefaultCulture())
            {
                CultureInfo.DefaultThreadCurrentCulture = culture;
                CultureInfo.DefaultThreadCurrentUICulture = culture;
            }

            // A localizer may have been created before the route selected its locale. Notify on every
            // explicit SetLanguage call so it can rebind even when the service already has this culture.
            LanguageChanged?.Invoke(this, culture);
        }

        /// <summary>
        /// The default culture is shared by the whole process, so in Blazor Server a request or a circuit must not
        /// change it: the language of one user would leak to all others. It can only be set in WebAssembly, which has
        /// a single user, and by the startup code, which runs on the main thread. Requests run on the thread pool,
        /// circuits have a synchronization context.
        /// </summary>
        private static bool CanSetDefaultCulture()
        {
            return RuntimeInformation.IsOSPlatform(OSPlatform.Create("BROWSER"))
                || (SynchronizationContext.Current is null && !Thread.CurrentThread.IsThreadPoolThread);
        }
    }
}
