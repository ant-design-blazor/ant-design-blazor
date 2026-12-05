// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading.Tasks;
using AntDesign.Core.Documentation;
using AntDesign.Core.HashCodes;
using AntDesign.Core.Reflection;
using AntDesign.Core.Services;
using AntDesign.Filters;
using AntDesign.Internal;
using AntDesign.JsInterop;
using AntDesign.Table.Internal;
using AntDesign.TableModels;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Logging;

#if NET6_0_OR_GREATER
using Microsoft.JSInterop;
using OneOf;
#endif

#if NET5_0_OR_GREATER

using Microsoft.AspNetCore.Components.Web.Virtualization;

#endif

namespace AntDesign
{
    /**
    <summary>
    <para>Displays rows of data.</para>

    <h2>When To Use</h2>

    <list type="bullet">
        <item>To display a collection of structured data.</item>
        <item>To sort, search, paginate, filter data.</item>
    </list>
    </summary>
    <seealso cref="PropertyColumn{TItem, TProp}"/>
    <seealso cref="ActionColumn"/>
    <seealso cref="Selection"/>
    <seealso cref="QueryModel{TItem}" />
    */
    [Documentation(DocumentationCategory.Components, DocumentationType.DataDisplay, "https://gw.alipayobjects.com/zos/alicdn/f-SbcX2Lx/Table.svg", Columns = 1, Title = "Table", SubTitle = "表格")]
#if NET6_0_OR_GREATER
    [CascadingTypeParameter(nameof(TItem))]
#endif

#if NETCOREAPP3_1_OR_GREATER
    public partial class Table<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] TItem> : AntDomComponentBase, ITable, IEqualityComparer<TItem>, IAsyncDisposable
#else
    public partial class Table<TItem> : AntDomComponentBase, ITable, IEqualityComparer<TItem>, IAsyncDisposable
