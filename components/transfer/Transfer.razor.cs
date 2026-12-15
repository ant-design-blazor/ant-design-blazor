// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using AntDesign.Internal;
using OneOf;

namespace AntDesign
{
    /**
    <summary>
    <para>Double column transfer choice box.</para>

    <h2>When To Use</h2>

    <list type="bullet">
        <item>It is a select control essentially which can be use for selecting multiple items.</item>
        <item>Transfer can display more information for items and take up more space.</item>
    </list>

    <para>Transfer the elements between two columns in an intuitive and efficient way.</para>

    <para>
        One or more elements can be selected from either column, one click on the proper `direction` button, and the transfer is done. 
        The left column is considered the `source` and the right column is considered the `target`. 
        As you can see in the API description, these names are reflected in.
    </para>
    </summary>
    */
    [Documentation(DocumentationCategory.Components, DocumentationType.DataEntry, "https://gw.alipayobjects.com/zos/alicdn/QAXskNI4G/Transfer.svg", Columns = 1, Title = "Transfer", SubTitle = "穿梭框")]
    public partial class Transfer : AntDomComponentBase
    {
        private const string PrefixName = "ant-transfer";
        private const string DisabledClass = "ant-transfer-list-content-item-disabled";
        private const string FooterClass = "ant-transfer-section-with-footer";

        /// <summary>
        /// Semantic classes for the transfer root, shared slots, and source/target slots.
        /// Direction-specific keys use the dotted form, for example <c>source.header</c>.
        /// </summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> ClassNames { get; set; }

        /// <summary>
        /// Semantic inline styles for the transfer root, shared slots, and source/target slots.
        /// Direction-specific keys use the dotted form, for example <c>target.section</c>.
        /// </summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> Styles { get; set; }

        private string SemanticClass(string slot, string baseClass, TransferDirection? direction = null)
        {
            var classes = new List<string>(3);
            if (!string.IsNullOrWhiteSpace(baseClass))
            {
                classes.Add(baseClass);
            }

            AddSemanticClass(classes, slot);
            if (direction.HasValue)
            {
                AddSemanticClass(classes, $"{SemanticDirection(direction.Value)}.{slot}");
            }

            return string.Join(" ", classes);
        }

        private void AddSemanticClass(List<string> classes, string key)
        {
            if (ClassNames != null && ClassNames.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value))
            {
                classes.Add(value);
            }
        }

        private string SemanticStyle(string slot, string baseStyle = null, TransferDirection? direction = null)
        {
            var style = baseStyle;
            if (Styles != null && Styles.TryGetValue(slot, out var sharedStyle) && !string.IsNullOrWhiteSpace(sharedStyle))
            {
                style = AppendStyle(style, sharedStyle);
            }

            if (direction.HasValue && Styles != null && Styles.TryGetValue($"{SemanticDirection(direction.Value)}.{slot}", out var directionStyle) && !string.IsNullOrWhiteSpace(directionStyle))
            {
                style = AppendStyle(style, directionStyle);
            }

            return string.IsNullOrWhiteSpace(style) ? null : style;
        }

        private static string AppendStyle(string current, string additional)
        {
            if (string.IsNullOrWhiteSpace(current)) return additional;
            return $"{current.Trim().TrimEnd(';')}; {additional}";
        }

        private static string SemanticDirection(TransferDirection direction) => direction == TransferDirection.Left ? "source" : "target";

        private string GetStatusClass() => Status?.ToLowerInvariant() switch
        {
            "error" => $"{PrefixName}-status-error",
            "warning" => $"{PrefixName}-status-warning",
            _ => null
        };

        /// <summary>
        /// Used for setting the source data. 
        /// The elements that are part of this array will be present jn the left column, except for the elements whose keys are included in <see cref="TargetKeys"/>.
        /// </summary>
        [Parameter]
        public IEnumerable<TransferItem> DataSource { get; set; } = Array.Empty<TransferItem>();

