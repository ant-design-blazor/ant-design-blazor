// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AntDesign.Core.Documentation;
using Microsoft.AspNetCore.Components;

namespace AntDesign
{
    /**
    <summary>
    <para>Segmented Controls. This component is available since `v0.12.0`.</para>

    <h2>When To Use</h2>

    <list type="bullet">
        <item>When displaying multiple options and user can select a single option</item>
        <item>When switching the selected option, the content of the associated area changes.</item>
    </list>
    </summary>
    <seealso cref="SegmentedItem{TValue}"/>
    */
    [Documentation(DocumentationCategory.Components, DocumentationType.DataDisplay, "https://gw.alipayobjects.com/zos/bmw-prod/a3ff040f-24ba-43e0-92e9-c845df1612ad.svg", Title = "Segmented", SubTitle = "分段控制器")]
#if NET6_0_OR_GREATER
    [CascadingTypeParameter(nameof(TValue))]
#endif
    public partial class Segmented<TValue> : AntDomComponentBase
    {
        /// <summary>
        /// Default selected value
        /// </summary>
        [Parameter]
        public TValue DefaultValue
        {
            get => _defaultValue;
            set
            {
                _defaultValueSet = true;
                _defaultValue = value;
            }
        }

        /// <summary>
        /// Disable all segments
        /// </summary>
        /// <default value="false"/>
        [Parameter]
        public bool Disabled { get; set; }

        /// <summary>
        /// The callback function that is triggered when the state changes
        /// </summary>
        [Parameter]
        public EventCallback<TValue> OnChange { get; set; }

        /// <summary>
        /// Options for the segments. Takes priority over <see cref="Labels"/>
        /// </summary>
        [Parameter]
        public IEnumerable<SegmentedOption<TValue>> Options { get; set; }

        /// <summary>
        /// Labels for the segments
        /// </summary>
        [Parameter]
        public IEnumerable<TValue> Labels { get; set; }

        /// <summary>
        /// Size of the UI element
        /// </summary>
        [Parameter]
        public SegmentedSize Size { get; set; }

        /// <summary>
        /// Currently selected value
        /// </summary>
        [Parameter]
        public TValue Value
        {
            get => _value;
            set
            {
                if (!_valueSet && value is null)
                    return;

                SetValue(value);
            }
        }

        /// <summary>
        /// Callback executed when the selected segment changes
        /// </summary>
        [Parameter]
        public EventCallback<TValue> ValueChanged { get; set; }

        /// <summary>
        /// Segments. Takes priority over <see cref="Labels"/> and <see cref="Options"/>
        /// </summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        /// <summary>
        /// Make the component the width of the parent
        /// </summary>
        [Parameter]
        public bool Block { get; set; }

        /// <summary>Accessible name for the segmented control.</summary>
        [Parameter]
        public string AriaLabel { get; set; } = "segmented control";

        /// <summary>Accessible orientation for the segmented control.</summary>
        [Parameter]
        public string AriaOrientation { get; set; } = "horizontal";

        /// <summary>ARIA role for the segmented control root.</summary>
        [Parameter]
        public string Role { get; set; } = "radiogroup";

        /// <summary>Tab order for the segmented control root.</summary>
        [Parameter]
        public int? TabIndex { get; set; }

        /// <summary>Classes for the root, item, label, and icon semantic nodes.</summary>
        [Parameter]
        [PublicApi("6.0.0")]
        public IReadOnlyDictionary<string, string> ClassNames { get; set; }

        /// <summary>Inline styles for the root, item, label, and icon semantic nodes.</summary>
        [Parameter]
        [PublicApi("6.0.0")]
        public IReadOnlyDictionary<string, string> Styles { get; set; }

        /// <summary>Build semantic classes from the current Segmented parameters.</summary>
        [Parameter]
        [PublicApi("6.0.0")]
        public Func<Segmented<TValue>, IReadOnlyDictionary<string, string>> ClassNamesFunc { get; set; }

