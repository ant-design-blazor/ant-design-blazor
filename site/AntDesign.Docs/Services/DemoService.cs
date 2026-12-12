// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Linq;
using System.Reflection;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using AntDesign.Extensions.Localization;
using Microsoft.AspNetCore.Components;

namespace AntDesign.Docs.Services
{
    public class DemoService
    {
        private readonly ILocalizationService _localizationService;
        private readonly HttpClient _httpClient;
        private readonly NavigationManager _navigationManager;
        private Uri _baseUrl;

        private string CurrentLanguage => _localizationService.CurrentCulture.Name;

        public DemoService(ILocalizationService localizationService, HttpClient httpClient, NavigationManager navigationManager)
        {
            _localizationService = localizationService;
            _httpClient = httpClient;
            _navigationManager = navigationManager;
            _baseUrl = _navigationManager.ToAbsoluteUri(_navigationManager.BaseUri);
        }

        public Task<DemoComponent> GetComponentAsync(string componentName)
        {
            var component = GeneratedDemoIndex.GetComponents(CurrentLanguage).FirstOrDefault(item =>
                string.Equals($"{item.Category}/{item.Title}", componentName, StringComparison.OrdinalIgnoreCase));
            return Task.FromResult(component);
        }

        private static readonly string ReleaseVersion = typeof(DemoService).Assembly
            .GetCustomAttributes<AssemblyMetadataAttribute>()
            .FirstOrDefault(attribute => attribute.Key == "LatestReleaseVersion")?.Value?.TrimStart('v', 'V');

        private static readonly Lazy<DemoMenuItem[]> EnglishMenu = new(() => BuildMenu(Menuen_US.Data.ToArray(), false));
        private static readonly Lazy<DemoMenuItem[]> ChineseMenu = new(() => BuildMenu(Menuzh_CN.Data.ToArray(), true));

        public Task<DemoMenuItem[]> GetMenuAsync() => Task.FromResult((CurrentLanguage == "zh-CN" ? ChineseMenu : EnglishMenu).Value);

        private static DemoMenuItem[] BuildMenu(DemoMenuItem[] menu, bool chinese)
        {
            // dim-sum groups every component by type. The two section pages
            // belong above the component categories, including on mobile.
            var section = menu.Single(item => Section(item.Url).Equals("Components", StringComparison.OrdinalIgnoreCase));
            var groups = section.Children;
            var overview = groups.Single(group => group.Url.Equals("Components/overview", StringComparison.OrdinalIgnoreCase));
            var docs = menu.Single(item => Section(item.Url).Equals("docs", StringComparison.OrdinalIgnoreCase));
            docs.Children = docs.Children.Where(item => !item.Url.Equals("docs/CHANGELOG", StringComparison.OrdinalIgnoreCase)).ToArray();
            section.Children = new[]
            {
                new DemoMenuItem { Type = "menuItem", Title = chinese ? "组件总览" : "Components Overview", Url = overview.Url },
                new DemoMenuItem { Type = "menuItem", Title = chinese ? "更新日志" : "Changelog", Url = "Components/changelog",
                    Version = ReleaseVersion == "0.0.0" ? null : ReleaseVersion }
            }.Concat(groups.Where(group => group != overview)).ToArray();
            return menu;
        }

        private static string Section(string url)
        {
            var path = url.TrimStart('/');
            if (path.StartsWith("en-US/", StringComparison.OrdinalIgnoreCase) || path.StartsWith("zh-CN/", StringComparison.OrdinalIgnoreCase))
                path = path[6..];
            var end = path.IndexOfAny(['/', '?', '#']);
            return end < 0 ? path : path[..end];
        }

        public static string GetLocalizedUrl(string language, string url)
        {
            var path = (url ?? string.Empty).TrimStart('/');
            if (path.StartsWith("en-US/", StringComparison.OrdinalIgnoreCase)) path = path[6..];
            else if (path.StartsWith("zh-CN/", StringComparison.OrdinalIgnoreCase)) path = path[6..];
            return $"/{language}/{path}";
        }

        public async ValueTask<DemoMenuItem[]> GetCurrentMenuItems()
        {
            var menuItems = await GetMenuAsync();
            var currentSubmenuUrl = GetCurrentSubMenuUrl();
            return menuItems.FirstOrDefault(item => Section(item.Url).Equals(currentSubmenuUrl, StringComparison.OrdinalIgnoreCase))?.Children
                ?? Array.Empty<DemoMenuItem>();
        }

        public string GetCurrentSubMenuUrl() => Section(_navigationManager.ToBaseRelativePath(_navigationManager.Uri));

        public DemoItem GetDemo(string componentId)
        {
            foreach (var component in GeneratedDemoIndex.GetComponents(CurrentLanguage))
            {
                var demo = component.DemoList?.FirstOrDefault(item =>
                    string.Equals($"components-{component.Title.ToLowerInvariant()}-demo-{item.Name}", componentId, StringComparison.Ordinal));
                if (demo == null) continue;
                return demo;
            }
            return null;
        }

        public async Task<DemoMenuItem[]> GetPrevNextMenu(string type, string currentTitle)
        {
            var menu = await GetMenuAsync();
            var section = menu.FirstOrDefault(item => Section(item.Url).Equals(type, StringComparison.OrdinalIgnoreCase));
            var items = (section?.Children ?? Array.Empty<DemoMenuItem>())
                .SelectMany(item => item.Type == "menuItem" ? new[] { item } : item.Children)
                .ToArray();
            var index = Array.FindIndex(items, item => item.Url.Equals($"{type}/{currentTitle}", StringComparison.OrdinalIgnoreCase));
            return new[] { index > 0 ? items[index - 1] : null, index >= 0 && index + 1 < items.Length ? items[index + 1] : null };
        }

        public async Task<Recommend[]> GetRecommend()
        {
            return await _httpClient.GetFromJsonAsync<Recommend[]>(new Uri(_baseUrl, $"_content/AntDesign.Docs/data/recommend.{CurrentLanguage}.json").ToString());
        }

        public async Task<Product[]> GetProduct()
        {
            return await _httpClient.GetFromJsonAsync<Product[]>(new Uri(_baseUrl, $"_content/AntDesign.Docs/data/products.json").ToString());
        }

        public async Task<MoreProps[]> GetMore()
        {
            return await _httpClient.GetFromJsonAsync<MoreProps[]>(new Uri(_baseUrl, $"_content/AntDesign.Docs/data/more-list.{CurrentLanguage}.json").ToString());
        }

        public async Task<Sponsor[]> GetSponsors()
        {
            return await _httpClient.GetFromJsonAsync<Sponsor[]>(new Uri(_baseUrl, $"_content/AntDesign.Docs/data/sponsors.{CurrentLanguage}.json").ToString());
        }
    }
}