        /// <summary>
        /// Titles for the columns left to right. Must be an array with 2 elements.
        /// </summary>
        [Parameter]
        public string[] Titles { get; set; } = new string[2];

        /// <summary>
        /// Labels to display next to the icons for the operations, from top to bottom. Must be an array with 2 elements.
        /// </summary>
        [Parameter]
        public string[] Operations { get; set; } = new string[2];

        /// <summary>Custom action for each direction. Invoke the context's MoveAsync to transfer selected items.</summary>
        [Parameter] public RenderFragment<TransferActionContext> Actions { get; set; }

        /// <summary>Icon for the selection menu in each header.</summary>
        [Parameter] public RenderFragment SelectionsIcon { get; set; }

        /// <summary>Move to the target list with one action and remove items individually.</summary>
        [Parameter] public bool OneWay { get; set; }

        /// <summary>Paginate the built-in lists. Custom list templates manage their own paging.</summary>
        [Parameter] public bool Pagination { get; set; }

        /// <summary>Number of rows per page when pagination is enabled.</summary>
        [Parameter] public int PageSize { get; set; } = 10;

        private int _sourcePage = 1;
        private int _targetPage = 1;

        /// <summary>
        /// Whether the component is disabled or not
        /// </summary>
        /// <default value="false"/>
        private bool? _disabled;

        [Parameter]
        public bool Disabled { get => _disabled ?? FormDisabled; set => _disabled = value; }

        /// <summary>
        /// Set the validation status of the transfer lists.
        /// </summary>
        [Parameter]
        public string Status { get; set; }

        /// <summary>
        /// Whether to show search bars in the columns or not
        /// </summary>
        /// <default value="false"/>
        [Parameter]
        public bool ShowSearch { get; set; } = false;

        /// <summary>
        /// Custom filter used by the search inputs. When omitted, the item title is searched.
        /// </summary>
        [Parameter]
        public Func<string, TransferItem, bool> FilterOption { get; set; }

        /// <summary>
        /// Whether to show select all buttons in the columns or not
        /// </summary>
        /// <default value="true"/>
        [Parameter]
        public bool ShowSelectAll { get; set; } = true;

        /// <summary>
        /// Custom labels for the source and target select-all checkboxes. Each entry can be
        /// static text or a template receiving the selected and total item counts.
        /// </summary>
        [Parameter]
        public OneOf<string, RenderFragment<TransferSelectAllLabelInfo>>[] SelectAllLabels { get; set; }

        /// <summary>
        /// Keys of elements that are listed in the right column
        /// </summary>
        [Parameter]
        public IEnumerable<string> TargetKeys { get; set; }

        /// <summary>Updated target keys after a move or one-way removal.</summary>
        [Parameter] public EventCallback<IEnumerable<string>> TargetKeysChanged { get; set; }

        /// <summary>
        /// Currently selected items
        /// </summary>
        [Parameter]
        public IEnumerable<string> SelectedKeys { get; set; }

        /// <summary>
        /// Callback invoked when the selected item keys change. Supports <c>@bind-SelectedKeys</c>.
        /// </summary>
        [Parameter]
        public EventCallback<IEnumerable<string>> SelectedKeysChanged { get; set; }

        /// <summary>
        /// Callback executed when an item moves columns
        /// </summary>
        [Parameter]
        public EventCallback<TransferChangeArgs> OnChange { get; set; }

        /// <summary>
        /// Callback executed when a column is scrolled
        /// </summary>
        [Parameter]
        public EventCallback<TransferScrollArgs> OnScroll { get; set; }

        /// <summary>
        /// Callback executed when a column is searched
        /// </summary>
        [Parameter]
        public EventCallback<TransferSearchArgs> OnSearch { get; set; }

        /// <summary>
        /// Callbac executed when the selected items change in either column
        /// </summary>
        [Parameter]
        public EventCallback<TransferSelectChangeArgs> OnSelectChange { get; set; }

