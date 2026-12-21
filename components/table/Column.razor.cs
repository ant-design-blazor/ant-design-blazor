// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading.Tasks;
using AntDesign.Core.Documentation;
using AntDesign.Core.Extensions;
using AntDesign.Core.Helpers;
using AntDesign.Filters;
using AntDesign.Internal;
using AntDesign.TableModels;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using OneOf;

namespace AntDesign
{
    /// <summary>
    /// The column definition, can be used to define a column for a <see cref="Table{TItem}"/>.
    /// <para>
    /// We recommend using <see cref="PropertyColumn{TItem, TProp}"/> instead.
    /// </para>
    /// </summary>
    /// <typeparam name="TData">
    /// The type of a property of the TItem objec. 
    /// </typeparam>
    public partial class Column<TData> : ColumnBase, IFieldColumn, IColumnInternal<TData>, IQuickRenderColumn
    {
        [CascadingParameter(Name = "AntDesign.Column.Blocked")]
        internal bool Blocked { get; set; }

        [CascadingParameter(Name = "ItemType")]
        internal Type ItemType { get; set; }

        /// <summary>
        /// Expression to get the data for the field
        /// </summary>
        [Parameter]
        [Obsolete]
        public Expression<Func<TData>> FieldExpression { get; set; }

        /// <summary>
        /// Field this column represents
        /// </summary>
        [Parameter]
        public RenderFragment<TableFilterDropdownContext> FilterDropdown { get; set; }

        /// <summary>
        /// Overlay options for the filter dropdown, corresponding to React's
        /// <c>filterDropdownProps</c>.
        /// </summary>
        [PublicApi("6.0.0")]
        [Parameter]
        public TableFilterDropdownOptions FilterDropdownProps { get; set; }

        /// <summary>
        /// Controls whether the filter dropdown is open. Leave unset to use the
        /// default click-to-toggle behavior.
        /// </summary>
        [Parameter]
        public bool? FilterDropdownOpen { get; set; }

        /// <summary>
        /// Callback invoked when the filter dropdown requests an open-state change.
        /// </summary>
        [PublicApi("1.7.0")]
        [Parameter]
        public EventCallback<bool> OnFilterDropdownOpenChange { get; set; }

        /// <summary>
        /// Custom filter trigger content. The value indicates whether the
        /// column currently has an active filter.
        /// </summary>
        [Parameter]
        public RenderFragment<bool> FilterIcon { get; set; }

        /// <summary>
        /// Whether the filter dropdown closes automatically when clicking outside of it.
        /// </summary>
        /// <default value="true" />
        [PublicApi("1.7.0")]
        [Parameter]
        public bool FilterDropdownAutoClose { get; set; } = true;

        /// <summary>
        /// Whether to apply the selected filters when the dropdown closes.
        /// This affects the default filter dropdown; custom dropdowns can call
        /// <see cref="TableFilterDropdownContext.FilterClose"/> explicitly;
        /// confirmation remains controlled by the custom dropdown.
        /// </summary>
        /// <default value="true" />
        [Parameter]
        public bool FilterOnClose { get; set; } = true;

        /// <summary>
        /// Default selected filter values, applied when the column is initialized.
        /// </summary>
        [Parameter]
        public IEnumerable<TData> DefaultFilteredValue { get; set; }

        /// <summary>
        /// Controls the selected filter values for this column. Set an empty
        /// sequence to control the column with no selected values.
        /// </summary>
        [PublicApi("1.7.0")]
        [Parameter]
        public IEnumerable FilteredValue { get; set; }

        /// <summary>
        /// Called when the selected filter values change. Bind this together
        /// with <see cref="FilteredValue"/> to keep the column filter controlled.
        /// </summary>
        [PublicApi("1.7.0")]
        [Parameter]
        public EventCallback<IEnumerable> FilteredValueChanged { get; set; }

        /// <summary>
        /// Whether Reset restores <see cref="DefaultFilteredValue"/> instead of clearing the pending selection.
        /// </summary>
        /// <default value="false" />
        [Parameter]
        public bool FilterResetToDefaultFilteredValue { get; set; }

        /// <summary>
        /// Use @bind-Field to bind to a property of TItem, we recommend using <see cref="PropertyColumn{TItem, TProp}"/> instead
        /// </summary>
        [Parameter]
        [Obsolete]
        public TData Field
        {
            get
            {
                return GetValue != null ? GetValue(RowData) : _field;
            }
            set
            {
                if (GetValue == null)
                {
                    _field = value;
                }
            }
        }

        /// <summary>
        /// Only used for @bind-Field and get the expression, no other purpose
        /// </summary>
        [Parameter]
        [Obsolete]
        public EventCallback<TData> FieldChanged { get; set; }

        private TData _field;

        /// <summary>
        /// Title of the column. Uses the following order of priority: <see cref="ColumnBase.Title"/>, <see cref="DisplayName"/>, then <see cref="FieldName"/>
        /// </summary>
        public override string Title
        {
            get => base.Title ?? DisplayName ?? FieldName;
            set => base.Title = value;
        }

        /// <summary>
        /// The corresponding path of the column data in the data item, support for querying the nested path through the array
        /// </summary>
        [Parameter]
        public string DataIndex { get; set; }

        /// <summary>
        /// Column data serialization rules, such as DateTime.ToString("XXX")
        /// </summary>
        [Parameter]
        public string Format { get; set; }

        /// <summary>
        /// Whether to allow sorting or not
        /// </summary>
        /// <default value="false"/>
        [Parameter]
        public bool Sortable { get; set; }

        /// <summary>
        /// Comparison function for custom sort
        /// </summary>
        [Parameter]
        public Func<TData, TData, int> SorterCompare { get; set; }

        /// <summary>
        /// Number of similtaneous sorts allowed
        /// </summary>
        [Parameter]
        public int SorterMultiple { get; set; }

        /// <summary>
        /// Whether to show tooltip when hovering over sort button or not
        /// </summary>
        /// <default value="true"/>
        [Parameter]
        public OneOf<bool, TableSorterTooltipOptions>? ShowSorterTooltip { get; set; }

        /// <summary>
        /// Allowable sort directions
        /// </summary>
        [Parameter]
        public SortDirection[] SortDirections { get; set; }

        /// <summary>Renders a custom sorter icon. The context is null when the column is not sorted.</summary>
        [Parameter]
        public RenderFragment<SortDirection?> SortIcon { get; set; }

        /// <summary>
        /// Default sort direction
        /// </summary>
        [Parameter]
        public SortDirection? DefaultSortOrder { get; set; }

