// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using AntDesign.Core.Documentation;

namespace AntDesign
{
    public class FormConfig
    {
        public FormValidateErrorMessages ValidateMessages { get; set; } = new();

        /// <summary>Default tooltip settings for Form and FormItem labels.</summary>
        [PublicApi("6.3.0")]
        public FormTooltipConfig Tooltip { get; set; }
    }
}
