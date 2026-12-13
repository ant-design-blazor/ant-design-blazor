// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Collections.Generic;
using Microsoft.AspNetCore.Components;
using OneOf;

namespace AntDesign
{
    public class NotificationConfig
    {
        /// <summary>
        /// 控制出现与消失的动画
        /// </summary>
        internal string AnimationClass { get; set; } = AnimationType.Enter;

        internal double? RemainingDuration { get; set; }

        internal double ProgressValue { get; set; } = 100;

        /// <summary>
        /// 自定义关闭按钮
        /// </summary>
        public RenderFragment Btn { get; set; } = null;

        /// <summary>Preferred action content API; takes precedence over the legacy Btn property.</summary>
        public RenderFragment Actions { get; set; } = null;

        /// <summary>
        /// 自定义 CSS class
        /// </summary>
        public string ClassName { get; set; } = null;

        /// <summary>
        /// 自定义关闭图标
        /// </summary>
        public RenderFragment CloseIcon { get; set; } = null;

        /// <summary>
        /// 通知提醒标题，必选，string 或者 RenderFragment
        /// </summary>
        [NotNull]
        public OneOf<string, RenderFragment> Message { get; set; }

        /// <summary>Preferred title API; takes precedence over the legacy Message property.</summary>
        public OneOf<string, RenderFragment>? Title { get; set; }

        /// <summary>
        /// 通知提醒内容，必选，string 或者 RenderFragment
        /// </summary>
        [NotNull]
        public OneOf<string, RenderFragment> Description { get; set; }

        /// <summary>
        /// 自动关闭的延时，单位为秒。默认 4.5 秒后自动关闭，配置为 0 则不自动关闭
        ///  </summary>
        public double? Duration { get; set; } = null;

        /// <summary>
        /// 自定义图标	
        /// </summary>
        public RenderFragment Icon { get; set; } = null;

        /// <summary>
        /// 当前通知唯一标志		
        /// </summary>
        public string Key { get; set; } = null;

        /// <summary>
        /// 当通知关闭时触发	
        /// </summary>
        public event Action OnClose;

        internal void InvokeOnClose()
        {
            OnClose?.Invoke();
        }


        /// <summary>
        /// 点击通知时触发的回调函数	
        /// </summary>
        public event Action OnClick;

        internal void InvokeOnClick()
        {
            OnClick?.Invoke();
        }


        /// <summary>
        /// 自定义内联样式	
        /// </summary>
        public string Style { get; set; } = null;

        /// <summary>
        /// 弹出位置
        /// </summary>
        public NotificationPlacement? Placement { get; set; } = null;

        /// <summary>
        /// 通知提醒框左侧的图标类型
        /// </summary>
        public NotificationType NotificationType { get; set; } = NotificationType.None;

        /// <summary>
        /// Display a progress bar for notifications that close automatically.
        /// </summary>
        public bool? ShowProgress { get; set; }

        /// <summary>Whether the auto-close timer pauses while the pointer is over the notice. Defaults to true.</summary>
        public bool? PauseOnHover { get; set; }

        /// <summary>Whether to render the close button. Defaults to true.</summary>
        public bool? Closable { get; set; }

        /// <summary>ARIA role for the notice. Defaults to alert.</summary>
        public string Role { get; set; }

        /// <summary>Semantic classes keyed by React Notification semantic DOM slot.</summary>
        public IReadOnlyDictionary<string, string> ClassNames { get; set; }

        /// <summary>Semantic inline styles keyed by React Notification semantic DOM slot.</summary>
        public IReadOnlyDictionary<string, string> Styles { get; set; }

        /// <summary>Additional attributes applied to the notification root element.</summary>
        public IReadOnlyDictionary<string, object> Props { get; set; }

        internal CancellationTokenSource Cts { get; set; }
    }
}