        /// <summary>
        /// Controls the current sort order. Pass <see cref="SortDirection.None"/>
        /// (or null) to clear the controlled sort state. The table's
        /// <see cref="Table{TItem}.OnChange"/> callback reports requested changes.
        /// </summary>
        [PublicApi("1.7.0")]
        [Parameter]
        public SortDirection? SortOrder { get; set; }

        /// <summary>
        /// Set cell attributes
        /// </summary>
        [Parameter]
        public Func<CellData, Dictionary<string, object>> OnCell { get; set; }

        /// <summary>
        /// Handles clicks on a data cell and receives the row record and mouse event.
        /// React Table's column <c>onCellClick</c> equivalent.
        /// </summary>
        [PublicApi("1.7.0")]
        [Parameter]
        public Func<object, MouseEventArgs, Task> OnCellClick { get; set; }

        /// <summary>
        /// Set header cell attributes
        /// </summary>
        [Parameter]
        public Func<Dictionary<string, object>> OnHeaderCell { get; set; }

        /// <summary>
        /// Gets or sets the content to be rendered in the relation area of the component.
        /// </summary>
        /// <remarks>Use this property to provide custom UI or markup that will be displayed in the
        /// relation section. This can include additional information, links, or interactive elements relevant to the
        /// component's context.</remarks>
        [Parameter]
        public RenderFragment RelationContent { get; set; }

        private bool _filterable;

        private bool _hasFilterableAttribute;

        /// <summary>
        /// Whether the column is filterable or not
        /// </summary>
        /// <default value="false"/>
        [Parameter]
        public bool Filterable
        {
            get => _filterable;
            set
            {
                _filterable = value;
                _hasFilterableAttribute = true;
            }
        }

        /// <summary>
        /// Whether the column is used for grouping or not
        /// </summary>
        [Parameter]
        public bool Grouping { get; set; }

        /// <summary>
        /// Specifies the grouping function for the column
        /// </summary>
        [Parameter]
        public virtual Func<TData, object> GroupBy { get; set; }

        private IEnumerable<TableFilter> _filters = [];

        private bool _hasFiltersAttribute;

        /// <summary>
        /// Filter options for the column
        /// </summary>
        [Parameter]
        public IEnumerable<TableFilter<TData>> Filters
        {
            get => _filters as IEnumerable<TableFilter<TData>>;
            set
            {
                _filters = value;
                _hasFiltersAttribute = true;
            }
        }

        /// <summary>
        /// Whether to allow multiple filters or not
        /// </summary>
        /// <default value="true"/>
        [Parameter]
        public IEnumerable<TableFilter> DefaultFilters { get; set; }

        /// <summary>
        /// Whether to allow multiple filters or not
        /// </summary>
        [Parameter]
        public bool FilterMultiple { get; set; } = true;

        /// <summary>
        /// Display the filter search input.
        /// </summary>
        [Parameter]
        public bool FilterSearch { get; set; }

        /// <summary>
        /// The display mode of the filter options.
        /// </summary>
        [Parameter]
        public TableFilterMode FilterMode { get; set; } = TableFilterMode.Menu;

        /// <summary>
        /// Filter type for the column
        /// </summary>
        [Parameter]
        public IFieldFilterType FieldFilterType { get; set; }

        /// <summary>
        /// Function that determines if the row is displayed when filtered
        /// <para>
        /// Parameter 1: The value of the filter item
        /// </para>
        /// <para>
        /// Parameter 2: The value of the column
        /// </para>
        /// </summary>
        [Parameter]
        public Expression<Func<TData, TData, bool>> OnFilter { get; set; }

        /// <summary>
        /// Whether the dataSource is filtered. Filter icon will be actived when it is true.
        /// </summary>
        [Parameter]
        public bool Filtered { get; set; }

        /// <summary>
        /// Set the column content to be displayed in the table
        /// </summary>
        [Parameter]
        public virtual RenderFragment<CellData<TData>> CellRender { get; set; }

        /// <summary>
        /// Determines whether this column's cell content should be updated when its row record changes.
        /// The arguments are the current and previous row records, respectively.
        /// </summary>
        [Parameter]
        public Func<object, object, bool> ShouldCellUpdate { get; set; }

        private sealed class CachedCellContent
        {
            public bool HasValue { get; set; }
            public object Record { get; set; }
            public RenderFragment Content { get; set; }
        }

        private readonly ConditionalWeakTable<RowData, CachedCellContent> _cellContentCache = new();

        private RenderFragment GetCellContent(CellData<TData> cellData)
        {
            if (ShouldCellUpdate == null || cellData.RowData.IsGrouping)
            {
                return CellContent(cellData);
            }

            var rowData = cellData.RowData;
            var cached = _cellContentCache.GetValue(rowData, _ => new CachedCellContent());
            if (cached.HasValue && !ShouldCellUpdate(rowData.Record, cached.Record))
            {
                return cached.Content;
            }

            var content = CellContent(cellData);
            cached.Record = rowData.Record;
            cached.Content = content;
            cached.HasValue = true;
            return content;
        }

        private TableFilterType _columnFilterType;
        private IFieldFilterType _fieldFilterType;

        private Type _columnDataType;

        /// <summary>
        /// Display name for the column
        /// </summary>
        public string DisplayName { get; private set; }

        /// <summary>
        /// Field name for the column
        /// </summary>
        public string FieldName { get; private set; }

        /// <summary>
        /// Sort model of the column
        /// </summary>
        public ITableSortModel SortModel { get; private set; }

        /// <summary>
        /// Filter model of the column
        /// </summary>
        public ITableFilterModel FilterModel { get; private set; }

        private SortDirection _sortDirection;

        protected Func<RowData, TData> GetValue { get; set; }

        protected LambdaExpression GetFieldExpression { get; set; }

        private Func<object, TData> _quickValueGetter;
        private Func<RowData, object> _quickItemGetter;
        private Type _quickRuntimeFilterType;

        void IQuickRenderColumn.RenderQuickBody(RenderTreeBuilder __builder, RowData rowData)
        {
            if (Hidden || Table.IsResponsiveColumnHidden(this) || GetRowSpan(rowData) == 0 || GetColSpan(rowData) == 0 || (rowData.IsGrouping && ColIndex != Table.TreeExpandIconColumnIndex))
            {
                return;
            }

            var value = rowData.IsGrouping || GetFieldExpression == null ? default : GetQuickValue(GetQuickItem(rowData));
            if (typeof(TData) == typeof(object) && value != null && _quickRuntimeFilterType != value.GetType())
            {
                _quickRuntimeFilterType = value.GetType();
                ((IFieldColumn)this).SetHeaderFilter(_quickRuntimeFilterType);
            }

            var cellData = new CellData<TData>(rowData, value, Format);
            var cellAttributes = rowData.IsGrouping ? null : OnCell?.Invoke(cellData);
            var title = Context?.HeaderColumns.LastOrDefault(x => x.ColIndex <= ColIndex && x.ColIndex + x.HeaderColSpan > ColIndex)?.Title;
            QuickBody(__builder, cellData, cellAttributes, title);
        }

