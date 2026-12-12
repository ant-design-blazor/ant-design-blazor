// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;

namespace AntDesign.Docs.Shared
{
    public partial class NavMenu : ComponentBase, IDisposable
    {
        private string[] _selectedKeys = Array.Empty<string>();

        private async Task LoadMenuAsync()
        {
            MenuItems = await DemoService.GetCurrentMenuItems();
            var path = NavigationManager.ToBaseRelativePath(NavigationManager.Uri).Split('?', '#')[0].TrimEnd('/');
            var url = path[(path.IndexOf('/') + 1)..];
            if (url.Equals("components", StringComparison.OrdinalIgnoreCase)) url = "Components/overview";
            _selectedKeys = MenuItems.SelectMany(item => item.Type == "menuItem" ? new[] { item } : item.Children)
                .Where(item => item.Url.Equals(url, StringComparison.OrdinalIgnoreCase))
                .Select(item => item.Url).ToArray();
        }

        protected override async Task OnInitializedAsync()
        {
            await LoadMenuAsync();

            LocalizationService.LanguageChanged += OnLanguageChanged;
            NavigationManager.LocationChanged += OnLocationChanged;

            StateHasChanged();

            await base.OnInitializedAsync();
        }

        private async void OnLanguageChanged(object sender, CultureInfo args)
        {
            await LoadMenuAsync();
            await InvokeAsync(StateHasChanged);
        }

        private async void OnLocationChanged(object sender, LocationChangedEventArgs args)
        {
            await LoadMenuAsync();
            StateHasChanged();
        }

        public void Dispose()
        {
            LocalizationService.LanguageChanged -= OnLanguageChanged;
            NavigationManager.LocationChanged -= OnLocationChanged;
        }
    }
}
