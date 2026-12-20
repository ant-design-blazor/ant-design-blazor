// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.Extensions.Localization;

namespace AntDesign.Docs.Shared
{
    public partial class ContributorsList : ComponentBase, IDisposable
    {
        [Parameter]
        public List<string> FilePaths
        {
            get => _filePaths;
            set
            {
                if (_filePaths == null || value?.SequenceEqual(_filePaths) != true)
                {
                    _filePaths = value;
                    _waitForRefresh = true;
                    _avatarList = Array.Empty<AvatarInfo>();
                }
            }
        }

        [Inject] public HttpClient HttpClient { get; set; }

        [Inject] public NavigationManager Navigation { get; set; }

        [Inject] private IStringLocalizer Localizer { get; set; }

        private AvatarInfo[] _avatarList;
        private List<string> _filePaths;
        private bool _waitForRefresh;

        protected override void OnInitialized()
        {
            Navigation.LocationChanged += OnLocationChanged;
            base.OnInitialized();
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                _waitForRefresh = true;
                StateHasChanged();
                return;
            }

            if (_waitForRefresh)
            {
                _waitForRefresh = false;
                _ = GetContributors();
            }

            await base.OnAfterRenderAsync(firstRender);
        }

        private void OnLocationChanged(object _, LocationChangedEventArgs e)
        {
            if (_waitForRefresh)
            {
                _waitForRefresh = true;
            }
        }

        private async Task GetContributors()
        {
            if (FilePaths?.Any() != true)
            {
                _avatarList = Array.Empty<AvatarInfo>();
                return;
            }

            try
            {
                const string componentsPrefix = "site/AntDesign.Docs/Demos/Components/";
                var componentPath = FilePaths.FirstOrDefault(path =>
                    path.StartsWith(componentsPrefix, StringComparison.OrdinalIgnoreCase));
                if (componentPath == null)
                {
                    _avatarList = Array.Empty<AvatarInfo>();
                    StateHasChanged();
                    return;
                }

                var component = componentPath[componentsPrefix.Length..].Split('/')[0];
                var usernames = await HttpClient.GetFromJsonAsync<string[]>(
                    $"https://ant.design/contributors/components/{component.ToLowerInvariant()}.json");
                _avatarList = (usernames ?? Array.Empty<string>())
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Select(username => new AvatarInfo
                    {
                        Username = username,
                        Url = $"https://github.com/{username}.png?size=80",
                        ProfileUrl = $"https://github.com/{username}"
                    })
                    .ToArray();
            }
            catch (HttpRequestException)
            {
                _avatarList = Array.Empty<AvatarInfo>();
            }
            StateHasChanged();
        }

        public void Dispose()
        {
            Navigation.LocationChanged -= OnLocationChanged;
        }

        public sealed class AvatarInfo
        {
            public string Username { get; set; }
            public string Url { get; set; }
            public string ProfileUrl { get; set; }
        }
    }
}