        void IQuickRenderColumn.RenderQuickHeader(RenderTreeBuilder builder)
        {
            InitializeQuickHeader();
            InitializeQuickHeaderState();
            if (Hidden || Table.IsResponsiveColumnHidden(this) || HeaderColSpan == 0)
            {
                return;
            }

            if (AppendExpandColumn)
            {
                builder.OpenElement(0, "th");
                builder.AddAttribute(1, "class", Table.GetSemanticClass("header.cell", "ant-table-cell ant-table-row-expand-icon-cell"));
                var expandCellStyle = Table.GetSemanticStyle("header.cell");
                if (!string.IsNullOrWhiteSpace(expandCellStyle))
                {
                    builder.AddAttribute(2, "style", expandCellStyle);
                }

                if (Table.ShouldShowExpandAll)
                {
                    var expanded = Table.AreCurrentPageRowsExpanded;
                    builder.OpenElement(3, "button");
                    builder.AddAttribute(4, "type", "button");
                    builder.AddAttribute(5, "class", $"ant-table-row-expand-icon {(expanded ? "ant-table-row-expand-icon-expanded" : "ant-table-row-expand-icon-collapsed")}");
                    builder.AddAttribute(6, "aria-label", expanded ? "Collapse all rows" : "Expand all rows");
                    builder.AddAttribute(7, "aria-expanded", expanded ? "true" : "false");
                    builder.AddAttribute(8, "disabled", !Table.CanExpandCurrentPage);
                    builder.AddAttribute(9, "onclick", EventCallback.Factory.Create(this, Table.ToggleExpandAllAsync));
                    builder.AddEventStopPropagationAttribute(10, "onclick", true);
                    builder.CloseElement();
                }

                builder.CloseElement();
            }

            var headerCellAttributes = OnHeaderCell?.Invoke() ?? new Dictionary<string, object>();
            headerCellAttributes.TryAdd("scope", HeaderColSpan > 1 ? "colgroup" : "col");
            if (Sortable)
            {
                headerCellAttributes.TryAdd("aria-description", Table.Locale.Sortable);
                headerCellAttributes.TryAdd("aria-label", Title ?? string.Empty);
                headerCellAttributes.TryAdd("tabindex", "0");
                if (_sortDirection == SortDirection.Ascending)
                {
                    headerCellAttributes.TryAdd("aria-sort", "ascending");
                }
                else if (_sortDirection == SortDirection.Descending)
                {
                    headerCellAttributes.TryAdd("aria-sort", "descending");
                }
            }

            var headerStyle = $"{FixedStyle}{HeaderStyle}".Trim();
            builder.OpenComponent<CascadingValue<bool>>(2);
            builder.AddAttribute(3, "Name", "IsHeader");
            builder.AddAttribute(4, "Value", false);
            builder.AddAttribute(5, "IsFixed", true);
            builder.AddAttribute(6, "ChildContent", (RenderFragment)(contentBuilder =>
            {
                contentBuilder.OpenElement(0, "th");
                contentBuilder.AddMultipleAttributes(1, GetAdditionalAttributes(headerCellAttributes));
                contentBuilder.AddAttribute(2, "class", ClassMapper.Class);
                if (!string.IsNullOrWhiteSpace(headerStyle)) contentBuilder.AddAttribute(3, "style", headerStyle);
                if (HeaderColSpan > 1) contentBuilder.AddAttribute(4, "colspan", HeaderColSpan);
                if (RowSpan > 1) contentBuilder.AddAttribute(5, "rowspan", RowSpan);
                if (Ellipsis) contentBuilder.AddAttribute(6, "title", Title);
                if (IsFixedEllipsis)
                {
                    contentBuilder.OpenElement(7, "span");
                    contentBuilder.AddAttribute(8, "class", "ant-table-cell-content");
                    contentBuilder.AddContent(9, HeaderCellContent());
                    contentBuilder.CloseElement();
                }
                else
                {
                    contentBuilder.AddContent(10, HeaderCellContent());
                }
                contentBuilder.CloseElement();
            }));
            builder.CloseComponent();
        }

        void IQuickRenderColumn.RenderQuickColGroup(RenderTreeBuilder builder)
        {
            RenderQuickColGroup(builder);
        }