        /// <summary>
        /// Custom render for the items in the columns
        /// </summary>
        [Parameter]
        public Func<TransferItem, OneOf<string, RenderFragment>> Render { get; set; }

        /// <summary>
        /// Locacle used for localization of text
        /// </summary>
        [Parameter]
        public TransferLocale Locale { get; set; } = LocaleProvider.CurrentLocale.Transfer;

        /// <summary>
        /// Footer string displayed in the footer of each column
        /// </summary>
        [Parameter]
        public string Footer { get; set; } = string.Empty;

        /// <summary>
        /// Footer content displayed in the footer of each column
        /// </summary>
        [Parameter]
        public RenderFragment FooterTemplate { get; set; }

        /// <summary>
        /// Custom content rendered inside each side panel. The context provides the current side's data, selection, and direction.
        /// </summary>
        [Parameter]
        public RenderFragment<TransferSidePanelContext<TransferItem>> ChildContent { get; set; }

        /// <summary>
        /// A custom CSS style used for rendering the transfer columns
        /// </summary>
        [Parameter]
        public Func<TransferDirection, string> ListStyle { get; set; } = _ => string.Empty;

        private List<string> _targetKeys = new List<string>();
        private List<string> _selectedKeys = new List<string>();

        private bool _leftCheckAllState = false;
        private bool _leftCheckAllIndeterminate = false;
        private bool _rightCheckAllState = false;
        private bool _rightCheckAllIndeterminate = false;

        private string _leftCountText = string.Empty;
        private string _rightCountText = string.Empty;

        private bool _leftButtonDisabled = true;
        private bool _rightButtonDisabled = true;

        private IEnumerable<TransferItem> _leftDataSource;
        private IEnumerable<TransferItem> _rightDataSource;

        private List<string> _sourceSelectedKeys;
        private List<string> _targetSelectedKeys;

        private string _leftFilterValue = string.Empty;
        private string _rightFilterValue = string.Empty;

        private bool _selectedKeysControlled;

        protected override void OnInitialized()
        {
            ClassMapper
                .Add(PrefixName)
                .GetIf(GetStatusClass, () => GetStatusClass() != null)
                .If($"{PrefixName}-rtl", () => RTL);
        }

        public override Task SetParametersAsync(ParameterView parameters)
        {
            if (parameters.TryGetValue(nameof(TargetKeys), out IEnumerable<string> targetKeys))
                _targetKeys = targetKeys?.Distinct(StringComparer.Ordinal).ToList() ?? new List<string>();

            _selectedKeysControlled = parameters.TryGetValue(nameof(SelectedKeys), out IEnumerable<string> selectedKeys);
            if (_selectedKeysControlled)
                _selectedKeys = selectedKeys?.Distinct(StringComparer.Ordinal).ToList() ?? new List<string>();

            return base.SetParametersAsync(parameters);
        }

        protected override void OnParametersSet()
        {
            base.OnParametersSet();
            RefreshDataSource();
            RefreshSelectedKeys();
        }

        private void RefreshSelectedKeys()
        {
            var targets = _targetKeys.ToHashSet(StringComparer.Ordinal);
            var enabled = DataSource.Where(item => !item.Disabled).Select(item => item.Key).ToHashSet(StringComparer.Ordinal);
            _selectedKeys.RemoveAll(key => !enabled.Contains(key) || (OneWay && targets.Contains(key)));
            _sourceSelectedKeys = _selectedKeys.Where(key => !targets.Contains(key)).ToList();
            _targetSelectedKeys = _selectedKeys.Where(targets.Contains).ToList();
            UpdateCounts();
        }

