// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using System;
using AntDesign.Core.Documentation;

namespace AntDesign
{
    public class MessageGlobalConfig
    {
        public double Duration { get; set; } = 3;

        public int MaxCount { get; set; }

        public double Top { get; set; } = 24;

        public bool Rtl { get; set; }

        /// <summary>Whether message dismissal timers pause while the pointer is over a message.</summary>
        [PublicApi("5.18.0")]
        public bool PauseOnHover { get; set; } = true;

        /// <summary>CSS classes keyed by Message Semantic DOM slot.</summary>
        [PublicApi("6.0.0")]
        public Dictionary<string, string> ClassNames { get; set; }

        /// <summary>Build semantic classes from the active message arguments.</summary>
        [PublicApi("6.7.0")]
        public Func<MessageConfig, IReadOnlyDictionary<string, string>> ClassNamesFunc { get; set; }

        /// <summary>Inline styles keyed by Message Semantic DOM slot.</summary>
        [PublicApi("6.0.0")]
        public Dictionary<string, string> Styles { get; set; }

        /// <summary>Build semantic styles from the active message arguments.</summary>
        [PublicApi("6.7.0")]
        public Func<MessageConfig, IReadOnlyDictionary<string, string>> StylesFunc { get; set; }
    }
}
