// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using System.Threading.Tasks;
using AntDesign.Core.Documentation;
using AntDesign.Internal;
using Microsoft.AspNetCore.Components;

namespace AntDesign
{
    public partial class FormProvider : AntComponentBase, IFormProvider
    {
        [Parameter]
        public EventCallback<FormProviderFinishEventArgs> OnFormFinish { get; set; }

        /// <summary>Invoked when a named form field changes.</summary>
        [Parameter]
        [PublicApi("4.6.0")]
        public EventCallback<FormProviderChangeEventArgs> OnFormChange { get; set; }

        [Parameter]
        public RenderFragment ChildContent { get; set; }

        private Dictionary<string, IForm> _forms = new Dictionary<string, IForm>();

        void IFormProvider.AddForm(IForm form)
        {
            if (string.IsNullOrWhiteSpace(form.Name))
            {
                return;
            }

            if (_forms.TryGetValue(form.Name, out var existingForm))
            {
                existingForm.OnFinishEvent -= OnFinish;
                existingForm.OnValuesChangeEvent -= OnChange;
            }

            _forms[form.Name] = form;

            form.OnFinishEvent += OnFinish;
            form.OnValuesChangeEvent += OnChange;
        }

        void IFormProvider.RemoveForm(IForm form)
        {
            if (string.IsNullOrWhiteSpace(form.Name))
            {
                return;
            }

            if (_forms.TryGetValue(form.Name, out var registeredForm) && ReferenceEquals(registeredForm, form))
            {
                _forms.Remove(form.Name);
            }

            form.OnFinishEvent -= OnFinish;
            form.OnValuesChangeEvent -= OnChange;
        }

        private Task OnChange(IForm form, FormProviderFieldData changedField, object values)
        {
            return OnFormChange.InvokeAsync(new FormProviderChangeEventArgs
            {
                Forms = _forms,
                ChangedForm = form,
                ChangedFields = new[] { changedField },
                ChangedValues = new Dictionary<string, object> { [changedField.Name] = changedField.Value },
                Values = values
            });
        }

        private void OnFinish(IForm form)
        {
            var args = new FormProviderFinishEventArgs
            {
                Forms = _forms,
                FinishForm = form
            };

            OnFormFinish.InvokeAsync(args);
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);

            _forms.Values.ForEach(form =>
            {
                form.OnFinishEvent -= OnFinish;
                form.OnValuesChangeEvent -= OnChange;
            });
        }

        public IForm GetForm(string formName)
        {
            if (_forms.TryGetValue(formName, out IForm form))
            {
                return form;
            }

            return null;
        }

        public bool TryGetForm(string formName, out IForm form)
        {
            if (_forms.TryGetValue(formName, out form))
            {
                return true;
            }

            return false;
        }
    }
}