        /// <summary>Build semantic styles from the current Segmented parameters.</summary>
        [Parameter]
        [PublicApi("6.0.0")]
        public Func<Segmented<TValue>, IReadOnlyDictionary<string, string>> StylesFunc { get; set; }

        protected string PrefixCls => "ant-segmented";

        internal string InputName { get; private set; }
        internal bool IsSliding => _from.HasValue;

        private TValue _value;
        private bool _valueSet;
        private TValue _defaultValue;
        private bool _defaultValueSet;
        private IReadOnlyDictionary<string, string> _resolvedClassNames;
        private IReadOnlyDictionary<string, string> _resolvedStyles;
        private SegmentedItem<TValue> _selectedItem;
        private ElementReference? _from;
        private ElementReference _thumb;
        private int _motionId;
        private int _startedMotionId;

        protected override void OnInitialized()
        {
            base.OnInitialized();

            InputName = $"ant-segmented-{Guid.NewGuid():N}";

            ClassMapper.Add(PrefixCls)
                .If($"{PrefixCls}-lg", () => Size == SegmentedSize.Large)
                .If($"{PrefixCls}-sm", () => Size == SegmentedSize.Small)
                .If($"{PrefixCls}-disabled", () => Disabled)
                .If($"{PrefixCls}-block", () => Block)
                .If($"{PrefixCls}-rtl", () => RTL)
                ;

            if (!_valueSet && _defaultValueSet)
                SetValue(DefaultValue);
        }

        protected override void OnParametersSet()
        {
            base.OnParametersSet();
            _resolvedClassNames = ClassNamesFunc?.Invoke(this) ?? ClassNames;
            _resolvedStyles = StylesFunc?.Invoke(this) ?? Styles;
        }

        internal string SemanticClass(string slot, string initial = null) =>
            SemanticSlots.Class(_resolvedClassNames, slot, initial);

        internal string SemanticStyle(string slot, string initial = null) =>
            SemanticSlots.Style(_resolvedStyles, slot, initial);

        private void SetValue(TValue value)
        {
            if (_valueSet && EqualityComparer<TValue>.Default.Equals(_value, value))
                return;

            // Commit before notifying the parent. A bound value echoed by the
            // next render must not start a second motion or raise another event.
            _valueSet = true;
            _value = value;
            _from = _selectedItem?.Ref;
            _selectedItem = null;
            _motionId++;
        }

        internal bool RegisterItem(SegmentedItem<TValue> item)
        {
            if (!_valueSet)
                SetValue(item.Value);

            if (!EqualityComparer<TValue>.Default.Equals(item.Value, _value))
            {
                RemoveItem(item);
                return false;
            }

            _selectedItem = item;
            return true;
        }

        internal void RemoveItem(SegmentedItem<TValue> item)
        {
            if (_selectedItem == item)
                _selectedItem = null;
        }

        internal async Task Select(SegmentedItem<TValue> item)
        {
            if (Disabled || item.Disabled || _selectedItem == item)
                return;

            var value = item.Value;
            SetValue(value);
            StateHasChanged();

            if (OnChange.HasDelegate)
                await OnChange.InvokeAsync(value);
            if (ValueChanged.HasDelegate)
                await ValueChanged.InvokeAsync(value);
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);
            if (!_from.HasValue || _startedMotionId == _motionId)
                return;

            var motionId = _startedMotionId = _motionId;
            try
            {
                if (_selectedItem != null)
                    await JsInvokeAsync(JSInteropConstants.SegmentedHelper.MoveThumb, _thumb, _from.Value, _selectedItem.Ref);
            }
            finally
            {
                // A more recent click can retarget the same thumb mid-transition.
                if (motionId == _motionId && !IsDisposed)
                {
                    _from = null;
                    StateHasChanged();
                }
            }
        }
    }
}