#endif
    {
        private static readonly ConcurrentDictionary<Type, PropertyInfo[]> _columnRenderParameters = new();
        private readonly Dictionary<IColumn, RenderFragment> _registeredColumnRenderers = new();

        private static TItem _fieldModel = typeof(TItem).IsInterface ? DispatchProxy.Create<TItem, TItemProxy>()
            : !typeof(TItem).IsAbstract ? ExpressionActivator<TItem>.CreateInstance()
            ?? (TItem)RuntimeHelpers.GetUninitializedObject(typeof(TItem))
            : default;

        private static readonly EventCallbackFactory _callbackFactory = new EventCallbackFactory();

        private bool _preventRender = false;
        private bool _shouldRender = true;
        private int _parametersHashCode;

        /// <summary>
        /// Enable or disable automatic column index assignments.
        /// Should be disabled if complex column structure is used and index assigned via ColIndex parameter.
        /// </summary>
        [Parameter]
        [PublicApi("1.1.0")]
        public bool AutoColIndexes { get; set; } = true;

        /// <summary>
        /// Render mode of table. See <see cref="AntDesign.RerenderStrategy"/> documentation for details.
        /// </summary>
        [Parameter]
        public RerenderStrategy RerenderStrategy { get; set; } = RerenderStrategy.Always;

        /// <summary>
        /// Data to display in table
        /// </summary>
        [Parameter]
        public IEnumerable<TItem> DataSource
        {
            get => _dataSource;
            set
            {
                _waitingDataSourceReload = true;
                _dataSourceCount = value is IQueryable<TItem> ? 0 : value?.Count() ?? 0;
                _dataSource = value ?? Enumerable.Empty<TItem>();
                _fieldModel ??= _dataSource.FirstOrDefault();
            }
        }

        /// <summary>
        /// Content of the table. Typically will contain <see cref="PropertyColumn{TItem, TProp}"/> and <see cref="ActionColumn"/> elements.
        /// </summary>
        [Parameter]
        public RenderFragment<TItem> ChildContent { get; set; }

        /// <summary>
        /// Template for the header of grouping blocks
        /// </summary>
        [Parameter]
        public RenderFragment<GroupResult<TItem>> GroupTitleTemplate { get; set; }

        /// <summary>
        /// Template for the footer of grouping blocks
        /// </summary>
        [Parameter]
        public RenderFragment<GroupResult<TItem>> GroupFooterTemplate { get; set; }

        /// <summary>
        /// Template for Rows
        /// </summary>
        [Parameter]
        public RenderFragment<RowData<TItem>> RowTemplate { get; set; }

        /// <summary>
        /// Custom renderer for expandable-row icons. The context provides the row record,
        /// current expanded state, and a callback that toggles the row.
        /// </summary>
        [Parameter]
        [PublicApi("1.7.0")]
        public RenderFragment<TableExpandIconContext<TItem>> ExpandIcon { get; set; }

        /// <summary>
        /// Renders summary rows using the currently displayed (sorted, filtered, and paginated) data.
        /// </summary>
        [Parameter]
        [PublicApi("1.7.0")]
        public RenderFragment<IEnumerable<TItem>> Summary { get; set; }

        /// <summary>
        /// Renders cells directly from initialized column definitions to reduce component creation for each row.
        /// Use <see cref="Column{TData}.CellRender"/> or <see cref="ActionColumn.CellRender"/> for row-specific content.
        /// </summary>
        /// <remarks>
        /// Quick rendering is enabled by default. Columns using regular ChildContent
        /// keep their existing per-row behavior through a compatibility rendering path.
        /// </remarks>
        /// <default value="true" />
        [Parameter]
        public bool Quick { get; set; } = true;

        /// <summary>
        /// Template for column definitions
        /// </summary>
        [Parameter]
        public RenderFragment<TItem> ColumnDefinitions { get; set; }

        /// <summary>
        /// Template for the header
        /// </summary>
        [Parameter]
        public RenderFragment<TItem> HeaderTemplate { get; set; }

        /// <summary>
        /// Whether to render the column header.
        /// </summary>
        [Parameter]
        public bool ShowHeader { get; set; } = true;

        /// <summary>
        /// Callback invoked when the table body is scrolled.
        /// </summary>
        [Parameter]
        public EventCallback<EventArgs> OnScroll { get; set; }

        /// <summary>
        /// Template use for what to display when a row is expanded
        /// </summary>
        [Parameter]
        public RenderFragment<RowData<TItem>> ExpandTemplate { get; set; }

        /// <summary>
        /// Force rendering expandable row content before the row is expanded.
        /// In virtual mode, content is rendered only for rows mounted by the virtual list.
        /// </summary>
        /// <default value="false" />
        [PublicApi("1.7.0")]
        [Parameter]
        public bool ForceRender { get; set; }

        /// <summary>
        /// Whether clicking anywhere on an expandable row toggles its expanded content.
        /// </summary>
        /// <default value="false" />
        [PublicApi("1.7.0")]
        [Parameter]
        public bool ExpandRowByClick { get; set; }

        /// <summary>
        /// Whether to show a control that expands or collapses all expandable rows on the current page.
        /// Only applies when <see cref="ExpandTemplate"/> is set.
        /// </summary>
        [Parameter]
        public bool ShowExpandAll { get; set; }

        /// <summary>
        /// Callback invoked when the expand-all control is clicked.
        /// </summary>
        [Parameter]
        public EventCallback<bool> OnExpandAll { get; set; }

        /// <summary>
        /// Callback invoked when the expanded row keys change.
        /// </summary>
        [Parameter]
        public EventCallback<IEnumerable<string>> OnExpandedRowsChange { get; set; }

        /// <summary>
        /// Controls which rows are expanded. The keys are compared with the value returned by <see cref="RowKey"/>.
        /// </summary>
        [PublicApi("1.7.0")]
        [Parameter]
        public IEnumerable<string> ExpandedRowKeys { get; set; }

        /// <summary>
        /// Callback used by <c>@bind-ExpandedRowKeys</c> when the expanded row keys change.
        /// </summary>
        [PublicApi("1.7.0")]
        [Parameter]
        public EventCallback<IEnumerable<string>> ExpandedRowKeysChanged { get; set; }

        /// <summary>
        /// Initially, whether to expand all rows
        /// </summary>
        [Parameter]
        public bool DefaultExpandAllRows { get; set; }

        /// <summary>
        /// Initially expanded row keys. The keys are compared with the value returned by <see cref="RowKey"/>.
        /// </summary>
        [Parameter]
        public IEnumerable<string> DefaultExpandedRowKeys { get; set; } = Array.Empty<string>();

        /// <summary>
        /// The max expand level when use DefaultExpandAllRows.
        /// This attribute is used to avoid endless loop when the tree records have circular reference.
        /// The default value is 4.
        /// </summary>
        [Parameter]
        public int DefaultExpandMaxLevel { get; set; } = 4;

        /// <summary>
        /// Function to determine if a specific row is expandable
        /// </summary>
        /// <default value="true for any rows" />
        [Parameter]
        public Func<RowData<TItem>, bool> RowExpandable { get; set; }

        /// <summary>
        /// Children tree items
        /// </summary>
        [Parameter]
        public Func<TItem, IEnumerable<TItem>> TreeChildren { get; set; }

        /// <summary>
        /// The record property containing child rows when displaying tree data.
        /// An explicit <see cref="TreeChildren"/> accessor takes precedence.
        /// </summary>
        [Parameter]
        public string ChildrenColumnName { get; set; }

        /// <summary>
        /// Callback executed when table initialized, paging, sorting, and filtering changes.
        /// </summary>
        [Parameter]
        public EventCallback<QueryModel<TItem>> OnChange { get; set; }

        /// <summary>
        /// Set row attributes
        /// </summary>
        [Parameter]
        public Func<RowData<TItem>, Dictionary<string, object>> OnRow { get; set; }

        /// <summary>
        /// Set header row attributes
        /// </summary>
        [Parameter]
        public Func<Dictionary<string, object>> OnHeaderRow { get; set; }

        /// <summary>
        /// Is the table loading
        /// </summary>
        /// <default value="false" />
        [Parameter]
        public bool Loading { get; set; }

        /// <summary>
        /// Table title text
        /// </summary>
        [Parameter]
        public string Title { get; set; }

        /// <summary>
        /// Table title content
        /// </summary>
        [Parameter]
        public RenderFragment TitleTemplate { get; set; }

        /// <summary>
        /// A native table caption rendered before the column group and header.
        /// </summary>
        [PublicApi("1.7.0")]
        [Parameter]
        public RenderFragment Caption { get; set; }

        /// <summary>
        /// Footer text
        /// </summary>
        [Parameter]
        public string Footer { get; set; }

        /// <summary>
        /// Footer content
        /// </summary>
        [Parameter]
        public RenderFragment FooterTemplate { get; set; }

        /// <summary>
        /// Table size
        /// </summary>
        [Parameter]
        public TableSize Size { get; set; } = TableSize.Default;

        /// <summary>Shared default properties for child columns, matching React Table's <c>column</c> prop.</summary>
        [Parameter]
        public TableColumnDefaults Column { get; set; }

        /// <summary>
        /// Default copywriting settings, currently including sorting, filtering, and empty data copywriting
        /// </summary>
        [Parameter]
        public TableLocale Locale { get; set; } = LocaleProvider.CurrentLocale.Table;

        /// <summary>
        /// Bordered table or not
        /// </summary>
        /// <default value="false" />
        [Parameter]
        public bool Bordered { get; set; } = false;

        /// <summary>
        /// Striped table or not
        /// </summary>
        /// <default value="false" />
        [Parameter]
        [PublicApi("1.1.0")]
        public bool Striped { get; set; } = false;

        /// <summary>
        /// Set horizontal scrolling, can also be used to specify the width of the scrolling area, can be set as pixel value, percentage
        /// </summary>
        [Parameter]
        public string ScrollX { get; set; }

        /// <summary>
        /// Set the vertical scroll, can also be used to specify the height of the scrolling area, can be set as a pixel value
        /// </summary>
        [Parameter]
        public string ScrollY { get; set; }

        /// <summary>
        /// Whether scrolling should return to the first row when pagination, sorting, or filtering changes.
        /// </summary>
        [Parameter]
        public bool ScrollToFirstRowOnChange { get; set; } = true;


        /// <summary>
        /// Automatically raise the table height to full screen display
        /// </summary>
        [Parameter]
        public bool AutoHeight { get; set; }


        /// <summary>
        /// Scroll bar width
        /// </summary>
        /// <default value="17px" />
        [Parameter]
        public string ScrollBarWidth { get; set; }

        /// <summary>
        /// When displaying tree data, the width of each level of indentation, in px
        /// </summary>
        /// <default value="15" />
        [Parameter]
        public int IndentSize { get; set; } = 15;

        /// <summary>
        /// Index of the column where the custom expand icon is located
        /// </summary>
        /// <default value="0" />
        [Parameter]
        public int ExpandIconColumnIndex { get; set; }

        /// <summary>
        /// Number of leading columns to keep fixed when rendering an expanded row.
        /// This is a React-compatible legacy option; prefer fixed columns and
        /// <see cref="ExpandIconColumnIndex"/> for new code.
        /// </summary>
        [Parameter]
        public int? ExpandedRowOffset { get; set; }

        /// <summary>
        /// Function to determine the class name of a specific row
        /// </summary>
        [Parameter]
        public Func<RowData<TItem>, string> RowClassName { get; set; } = _ => "";

        /// <summary>
        /// Function to determine the class name of a specific row when expanded
        /// </summary>
        [Parameter]
        public Func<RowData<TItem>, string> ExpandedRowClassName { get; set; } = _ => "";

        /// <summary>
        /// Whether rows show a hover highlight when the pointer moves over them.
        /// </summary>
        [Parameter]
        public bool RowHoverable { get; set; } = true;

        /// <summary>
        /// Gets the container element for popup overlays opened by the table,
        /// such as column filter menus.
        /// </summary>
        [Parameter]
        public Func<ElementReference, ElementReference> GetPopupContainer { get; set; }

        /// <summary>
        /// Callback executed when row expands
        /// </summary>
        [Parameter]
        public EventCallback<RowData<TItem>> OnExpand { get; set; }

        /// <summary>
        /// Supported sorting methods, covering sortDirections in Table
        /// </summary>
        [Parameter]
        public SortDirection[] SortDirections { get; set; } = [SortDirection.Ascending, SortDirection.Descending, SortDirection.None];

        /// <summary>Whether sort direction tooltips are shown and which part of the header triggers them.</summary>
        [Parameter]
        public OneOf<bool, TableSorterTooltipOptions> ShowSorterTooltip { get; set; } = new TableSorterTooltipOptions();

        /// <summary>
        /// The table-layout attribute of the table element, set to fixed means that the content will not affect the layout of the column
        /// </summary>
        [Parameter]
        public string TableLayout { get; set; }

        /// <summary>
        /// Callback executed when a row is clicked
        /// </summary>
        [Parameter]
        public EventCallback<RowData<TItem>> OnRowClick { get; set; }

        private bool _remoteDataSource;
        private bool _hasRemoteDataSourceAttribute;

        /// <summary>
        /// If the datasource is remote or not for more complex use cases
        /// </summary>
        /// <default value="false" />
        [Parameter]
        public bool RemoteDataSource
        {
            get => _remoteDataSource;
            set
            {
                _remoteDataSource = value;
                _hasRemoteDataSourceAttribute = true;
            }
        }

        /// <summary>
        /// When set to true and the screen width is less than 960px, the table would switch to small-screen mode.
        /// In small-screen mode, only certain features are currently supported, and mis-styling will occur in tables with some features such as group, expanded columns, tree data, summary cell, etc.
        /// </summary>
        /// <default value="false" />
        [Parameter]
        public bool Responsive { get; set; }

        /// <summary>
        /// Customize the empty template when the table is empty
        /// </summary>
        [Parameter]
        public RenderFragment EmptyTemplate { get; set; }

        /// <summary>
        /// Specify the identifier of each row. Default is the hash code of the row item.
        /// </summary>
        [Parameter] public Func<TItem, object> RowKey { get; set; } = default!;

        /// <summary>
        /// Enable resizable column
        /// </summary>
        [Parameter] public bool Resizable { get; set; }

        /// <summary>
        /// Set the field filter type resolver
        /// </summary>
        [Parameter]
        public IFieldFilterTypeResolver FieldFilterTypeResolver { get; set; }

#if NET5_0_OR_GREATER
        /// <summary>
        /// Enable virtual rendering for large data sets. Use with <see cref="ScrollY"/>.
        /// </summary>
        /// <default value="false"/>
        [Parameter]
        public bool Virtual { get; set; }

        /// <summary>
        /// Compatibility alias for <see cref="Virtual"/>. Prefer <see cref="Virtual"/> for new code.
        /// </summary>
        /// <default value="false"/>
        [Parameter]
        [Obsolete("Use Virtual instead.")]
        public bool EnableVirtualization
        {
            get => Virtual;
            set => Virtual = value;
        }

#endif
        /// <summary>
        /// Enables sticky table headers and the horizontal sticky scrollbar.
        /// Set <see cref="StickyOffsetHeader"/> or <see cref="StickyOffsetScroll"/>
        /// to control their viewport offsets.
        /// </summary>
        [Parameter]
        public bool Sticky { get; set; }

        [Parameter]
        public int? StickyOffsetHeader { get; set; }

        /// <summary>
        /// Sets the bottom offset, in pixels, of the sticky horizontal scrollbar.
        /// </summary>
        [Parameter]
        public int? StickyOffsetScroll { get; set; }

        /// <summary>
        /// Gets the element used as the sticky scrollbar's viewport and scroll container.
        /// When unset, the browser window is used, matching React's default sticky container.
        /// </summary>
        [Parameter]
        public ElementReference? StickyContainer { get; set; }

        [Inject]
        private IDomEventListener DomEventListener { get; set; }

        [Inject]
        private ILogger<Table<TItem>> Logger { get; set; }

        [Inject]
        private IFieldFilterTypeResolver InjectedFieldFilterTypeResolver { get; set; }

        [Inject]
        private ClientDimensionService ClientDimensionService { get; set; }

        protected ColumnContext ColumnContext { get; set; }

        private IEnumerable<TItem> _showItems;

        private IEnumerable<TItem> _dataSource;

        private IList<SummaryRow> _summaryRows;

        private bool HasFixedSummary => _summaryRows?.Any(row => row.Fixed) == true;

        private bool _hasInitialized;
        private bool _quickCompatibilityWarningLogged;

        private int _columnRegistrationVersion;
        private bool _waitingDataSourceReload;
        private bool _waitingReloadAndInvokeChange;
        private bool _treeMode;
        private string _scrollBarWidth;

        private bool IsVirtualEnabled => Virtual;

        private bool HasConfiguredScrollbarWidth => ScrollBarWidth != null && !string.Equals(_scrollBarWidth, "0px", StringComparison.OrdinalIgnoreCase) && !string.Equals(_scrollBarWidth, "0", StringComparison.OrdinalIgnoreCase);

        private bool HasScrollbarPlaceholder => ScrollY != null && !IsVirtualEnabled && !string.Equals(_scrollBarWidth, "0px", StringComparison.OrdinalIgnoreCase);
        private bool _hasFixLeft;
        private bool _hasFixRight;
        private int _treeExpandIconColumnIndex;

        private QueryModel<TItem> _currentQueryModel;
        private readonly ClassMapper _wrapperClassMapper = new();
        private List<GroupResult<TItem>> _groups = [];

        /// <summary>Additional class applied to the Table root wrapper. React-compatible name.</summary>
        [Parameter]
        public string RootClassName { get; set; }

        /// <summary>Semantic classes keyed by Table semantic slot names such as <c>root</c> and <c>body.cell</c>.</summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> ClassNames { get; set; }

        /// <summary>
        /// Computes semantic class names from the current Table parameters.
        /// </summary>
        [Parameter]
        public Func<Table<TItem>, IReadOnlyDictionary<string, string>> ClassNamesFunc { get; set; }

        /// <summary>Semantic inline styles keyed by Table semantic slot names such as <c>root</c> and <c>body.cell</c>.</summary>
        [Parameter]
        public IReadOnlyDictionary<string, string> Styles { get; set; }

        /// <summary>
        /// Computes semantic inline styles from the current Table parameters.
        /// </summary>
        [Parameter]
        public Func<Table<TItem>, IReadOnlyDictionary<string, string>> StylesFunc { get; set; }

        private IReadOnlyDictionary<string, string> _resolvedClassNames;
        private IReadOnlyDictionary<string, string> _resolvedStyles;

        public string GetSemanticClass(string slot, string baseClass = null)
        {
            var semanticClass = _resolvedClassNames != null && _resolvedClassNames.TryGetValue(slot, out var value) ? value : null;
            if (string.IsNullOrWhiteSpace(semanticClass)) return baseClass;
            return string.IsNullOrWhiteSpace(baseClass) ? semanticClass : $"{baseClass} {semanticClass}";
        }

        private string GetRootClass() => string.IsNullOrWhiteSpace(RootClassName)
            ? _wrapperClassMapper.Class
            : $"{_wrapperClassMapper.Class} {RootClassName}";

        public string GetSemanticStyle(string slot, string baseStyle = null)
        {
            var semanticStyle = _resolvedStyles != null && _resolvedStyles.TryGetValue(slot, out var value) ? value : null;
            if (string.IsNullOrWhiteSpace(semanticStyle)) semanticStyle = null;
            if (string.IsNullOrWhiteSpace(baseStyle)) return semanticStyle;
            if (string.IsNullOrWhiteSpace(semanticStyle)) return baseStyle;
            return $"{baseStyle.Trim().TrimEnd(';')}; {semanticStyle}";
        }

        private string TableLayoutStyle => $"table-layout: {(IsVirtualEnabled ? "fixed" : TableLayout ?? "auto")};";

        private string TableColumnCountStyle => IsSticky || ColumnContext?.Columns.Any(column => column.Fixed.HasValue) == true
            ? $"--columns-count: {ColumnContext?.Columns.Count ?? 0};"
            : null;

        private string GetSplitBodyStyle()
        {
            var style = $"{(ScrollX != null ? "overflow: auto scroll;" : ScrollY != null ? "overflow-y: scroll;" : "")}{(ScrollY != null && !AutoHeight ? $" max-height: {(CssSizeLength)ScrollY};" : "")}{(ScrollY != null && UseItemsProvider && !AutoHeight ? $" min-height: {(CssSizeLength)ScrollY};" : "")}{(ScrollY != null && HasConfiguredScrollbarWidth ? $" --scrollbar-width: {(CssSizeLength)_scrollBarWidth};" : "")}";
            return GetSemanticStyle("body.wrapper", string.IsNullOrWhiteSpace(style) ? null : style);
        }

        private string VirtualViewportHeight
        {
            get
            {
                const double headerAndBorderHeight = 29;
                if (ScrollY != null && ScrollY.EndsWith("px", StringComparison.OrdinalIgnoreCase)
                    && double.TryParse(ScrollY[..^2], out var height))
                {
                    return $"{Math.Max(0, height - headerAndBorderHeight):0.###}px";
                }

                return "100%";
            }
        }

        private bool ShouldWindowVirtualItems(IEnumerable<TItem> items)
        {
            if (UseItemsProvider)
            {
                return true;
            }

            var count = items?.Count() ?? 0;
            if (count < 1)
            {
                return false;
            }

            if (ScrollY != null && ScrollY.EndsWith("px", StringComparison.OrdinalIgnoreCase)
                && double.TryParse(ScrollY[..^2], out var height))
            {
                return count * 54 > Math.Max(0, height - 29);
            }

            return true;
        }

        private const int ClientVirtualItemHeight = 55;
        private int _clientVirtualWindowTotal = -1;
        private double ClientVirtualViewportHeight => ScrollY != null
            && ScrollY.EndsWith("px", StringComparison.OrdinalIgnoreCase)
            && double.TryParse(ScrollY[..^2], out var height)
                ? height
                : 400d;

        private bool UseClientVirtualWindow => _hasInitialized
            && IsVirtualEnabled
            && !UseItemsProvider
            && _groupedColumns.Count == 0
            && ShouldWindowVirtualItems(_showItems);

        private string ClientVirtualContentHeight => $"{Math.Max(0, _total * ClientVirtualItemHeight)}px";

        private void ResetClientVirtualWindow()
        {
            var initialCount = Math.Max(1, (int)Math.Ceiling(ClientVirtualViewportHeight / ClientVirtualItemHeight) + 2);
            if (_clientVirtualWindowTotal == _total && _virtualEndIndex > _virtualStartIndex)
            {
                _virtualStartIndex = Math.Clamp(_virtualStartIndex, 0, Math.Max(0, _total - 1));
                _virtualEndIndex = Math.Clamp(_virtualEndIndex, _virtualStartIndex + 1, _total);
                return;
            }

            _clientVirtualWindowTotal = _total;
            _virtualStartIndex = 0;
            _virtualEndIndex = Math.Min(_total, initialCount);
        }

        private string TableLayoutWithScrollbar => !HasConfiguredScrollbarWidth
            ? TableLayoutStyle
            : $"{TableLayoutStyle} --scrollbar-width: {(CssSizeLength)_scrollBarWidth};";

        private bool ShouldRenderColGroup => ScrollX != null || ScrollY != null || IsSticky
            || ColumnContext?.Columns.Any(column => column is not ColumnBase baseColumn || baseColumn.RequiresColGroup) == true;

        private string StickyHolderStyle => StickyOffsetHeader.HasValue || Sticky ? $"top: {StickyOffsetHeader.GetValueOrDefault()}px;" : "";

        private ElementReference _wrapperRef;
        private ElementReference _tableHeaderRef;
        private ElementReference _tableBodyRef;

        /// <summary>
        /// Gets the root wrapper element of the table.
        /// </summary>
        public ElementReference NativeElement => Ref;
        private ElementReference _tableRef;

        private decimal _tableWidth;
        private decimal? _responsiveViewportWidth;

        private bool _isVirtualizeEmpty;
        private int _virtualStartIndex;
        private int _virtualEndIndex;
        private bool _virtualWindowRenderRequested;
        private bool _rowHoverBound;
        private bool _rowHoverStateInitialized;
#if NET6_0_OR_GREATER
        private DotNetObjectReference<Table<TItem>> _virtualWindowReference;
        private bool _virtualWindowBound;
        private int _virtualWindowRequestSequence;
#endif
        private bool _afterFirstRender;
        private bool _scrollToFirstRowAfterRender;
        private bool _isRebuilding;
        private RenderFragment<TItem> _childContent;

        private HashSet<string> _outsideParameters;
        private bool ServerSide => _hasRemoteDataSourceAttribute ? RemoteDataSource : Total > _dataSourceCount;
        private bool IsSticky => Sticky || StickyOffsetHeader.HasValue || StickyOffsetScroll.HasValue;
        private bool IsEntityFrameworkCore => _dataSource is IQueryable<TItem> query && query.Provider.ToString().Contains("EntityFrameworkCore");

        private bool UseItemsProvider
        {
            get
            {
#if NET5_0_OR_GREATER
                return IsVirtualEnabled && (ServerSide || IsEntityFrameworkCore);
#else
                return false;
#endif
            }
        }

        bool ITable.TreeMode => _treeMode;

        bool ITable.Responsive => Responsive;

        bool ITable.IsResponsiveColumnHidden(IColumn column)
        {
            var breakpoints = column?.Responsive;
            if (breakpoints == null || breakpoints.Length == 0)
            {
                return false;
            }

            // Keep the initial render stable until the browser viewport is known.
            // Treating an unknown width as 0 incorrectly hides every non-xs column
            // during prerender and the first interactive render.
            if (!_responsiveViewportWidth.HasValue)
            {
                return false;
            }

            var width = (double)_responsiveViewportWidth.Value;
            var tokens = ConfigProvider?.ThemeConfig?.GetResolvedTokenValues(
                ConfigProvider.ExplicitThemeTokens,
                ConfigProvider.ResolvedAlgorithm) ?? new Theming.ThemeConfig().GetResolvedTokenValues();
            return !breakpoints.Any(breakpoint => breakpoint?.ToLowerInvariant() switch
            {
                "xs" => width <= GetResponsiveToken(tokens, "screenXSMax", 575),
                "sm" => width >= GetResponsiveToken(tokens, "screenSM", 576),
                "md" => width >= GetResponsiveToken(tokens, "screenMD", 768),
                "lg" => width >= GetResponsiveToken(tokens, "screenLG", 992),
                "xl" => width >= GetResponsiveToken(tokens, "screenXL", 1200),
                "xxl" => width >= GetResponsiveToken(tokens, "screenXXL", 1600),
                "xxxl" => width >= GetResponsiveToken(tokens, "screenXXXL", 1920),
                _ => false
            });
        }

        private static double GetResponsiveToken(IReadOnlyDictionary<string, string> tokens, string name, double fallback)
        {
            return tokens.TryGetValue(name, out var value)
                && double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var breakpoint)
                    ? breakpoint
                    : fallback;
        }

        int ITable.IndentSize => IndentSize;
        string ITable.ScrollX => ScrollX;
        string ITable.ScrollY => ScrollY;
        string ITable.ScrollBarWidth => _scrollBarWidth ?? "15px";
        int ITable.ExpandIconColumnIndex => ExpandIconColumnIndex;
        int? ITable.ExpandedRowOffset => ExpandedRowOffset;
        int ITable.TreeExpandIconColumnIndex => _treeExpandIconColumnIndex;
        bool ITable.HasExpandTemplate => ExpandTemplate != null;

        internal bool ShouldShowExpandAll => ShowExpandAll && ExpandTemplate != null && !_treeMode;

        bool ITable.ShouldShowExpandAll => ShouldShowExpandAll;

        internal bool AreCurrentPageRowsExpanded
        {
            get
            {
                var expandableRows = GetCurrentPageExpandableRows();
                return expandableRows.Count > 0 && expandableRows.All(row => row.Expanded);
            }
        }

        internal bool CanExpandCurrentPage => GetCurrentPageExpandableRows().Count > 0;

        bool ITable.AreCurrentPageRowsExpanded => AreCurrentPageRowsExpanded;

        bool ITable.CanExpandCurrentPage => CanExpandCurrentPage;

        internal async Task ToggleExpandAllAsync()
        {
            var expandableRows = GetCurrentPageExpandableRows();
            if (expandableRows.Count == 0)
            {
                return;
            }

            var expanded = !expandableRows.All(row => row.Expanded);
            foreach (var row in expandableRows)
            {
                row.SetExpanded(expanded);
            }

            var expandedRowKeys = GetExpandedRowKeys().ToArray();
            await OnExpandAll.InvokeAsync(expanded);
            await OnExpandedRowsChange.InvokeAsync(expandedRowKeys);
            await ExpandedRowKeysChanged.InvokeAsync(expandedRowKeys);
            SyncControlledExpandedRowStates();
            _shouldRender = true;
            await InvokeAsync(StateHasChanged);
        }

        private IEnumerable<string> GetExpandedRowKeys()
        {
            var visited = new HashSet<RowData>();
            return _rootRowDataCache.Values
                .SelectMany(row => EnumerateRows(row, visited))
                .Where(row => !row.IsGrouping && row.Expanded)
                .Select(row => row.DataKey)
                .Where(key => key != null)
                .Distinct(StringComparer.Ordinal)
                .ToArray();
        }

        private IEnumerable<RowData<TItem>> EnumerateRows(RowData<TItem> rowData, HashSet<RowData> visited)
        {
            if (rowData == null || !visited.Add(rowData))
            {
                yield break;
            }

            yield return rowData;
            if (rowData.Children == null)
            {
                yield break;
            }

            foreach (var child in rowData.Children.Values)
            {
                foreach (var descendant in EnumerateRows(child, visited))
                {
                    yield return descendant;
                }
            }
        }

        Task ITable.ToggleExpandAllAsync() => ToggleExpandAllAsync();

        private List<RowData<TItem>> GetCurrentPageExpandableRows()
        {
            if (_showItems == null)
            {
                return [];
            }

            return _showItems
                .Select(item => _rootRowDataCache.TryGetValue(GetHashCode(item), out var rowData) ? rowData : null)
                .Where(rowData => rowData != null && InternalRowExpandable(rowData))
                .ToList();
        }

        private void SyncControlledExpandedRowStates()
        {
            if (!_expandedRowKeysParameterSupplied || _rootRowDataCache.Count == 0)
            {
                return;
            }

            var visited = new HashSet<RowData>();
            foreach (var rowData in _rootRowDataCache.Values)
            {
                SyncControlledExpandedRowState(rowData, visited);
            }
        }

        private void SyncControlledExpandedRowState(RowData<TItem> rowData, HashSet<RowData> visited)
        {
            if (rowData == null || !visited.Add(rowData))
            {
                return;
            }

            if (!rowData.IsGrouping)
            {
                rowData.Expanded = _controlledExpandedRowKeys.Contains(rowData.DataKey);
            }

            if (rowData.Children != null)
            {
                foreach (var child in rowData.Children.Values)
                {
                    SyncControlledExpandedRowState(child, visited);
                }
            }
        }
        bool ITable.HasHeaderTemplate => HeaderTemplate != null;
        bool ITable.HasRowTemplate => RowTemplate != null;
        bool ITable.Quick => Quick;
        bool ITable.ServerSide => ServerSide;
        bool ITable.IsSticky => IsSticky;
        bool ITable.IsVirtual => IsVirtualEnabled;
        string ITable.VirtualWidth => ScrollX != null
            ? (CssSizeLength)ScrollX
            : _tableWidth > 0 ? $"{_tableWidth}px" : "100%";

        void ITable.AddGroupColumn(IFieldColumn column) => AddGroupColumn(column);

        void ITable.RemoveGroupColumn(IFieldColumn column) => RemoveGroupColumn(column);

        TableLocale ITable.Locale => this.Locale;
        Func<ElementReference, ElementReference> ITable.GetPopupContainer => GetPopupContainer;

        RenderFragment<RowData> ITable.GroupTitleTemplate => rowData =>
        {
            var groupResult = ((RowData<TItem>)rowData).GroupResult;
            if (GroupTitleTemplate == null)
            {
                return builder =>
                {
                    builder.AddContent(0, groupResult.Key);
                };
            }
            return builder =>
            {
                builder.AddContent(0, GroupTitleTemplate(groupResult));
            };
        };

        SortDirection[] ITable.SortDirections => SortDirections;

        public Table()
        {
            _dataSourceCache = new();
            _rootRowDataCache = new();
            _selectedRows = new(this);
            _showItemHashs = new(this);
        }

        private List<IFieldColumn> _groupedColumns = [];

        /// <summary>
        /// This method will be called when all columns have been set
        /// </summary>
        void ITable.OnColumnInitialized() => OnColumnInitialized();

        bool ITable.RebuildColumns(bool add) => RebuildColumns(add);

        void ITable.OnExpandChange(RowData rowData)
        {
            _preventRender = true;
            var expandedRowKeys = GetExpandedRowKeys().ToArray();
            if (OnExpand.HasDelegate)
            {
                OnExpand.InvokeAsync(rowData as RowData<TItem>);
            }

            if (OnExpandedRowsChange.HasDelegate || ExpandedRowKeysChanged.HasDelegate)
            {
                _ = InvokeAsync(async () =>
                {
                    await OnExpandedRowsChange.InvokeAsync(expandedRowKeys);
                    await ExpandedRowKeysChanged.InvokeAsync(expandedRowKeys);
                });
            }

            SyncControlledExpandedRowStates();
        }

        internal RenderFragment GetExpandIconContent(RowData rowData)
        {
            if (ExpandIcon != null && !rowData.IsGrouping && rowData.Record is TItem record)
            {
                var context = new TableExpandIconContext<TItem>
                {
                    Record = record,
                    Expanded = rowData.Expanded,
                    OnExpand = EventCallback.Factory.Create<MouseEventArgs>(this, args => ToggleExpandedRow(rowData, args))
                };
                return ExpandIcon(context);
            }

            return builder =>
            {
                builder.OpenElement(0, "button");
                builder.AddAttribute(1, "type", "button");
                builder.AddAttribute(2, "onclick", EventCallback.Factory.Create<MouseEventArgs>(this, args => ToggleExpandedRow(rowData, args)));
                builder.AddEventStopPropagationAttribute(3, "onclick", true);
                builder.AddAttribute(4, "class", $"ant-table-row-expand-icon {(rowData.Expanded ? "ant-table-row-expand-icon-expanded" : "ant-table-row-expand-icon-collapsed")}");
                builder.AddAttribute(5, "aria-label", rowData.Expanded ? Locale.Collapse : Locale.Expand);
                builder.AddAttribute(6, "aria-expanded", rowData.Expanded ? "true" : "false");
                builder.CloseElement();
            };
        }

        RenderFragment ITable.GetExpandIconContent(RowData rowData) => GetExpandIconContent(rowData);

        private Task ToggleExpandedRow(RowData rowData, MouseEventArgs _)
        {
            rowData.Expanded = !rowData.Expanded;
            ((ITable)this).OnExpandChange(rowData);
            return Task.CompletedTask;
        }

        void ITable.AddSummaryRow(SummaryRow summaryRow)
        {
            _summaryRows ??= new List<SummaryRow>();
            _summaryRows.Add(summaryRow);
        }

        private void OnColumnInitialized()
        {
            if (_hasInitialized)
            {
                return;
            }

            _hasInitialized = true;
            _ = HasQuickLegacyChildContent;
            ReloadAndInvokeChange();
        }

        /// <summary>
        /// Reload the data for the table, go to page 1
        /// </summary>
        public void ReloadData()
        {
            ResetData();

            ChangePageIndex(1);

            this.ReloadAndInvokeChange();
        }

        /// <summary>
        /// Reload the data for the table and go to specific page at page size
        /// </summary>
        /// <param name="pageIndex">Page to load after reload. Defaults to 1.</param>
        /// <param name="pageSize">Page size to use after reload. Defaults to the current value of <see cref="PageSize"/></param>
        public void ReloadData(int? pageIndex, int? pageSize = null)
        {
            ResetData();

            ChangePageIndex(pageIndex ?? 1);
            ChangePageSize(pageSize ?? PageSize);

            this.ReloadAndInvokeChange();
        }

        /// <summary>
        /// Reload the table's data from the provided query model
        /// </summary>
        /// <param name="queryModel"></param>
        public void ReloadData(QueryModel queryModel)
        {
            ResetData();

            if (queryModel is not null)
            {
                ChangePageIndex(queryModel.PageIndex);
                ChangePageSize(queryModel.PageSize);

                foreach (var sorter in queryModel.SortModel)
                {
                    var fieldColumn = ColumnContext.HeaderColumns[sorter.ColumnIndex] as IFieldColumn;
                    fieldColumn?.SetSortModel(sorter);
                }

                foreach (var filter in queryModel.FilterModel)
                {
                    var fieldColumn = ColumnContext.HeaderColumns[filter.ColumnIndex] as IFieldColumn;
                    fieldColumn?.SetFilterModel(filter);
                }

                this.ReloadAndInvokeChange();
            }
        }

        /// <summary>
        /// Reset the table to its default view. Goes to page 1, default page size and clears sorts and filters.
        /// </summary>
        public void ResetData()
        {
            ChangePageIndex(1);
            ChangePageSize(PageSize);

            foreach (var col in ColumnContext.HeaderColumns)
            {
                if (col is IFieldColumn fieldColumn)
                {
                    if (fieldColumn.SortModel != null)
                    {
                        fieldColumn.ClearSorter();
                    }

                    if (fieldColumn.FilterModel != null)
                    {
                        fieldColumn.ClearFilters();
                    }
                }
            }
        }

        /// <summary>
        /// Get the query model for the table
        /// </summary>
        /// <returns></returns>
        public QueryModel GetQueryModel() => BuildQueryModel().Clone() as QueryModel;

        /// <summary>
        /// Scrolls a virtual table to the row at the specified zero-based data index.
        /// </summary>
        /// <param name="index">Zero-based index of the row.</param>
        public Task ScrollTo(int index)
        {
            if (index < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            return ScrollTo(new TableScrollToOptions { Index = index });
        }

        /// <summary>
        /// Scrolls the table to the row matching the supplied key or index, or to an explicit vertical offset.
        /// </summary>
        public Task ScrollTo(TableScrollToOptions options)
        {
            if (options == null)
            {
                throw new ArgumentNullException(nameof(options));
            }

            var index = options.Index;
            if (index.HasValue && index.Value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(options), index, "Index cannot be negative.");
            }
            if (options.Key != null && RowKey != null)
            {
                var matchingIndex = (_showItems ?? Enumerable.Empty<TItem>())
                    .Select((item, itemIndex) => new { item, itemIndex })
                    .FirstOrDefault(entry => Equals(RowKey(entry.item), options.Key))?.itemIndex;
                if (matchingIndex.HasValue)
                {
                    index = matchingIndex;
                }
            }

            var align = string.IsNullOrWhiteSpace(options.Align) ? "nearest" : options.Align.ToLowerInvariant();
            if (align is not ("start" or "center" or "end" or "nearest"))
            {
                throw new ArgumentOutOfRangeException(nameof(options), options.Align, "Align must be start, center, end, or nearest.");
            }

            if (options.Offset.HasValue && options.Top.HasValue)
            {
                throw new ArgumentException("Offset cannot be combined with Top.", nameof(options));
            }

            if (IsVirtualEnabled && align == "center")
            {
                // React Table does not support center alignment in virtual mode.
                align = "nearest";
            }

            return JsInvokeAsync(JSInteropConstants.TableComponentHelper.ScrollTo, _tableBodyRef,
                options.Key?.ToString(), index, options.Top, options.Offset, align,
                IsVirtualEnabled, ClientVirtualItemHeight);
        }

        private QueryModel<TItem> BuildQueryModel()
        {
            var queryModel = new QueryModel<TItem>(_pageIndex, _pageSize, _startIndex);

            foreach (var col in ColumnContext.HeaderColumns)
            {
                if (col is IFieldColumn fieldColumn)
                {
                    if (fieldColumn.SortModel != null)
                    {
                        queryModel.AddSortModel(fieldColumn.SortModel);
                    }

                    if (fieldColumn.FilterModel != null)
                    {
                        queryModel.AddFilterModel(fieldColumn.FilterModel);
                    }
                }
            }

            return queryModel;
        }

        private RenderFragment RenderQuickCells(RowData rowData) => builder =>
        {
            var sequence = 0;
            foreach (var column in ColumnContext.Columns.Cast<IQuickRenderColumn>())
            {
                builder.OpenRegion(sequence++);
                column.RenderQuickBody(builder, rowData);
                builder.CloseRegion();
            }
        };

        // A plain column ChildContent is a RenderFragment that may close over the
        // item passed to Table.ChildContent. The quick registration pass only has
        // the field model, so re-render the original column definitions per row
        // when such legacy content is present. CellRender remains on the quick path.
        private bool HasQuickLegacyChildContent
        {
            get
            {
                var hasLegacyChildContent = Quick && ColumnContext.Columns
                    .OfType<ColumnBase>()
                    .Any(column => column.ChildContent != null
                        && (!column.RegisteredParameters.TryGetValue("CellRender", out var cellRender) || cellRender == null));

                if (hasLegacyChildContent && !_quickCompatibilityWarningLogged)
                {
                    Logger?.LogWarning("Table Quick mode is using the compatibility rendering path because a column defines ChildContent without CellRender. Use CellRender to avoid re-executing the column template for every row and improve rendering performance.");
                    _quickCompatibilityWarningLogged = true;
                }

                return hasLegacyChildContent;
            }
        }

        private RenderFragment RenderRegisteredColumns() => builder =>
        {
            var sequence = 0;
            foreach (var column in ColumnContext.Columns)
            {
                builder.AddContent(sequence++, GetRegisteredColumnRenderer(column));
            }
        };

        private RenderFragment RenderRegisteredHeaders() => builder =>
        {
            ColumnContext.BeginQuickHeaderRow();
            var sequence = 0;
            foreach (var column in ColumnContext.Columns)
            {
                if (column is IQuickRenderColumn quickColumn)
                {
                    builder.OpenRegion(sequence++);
                    quickColumn.RenderQuickHeader(builder);
                    builder.CloseRegion();
                }
                else
                {
                    builder.AddContent(sequence++, GetRegisteredColumnRenderer(column));
                }
            }
        };

        private RenderFragment RenderRegisteredColGroups() => builder =>
        {
            var sequence = 0;
            foreach (var column in ColumnContext.Columns)
            {
                if (column is IQuickRenderColumn quickColumn)
                {
                    builder.OpenRegion(sequence++);
                    quickColumn.RenderQuickColGroup(builder);
                    builder.CloseRegion();
                }
                else
                {
                    builder.AddContent(sequence++, GetRegisteredColumnRenderer(column));
                }
            }
        };

        private RenderFragment RenderRegisteredBodyColumns(RowData rowData) => builder =>
        {
            var sequence = 0;
            foreach (var column in ColumnContext.Columns)
            {
                if (column is IQuickRenderColumn quickColumn)
                {
                    builder.OpenRegion(sequence++);
                    quickColumn.RenderQuickBody(builder, rowData);
                    builder.CloseRegion();
                }
                else
                {
                    builder.AddContent(sequence++, GetRegisteredColumnRenderer(column));
                }
            }
        };

        private RenderFragment GetRegisteredColumnRenderer(IColumn column)
        {
            if (!_registeredColumnRenderers.TryGetValue(column, out var renderer))
            {
                renderer = RenderRegisteredColumn(column);
                _registeredColumnRenderers.Add(column, renderer);
            }

            return renderer;
        }

        private static RenderFragment RenderRegisteredColumn(IColumn column) => builder =>
        {
            builder.OpenComponent(0, column.GetType());
            var parameters = _columnRenderParameters.GetOrAdd(column.GetType(), type => type
                .GetProperties(BindingFlags.Instance | BindingFlags.Public)
                .Where(property => property.GetCustomAttribute<ParameterAttribute>() != null)
                .GroupBy(property => property.Name)
                .Select(group => group.Last())
                .ToArray());

            var sequence = 1;
            if (column is ColumnBase columnBase)
            {
                foreach (var parameter in columnBase.RegisteredParameters)
                {
                    builder.AddAttribute(sequence++, parameter.Key, parameter.Value);
                }
            }
            else
            {
                foreach (var parameter in parameters)
                {
                    builder.AddAttribute(sequence++, parameter.Name, parameter.GetValue(column));
                }
            }

            builder.CloseComponent();
        };

        private void ForceReRender()
        {
            _shouldRender = true;
            StateHasChanged();
        }

        void ITable.Refresh() => ForceReRender();

        void ITable.ColumnFilterChange()
        {
            RequestScrollToFirstRow();
            ChangePageIndex(1);
            ReloadAndInvokeChange();
        }

        void ITable.ColumnControlledFilterValueChange()
        {
            RequestScrollToFirstRow();
            ChangePageIndex(1);
            InternalReload();
            _selection?.OnDataSourceChange();
            StateHasChanged();
        }

        void ITable.ColumnSorterChange(IFieldColumn column)
        {
            RequestScrollToFirstRow();
            foreach (var col in ColumnContext.HeaderColumns)
            {
                if (col.ColIndex != column.ColIndex && col is IFieldColumn fieldCol && fieldCol.SorterMultiple <= 0 && fieldCol.Sortable)
                {
                    fieldCol.ClearSorter();
                }
            }

            ChangePageIndex(1);
            ReloadAndInvokeChange();
        }

        private void ReloadAndInvokeChange()
        {
#if NET5_0_OR_GREATER
            if (UseItemsProvider)
            {
                StateHasChanged();
                return;
            }
#endif

            if (_fieldModel is null)
            {
                StateHasChanged();
                return;
            }

            var queryModel = this.InternalReload();
            _selection?.OnDataSourceChange();

            StateHasChanged();

            if (OnChange.HasDelegate && _pageIndex > 0)
            {
                OnChange.InvokeAsync(queryModel);
            }
        }

        private void RequestScrollToFirstRow()
        {
            if (_afterFirstRender && ScrollToFirstRowOnChange && (ScrollX != null || ScrollY != null || IsSticky))
            {
                _scrollToFirstRowAfterRender = true;
            }
        }

        private async Task ReloadAndInvokeChangeAsync()
        {
            var queryModel = this.InternalReload();
            if (OnChange.HasDelegate)
            {
                await OnChange.InvokeAsync(queryModel);
            }
        }

        private QueryModel<TItem> InternalReload()
        {
            if (HidePagination && !_outsideParameters.Contains(nameof(PageSize)) && _dataSourceCount > 0)
            {
                _pageSize = _dataSourceCount;
            }

            var queryModel = BuildQueryModel();
            _currentQueryModel = queryModel;

            if (ServerSide)
            {
                _showItems = _dataSource ?? Enumerable.Empty<TItem>();
                _total = Total;
            }
            else
            {
                if (_dataSource != null)
                {
                    var query = queryModel.ExecuteQuery(_dataSource.AsQueryable());

                    _total = query.Count();
                    _showItems = queryModel.CurrentPagedRecords(query).ToList();
                }
                else
                {
                    _showItems = Enumerable.Empty<TItem>();
                    _total = 0;
                }

                if (_total != Total && TotalChanged.HasDelegate)
                {
                    TotalChanged.InvokeAsync(_total);
                }

                _shouldRender = true;
            }

            FlushCache();

            if (_groupedColumns.Count > 0)
            {
                GroupItems();
            }

            if (!_preventRender)
            {
                if (_outerSelectedRows != null)
                {
                    UpdateSelection(_outerSelectedRows);
                }

                RemoveMissingSelectedRows();
            }

            _treeMode = (HasTreeChildrenSource && (_showItems?.Any(x => GetTreeChildren(x)?.Any() == true) == true || OnExpand.HasDelegate)) || _groupedColumns.Count > 0;
            if (_treeMode)
            {
                _treeExpandIconColumnIndex = ExpandIconColumnIndex + (_selection != null && _selection.ColIndex <= ExpandIconColumnIndex ? 1 : 0);
            }

            ResetClientVirtualWindow();

            _ = LoadRelationDataAsync();

            return queryModel;
        }

        /// <summary>
        /// Call this method after data source has changed to refresh the state of the table.
        /// </summary>
        /// Make the method protected to allow derived classes to call it.
        protected void InvokeDataSourceHasChanged()
        {
            if (_hasInitialized)
            {
                InternalReload();
            }
        }

