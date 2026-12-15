// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace AntDesign
{
    public partial class NotificationItem
    {
        [Parameter]
        public NotificationConfig Config { get; set; }

        [Parameter]
        public bool PurePanel { get; set; }

        [Parameter]
        public bool StackEnabled { get; set; }

        [Parameter]
        public int StackThreshold { get; set; } = 3;

        [Parameter]
        public int NotificationIndex { get; set; }

        [Parameter]
        public Func<NotificationConfig, Task> OnClose { get; set; }

        [Parameter]
        public EventCallback<NotificationItem> OnMouseEnter { get; set; }

        [Parameter]
        public EventCallback<NotificationItem> OnMouseLeave { get; set; }

        private string GetIconClassName()
        {
            var className = $"{ClassPrefix}-notice-icon";
            if (Config.NotificationType != NotificationType.None)
            {
                className += $" {ClassPrefix}-notice-icon-{Config.NotificationType.ToString().ToLowerInvariant()}";
            }
            return GetSemanticClass("icon", className);
        }

        protected string GetSemanticClass(string slot, string baseClass = null)
        {
            var custom = Config?.ClassNames != null && Config.ClassNames.TryGetValue(slot, out var value) ? value : null;
            return string.Join(" ", new[] { baseClass, custom }.Where(value => !string.IsNullOrWhiteSpace(value)));
        }

        protected string GetSemanticStyle(string slot, string baseStyle = null)
        {
            var custom = Config?.Styles != null && Config.Styles.TryGetValue(slot, out var value) ? value : null;
            return string.Join(";", new[] { baseStyle, custom }.Where(value => !string.IsNullOrWhiteSpace(value)));
        }

        private IReadOnlyDictionary<string, object> GetRootAttributes() => GetAdditionalAttributes(Config?.Props);

        protected string GetNotificationIndex() => StackEnabled ? NotificationIndex.ToString(System.Globalization.CultureInfo.InvariantCulture) : null;

        protected string GetRole()
        {
            if (!string.IsNullOrWhiteSpace(Config?.Role)) return Config.Role;
            if (Config?.Props != null && Config.Props.TryGetValue("role", out var role) && role != null) return role.ToString();
            return "alert";
        }

        private string GetClassName()
        {
            if (Config.ClassName != null)
            {
                return Config.ClassName + (PurePanel ? null : Config.AnimationClass);
            }
            return PurePanel ? null : Config.AnimationClass;
        }

        private string GetStyle()
        {
            if (PurePanel) return GetComponentStyle("Notification", "--notification-index: 0;");
            if (StackEnabled)
            {
                var customStackStyle = Config.Style?.Trim().TrimEnd(';');
                var stackStyle = $"--notification-index: {NotificationIndex}; --notification-y: 0px;";
                if (!string.IsNullOrWhiteSpace(customStackStyle)) stackStyle += $" {customStackStyle};";
                return GetComponentStyle("Notification", stackStyle);
            }

            // React's rc-notification positions notices absolutely and calculates each
            // notice's coordinates at runtime. Blazor doesn't run that positioning
            // algorithm, so keep notices in the list's flex flow to prevent overlap.
            const string listLayoutStyle = "position: relative; inset: auto; width: 100%; transform: none;";
            var customStyle = Config.Style?.Trim();
            if (string.IsNullOrEmpty(customStyle))
            {
                return GetComponentStyle("Notification", listLayoutStyle);
            }

            return GetComponentStyle("Notification", $"{listLayoutStyle} {customStyle.TrimEnd(';')};");
        }

        private async Task Close(MouseEventArgs e)
        {
            var task = OnClose?.Invoke(Config);
            if (task != null)
            {
                await task;
            }
        }

        private void OnClick()
        {
            Config.InvokeOnClick();
        }

        private void HandleMouseEnter()
        {
            OnMouseEnter.InvokeAsync(this);
        }

        private void HandleMouseLeave()
        {
            OnMouseLeave.InvokeAsync(this);
        }
    }
}