        private void RefreshDataSource()
        {
            bool Matches(TransferItem item, string value) => string.IsNullOrEmpty(value) ||
                (FilterOption?.Invoke(value, item) ?? item.Title.Contains(value, StringComparison.InvariantCultureIgnoreCase));

            var targets = _targetKeys.ToHashSet(StringComparer.Ordinal);
            var items = new Dictionary<string, TransferItem>(StringComparer.Ordinal);
            var source = new List<TransferItem>();
            foreach (var item in DataSource)
            {
                if (targets.Contains(item.Key)) items[item.Key] = item;
                else if (Matches(item, _leftFilterValue)) source.Add(item);
            }

            _leftDataSource = source;
            _rightDataSource = _targetKeys.Where(items.ContainsKey).Select(key => items[key])
                .Where(item => Matches(item, _rightFilterValue)).ToList();

            int LastPage(int count) => EffectivePageSize > 0 ? Math.Max(1, (count + EffectivePageSize - 1) / EffectivePageSize) : 1;
            _sourcePage = Math.Min(_sourcePage, LastPage(_leftDataSource.Count()));
            _targetPage = Math.Min(_targetPage, LastPage(_rightDataSource.Count()));
        }

        private void UpdateCounts()
        {
            _rightButtonDisabled = _sourceSelectedKeys?.Count == 0;
            _leftButtonDisabled = _targetSelectedKeys?.Count == 0;

            var leftDataSourceCount = _leftDataSource?.Count() ?? 0;
            var rightDataSourceCount = _rightDataSource?.Count() ?? 0;

            var leftSuffix = leftDataSourceCount == 1 ? Locale.ItemUnit : Locale.ItemsUnit;
            var rightSuffix = rightDataSourceCount == 1 ? Locale.ItemUnit : Locale.ItemsUnit;

            var leftChecked = CountSelected(_leftDataSource, _sourceSelectedKeys);
            var rightChecked = CountSelected(_rightDataSource, _targetSelectedKeys);
            var leftCount = leftChecked == 0 ? $"{leftDataSourceCount}" : $"{leftChecked}/{leftDataSourceCount}";
            var rightCount = rightChecked == 0 ? $"{rightDataSourceCount}" : $"{rightChecked}/{rightDataSourceCount}";

            _leftCountText = $"{leftCount} {leftSuffix}";
            _rightCountText = $"{rightCount} {rightSuffix}";

            _leftCheckAllState = leftChecked > 0 && leftChecked == _leftDataSource.Count(item => !item.Disabled);
            _leftCheckAllIndeterminate = !_leftCheckAllState && leftChecked > 0;
            _rightCheckAllState = rightChecked > 0 && rightChecked == _rightDataSource.Count(item => !item.Disabled);
            _rightCheckAllIndeterminate = !_rightCheckAllState && rightChecked > 0;
        }

        private async Task SelectItem(bool isCheck, TransferDirection direction, string key)
        {
            var sourceSelectedKeys = _sourceSelectedKeys.ToList();
            var targetSelectedKeys = _targetSelectedKeys.ToList();
            var items = direction == TransferDirection.Left ? _leftDataSource : _rightDataSource;
            if (Disabled || (OneWay && direction == TransferDirection.Right) || !items.Any(item => !item.Disabled && item.Key == key)) return;
            var holder = direction == TransferDirection.Left ? sourceSelectedKeys : targetSelectedKeys;
            var index = holder.IndexOf(key);

            if (index > -1)
            {
                holder.RemoveAt(index);
            }
            if (isCheck)
                holder.Add(key);

            await UpdateSelection(sourceSelectedKeys, targetSelectedKeys);
        }

        private Task SelectAll(TransferSideSelectAll selection)
        {
            var source = selection.Direction == TransferDirection.Left;
            if (Disabled || (!source && OneWay)) return Task.CompletedTask;

            var keys = selection.Keys?.ToHashSet(StringComparer.Ordinal);
            var items = source ? _leftDataSource : _rightDataSource;
            var selected = (source ? _sourceSelectedKeys : _targetSelectedKeys).ToHashSet(StringComparer.Ordinal);
            foreach (var item in items)
            {
                if (item.Disabled || (keys != null && !keys.Contains(item.Key))) continue;
                if (selection.Invert ? !selected.Contains(item.Key) : selection.Selected)
                    selected.Add(item.Key);
                else
                    selected.Remove(item.Key);
            }

            return source
                ? UpdateSelection(selected.ToList(), _targetSelectedKeys)
                : UpdateSelection(_sourceSelectedKeys, selected.ToList());
        }