        private void InitializeQuickHeaderState()
        {
            if (_quickHeaderStateInitialized)
            {
                return;
            }

            _quickHeaderStateInitialized = true;
            if (FieldExpression != null)
            {
                if (FieldExpression.Body is not MemberExpression memberExp)
                {
                    throw new ArgumentException("'Field' parameter must be child member");
                }

                var paramExp = Expression.Parameter(ItemType);
                var bodyExp = Expression.MakeMemberAccess(paramExp, memberExp.Member);
                GetFieldExpression = Expression.Lambda(bodyExp, paramExp);
            }
            else if (DataIndex != null)
            {
                (_, GetFieldExpression) = ColumnDataIndexHelper<TData>.GetDataIndexConfig(this);
            }

            if (GetFieldExpression != null)
            {
                var member = ColumnExpressionHelper.GetReturnMemberInfo(GetFieldExpression);
                DisplayName = member?.GetCustomAttribute<DisplayNameAttribute>(true)?.DisplayName
                           ?? member?.GetCustomAttribute<DisplayAttribute>(true)?.GetName()
                           ?? member?.Name;
                FieldName = DataIndex ?? member?.Name;
            }

            if (Sortable && GetFieldExpression != null)
            {
                SortModel = new SortModel<TData>(this, GetFieldExpression, FieldName, SorterMultiple, InitialSortOrder, SorterCompare);
            }

            if (Grouping) Table.AddGroupColumn(this);
            else Table.RemoveGroupColumn(this);

            if (_hasFiltersAttribute)
            {
                if (!_hasFilterableAttribute) Filterable = true;
                _columnFilterType = TableFilterType.List;
            }
            else if (_hasFilterableAttribute)
            {
                _columnDataType = THelper.GetUnderlyingType<TData>();
                _columnFilterType = TableFilterType.FieldType;

                if (FieldFilterType is null)
                {
                    if (_columnDataType == typeof(bool))
                    {
                        _columnFilterType = TableFilterType.List;
                        _filters = new List<TableFilter>();
                        var trueFilterOption = GetNewFilter();
                        trueFilterOption.Text = Table.Locale.FilterOptions.True;
                        trueFilterOption.Value = true;
                        ((List<TableFilter>)_filters).Add(trueFilterOption);
                        var falseFilterOption = GetNewFilter();
                        falseFilterOption.Text = Table.Locale.FilterOptions.False;
                        falseFilterOption.Value = false;
                        ((List<TableFilter>)_filters).Add(falseFilterOption);
                    }
                    else if (_columnDataType.IsEnum && _columnDataType.GetCustomAttribute<FlagsAttribute>() == null)
                    {
                        _columnFilterType = TableFilterType.List;
                        _filters = EnumHelper<TData>.GetValueLabelList().Select(item =>
                        {
                            var filterOption = GetNewFilter();
                            filterOption.Text = item.Label;
                            filterOption.Value = item.Value;
                            return filterOption;
                        }).ToList();
                    }
                }

                if (_columnFilterType == TableFilterType.List && THelper.IsTypeNullable<TData>())
                {
                    var nullFilterOption = GetNewFilter();
                    nullFilterOption.Text = Table.Locale.FilterOptions.Operator(TableFilterCompareOperator.IsNull);
                    nullFilterOption.Value = null;
                    ((List<TableFilter>)_filters).Add(nullFilterOption);
                }
            }

            Context.HeaderColumnInitialized(this);
            _renderDefaultFilterDropdown = RenderDefaultFilterDropdown;
            SortDirections ??= Table.SortDirections;
            Sortable = Sortable || SortModel != null;
            _sortDirection = SortModel?.SortDirection ?? DefaultSortOrder ?? SortDirection.None;
            _filterable = _filterable || FilterDropdown != null;
            if (_columnFilterType == TableFilterType.FieldType && _fieldFilterType == null && Filterable)
            {
                _fieldFilterType = FieldFilterType ?? Table.FieldFilterTypeResolver.Resolve<TData>();
                if (DefaultFilters is null)
                {
                    ResetFieldFilters();
                }
                else
                {
                    _filters = DefaultFilters;
                    _hasFilterSelected = DefaultFilters.Any(filter => filter.Selected);
                }
            }

            // Quick tables render their header through IQuickRenderColumn and do
            // not run the column's normal header parameter lifecycle. Apply a
            // controlled value after the filter options have been initialized.
            if (_filteredValueParameterSupplied && ApplyControlledFilteredValue())
            {
                ScheduleControlledFilterReload();
            }

            FilterModel = _filterable && _filters?.Any(filter => filter.Selected) == true
                ? new FilterModel<TData>(this, GetFieldExpression, FieldName, OnFilter,
                    _filters.Where(filter => filter.Selected).ToList(), _columnFilterType, _fieldFilterType)
                : null;
        }

        private object GetQuickItem(RowData rowData)
        {
            if (_quickItemGetter == null)
            {
                var rowType = typeof(RowData<>).MakeGenericType(ItemType);
                var rowParameter = Expression.Parameter(typeof(RowData), "row");
                var typedRow = Expression.Convert(rowParameter, rowType);
                var dataProperty = rowType.GetProperty(nameof(RowData<int>.Data));
                _quickItemGetter = Expression.Lambda<Func<RowData, object>>(
                    Expression.Convert(Expression.Property(typedRow, dataProperty), typeof(object)),
                    rowParameter).Compile();
            }

            return _quickItemGetter(rowData);
        }

        private TData GetQuickValue(object item)
        {
            if (item == null)
            {
                return default;
            }

            if (_quickValueGetter == null)
            {
                var itemParameter = Expression.Parameter(typeof(object), "item");
                var fieldValue = Expression.Invoke(GetFieldExpression, Expression.Convert(itemParameter, ItemType));
                _quickValueGetter = Expression.Lambda<Func<object, TData>>(fieldValue, itemParameter).Compile();
            }

            return _quickValueGetter(item);
        }

        void IFieldColumn.ClearSorter()
        {
            SetSorter(SortDirection.None);
            if (FieldExpression == null)
            {
                RefreshQuickHeader();
            }
        }

        private void RefreshQuickHeader()
        {
            if (QuickHeaderInitialized)
            {
                Table?.Refresh();
            }
            else
            {
                StateHasChanged();
            }
        }

        private static readonly EventCallbackFactory _callbackFactory = new();

        private bool _filterOpened;

        private Dropdown _filterDropdownRef;

        private bool _hasFilterSelected;

        private string[] _selectedFilterValues;

        private bool _defaultFilteredValuesInitialized;
        private bool _defaultFilteredValuesReloadPending;

        private bool _hasAppliedControlledFilteredValue;

        private bool _hasRendered;

        private bool _controlledFilterReloadPending;

        private string[] _lastAppliedControlledFilteredValues = Array.Empty<string>();

        private RenderFragment _renderDefaultFilterDropdown;

        private bool _quickHeaderStateInitialized;

        private bool IsFixedEllipsis => ShouldShowEllipsis && Fixed is ColumnFixPlacement.Left or ColumnFixPlacement.Right;

        private EventCallback<MouseEventArgs> GetCellClickCallback(CellData<TData> cellData)
        {
            if (OnCellClick == null || cellData.RowData.IsGrouping)
            {
                return default;
            }

            return EventCallback.Factory.Create<MouseEventArgs>(this, args => OnCellClick(cellData.RowData.Record, args));
        }

        private bool IsFiltered => _hasFilterSelected || Filtered;

        private bool HasFilterControl => _filterable || _hasFiltersAttribute || _hasFilterableAttribute || FilterDropdown != null;

        private bool _preventClose = false;

        private string _filterSearchValue = string.Empty;

        private bool _sortOrderParameterSupplied;
        private bool _filteredValueParameterSupplied;

        private SortDirection InitialSortOrder => _sortOrderParameterSupplied
            ? SortOrder ?? SortDirection.None
            : DefaultSortOrder ?? SortDirection.None;

        public override Task SetParametersAsync(ParameterView parameters)
        {
            _sortOrderParameterSupplied = parameters.TryGetValue<SortDirection?>(nameof(SortOrder), out _);
            _filteredValueParameterSupplied = parameters.TryGetValue<IEnumerable>(nameof(FilteredValue), out _);
            return base.SetParametersAsync(parameters);
        }