#if NET5_0_OR_GREATER
        private async ValueTask<ItemsProviderResult<RowData<TItem>>> ItemsProvider(ItemsProviderRequest request)
        {
            _startIndex = request.StartIndex;
            if (_total > 0)
            {
                PageSize = Math.Min(request.Count, _total - _startIndex);
            }
            else
            {
                PageSize = request.Count;
            }

            IEnumerable<TItem> items = Array.Empty<TItem>();

            if (_dataSource is IQueryable<TItem> query)
            {
                _total = query.Count();
                items = query.Skip(_startIndex).Take(PageSize).ToArray();
            }
            else
            {
                await ReloadAndInvokeChangeAsync();
                items = _dataSource;
            }

            if (_startIndex == 0 && _total == 0)
            {
                _isVirtualizeEmpty = true;
            }

            return new ItemsProviderResult<RowData<TItem>>(items.Select((data, index) => GetRowData(data, index, 0)), _total);
        }
#endif

        private void GroupItems()
        {
            if (_groupedColumns.Count == 0)
            {
                _groups = [];
                StateHasChanged();
                return;
            }

            var selectedKeys = _groupedColumns.Select(x => x.GetGroupByExpression<TItem>()).ToArray();
            _groups = DynamicGroupByHelper.DynamicGroupBy(_showItems, selectedKeys);
        }

        internal void AddGroupColumn(IFieldColumn column)
        {
            this._groupedColumns.Add(column);
        }

        internal void RemoveGroupColumn(IFieldColumn column)
        {
            this._groupedColumns.RemoveAll(x => x.ColIndex == column.ColIndex);
        }

        private void SetClass()
        {
            string prefixCls = "ant-table";
            ClassMapper.Add($"{prefixCls} {prefixCls}-css-var")
                .If($"{prefixCls}-empty", () => _showItems?.Any() != true)
                .If($"{prefixCls}-fixed-header", () => ScrollY != null)
                .If($"{prefixCls}-virtual", () => IsVirtualEnabled)
                .If($"{prefixCls}-bordered", () => Bordered)
                .If($"{prefixCls}-striped", () => Striped)
                .If($"{prefixCls}-small", () => Size == TableSize.Small)
                .If($"{prefixCls}-medium", () => Size == TableSize.Medium)
                .If($"{prefixCls}-fixed-column", () => ScrollX != null)
                .If($"{prefixCls}-scroll-horizontal", () => ScrollX != null || IsVirtualEnabled)
                .If($"{prefixCls}-has-fix-start", () => _hasFixLeft)
                .If($"{prefixCls}-has-fix-end", () => _hasFixRight)
                .If($"{prefixCls}-fix-start-shadow {prefixCls}-fix-end-shadow", () => ScrollX != null || IsVirtualEnabled)
                .If($"{prefixCls}-fix-end-shadow-show", () => ScrollX != null)
                .If($"{prefixCls}-has-scrollbar-width", () => HasConfiguredScrollbarWidth)
                //.If($"{prefixCls}-ping-left", () => _pingLeft)
                //.If($"{prefixCls}-ping-right", () => _pingRight)
                .If($"{prefixCls}-rtl", () => RTL)
                .If($"{prefixCls}-resizable", () => Resizable)
                ;

            _wrapperClassMapper
                .Add($"{prefixCls}-css-var {prefixCls}-wrapper")
                .If($"{prefixCls}-responsive", () => Responsive) // Not implemented in ant design
                .If($"{prefixCls}-wrapper-rtl", () => RTL);
        }

        protected override void OnInitialized()
        {
            base.OnInitialized();
            if (ColumnDefinitions != null)
            {
                ChildContent = ColumnDefinitions;
            }

            this.ColumnContext = new ColumnContext(this);

            SetClass();

            _scrollBarWidth = ScrollBarWidth;

#if NET5_0_OR_GREATER
            if (UseItemsProvider)
            {
                HidePagination = true;
            }
#endif

            FieldFilterTypeResolver ??= InjectedFieldFilterTypeResolver;
        }
        public override async Task SetParametersAsync(ParameterView parameters)
        {
            _outsideParameters ??= [.. parameters.ToDictionary().Keys];

            if (parameters.TryGetValue<IEnumerable<string>>(nameof(ExpandedRowKeys), out var expandedRowKeys))
            {
                _expandedRowKeysParameterSupplied = true;
                _controlledExpandedRowKeys = expandedRowKeys?.ToHashSet(StringComparer.Ordinal)
                    ?? new HashSet<string>(StringComparer.Ordinal);
            }

            await base.SetParametersAsync(parameters);

            if (AutoHeight)
            {
                ScrollY = "0px";
            }

            if (ScrollX != null || ScrollY != null || IsSticky)
            {
                TableLayout ??= "fixed";
            }
        }

        protected override void OnParametersSet()
        {
            base.OnParametersSet();
            SyncControlledExpandedRowStates();
            _resolvedClassNames = ClassNamesFunc?.Invoke(this) ?? ClassNames;
            _resolvedStyles = StylesFunc?.Invoke(this) ?? Styles;
            if (_preventRender)
            {
                _shouldRender = false;
                _preventRender = false;
            }
            else if (this.RerenderStrategy == RerenderStrategy.ParametersHashCodeChanged)
            {
                var hashCode = this.GetParametersHashCode();
                this._shouldRender = this._parametersHashCode != hashCode;
                this._parametersHashCode = hashCode;
            }
            else if (_isRebuilding)
            {
                // because the ChildContent was clear inside, it would be set again after parent component is re-rendered
                // avoid re-render during rebuilding 
                _shouldRender = false;
            }
            else
            {
                _shouldRender = true;
            }

            if (!this._shouldRender)
            {
                return;
            }

            if (_waitingReloadAndInvokeChange)
            {
                _waitingReloadAndInvokeChange = false;

                if (_hasInitialized)
                {
                    _waitingDataSourceReload = false;

                    ReloadAndInvokeChange();
                }
            }
            else if (_waitingDataSourceReload)
            {
                _waitingDataSourceReload = false;
                InvokeDataSourceHasChanged();
            }
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);
            var responsiveColumnsInitialized = false;

            if (_scrollToFirstRowAfterRender)
            {
                _scrollToFirstRowAfterRender = false;
                await ScrollTo(new TableScrollToOptions { Top = 0 });
            }