        private async Task UpdateSelection(List<string> sourceSelectedKeys, List<string> targetSelectedKeys)
        {
            var selectedKeys = sourceSelectedKeys.Concat(targetSelectedKeys).Distinct(StringComparer.Ordinal).ToArray();

            if (!_selectedKeysControlled)
            {
                _sourceSelectedKeys = sourceSelectedKeys;
                _targetSelectedKeys = targetSelectedKeys;
                _selectedKeys = selectedKeys.ToList();
                UpdateCounts();
            }

            if (SelectedKeysChanged.HasDelegate)
            {
                await SelectedKeysChanged.InvokeAsync(selectedKeys);
            }

            if (OnSelectChange.HasDelegate)
            {
                await OnSelectChange.InvokeAsync(new TransferSelectChangeArgs(sourceSelectedKeys.ToArray(), targetSelectedKeys.ToArray()));
            }
        }

        private Task MoveItem(TransferDirection direction)
        {
            if (OneWay && direction == TransferDirection.Left) return Task.CompletedTask;
            return MoveKeys(direction, direction == TransferDirection.Right ? _sourceSelectedKeys : _targetSelectedKeys);
        }

        private Task RemoveItems(string[] keys) => MoveKeys(TransferDirection.Left, keys);

        private async Task MoveKeys(TransferDirection direction, IEnumerable<string> keys)
        {
            if (Disabled) return;
            var targets = _targetKeys.ToHashSet(StringComparer.Ordinal);
            var enabled = DataSource.Where(item => !item.Disabled).Select(item => item.Key).ToHashSet(StringComparer.Ordinal);
            var moveKeys = keys.Where(key => enabled.Contains(key) && targets.Contains(key) == (direction == TransferDirection.Left))
                .Distinct(StringComparer.Ordinal).ToArray();
            if (moveKeys.Length == 0) return;

            if (direction == TransferDirection.Left)
                _targetKeys.RemoveAll(moveKeys.ToHashSet(StringComparer.Ordinal).Contains);
            else
                _targetKeys.InsertRange(0, moveKeys);

            RefreshDataSource();
            await UpdateSelection(_sourceSelectedKeys.Except(moveKeys).ToList(), _targetSelectedKeys.Except(moveKeys).ToList());
            UpdateCounts();

            // A custom action can run outside this component's event pipeline.
            if (Actions != null) StateHasChanged();
            var result = _targetKeys.ToArray();
            await TargetKeysChanged.InvokeAsync(result);
            await OnChange.InvokeAsync(new TransferChangeArgs(result, direction, moveKeys));
        }

        private static int CountSelected(IEnumerable<TransferItem> items, List<string> keys)
        {
            if (keys.Count == 0) return 0;
            var selected = keys.ToHashSet(StringComparer.Ordinal);
            return items.Count(item => !item.Disabled && selected.Contains(item.Key));
        }

        private async Task HandleScroll(TransferDirection direction, EventArgs e)
        {
            if (OnScroll.HasDelegate)
            {
                await OnScroll.InvokeAsync(new TransferScrollArgs(direction, e));
            }
        }

        private async Task HandleSearch(ChangeEventArgs e, TransferDirection direction)
        {
            var value = e.Value?.ToString() ?? string.Empty;
            if (direction == TransferDirection.Left)
            {
                _leftFilterValue = value;
                _sourcePage = 1;
            }
            else
            {
                _rightFilterValue = value;
                _targetPage = 1;
            }

            RefreshDataSource();
            UpdateCounts();
            await OnSearch.InvokeAsync(new TransferSearchArgs(direction, value));
        }
    }
}
