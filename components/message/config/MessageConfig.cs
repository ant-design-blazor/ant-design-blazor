// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Threading;
using AntDesign.Core.Documentation;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using OneOf;

namespace AntDesign
{
    public class MessageConfig
    {
        internal int Order { get; set; }

        internal string AnimationClass { get; set; } = MessageAnimationType.Enter;

        internal CancellationTokenSource Cts { get; set; }

        internal Stopwatch TimerStopwatch { get; set; }

        internal double? RemainingDuration { get; set; }

        /// <summary>
        /// Content for message
        /// </summary>
        public OneOf<string, RenderFragment> Content { get; set; }

        /// <summary>
        /// Time before auto-dismiss, in seconds
        /// </summary>
        public double? Duration { get; set; } = null;

        /// <summary>Whether to pause the message dismissal timer while the pointer is over the message.</summary>
        [PublicApi("5.18.0")]
        public bool? PauseOnHover { get; set; }

        /// <summary>CSS class applied to the notice root.</summary>
        [PublicApi("5.7.0")]
        public string ClassName { get; set; }

        /// <summary>Inline style applied to the notice root.</summary>
        [PublicApi("5.7.0")]
        public string Style { get; set; }

        /// <summary>CSS classes keyed by Message Semantic DOM slot.</summary>
        [PublicApi("6.0.0")]
        public Dictionary<string, string> ClassNames { get; set; }

        /// <summary>Build semantic classes from this message's arguments.</summary>
        [PublicApi("6.7.0")]
        public Func<MessageConfig, IReadOnlyDictionary<string, string>> ClassNamesFunc { get; set; }

        /// <summary>Inline styles keyed by Message Semantic DOM slot.</summary>
        [PublicApi("6.0.0")]
        public Dictionary<string, string> Styles { get; set; }

        /// <summary>Build semantic styles from this message's arguments.</summary>
        [PublicApi("6.7.0")]
        public Func<MessageConfig, IReadOnlyDictionary<string, string>> StylesFunc { get; set; }

        /// <summary>Callback invoked when this message is clicked.</summary>
        [PublicApi("6.0.0")]
        public Action<MouseEventArgs> OnClick { get; set; }

        /// <summary>
        /// Icon for message
        /// </summary>
        public RenderFragment Icon { get; set; } = null;

        /// <summary>
        /// Callback executed on close of message
        /// </summary>
        public event Action OnClose;

        internal void InvokeOnClose()
        {
            OnClose?.Invoke();
        }

        /// <summary>
        /// Unique identifier for component
        /// </summary>
        public string Key { get; set; } = null;

        /// <summary>
        /// Style of message
        /// </summary>
        public MessageType Type { get; set; }

        /// <summary>
        /// Whether to wait for animation completion when awaited externally
        /// </summary>
        public bool WaitForAnimation { get; set; } = true;
    }
}