#if NET6_0_OR_GREATER
            if (UseClientVirtualWindow)
            {
                _virtualWindowReference ??= DotNetObjectReference.Create(this);
                await JsInvokeAsync(JSInteropConstants.TableComponentHelper.BindVirtualWindow, _tableBodyRef, _virtualWindowReference, _total, ClientVirtualItemHeight, _virtualStartIndex, _virtualEndIndex);
                _virtualWindowBound = true;
            }
            else if (_virtualWindowBound)
            {
                await JsInvokeAsync(JSInteropConstants.TableComponentHelper.UnbindVirtualWindow, _tableBodyRef);
                _virtualWindowBound = false;
            }
#endif

            if (firstRender)
            {
                _afterFirstRender = true;
                DomEventListener.AddShared<JsonElement>("window", "beforeunload", Reloading);

                if (ColumnContext.Columns.Any(column => column.Responsive?.Length > 0))
                {
                    var dimensions = await JsInvokeAsync<Window>(JSInteropConstants.GetWindow);
                    _responsiveViewportWidth = dimensions.InnerWidth;
                    DomEventListener.AddShared<Window>("window", "resize", OnResponsiveWindowResize);
                    responsiveColumnsInitialized = true;
                    _shouldRender = true;
                }

                if (ScrollY != null || ScrollX != null || IsSticky || Resizable || AutoHeight)
                {
                    await JsInvokeAsync(JSInteropConstants.BindTableScroll, _wrapperRef, _tableBodyRef, _tableRef, _tableHeaderRef, ScrollX != null, ScrollY != null || IsSticky, Resizable, AutoHeight, StickyContainer, StickyOffsetScroll.GetValueOrDefault());
                }

                if (ScrollY != null && ScrollY != null && _scrollBarWidth == null)
                {
                    var scrollBarSize = await ClientDimensionService.GetScrollBarSizeAsync();
                    _scrollBarWidth = $"{scrollBarSize}px";
                    ColumnContext.HeaderColumns.LastOrDefault()?.UpdateFixedStyle();
                }

                // To handle the case where JS is called asynchronously and does not render when there is a fixed header or are any fixed columns.
                if (_hasInitialized && !_shouldRender)
                {
                    _shouldRender = true;
                    StateHasChanged();
                    return;
                }

                // To handle the case where a dynamic table does not render columns until the data is requested
                if ((!ColumnContext.HeaderColumns.Any() || _fieldModel is null) && !_hasInitialized)
                {
                    OnColumnInitialized();
                    return;
                }
            }

            if (!_rowHoverStateInitialized || RowHoverable != _rowHoverBound)
            {
                if (RowHoverable)
                {
                    await JsInvokeAsync(JSInteropConstants.TableComponentHelper.BindTableRowHover, Ref);
                }
                else if (_rowHoverBound)
                {
                    await JsInvokeAsync(JSInteropConstants.TableComponentHelper.UnbindTableRowHover, Ref);
                }

                _rowHoverBound = RowHoverable;
                _rowHoverStateInitialized = true;
            }

            if (responsiveColumnsInitialized)
            {
                StateHasChanged();
                return;
            }

            if (!firstRender)
            {
                this.FinishLoadPage();
            }

            if (_isRebuilding)
            {
                // call from Rerender, ChildContent is empty at this time,
                // so we need to rerender again for rebuild the columns
                _shouldRender = true;
                ChildContent = _childContent;
                StateHasChanged();

                // set the flag to false after calling StateHasChanged because we need to re-render when _hasInitialized is false
                _isRebuilding = false;
                return;
            }

            _shouldRender = false;
        }

        protected override bool ShouldRender()
        {
            if (_virtualWindowRenderRequested)
            {
                _virtualWindowRenderRequested = false;
                return true;
            }

            // Do not render until initialisation is complete.
            this._shouldRender = this._shouldRender && (_hasInitialized || _isRebuilding);

            return this._shouldRender;
        }

        void ITable.HasFixLeft() => _hasFixLeft = true;

        void ITable.HasFixRight() => _hasFixRight = true;

        void ITable.TableLayoutIsFixed()
        {
            TableLayout = "fixed";
            StateHasChanged();
        }

        private void OnResize(DomRect domRect)
        {
            if (_tableWidth == domRect.Width)
            {
                return;
            }

            _tableWidth = domRect.Width;
            _shouldRender = true;
            StateHasChanged();
        }

        private void OnResponsiveWindowResize(Window dimensions)
        {
            if (_responsiveViewportWidth == dimensions.InnerWidth)
            {
                return;
            }

            _responsiveViewportWidth = dimensions.InnerWidth;
            _shouldRender = true;
            _ = InvokeAsync(StateHasChanged);
        }

        protected override void Dispose(bool disposing)
        {
            DomEventListener?.Dispose();

            base.Dispose(disposing);
        }

        async ValueTask IAsyncDisposable.DisposeAsync()
        {
            try
            {
                if (_afterFirstRender && !_isReloading)
                {
                    if (_rowHoverBound)
                    {
                        await JsInvokeAsync(JSInteropConstants.TableComponentHelper.UnbindTableRowHover, Ref);
                    }

                    if (ScrollY != null || ScrollX != null || IsSticky || Resizable || AutoHeight)
                    {
                        await JsInvokeAsync(JSInteropConstants.UnbindTableScroll, _tableBodyRef);
                    }

#if NET6_0_OR_GREATER
                    if (_virtualWindowBound)
                    {
                        await JsInvokeAsync(JSInteropConstants.TableComponentHelper.UnbindVirtualWindow, _tableBodyRef);
                        _virtualWindowBound = false;
                    }
#endif
                }
                DomEventListener?.Dispose();
            }
#if NET6_0_OR_GREATER
            catch (JSDisconnectedException) { }
#endif
            catch (Exception ex)
            {
                Logger.LogError(ex, "AntDesign: an exception was thrown at Table `DisposeAsync` method.");
            }
#if NET6_0_OR_GREATER
            _virtualWindowReference?.Dispose();
#endif
        }