        protected override void OnInitialized()
        {
            base.OnInitialized();

            Sortable = Sortable || SorterMultiple != default || SorterCompare != default || DefaultSortOrder != default || SortDirections?.Any() == true;

            if (IsInitialize)
            {
                if (FieldExpression != null)
                {
                    if (FieldExpression.Body is not MemberExpression memberExp)
                    {
                        throw new ArgumentException("'Field' parameter must be child member");
                    }

                    var paramExp = Expression.Parameter(ItemType);
                    var bodyExp = Expression.MakeMemberAccess(paramExp, memberExp.Member);
                    GetFieldExpression = Expression.Lambda(bodyExp, paramExp);
                }
                else if (DataIndex != null)
                {
                    (_, GetFieldExpression) = ColumnDataIndexHelper<TData>.GetDataIndexConfig(this);
                }
                // Collect RelationColumnAttribute at Header initialization stage
                // This allows the RenderFragment to be created once and reused across all rows
                if (RelationContent == null && ChildContent == null && GetFieldExpression != null)
                {
                    var member = ColumnExpressionHelper.GetReturnMemberInfo(GetFieldExpression);
                    RelationContent = member?.GetCustomAttribute<RelationColumnAttribute>()?.CreateRelationComponentContent();
                }
            }
            else if (IsMeasure)
            {
                if (GetFieldExpression != null)
                {
                    var member = ColumnExpressionHelper.GetReturnMemberInfo(GetFieldExpression);
                    DisplayName = member?.GetCustomAttribute<DisplayNameAttribute>(true)?.DisplayName
                               ?? member?.GetCustomAttribute<DisplayAttribute>(true)?.GetName()
                               ?? member?.Name;
                    FieldName = DataIndex ?? member?.Name;
                }
            }
            else if (IsHeader)
            {
                if (FieldExpression != null)
                {
                    if (FieldExpression.Body is not MemberExpression memberExp)
                    {
                        throw new ArgumentException("'Field' parameter must be child member");
                    }

                    var paramExp = Expression.Parameter(ItemType);
                    var bodyExp = Expression.MakeMemberAccess(paramExp, memberExp.Member);
                    GetFieldExpression = Expression.Lambda(bodyExp, paramExp);
                }
                else if (DataIndex != null)
                {
                    (_, GetFieldExpression) = ColumnDataIndexHelper<TData>.GetDataIndexConfig(this);
                }

                if (GetFieldExpression != null)
                {
                    var member = ColumnExpressionHelper.GetReturnMemberInfo(GetFieldExpression);
                    DisplayName = member?.GetCustomAttribute<DisplayNameAttribute>(true)?.DisplayName
                               ?? member?.GetCustomAttribute<DisplayAttribute>(true)?.GetName()
                               ?? member?.Name;
                    FieldName = DataIndex ?? member?.Name;
                }

                if (Sortable && GetFieldExpression != null)
                {
                    SortModel = new SortModel<TData>(this, GetFieldExpression, FieldName, SorterMultiple, InitialSortOrder, SorterCompare);
                }

                if (Grouping)
                {
                    Table.AddGroupColumn(this);
                }
                else
                {
                    Table.RemoveGroupColumn(this);
                }

                // 初始化过滤器
                if (_hasFiltersAttribute)
                {
                    if (!_hasFilterableAttribute) Filterable = true;
                    _columnFilterType = TableFilterType.List;
                }
                else if (_hasFilterableAttribute)
                {
                    _columnDataType = THelper.GetUnderlyingType<TData>();
                    _columnFilterType = TableFilterType.FieldType;

                    if (FieldFilterType is null)
                    {
                        if (_columnDataType == typeof(bool))
                        {
                            _columnFilterType = TableFilterType.List;

                            _filters = new List<TableFilter>();

                            var trueFilterOption = GetNewFilter();
                            trueFilterOption.Text = Table.Locale.FilterOptions.True;
                            trueFilterOption.Value = true;
                            ((List<TableFilter>)_filters).Add(trueFilterOption);
                            var falseFilterOption = GetNewFilter();
                            falseFilterOption.Text = Table.Locale.FilterOptions.False;
                            falseFilterOption.Value = false;
                            ((List<TableFilter>)_filters).Add(falseFilterOption);
                        }
                        else if (_columnDataType.IsEnum && _columnDataType.GetCustomAttribute<FlagsAttribute>() == null)
                        {
                            _columnFilterType = TableFilterType.List;

                            _filters = EnumHelper<TData>.GetValueLabelList().Select(item =>
                            {
                                var filterOption = GetNewFilter();
                                filterOption.Text = item.Label;
                                filterOption.Value = item.Value;
                                return filterOption;
                            }).ToList();
                        }
                    }

                    if (_columnFilterType == TableFilterType.List && THelper.IsTypeNullable<TData>())
                    {
                        var nullFilterOption = GetNewFilter();
                        nullFilterOption.Text = Table.Locale.FilterOptions.Operator(TableFilterCompareOperator.IsNull);
                        nullFilterOption.Value = null;
                        ((List<TableFilter>)_filters).Add(nullFilterOption);
                    }
                }

                InitializeDefaultFilteredValues();
                if (_filterable && GetFilterOptions().Any(filter => filter.Selected))
                {
                    FilterModel = new FilterModel<TData>(this, GetFieldExpression, FieldName, OnFilter,
                        GetFilterOptions().Where(filter => filter.Selected).ToList(), _columnFilterType, _fieldFilterType);
                }

                Context.HeaderColumnInitialized(this);

                _renderDefaultFilterDropdown = RenderDefaultFilterDropdown;
            }
            else if (IsBody)
            {
                if (!Table.HasRowTemplate)
                {
                    SortModel = (Context.HeaderColumns.LastOrDefault(x => x.ColIndex == ColIndex) as IFieldColumn)?.SortModel;
                }

                if (DataIndex != null)
                {
                    (GetValue, _) = ColumnDataIndexHelper<TData>.GetDataIndexConfig(this);
                }

                if (RowData.IsGrouping)
                {
                    ColSpan = ColIndex == Table.TreeExpandIconColumnIndex ? Context.Columns.Count + 1 : 0;
                }
            }

            SortDirections ??= Table.SortDirections;

            Sortable = Sortable || SortModel != null;
            _sortDirection = SortModel?.SortDirection ?? DefaultSortOrder ?? SortDirection.None;

            _filterable = _filterable || FilterDropdown != null;

            // When the column type is object, the filter type is recognized by the type of the value
            if (IsBody && _hasFilterableAttribute && _fieldFilterType is null && Field is not null)
            {
                var headerColumn = Context.HeaderColumns[ColIndex];
                if (headerColumn is IFieldColumn fieldColumn)
                {
                    var columnDataType = Field.GetType();
                    fieldColumn.SetHeaderFilter(columnDataType);
                }
            }

            ClassMapper
               .If("ant-table-column-has-sorters", () => Sortable)
               .If($"ant-table-column-sort", () => Sortable && SortModel != null && SortModel.SortDirection.IsIn(SortDirection.Ascending, SortDirection.Descending));
        }

