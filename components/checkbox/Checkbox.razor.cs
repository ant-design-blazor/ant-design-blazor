// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using AntDesign.Internal;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace AntDesign
{
    /**
    <summary>
    <para>Checkbox component.</para>

    <h2>When To Use</h2>

    <list type="bullet">
        <item>Used for selecting multiple values from several options.</item>
        <item>If you use only one checkbox, it is the same as using Switch to toggle between two states. </item>
    </list>

    <para>The difference is that Switch will trigger the state change directly, but Checkbox just marks the state as changed and this needs to be submitted.</para>
    </summary>
    <seealso cref="CheckboxGroup"/>
    */
    [Documentation(DocumentationCategory.Components, DocumentationType.DataEntry, "https://gw.alipayobjects.com/zos/alicdn/8nbVbHEm_/CheckBox.svg", Title = "Checkbox", SubTitle = "多选框")]
    public partial class Checkbox : AntInputBoolComponentBase
    {
        /// <summary>
        /// Content to display next to checkbox
        /// </summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        /// <summary>
        /// Callback executed when checked state changes
        /// </summary>
        //[Obsolete] attribute does not work with [Parameter] for now. Tracking issue: https://github.com/dotnet/razor/issues/7657
        [Obsolete("Instead use @bind-Checked or EventCallback<bool> CheckedChanged .")]
        [Parameter]
        public EventCallback<bool> CheckedChange { get; set; }

        [Obsolete("Currently not implemented")]
        [Parameter]
        public Expression<Func<bool>> CheckedExpression { get; set; }

        /// <summary>
        /// Indeterminate checked state of checkbox
        /// </summary>
        [Parameter]
        public bool Indeterminate { get; set; }


        /// <summary>
        /// Label for checkbox
        /// </summary>
        [Parameter] 
        public string Label { get; set; }

        [CascadingParameter] private ICheckboxGroup CheckboxGroup { get; set; }

        [CascadingParameter(Name = "ItemValue")]
        internal object ItemValue { get; set; }

        internal bool IsFromOptions { get; set; }

        private bool IsDisabled => IsFromOptions ? Disabled : Disabled || (CheckboxGroup?.Disabled ?? false);

        /// <summary>Initial state for an unbound checkbox outside a group.</summary>
        [Parameter]
        public bool DefaultChecked { get; set; }

        /// <summary>Fires when the native checkbox receives focus.</summary>
        [Parameter]
        public EventCallback<FocusEventArgs> OnFocus { get; set; }

        /// <summary>Fires when the native checkbox loses focus.</summary>
        [Parameter]
        public EventCallback<FocusEventArgs> OnBlur { get; set; }

        private bool _hasExplicitValue;
        private Dictionary<string, object> _attributes;

        public override Task SetParametersAsync(ParameterView parameters)
        {
            _hasExplicitValue = parameters.TryGetValue<bool>(nameof(Checked), out _)
                || parameters.TryGetValue<bool>(nameof(Value), out _);
            return base.SetParametersAsync(parameters);
        }

        [CascadingParameter(Name = "PrefixCls")]
        private string CascadingPrefixCls { get; set; }

        protected override void OnInitialized()
        {
            if (!_hasExplicitValue && CheckboxGroup == null && DefaultChecked)
                Checked = true;

            base.OnInitialized();
            if (!string.IsNullOrWhiteSpace(CascadingPrefixCls))
                _prefixCls = CascadingPrefixCls;
            SetClass();
            CheckboxGroup?.AddItem(this);
        }

        protected override void Dispose(bool disposing)
        {
            CheckboxGroup?.RemoveItem(this);
            base.Dispose(disposing);
        }

        protected override void OnParametersSet()
        {
            _attributes = AdditionalAttributes?.ToDictionary(x => x.Key, x => x.Value) ?? [];

            var name = CheckboxGroup?.NameAttributeValue ?? NameAttributeValue;
            if (!string.IsNullOrWhiteSpace(name))
            {
                _attributes.TryAdd("name", name);
            }
            base.OnParametersSet();
        }

        protected ClassMapper ClassMapperLabel { get; } = new ClassMapper();

        /// <summary>
        /// Additional class names applied to the checkbox label wrapper.
        /// </summary>
        [Parameter]
        public string WrapperClass { get; set; }

        /// <summary>
        /// Omits the empty label span when this checkbox has no label content.
        /// </summary>
        [Parameter]
        public bool HideEmptyLabel { get; set; } = true;

        /// <summary>Semantic class names keyed by root, icon, and label.</summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> ClassNames { get; set; }

        /// <summary>Semantic inline styles keyed by root, icon, and label.</summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> Styles { get; set; }

        private string _prefixCls = "ant-checkbox";

        internal string SemanticClass(string slot, string baseClass)
            => SemanticSlots.ChoiceClass(CheckboxGroup?.ClassNames, ClassNames, slot, baseClass);

        internal string SemanticStyle(string slot, string baseStyle = null)
            => SemanticSlots.ChoiceStyle(CheckboxGroup?.Styles, Styles, slot, baseStyle);

        protected void SetClass()
        {
            ClassMapperLabel
                .Add($"{_prefixCls}-css-var")
                .Add($"{_prefixCls}-wrapper")
                .Add(WrapperClass)
                .If($"{_prefixCls}-wrapper-checked", () => Checked)
                .If($"{_prefixCls}-wrapper-disabled", () => IsDisabled)
                .If($"{_prefixCls}-wrapper-in-form-item", () => FormItem != null)
                .If($"{_prefixCls}-group-item", () => CheckboxGroup != null);

            ClassMapper
                .Add(_prefixCls)
                .Add("ant-wave-target")
                .If($"{_prefixCls}-checked", () => Checked && !Indeterminate)
                .If($"{_prefixCls}-disabled", () => IsDisabled)
                .If($"{_prefixCls}-indeterminate", () => Indeterminate)
                .If($"{_prefixCls}-rtl", () => RTL);
        }

        protected async Task InputCheckedChange(ChangeEventArgs args)
        {
            if (args != null && args.Value is bool value)
            {
                await base.ChangeValue(value);

                if (CheckedChange.HasDelegate) //kept for compatibility reasons with previous versions
                    await CheckedChange.InvokeAsync(value);
                CheckboxGroup?.OnCheckboxChange(this);
            }
        }

        internal void SetValue(bool value)
        {
            if (value == Checked)
                return;

            Checked = value;
            StateHasChanged();
        }

        internal void SetItemValue(object itemValue) => ItemValue = itemValue;
    }
}
