// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using OneOf;

namespace AntDesign
{
#if NET6_0_OR_GREATER
    [CascadingTypeParameter(nameof(TValue))]
#endif
    /// <summary>
    /// A group of radio buttons
    /// </summary>
    /// <typeparam name="TValue"> The type of <see cref="Radio{TValue}.Value" />, should have the same type with <see cref="Radio{TValue}" />s'. </typeparam>
    public partial class RadioGroup<TValue> : AntInputComponentBase<TValue>
    {
        [Inject]
        private IComponentIdGenerator ComponentIdGenerator { get; set; }

        /// <summary>
        /// Radio elements for the group. Use either this or <see cref="Options"/>
        /// </summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        /// <summary>Classes for root, item, itemIcon and itemLabel.</summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> ClassNames { get; set; }

        /// <summary>Inline styles for root, item, itemIcon and itemLabel.</summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> Styles { get; set; }

        /// <summary>
        /// If the group is disabled or not
        /// </summary>
        [Parameter]
        public override bool Disabled { get => base.Disabled; set => base.Disabled = value; }

        /// <summary>Make each radio fill an equal share of the group width.</summary>
        [Parameter]
        public bool Block { get; set; }

        /// <summary>Layout direction. Takes precedence over Vertical.</summary>
        [Parameter]
        public RadioOrientation? Orientation { get; set; }

        /// <summary>Use buttons or regular radios. If omitted, setting ButtonStyle still enables buttons for options.</summary>
        [Parameter]
        public RadioOptionType? OptionType { get; set; }

        /// <summary>Arrange the radios vertically.</summary>
        [Parameter]
        public bool Vertical { get; set; }

        /// <summary>
        /// Button style for the group.
        /// </summary>
        /// <default value="RadioButtonStyle.Outline"/>
        [Parameter]
        public RadioButtonStyle? ButtonStyle { get; set; }

        /// <summary>
        /// Input name for all the radios in the group
        /// </summary>
        [Parameter]
        public string Name { get; set; }

        /// <summary>
        /// The default selected value for the group
        /// </summary>
        [Parameter]
        public TValue DefaultValue
        {
            get => _defaultValue;
            set
            {
                _defaultValue = value;
                _hasDefaultValue = true;
            }
        }

        /// <summary>
        /// Callback executed when the selected value changes
        /// </summary>
        [Parameter]
        public EventCallback<TValue> OnChange { get; set; }

        /// <summary>
        /// Options to display a radio for in the group. Use either this or <see cref="ChildContent"/>
        /// </summary>
        [Parameter]
        public OneOf<string[], RadioOption<TValue>[]> Options { get; set; }

        private bool IsButton => OptionType.HasValue ? OptionType == RadioOptionType.Button : ButtonStyle.HasValue;

        private bool _lastEffectiveDisabled;
        private Action<bool> OnDisabledValueChanged { get; set; }

        private TValue _defaultValue;

        private bool _hasDefaultValue;
        private bool _defaultValueSetted;

        private readonly List<Radio<TValue>> _radioItems = new();
        private Radio<TValue> _selectedRadio;

        private static readonly Dictionary<RadioButtonStyle, string> _buttonStyleDics = new()
        {
            [RadioButtonStyle.Outline] = "outline",
            [RadioButtonStyle.Solid] = "solid",
        };

        protected override void OnInitialized()
        {
            string prefixCls = "ant-radio-group";
            ClassMapper.Add(prefixCls)
                .If($"{prefixCls}-large", () => Size == InputSize.Large)
                .If($"{prefixCls}-small", () => Size == InputSize.Small)
                .GetIf(() => $"{prefixCls}-{_buttonStyleDics[ButtonStyle.Value]}", () => ButtonStyle.HasValue && ButtonStyle.IsIn(RadioButtonStyle.Outline, RadioButtonStyle.Solid))
                .If($"{prefixCls}-block", () => Block)
                .If($"{prefixCls}-vertical", () => Orientation.HasValue ? Orientation == RadioOrientation.Vertical : Vertical)
                .If($"{prefixCls}-outline", () => !ButtonStyle.HasValue)
                .If($"{prefixCls}-rtl", () => RTL)
                .Add("ant-radio-css-var")
                ;

            base.OnInitialized();

            if (_hasDefaultValue && !_defaultValueSetted)
            {
                CurrentValue = _defaultValue;
                _defaultValueSetted = true;
            }

            if (string.IsNullOrEmpty(Name))
            {
                Name = !string.IsNullOrWhiteSpace(NameAttributeValue)
                    ? NameAttributeValue
                    : !string.IsNullOrWhiteSpace(PropertyName)
                        ? PropertyName
                        : ComponentIdGenerator.Generate(this);
            }
        }

        protected override void OnParametersSet()
        {
            base.OnParametersSet();
            if (_lastEffectiveDisabled != Disabled)
            {
                _lastEffectiveDisabled = Disabled;
                OnDisabledValueChanged?.Invoke(Disabled);
            }
        }

        internal async Task AddRadio(Radio<TValue> radio)
        {
            if (this.Name != null)
            {
                radio.SetName(Name);
            }

            _radioItems.Add(radio);
            // If the current radio has been already disabled, this radio group won't sync the value of `Disabled`.
            if (!radio.Disabled)
            {
                radio.SetDisabledValue(Disabled);
                OnDisabledValueChanged += radio.SetDisabledValue;
            }
            if (EqualsValue(this.CurrentValue, radio.Value))
            {
                OnValueChange(radio.Value);
            }
        }

        internal void RemoveRadio(Radio<TValue> radio)
        {
            _radioItems.Remove(radio);
            OnDisabledValueChanged -= radio.SetDisabledValue;
        }

        protected override void OnValueChange(TValue value)
        {
            if (_selectedRadio != null && EqualsValue(CurrentValue, _selectedRadio.Value))
            {
                return;
            }

            _ = _selectedRadio?.UnSelect();
            _selectedRadio = null;

            foreach (var radio in _radioItems)
            {
                if (EqualsValue(this.CurrentValue, radio.Value))
                {
                    _ = radio.Select();
                    _selectedRadio = radio;
                }
                else
                {
                    _ = radio.UnSelect();
                }
            }

            // refresh ui in modal
            InvokeStateHasChanged();
        }

        internal async Task OnRadioChange(TValue value)
        {
            var oldValue = CurrentValue;
            // If the current value changes, it will invoke `ValueChanged` among property-set method.
            CurrentValue = value;
            // Have to check equal again in order to decide whether invoking `OnChange` or not.
            if (!EqualsValue(oldValue, CurrentValue))
            {
                if (OnChange.HasDelegate)
                {
                    await OnChange.InvokeAsync(value);
                }
            }
        }

        private static bool EqualsValue(TValue left, TValue right)
            => EqualityComparer<TValue>.Default.Equals(left, right);
    }
}