        protected override void OnParametersSet()
        {
            base.OnParametersSet();

            if (FilterDropdownOpen.HasValue)
            {
                _filterOpened = FilterDropdownOpen.Value;
            }

            InitializeDefaultFilteredValues();

            if (IsHeader || _quickHeaderStateInitialized)
            {
                if (_columnFilterType == TableFilterType.FieldType && _fieldFilterType == null && Filterable)
                {
                    _fieldFilterType = FieldFilterType ?? Table.FieldFilterTypeResolver.Resolve<TData>();
                    if (DefaultFilters is null)
                        ResetFieldFilters();
                    else
                    {
                        _filters = DefaultFilters;
                        _hasFilterSelected = GetFilterOptions().Any(f => f.Selected);
                    }
                }

                var filterOptions = GetFilterOptions().ToArray();

                var controlledFilterStateChanged = _filteredValueParameterSupplied && ApplyControlledFilteredValue();
                if (!_filteredValueParameterSupplied)
                {
                    _hasAppliedControlledFilteredValue = false;
                }

                FilterModel = _filterable && filterOptions.Any(x => x.Selected) ?
                    new FilterModel<TData>(this, GetFieldExpression, FieldName, OnFilter, filterOptions.Where(x => x.Selected).ToList(), _columnFilterType, _fieldFilterType) :
                    null;

                if (controlledFilterStateChanged)
                {
                    ScheduleControlledFilterReload();
                }
                if (_sortOrderParameterSupplied && SortModel != null)
                {
                    SetSorter(SortOrder ?? SortDirection.None);
                }
            }
        }

        private bool ApplyControlledFilteredValue()
        {
            var controlledValues = FilteredValue?.Cast<object>()
                .Select(value => value?.ToString() ?? string.Empty)
                .ToArray() ?? Array.Empty<string>();
            var controlledValueChanged = !_hasAppliedControlledFilteredValue ||
                !_lastAppliedControlledFilteredValues.OrderBy(value => value, StringComparer.Ordinal)
                    .SequenceEqual(controlledValues.OrderBy(value => value, StringComparer.Ordinal), StringComparer.Ordinal);

            if (!controlledValueChanged)
            {
                return false;
            }

            var selectedValues = GetSelectedFilterValues();
            var stateChanged = !_hasAppliedControlledFilteredValue || !selectedValues.OrderBy(value => value, StringComparer.Ordinal)
                .SequenceEqual(controlledValues.OrderBy(value => value, StringComparer.Ordinal), StringComparer.Ordinal);
            var controlledValueSet = controlledValues.ToHashSet(StringComparer.Ordinal);
            foreach (var filter in GetFilterOptions())
            {
                filter.Selected = controlledValueSet.Contains(filter.Value?.ToString() ?? filter.Text);
            }

            _selectedFilterValues = GetSelectedFilterValues();
            _hasFilterSelected = _selectedFilterValues.Length > 0;
            _lastAppliedControlledFilteredValues = controlledValues;
            _hasAppliedControlledFilteredValue = true;
            return stateChanged;
        }

        private void ScheduleControlledFilterReload()
        {
            if (_quickHeaderStateInitialized)
            {
                // Quick headers are emitted from the table's render fragment,
                // so this column does not receive its own after-render callback.
                _ = InvokeAsync(async () =>
                {
                    await Task.Yield();
                    Table?.ColumnControlledFilterValueChange();
                });
            }
            else if (_hasRendered)
            {
                Table?.ColumnControlledFilterValueChange();
            }
            else
            {
                _controlledFilterReloadPending = true;
            }
        }

        protected override Task OnAfterRenderAsync(bool firstRender)
        {
            _hasRendered = true;
            if (_defaultFilteredValuesReloadPending && IsHeader)
            {
                _defaultFilteredValuesReloadPending = false;
                Table?.ColumnFilterChange();
            }

            if (_controlledFilterReloadPending)
            {
                _controlledFilterReloadPending = false;
                Table?.ColumnControlledFilterValueChange();
            }

            return base.OnAfterRenderAsync(firstRender);
        }

        protected override bool ShouldRender()
        {
            if (Blocked) return false;
            return true;
        }

        private void HandleSort()
        {
            if (Sortable)
            {
                var requestedSortOrder = NextSortDirection();
                SetSorter(requestedSortOrder);
                Table.ColumnSorterChange(this);
                if (_sortOrderParameterSupplied)
                {
                    SetSorter(SortOrder ?? SortDirection.None);
                }
            }
        }

        private string BodyCellClass => string.Join(" ", (ClassMapper.Class ?? string.Empty)
            .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
            .Where(className => className != "ant-table-column-has-sorters"));

        private void HandleSortKeyDown(KeyboardEventArgs args)
        {
            if (args.Key == "Enter")
            {
                HandleSort();
            }
        }

        private string SorterTooltip
        {
            get
            {
                var next = NextSortDirection();

                return next switch
                {
                    SortDirection.None => Table.Locale.CancelSort,
                    SortDirection.Ascending => Table.Locale.TriggerAsc,
                    SortDirection.Descending => Table.Locale.TriggerDesc,
                    _ => Table.Locale.CancelSort,
                };
            }
        }

        private OneOf<bool, TableSorterTooltipOptions> EffectiveSorterTooltip => ShowSorterTooltip ?? Table.ShowSorterTooltip;

        private bool IsSorterTooltipEnabled => EffectiveSorterTooltip.IsT0 ? EffectiveSorterTooltip.AsT0 : true;

        private bool IsSorterTooltipOpen => EffectiveSorterTooltip.IsT1 && EffectiveSorterTooltip.AsT1?.Open == true;

        private bool IsSorterIconTooltipTarget => EffectiveSorterTooltip.IsT1
            && string.Equals(EffectiveSorterTooltip.AsT1?.Target, "sorter-icon", StringComparison.Ordinal);

        private SortDirection NextSortDirection()
        {
            if (_sortDirection == SortDirection.None)
            {
                return SortDirections[0];
            }
            else
            {
                var index = Array.IndexOf(SortDirections, _sortDirection);
                if (index >= SortDirections.Length - 1)
                {
                    return SortDirection.None;
                }

                return SortDirections[index + 1];
            }
        }

        Expression<Func<TItem, object>> IFieldColumn.GetGroupByExpression<TItem>()
        {
            var param = Expression.Parameter(typeof(TItem), "item");

            Expression field = Expression.Invoke(GetFieldExpression, param);

            if (GroupBy != null)
            {
                var instance = Expression.Constant(GroupBy.Target);
                field = Expression.Call(instance, GroupBy.Method, field);
            }

            var body = Expression.Convert(field, typeof(object));
            var lambda = Expression.Lambda<Func<TItem, object>>(body, param);

            return lambda;
        }

