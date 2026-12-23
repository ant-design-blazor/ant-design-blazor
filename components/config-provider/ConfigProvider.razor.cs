// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;

namespace AntDesign
{
    /// <summary>
    /// Provides global configuration for Ant Design components in its child content.
    /// </summary>
    public partial class ConfigProvider : AntComponentBase
    {
        /// <summary>
        /// Gets or sets the text direction for descendant components.
        /// Use <c>LTR</c> for left-to-right or <c>RTL</c> for right-to-left; the value is case-insensitive.
        /// </summary>
        [Parameter]
        public string Direction
        {
            get => _direction;
            set
            {
                if (_direction != value)
                {
                    _direction = value;
                    _waitingDirectionUpdate = true;
                }
            }
        }

        /// <summary>
        /// Gets or sets the global visual theme used by descendant components.
        /// </summary>
        [Parameter]
        public GlobalTheme Theme
        {
            get => _globalTheme;
            set
            {
                if (_globalTheme != value)
                {
                    _globalTheme = value;
                    _waitingGlobalThemeUpdate = true;
                }
            }
        }

        /// <summary>
        /// Gets or sets the default form configuration, including validation messages, for descendant forms.
        /// </summary>
        [Parameter]
        public FormConfig Form { get; set; }

        /// <summary>
        /// Gets or sets the content to which the global configuration applies.
        /// </summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        [Inject]
        private ConfigService ConfigService { get; set; }

        private string _direction;

        private GlobalTheme _globalTheme;

        private bool _waitingDirectionUpdate;
        private bool _waitingGlobalThemeUpdate;
        private bool _afterFirstRender;

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);

            if (firstRender)
            {
                _afterFirstRender = true;
            }

            if (_afterFirstRender)
            {
                if (_waitingDirectionUpdate)
                {
                    _waitingDirectionUpdate = false;
                    await ChangeDirection(_direction);
                }

                if (_waitingGlobalThemeUpdate)
                {
                    _waitingGlobalThemeUpdate = false;
                    await ChangeGlobalTheme(_globalTheme);
                }
            }
        }

        /// <summary>
        /// Changes the global text direction and updates descendant components.
        /// </summary>
        /// <param name="direction"><c>LTR</c> for left-to-right or <c>RTL</c> for right-to-left.</param>
        /// <returns>A task that completes after the direction has been changed and the component has rerendered.</returns>
        public async Task ChangeDirection(string direction)
        {
            _direction = direction?.ToUpperInvariant();
            await ConfigService.ChangeDirection(_direction);
            await InvokeAsync(StateHasChanged);
        }

        /// <summary>
        /// Changes the global visual theme and updates descendant components.
        /// </summary>
        /// <param name="mode">The theme to apply.</param>
        /// <returns>A task that completes after the theme has been changed and the component has rerendered.</returns>
        public async Task ChangeGlobalTheme(GlobalTheme mode)
        {
            _globalTheme = mode;
            await ConfigService.SetTheme(mode);
            await InvokeAsync(StateHasChanged);
        }
    }
}
