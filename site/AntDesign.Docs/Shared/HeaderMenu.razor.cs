// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Globalization;
using System.Threading.Tasks;
using AntDesign.Docs.Services;
using AntDesign.Extensions.Localization;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;

namespace AntDesign.Docs.Shared
{
    public partial class HeaderMenu : ComponentBase
    {
        [Parameter] public bool IsMobile { get; set; }

        [Inject] private DemoService DemoService { get; set; }

        [Inject] private ILocalizationService LocalizationService { get; set; }

        [Inject] private NavigationManager NavigationManager { get; set; }

        [Inject] private ILogger<HeaderMenu> Logger { get; set; }

        [Inject] public IJSRuntime JsInterop { get; set; }

        [CascadingParameter] public ConfigProvider ConfigProvider { get; set; }

        private string CurrentLanguage => LocalizationService.CurrentCulture.Name;

        private string Direction => ConfigProvider?.Direction;

        private DemoMenuItem[] _menuItems = { };

        private bool _firstRender;

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            _menuItems = await DemoService.GetMenuAsync();

            LocalizationService.LanguageChanged += OnLanguageChanged;
        }

        private void ChangeLanguage(string language)
        {
            var currentUrl = NavigationManager.ToBaseRelativePath(NavigationManager.Uri);
            var newUrl = currentUrl.IndexOf('/') > 0 ? currentUrl.Substring(currentUrl.IndexOf('/') + 1) : currentUrl;
            NavigationManager.NavigateTo($"/{language}/{newUrl}");
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                _firstRender = true;
                await InitializeDocSearchAsync(CurrentLanguage);
            }
        }

        private async void OnLanguageChanged(object sender, CultureInfo culture)
        {
            if (!_firstRender)
            {
                return;
            }
            try
            {
                await InvokeAsync(async () =>
                {
                    _menuItems = await DemoService.GetMenuAsync();
                    await InitializeDocSearchAsync(culture.Name);
                    StateHasChanged();
                });
            }
            catch (Exception ex)
            {
                // This callback is async void because LocalizationService exposes an EventHandler.
                // Never let a third-party search failure escape onto the thread pool and terminate
                // the Blazor WebAssembly runtime.
                Logger.LogWarning(ex, "Failed to update the documentation header after a language change.");
            }
        }

        private async Task InitializeDocSearchAsync(string language)
        {
            try
            {
                await JsInterop.InvokeVoidAsync("window.DocSearchInit", language);
            }
            catch (JSException ex)
            {
                // Search is an optional third-party feature and must not prevent the docs from rendering.
                Logger.LogWarning(ex, "DocSearch initialization failed for language {Language}.", language);
            }
        }

        public void Dispose()
        {
            LocalizationService.LanguageChanged -= OnLanguageChanged;
        }
    }
}