        internal Func<TItem, TData> GetItemValueExpression<TItem>()
        {
            var param = Expression.Parameter(typeof(TItem), "item");

            Expression field = Expression.Invoke(GetFieldExpression, param);
            var body = Expression.Convert(field, typeof(TData));
            var lambda = Expression.Lambda<Func<TItem, TData>>(body, param);

            return lambda.Compile();
        }

        private void SetSorter(SortDirection sortDirection)
        {
            _sortDirection = sortDirection;
            SortModel?.SetSortDirection(sortDirection);
        }

        private void SetFilterCompareOperator(TableFilter filter, TableFilterCompareOperator compareOperator)
        {
            filter.Value = default;
            filter.FilterCompareOperator = compareOperator;
        }

        private void SetFilterCondition(TableFilter filter, TableFilterCondition filterCondition)
        {
            filter.FilterCondition = filterCondition;
        }

        private void FilterSelected(TableFilter filter, bool? selected = null)
        {
            if (_columnFilterType == TableFilterType.FieldType) return;
            if (!FilterMultiple)
            {
                foreach (var option in GetFilterOptions()) option.Selected = false;
                filter.Selected = true;
            }
            else
            {
                filter.Selected = selected ?? !filter.Selected;
            }

            _selectedFilterValues = GetSelectedFilterValues();
            _filterDropdownRef?.RefreshPopupContent();
            StateHasChanged();
        }

        private string FilterKey(TreeNode<TableFilter> node) => node.DataItem.Value?.ToString() ?? node.DataItem.Text;

        private bool InitializeDefaultFilteredValues()
        {
            if (_defaultFilteredValuesInitialized || DefaultFilteredValue == null)
            {
                return false;
            }

            var filterOptions = GetFilterOptions().ToArray();
            if (filterOptions.Length == 0)
            {
                return false;
            }

            var defaultValues = DefaultFilteredValue.Select(value => value?.ToString()).ToHashSet(StringComparer.Ordinal);
            foreach (var filter in filterOptions)
            {
                filter.Selected = defaultValues.Contains(filter.Value?.ToString());
            }

            _defaultFilteredValuesInitialized = true;
            _defaultFilteredValuesReloadPending = true;
            _selectedFilterValues = GetSelectedFilterValues();
            _hasFilterSelected = _selectedFilterValues.Length > 0;
            return true;
        }

        private string[] GetSelectedFilterValues() => GetFilterOptions()
            .Where(x => x.Selected)
            .Select(x => x.Value?.ToString() ?? x.Text)
            .ToArray();

        private void OnTreeFilterCheckedKeysChanged(string[] keys)
        {
            var selectedKeys = keys?.ToHashSet(StringComparer.Ordinal) ?? new HashSet<string>(StringComparer.Ordinal);
            foreach (var filter in GetFilterOptions())
            {
                filter.Selected = selectedKeys.Contains(filter.Value?.ToString() ?? filter.Text);
            }

            _selectedFilterValues = GetSelectedFilterValues();
            _filterDropdownRef?.RefreshPopupContent();
        }

        private bool AreAllFiltersSelected => GetFilterOptions().Any() && GetFilterOptions().All(x => x.Selected);

        private bool AreSomeFiltersSelected => GetFilterOptions().Any(x => x.Selected);

        private void ToggleAllFilters(bool selected)
        {
            foreach (var filter in GetFilterOptions())
            {
                filter.Selected = selected;
            }

            _selectedFilterValues = GetSelectedFilterValues();
            _filterDropdownRef?.RefreshPopupContent();
        }

        private bool FilterMatchesSearch(TableFilter filter)
        {
            if (string.IsNullOrWhiteSpace(_filterSearchValue) || filter.Text?.Contains(_filterSearchValue, StringComparison.OrdinalIgnoreCase) == true)
                return true;

            return filter.Children?.Any(FilterMatchesSearch) == true;
        }

        private void FilterConfirm(bool isReset = false)
        {
            _ = FilterConfirmAsync(isReset);
        }

        private async Task FilterConfirmAsync(bool isReset = false)
        {
            SetFilterDropdownOpen(false);
            if (!isReset && _columnFilterType == TableFilterType.FieldType)
            {
                _filters?.ForEach(f =>
                {
                    f.Selected =
                        f.Value != null ||
                        f.FilterCompareOperator == TableFilterCompareOperator.IsNotNull ||
                        f.FilterCompareOperator == TableFilterCompareOperator.IsNull;
                });
            }
            _hasFilterSelected = GetFilterOptions().Any(x => x.Selected);
            FilterModel = _hasFilterSelected
                ? new FilterModel<TData>(this, GetFieldExpression, FieldName, OnFilter,
                    GetFilterOptions().Where(x => x.Selected).ToList(), _columnFilterType, _fieldFilterType)
                : null;

            if (_filteredValueParameterSupplied)
            {
                var requestedValues = GetFilterOptions()
                    .Where(filter => filter.Selected)
                    .Select(filter => filter.Value)
                    .ToArray();

                if (FilteredValueChanged.HasDelegate)
                {
                    await FilteredValueChanged.InvokeAsync(requestedValues);
                }

                var controlledValues = FilteredValue?.Cast<object>()
                    .Select(value => value?.ToString() ?? string.Empty)
                    .ToArray() ?? Array.Empty<string>();
                var selectedValues = GetSelectedFilterValues();
                var controlledStateChanged = !selectedValues.OrderBy(value => value, StringComparer.Ordinal)
                    .SequenceEqual(controlledValues.OrderBy(value => value, StringComparer.Ordinal), StringComparer.Ordinal);

                if (controlledStateChanged)
                {
                    var controlledValueSet = controlledValues.ToHashSet(StringComparer.Ordinal);
                    foreach (var filter in GetFilterOptions())
                    {
                        filter.Selected = controlledValueSet.Contains(filter.Value?.ToString() ?? filter.Text);
                    }

                    _selectedFilterValues = GetSelectedFilterValues();
                    _hasFilterSelected = _selectedFilterValues.Length > 0;
                    FilterModel = _hasFilterSelected
                        ? new FilterModel<TData>(this, GetFieldExpression, FieldName, OnFilter,
                            GetFilterOptions().Where(filter => filter.Selected).ToList(), _columnFilterType, _fieldFilterType)
                        : null;
                    Table?.ColumnControlledFilterValueChange();
                }

                return;
            }

            Table?.ColumnFilterChange();
        }

        private async Task CloseFilterDropdown()
        {
            if (!_filterOpened)
            {
                return;
            }

            if (FilterOnClose && FilterDropdown is null)
            {
                await FilterConfirmAsync();
                return;
            }

            SetFilterDropdownOpen(false);
            RefreshQuickHeader();
        }