#if NET6_0_OR_GREATER
        [JSInvokable]
        public Task OnVirtualWindowChanged(int startIndex, int endIndex, int requestSequence)
        {
            if (requestSequence <= _virtualWindowRequestSequence || !UseClientVirtualWindow)
            {
                return Task.CompletedTask;
            }

            _virtualWindowRequestSequence = requestSequence;
            var nextStart = Math.Clamp(startIndex, 0, Math.Max(0, _total - 1));
            var nextEnd = Math.Clamp(endIndex, nextStart + 1, _total);
            if (nextStart == _virtualStartIndex && nextEnd == _virtualEndIndex)
            {
                return Task.CompletedTask;
            }

            _virtualStartIndex = nextStart;
            _virtualEndIndex = nextEnd;
            return InvokeAsync(() =>
            {
                _virtualWindowRenderRequested = true;
                StateHasChanged();
            });
        }
#endif

        bool ITable.RowExpandable(RowData rowData) => InternalRowExpandable(rowData as RowData<TItem>);

        private bool InternalRowExpandable(RowData<TItem> rowData)
        {
            if (RowExpandable != null)
            {
                return RowExpandable.Invoke(rowData);
            }

            if (_treeMode && HasTreeChildrenSource)
            {
                return GetTreeChildren(rowData.Data)?.Any() == true || OnExpand.HasDelegate;
            }

            if (ExpandTemplate != null)
            {
                return true;
            }

            return OnExpand.HasDelegate;
        }

        private bool HasTreeChildrenSource => TreeChildren != null || !string.IsNullOrWhiteSpace(ChildrenColumnName);

        private string _resolvedChildrenColumnName;
        private PropertyInfo _resolvedChildrenProperty;

        private IEnumerable<TItem> GetTreeChildren(TItem item)
        {
            if (TreeChildren != null)
            {
                return TreeChildren(item);
            }

            if (string.IsNullOrWhiteSpace(ChildrenColumnName) || item is null)
            {
                return null;
            }

            if (!string.Equals(_resolvedChildrenColumnName, ChildrenColumnName, StringComparison.Ordinal))
            {
                _resolvedChildrenColumnName = ChildrenColumnName;
                _resolvedChildrenProperty = typeof(TItem).GetProperty(ChildrenColumnName, BindingFlags.Instance | BindingFlags.Public);
            }

            return _resolvedChildrenProperty?.GetValue(item) as IEnumerable<TItem>;
        }

        private IEnumerable<TItem> SortFilterChildren(IEnumerable<TItem> children)
        {
            if (_currentQueryModel == null || ServerSide)
            {
                return children;
            }

            var query = children.AsQueryable();
            foreach (var sort in _currentQueryModel.SortModel.OrderByDescending(x => x.Priority))
            {
                query = sort.SortList(query);
            }

            foreach (var filter in _currentQueryModel.FilterModel)
            {
                query = filter.FilterList(query);
            }

            return query;
        }

        /// <summary>
        /// Indicates that a page is being refreshed
        /// </summary>
        private bool _isReloading;

        private void Reloading(JsonElement jsonElement)
        {
            _isReloading = true;
        }

        bool IEqualityComparer<TItem>.Equals(TItem x, TItem y)
        {
            if (RowKey == null)
                RowKey = data => data;

            if (x is null && y is null)
                return true;

            return RowKey(x).Equals(RowKey(y));
        }

        int IEqualityComparer<TItem>.GetHashCode(TItem obj) => GetHashCode(obj);

        private int GetHashCode(TItem obj)
        {
            if (RowKey == null)
                RowKey = data => data;

            return RowKey(obj).GetHashCode();
        }

        /// <summary>
        /// For each column change, it needs to rerender four times
        /// <br/> 1. re-render once for recognize there is any column changed after calling at <see cref="OnParametersSet"/>, trigger render the empty ChildContent.
        /// <br/> 2. re-render once for empty ChildContent after calling at <see cref="ITable.RebuildColumns" />, then trigger rendering for rebuild the origin content. 
        /// <br/> 3. re-render for rebuilding columns after calling at <see cref="OnAfterRenderAsync(bool)"/>, and then trigger rendering for load data after the columns are ready.
        /// <br/> 4. re-render for reload data after calling at <see cref="OnColumnInitialized" />
        /// </summary>
        /// <param name="add">Whether a column is added/removed</param>
        /// <remarks>
        /// lifecycle process: columns was changed -> render#1(true) -> column add/dispose -> call rebuild(call render#2) -> render#2(true) -> OnAfterRenderAsync#2 (call render#3) -> render#3(true)
        /// -> OnColumnInitialized call render#4 -> OnAfterRenderAsync#4 -> OnAfterRenderAsync#3 -> OnAfterRenderAsync#1 (the last 2 steps are duplicated and useless)
        /// </remarks>
        /// <returns>Whether to start rebuilding</returns>
        protected virtual bool RebuildColumns(bool add)
        {
            // Quick mode keeps the registered column components mounted in ColumnRegistrationHost.
            // Clearing and restoring ChildContent would execute the column definitions again.
            if (Quick) return false;

            // avoid rerender again before initialized (beacuse when we render the empty ChildContent, it will be called by Dispose)
            if (add && !_hasInitialized) return false;
            // avoid rerender again when the column are cleared
            if (!add && ColumnContext.Columns.Count == 0) return false;

            if (!_afterFirstRender) return false;
            if (IsDisposed || _isReloading) return false;

            _childContent = ChildContent;

            ChildContent = c => c => { };
            ColumnContext = new ColumnContext(this);
            _hasInitialized = false;
            _isRebuilding = true;

            StateHasChanged();

            return true;
        }

        #region Linked Data Management

        /// <summary>
        /// Shared cache for associated data, used to store loaded associated data.
        /// </summary>
        internal ConcurrentDictionary<string, object> RelationDataCache { get; } = [];

        /// <summary>
        /// Asynchronously load all associated data
        /// </summary>
        private async Task LoadRelationDataAsync()
        {
            await Task.Yield();

            var relationComponents = ColumnContext.ColumnDefs.Select(x => x is IColumnInternal inter ? inter.GetRelationComponent() : null)
                .Where(x => x != null).ToList();

            if (_showItems == null)
            {
                return;
            }

            try
            {
                RelationDataCache.Clear();

                foreach (var component in relationComponents)
                {
                    component.SetDataSource(_showItems, _currentQueryModel);
                }

                var loadTasks = relationComponents.Select(c => c.OnLoadBatchAsync()).ToArray();
                await Task.WhenAll(loadTasks);

                ForceReRender();
            }
            catch (Exception ex)
            {
                Logger?.LogError(ex, "Error loading relation data");
            }
        }

        #endregion
    }
}
