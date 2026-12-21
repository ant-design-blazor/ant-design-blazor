// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using System.Threading.Tasks;

namespace AntDesign.Internal
{
    public interface IFormItem
    {
        public FormValidateStatus ValidateStatus { get; }

        public bool HasFeedback { get; }

        public RenderFragment FeedbackIcon { get; }

        public string Name { get; }

        internal string[]? Dependencies { get; }

        internal bool? Preserve { get; }

        internal int ValidateDebounce { get; }

        internal bool ShouldValidateOn(string trigger);

        public string AriaDescribedBy { get; }

        internal IReadOnlyList<string> Warnings { get; }

        internal void ClearWarnings();

        internal IForm Form { get; }

        internal bool IsRequired { get; }

        internal void AddControl<TValue>(AntInputComponentBase<TValue> control);

        internal IEnumerable<ValidationResult> ValidateFieldWithRules(string trigger);

        internal FieldIdentifier GetFieldIdentifier();

        internal object GetFieldValue();

        internal object GetInitialFieldValue();

        internal bool HasInitialFieldValue { get; }

        internal void SetValidationMessage(string[] errorMessages);

        Task ScrollIntoViewAsync();
    }
}