        private void SetFilterDropdownOpen(bool open)
        {
            if (_filterOpened == open)
            {
                return;
            }

            _filterOpened = open;
            if (OnFilterDropdownOpenChange.HasDelegate)
            {
                _ = OnFilterDropdownOpenChange.InvokeAsync(open);
            }

            StateHasChanged();
        }

        private void ResetFilters()
        {
            var defaultValues = FilterResetToDefaultFilteredValue
                ? DefaultFilteredValue?.Select(value => value?.ToString()).ToHashSet(StringComparer.Ordinal)
                : null;

            if (_columnFilterType == TableFilterType.List)
            {
                foreach (var filter in GetFilterOptions())
                {
                    filter.Selected = defaultValues?.Contains(filter.Value?.ToString()) == true;
                }
            }
            else
            {
                ResetFieldFilters();
            }

            _selectedFilterValues = GetSelectedFilterValues();
            _filterSearchValue = string.Empty;
            _filterDropdownRef?.RefreshPopupContent();
            StateHasChanged();
        }

        private bool IsFilterResetDisabled
        {
            get
            {
                var selectedValues = (_selectedFilterValues ?? GetSelectedFilterValues()).ToHashSet(StringComparer.Ordinal);
                if (FilterResetToDefaultFilteredValue)
                {
                    var defaultValues = DefaultFilteredValue?.Select(value => value?.ToString()).ToHashSet(StringComparer.Ordinal)
                        ?? new HashSet<string>(StringComparer.Ordinal);
                    return selectedValues.SetEquals(defaultValues);
                }

                return selectedValues.Count == 0;
            }
        }

        private void AddFilter()
        {
            ((List<TableFilter>)_filters).Add(GetNewFilter());
        }

        private void RemoveFilter(TableFilter filter)
        {
            ((List<TableFilter>)_filters).Remove(filter);
        }

        private TableFilter GetNewFilter()
        {
            if (_columnFilterType == TableFilterType.FieldType)
            {
                return new TableFilter()
                {
                    FilterCondition = TableFilterCondition.And,
                    FilterCompareOperator = _fieldFilterType?.DefaultCompareOperator ?? TableFilterCompareOperator.Equals
                };
            }
            else
            {
                return new TableFilter()
                {
                    FilterCondition = TableFilterCondition.Or,
                    FilterCompareOperator = TableFilterCompareOperator.Equals
                };
            }
        }

        private void ResetFieldFilters()
        {
            _filters = new List<TableFilter>() { GetNewFilter() };
        }

        void IFieldColumn.ClearFilters() => ResetFilters();

        void IFieldColumn.SetFilterModel(ITableFilterModel filterModel)
        {
            foreach (var filter in filterModel.Filters)
            {
                if (filter.Value is JsonElement jsonElement)
                {
                    filter.Value = JsonElementHelper<TData>.GetValue(jsonElement);
                }
            }

            if (_columnFilterType == TableFilterType.List)
            {
                foreach (var filter in GetFilterOptions().Where(f => f.Value != null && filterModel.Filters.Any(x => Equals(x.Value, f.Value))))
                {
                    filter.Selected = true;
                }
            }
            else
            {
                _filters = filterModel.Filters;
            }

            FilterModel = new FilterModel<TData>(this, GetFieldExpression, FieldName, OnFilter,
                GetFilterOptions().Where(x => x.Selected).ToList(), _columnFilterType, _fieldFilterType);

            _hasFilterSelected = true;
        }

        private IEnumerable<TableFilter> GetFilterOptions()
        {
            return GetFilterOptions(_filters);
        }

        private static IEnumerable<TableFilter> GetFilterOptions(IEnumerable<TableFilter> filters)
        {
            foreach (var filter in filters ?? Enumerable.Empty<TableFilter>())
            {
                if (filter.Children?.Any() == true)
                {
                    foreach (var child in GetFilterOptions(filter.Children))
                    {
                        yield return child;
                    }
                }
                else
                {
                    yield return filter;
                }
            }
        }

        void IFieldColumn.SetSortModel(ITableSortModel sortModel)
        {
            SortModel = new SortModel<TData>(this, GetFieldExpression, FieldName, SorterMultiple, sortModel.SortDirection, SorterCompare);
            this.SetSorter(sortModel.SortDirection);
        }

        protected object _filterInputRef;

        private async Task OnFilterTriggerClick()
        {
            if (_filterOpened)
            {
                await CloseFilterDropdown();
            }
            else
            {
                SetFilterDropdownOpen(true);
            }

            RefreshQuickHeader();
        }

        private async Task FilterDropdownOnVisibleChange(bool visible)
        {
            if (!visible)
            {
                await CloseFilterDropdown();
                return;
            }

#if NET5_0_OR_GREATER
            if (_filterInputRef is not AntDomComponentBase baseDomComponent ||
                baseDomComponent.GetType().GetGenericTypeDefinition() != typeof(Input<>) ||
                baseDomComponent.Ref.Context == null) return;

            _ = Task.Run(async () =>
            {
                var filterInputFocused = false;
                var attemptCount = 0;

                do
                {
                    await Task.Delay(50);
                    try
                    {
                        await Js.FocusAsync(baseDomComponent.Ref, FocusBehavior.FocusAtLast);
                        await Task.Delay(50);
                        filterInputFocused = await JsInvokeAsync<string>(JSInteropConstants.GetActiveElement) == baseDomComponent.Id;
                    }
                    catch (JSException jsex)
                    {
                        Console.WriteLine(jsex.ToString());
                        break;
                    }
                    catch
                    {
                        throw;
                    }
                    finally
                    {
                        attemptCount++;
                    }
                    if (attemptCount > 2) break;

                } while (!filterInputFocused);
            });
#endif
        }

        void IFieldColumn.SetHeaderFilter(Type columnDataType)
        {
            if (IsHeader && _fieldFilterType is null)
            {
                _columnDataType = columnDataType;
                _fieldFilterType = Table.FieldFilterTypeResolver.Resolve(columnDataType);

                var getValue = GetValue;
                GetValue = rowData =>
                {
                    var value = getValue(rowData);
                    return (TData)Convert.ChangeType(value, columnDataType);
                };

                var getFieldExpression = GetFieldExpression;

                RefreshQuickHeader();
            }
        }

        #region IColumnInternal<TData> 接口实现

        private IRelationComponent _relationComponent;

        void IColumnInternal.SetRelationComponent(IRelationComponent relationComponent)
        {
            _relationComponent = relationComponent;
        }

        IRelationComponent IColumnInternal.GetRelationComponent() => this.CurrentRelationComponent;

        private IRelationComponent CurrentRelationComponent => IsInitialize ? _relationComponent : ((Context.ColumnDefs[ColIndex] is IColumnInternal columnInternal) ? columnInternal.GetRelationComponent() : null);

        #endregion
    }
}
