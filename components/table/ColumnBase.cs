// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AntDesign.Core.Documentation;
using AntDesign.TableModels;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace AntDesign
{
    public class ColumnBase : AntDomComponentBase, IColumn
    {
        private readonly Dictionary<string, object> _registeredParameters = new(StringComparer.Ordinal);

        internal IReadOnlyDictionary<string, object> RegisteredParameters => _registeredParameters;

        public override Task SetParametersAsync(ParameterView parameters)
        {
            foreach (var parameter in parameters)
            {
                _registeredParameters[parameter.Name] = parameter.Value;
            }

            return base.SetParametersAsync(parameters);
        }

        [CascadingParameter]
        public ITable Table { get; set; }

        // A changing cascading value notifies columns when viewport breakpoints
        // change even though the table instance itself is cascaded as IsFixed.
        [CascadingParameter(Name = "ResponsiveViewportWidth")]
        internal decimal? ResponsiveViewportWidth { get; set; }

        [CascadingParameter(Name = "IsInitialize")]
        public bool IsInitialize { get; set; }

        [CascadingParameter(Name = "IsHeader")]
        public bool IsHeader { get; set; }

        [CascadingParameter(Name = "IsColGroup")]
        public bool IsColGroup { get; set; }

        [CascadingParameter(Name = "IsHeaderColGroup")]
        public bool IsHeaderColGroup { get; set; }


        [CascadingParameter(Name = "IsPlaceholder")]
        public bool IsPlaceholder { get; set; }

        [CascadingParameter(Name = "IsBody")]
        public bool IsBody { get; set; }

        [CascadingParameter]
        public ColumnContext Context { get; set; }

        [CascadingParameter(Name = "RowData")]
        public RowData RowData { get; set; }

        protected TableDataItem DataItem => RowData?.TableDataItem;

        [CascadingParameter(Name = "IsMeasure")]
        public bool IsMeasure { get; set; }

        [CascadingParameter(Name = "IsSummary")]
        public bool IsSummary { get; set; }

        /// <summary>
        /// Title for column header
        /// </summary>
        [Parameter]
        public virtual string Title { get; set; }

        /// <summary>
        /// CSS class applied to this column's header and body cells. This is
        /// equivalent to the React Table column `className` property.
        /// </summary>
        [Parameter]
        public string ClassName { get; set; }

        /// <summary>
        /// Title content for column header
        /// </summary>
        [Parameter]
        public RenderFragment TitleTemplate { get; set; }

        /// <summary>
        /// Width for column
        /// </summary>
        [Parameter]
        public string Width { get; set; }

        /// <summary>
        /// Minimum width for the column. Like React Table's minWidth, this is effective with automatic table layout.
        /// </summary>
        [Parameter]
        public int? MinWidth { get; set; }

        /// <summary>
        /// Style for the header cell
        /// </summary>
        [Parameter]
        public string HeaderStyle { get; set; }

        /// <summary>
        /// Row span
        /// </summary>
        /// <default value="1" />
        [Parameter]
        public int RowSpan { get; set; } = 1;

        /// <summary>
        /// Gets the row span for each data row. Use this when the span depends on the current row.
        /// </summary>
        [Parameter]
        public Func<RowData, int> RowSpanFunc { get; set; }

        /// <summary>
        /// Column span
        /// </summary>
        /// <default value="1" />
        [Parameter]
        public int ColSpan { get; set; } = 1;

        /// <summary>
        /// Gets the column span for each data row. Use this when the span depends on the current row.
        /// </summary>
        [Parameter]
        public Func<RowData, int> ColSpanFunc { get; set; }

        public int GetRowSpan(RowData rowData) => RowSpanFunc?.Invoke(rowData) ?? RowSpan;

        public int GetColSpan(RowData rowData) => ColSpanFunc?.Invoke(rowData) ?? ColSpan;

        /// <summary>
        /// Header column span
        /// </summary>
        /// <default value="1" />
        [Parameter]
        public int HeaderColSpan { get; set; } = 1;

        /// <summary>
        /// Defines the scope for cells in this column, such as `row` or `rowgroup`.
        /// </summary>
        [Parameter]
        public string RowScope { get; set; }

        /// <summary>
        /// Fix a column
        /// </summary>
        [Parameter]
        public ColumnFixPlacement? Fixed { get; set; }

        /// <summary>
        /// Content of the column
        /// </summary>
        [Parameter]
        public RenderFragment ChildContent { get; set; }

        /// <summary>
        /// Cut off content with ellipsis when set to true
        /// </summary>
        /// <default value="false" />
        [Parameter]
        public bool Ellipsis
        {
            get => _ellipsis;
            set
            {
                _ellipsisSpecified = true;
                _ellipsis = value;
            }
        }

        /// <summary>
        /// Whether to show native title attribute (true)
        /// Setting this property will automatically enable ellipsis.
        /// </summary>
        /// <default value="null" />
        [Parameter]
        public bool? EllipsisShowTitle { get; set; }

        /// <summary>
        /// If the column is hidden or not
        /// </summary>
        /// <default value="false" />
        [Parameter]
        public bool Hidden { get; set; }

        /// <summary>
        /// Breakpoints at which this column is displayed. Supported values are
        /// <c>xs</c>, <c>sm</c>, <c>md</c>, <c>lg</c>, <c>xl</c>, <c>xxl</c>, and <c>xxxl</c>.
        /// The column is hidden when none of the configured breakpoints matches the viewport.
        /// </summary>
        [Parameter]
        public string[] Responsive { get; set; }

        /// <summary>
        /// Alignment for column contents
        /// </summary>
        [Parameter]
        public ColumnAlign Align
        {
            get => _align;
            set
            {
                _alignSpecified = true;
                if (_align == value)
                    return;

                _align = value;
                _fixedStyle = CalcFixedStyle();
            }
        }

        /// <summary>
        /// Index of this column in the table
        /// </summary>
        [Parameter]
        [PublicApi("1.1.0")]
        public int ColIndex { get; set; }

        protected bool AppendExpandColumn => Table.HasExpandTemplate && ColIndex == (Table.TreeMode ? Table.TreeExpandIconColumnIndex : Table.ExpandIconColumnIndex);

        protected bool ShouldExtendExpandedRowSpan
        {
            get
            {
                if (!Table.ExpandedRowOffset.HasValue || Table.TreeMode || RowData?.Expanded != true || RowData.IsGrouping)
                {
                    return false;
                }

                var logicalIndex = ColIndex + (ColIndex >= Table.ExpandIconColumnIndex ? 1 : 0);
                return logicalIndex < Table.ExpandedRowOffset.Value;
            }
        }

        protected bool ShouldExtendExpandIconRowSpan => Table.ExpandedRowOffset.HasValue
            && !Table.TreeMode
            && RowData?.Expanded == true
            && Table.ExpandIconColumnIndex < Table.ExpandedRowOffset.Value;

        protected bool IsExpandIconFixedLeft => Table.ExpandedRowOffset.HasValue
            ? Table.ExpandIconColumnIndex < Table.ExpandedRowOffset.Value
            : Context?.Columns.Any(column => GetEffectiveFixed(column) == ColumnFixPlacement.Left && column.ColIndex < Table.ExpandIconColumnIndex) == true
                && Context.Columns.Any(column => GetEffectiveFixed(column) == ColumnFixPlacement.Left && column.ColIndex >= Table.ExpandIconColumnIndex);

        protected string ExpandIconCellClass
        {
            get
            {
                var expandIndex = Table.ExpandIconColumnIndex;
                var isFixedLeft = IsExpandIconFixedLeft;
                var hasFixedColumnAfter = Context?.Columns.Any(column => GetEffectiveFixed(column) == ColumnFixPlacement.Left && column.ColIndex == expandIndex) == true;
                var classes = new List<string> { "ant-table-cell", "ant-table-row-expand-icon-cell" };
                if (isFixedLeft)
                {
                    classes.Add("ant-table-cell-fix");
                    classes.Add("ant-table-cell-fix-start");
                    if (!hasFixedColumnAfter)
                    {
                        classes.Add("ant-table-cell-fix-start-shadow");
                    }
                    if (Table.IsSticky)
                    {
                        classes.Add("ant-table-cell-fix-sticky");
                    }
                }
                return string.Join(" ", classes);
            }
        }

        protected string ExpandIconCellStyle
        {
            get
            {
                var expandIndex = Table.ExpandIconColumnIndex;
                var isFixedLeft = IsExpandIconFixedLeft;
                if (!isFixedLeft)
                {
                    return null;
                }

                var columnCount = (Context?.Columns.Count ?? 0) + 1;
                var styles = new CssStyleBuilder();
                styles.AddStyle("inset-inline-start", "0px");
                styles.AddStyle("--z-offset", (2 * columnCount - expandIndex).ToString());
                styles.AddStyle("--z-offset-reverse", (columnCount + expandIndex).ToString());
                return styles.Build().TrimEnd();
            }
        }

        protected int VirtualColumnIndex
        {
            get
            {
                var expandColumnIndex = Table.TreeMode ? Table.TreeExpandIconColumnIndex : Table.ExpandIconColumnIndex;
                return Table.HasExpandTemplate && ColIndex >= expandColumnIndex ? ColIndex + 1 : ColIndex;
            }
        }

        internal virtual bool RequiresColGroup => Width != null || MinWidth.HasValue || GetEffectiveFixed(this) != null || AppendExpandColumn;

        protected bool RowExpandable => Table.RowExpandable(RowData);

        private string _fixedStyle;

        private bool _quickHeaderInitialized;

        protected bool QuickHeaderInitialized => _quickHeaderInitialized;

        private ColumnAlign _align = ColumnAlign.Left;
        private bool _alignSpecified;
        private bool _ellipsis;
        private bool _ellipsisSpecified;
        private bool _columnInitialized;

        protected string FixedStyle => _fixedStyle;

        // Quick rendering reuses each registered column instance for both the
        // header and body. InitializeQuickHeader leaves IsHeader set on that
        // instance, so calculate body sticky offsets explicitly without the
        // extra scrollbar gutter that only belongs to the fixed header.
        protected string QuickFixedStyle => CalcFixedStyle(isHeader: false);

        private int ActualColumnSpan => IsHeader ? HeaderColSpan : ColSpan;

        private int ColEndIndex => ColIndex + ActualColumnSpan;

        protected bool ShouldShowEllipsis => Ellipsis || EllipsisShowTitle.HasValue;

        private ColumnFixPlacement? GetEffectiveFixed(IColumn column)
        {
            if (column.Fixed.HasValue) return column.Fixed;
            if (Table.ExpandedRowOffset.HasValue && Table.HasExpandTemplate && !Table.TreeMode)
            {
                var logicalIndex = column.ColIndex + (column.ColIndex >= Table.ExpandIconColumnIndex ? 1 : 0);
                if (logicalIndex < Table.ExpandedRowOffset.Value) return ColumnFixPlacement.Left;
            }
            return null;
        }

        private bool IsFixRight => Context.Columns.Any(x => GetEffectiveFixed(x) == ColumnFixPlacement.Right && x.ColIndex >= ColIndex && x.ColIndex < ColEndIndex);

        private bool IsFixLeft => Context.Columns.Any(x => GetEffectiveFixed(x) == ColumnFixPlacement.Left && x.ColIndex >= ColIndex && x.ColIndex < ColEndIndex)
            || IsAutoFixedSelection(this);

        private bool IsAutoFixedSelection(IColumn column) => column is ISelectionColumn
            && Context?.Columns.Any(x => !ReferenceEquals(x, column)
                && x.ColIndex > column.ColIndex
                && GetEffectiveFixed(x) == ColumnFixPlacement.Left) == true;

        private void SetClass()
        {
            var isFixedLeftShadow = IsFixLeft && !Context.Columns.Any(x =>
                GetEffectiveFixed(x) == ColumnFixPlacement.Left && x.ColIndex == ColEndIndex);
            var isFixedRightShadow = IsFixRight && !Context.Columns.Any(x =>
                GetEffectiveFixed(x) == ColumnFixPlacement.Right && x.ColIndex + Math.Max(x.ColSpan, 1) == ColIndex);

            ClassMapper
                .Clear()
                .Add("ant-table-cell")
                .Add(ClassName)
                .If("ant-table-cell-fix", () => IsFixLeft || IsFixRight)
                .If("ant-table-cell-fix-start", () => IsFixLeft)
                .If("ant-table-cell-fix-end", () => IsFixRight)
                .If("ant-table-cell-fix-start-shadow", () => isFixedLeftShadow)
                .If("ant-table-cell-fix-end-shadow", () => isFixedRightShadow)
                .If("ant-table-cell-fix-end-shadow-show", () => isFixedRightShadow && Table.ScrollX != null)
                .If($"ant-table-cell-with-append", () => IsBody && Table.TreeMode && Table.TreeExpandIconColumnIndex >= ColIndex && Table.TreeExpandIconColumnIndex < ColEndIndex)
                .If($"ant-table-cell-ellipsis", () => ShouldShowEllipsis)
                .If("ant-table-cell-fix-sticky", () => Table.IsSticky && (IsFixRight || IsFixLeft))
                ;
        }

        protected override void OnInitialized()
        {
            base.OnInitialized();

            // Render Pipeline: Initialize -> ColGroup -> Header ...
            if (IsInitialize)
            {
                if (Table?.RebuildColumns(true) ?? false)
                {
                    return;
                }

                Context?.AddColumn(this);

                if (GetEffectiveFixed(this) == ColumnFixPlacement.Left)
                {
                    Table?.HasFixLeft();
                }
                else if (GetEffectiveFixed(this) == ColumnFixPlacement.Right)
                {
                    Table?.HasFixRight();
                }

                if (ShouldShowEllipsis)
                {
                    Table?.TableLayoutIsFixed();
                }
            }
            else if (IsColGroup/* && Width == null*/)
            {
                Context?.AddColGroup(this);
            }
            else if (IsHeader)
            {
                Context?.AddHeaderColumn(this);
            }
            else if (IsMeasure)
            {
                // Measurement columns render markup only; they are not row columns.
            }
            else
            {
                Context?.AddRowColumn(this);
            }

            if (IsHeader || IsBody || IsSummary)
            {
                _fixedStyle = CalcFixedStyle();
            }

            SetClass();
            _columnInitialized = true;
        }

        protected override void OnParametersSet()
        {
            base.OnParametersSet();

            var defaults = Table?.Column;
            var effectiveAlign = _alignSpecified ? _align : defaults?.Align ?? ColumnAlign.Left;
            var effectiveEllipsis = _ellipsisSpecified ? _ellipsis : defaults?.Ellipsis ?? false;
            var changed = _align != effectiveAlign || _ellipsis != effectiveEllipsis;

            _align = effectiveAlign;
            _ellipsis = effectiveEllipsis;

            if ((changed || this is ISelectionColumn) && _columnInitialized)
            {
                _fixedStyle = CalcFixedStyle();
                SetClass();
                if (ShouldShowEllipsis)
                    Table?.TableLayoutIsFixed();
            }

            // ColumnRegistrationHost starts a fresh registration pass whenever
            // the column definition fragment changes. Re-register existing
            // component instances as they receive their updated parameters so
            // removed and reordered dynamic columns are reflected in Quick mode.
            if (IsInitialize)
            {
                Context?.AddColumn(this);
            }
        }

        protected void InitializeQuickHeader()
        {
            if (!_quickHeaderInitialized)
            {
                _quickHeaderInitialized = true;
                IsHeader = true;
            }

            Context?.AddHeaderColumn(this);
            _fixedStyle = CalcFixedStyle();
        }

        protected void RenderQuickColGroup(RenderTreeBuilder builder)
        {
            Context?.AddColGroup(this);
            if (Hidden)
            {
                return;
            }
            if (AppendExpandColumn)
            {
                builder.OpenElement(0, "col");
                builder.AddAttribute(1, "class", "ant-table-expand-icon-col");
                builder.CloseElement();
            }

            if (Width != null)
            {
                var columnStyle = $"width: {(CssSizeLength)Width};";
                if (MinWidth.HasValue)
                {
                    columnStyle += $" min-width: {MinWidth.Value}px;";
                }
                builder.OpenElement(2, "col");
                builder.AddAttribute(3, "style", columnStyle);
                builder.CloseElement();
            }
            else if (MinWidth.HasValue)
            {
                builder.OpenElement(2, "col");
                builder.AddAttribute(3, "style", $"min-width: {MinWidth.Value}px;");
                builder.CloseElement();
            }
            else if (Table.ScrollX == "max-content"
                || ((Table.ScrollY != null || Table.IsSticky) && IsHeaderColGroup)
                || Context?.Columns.Skip(ColIndex + 1).Any(column => column is not ColumnBase baseColumn || baseColumn.RequiresColGroup) == true)
            {
                builder.OpenElement(2, "col");
                builder.CloseElement();
            }
        }

        protected override void Dispose(bool disposing)
        {
            Context?.RemoveColumn(this);
            if (IsInitialize)
            {
                Table?.RebuildColumns(false);
            }
            base.Dispose(disposing);
        }

        private string CalcFixedStyle(bool? isHeader = null)
        {
            CssStyleBuilder cssStyleBuilder = new CssStyleBuilder();
            if (Align != ColumnAlign.Left || _alignSpecified)
            {
                string alignment = Align switch
                {
                    ColumnAlign.Left => "left",
                    ColumnAlign.Center => "center",
                    ColumnAlign.Right => "right",
                    _ => ""
                };

                if (!string.IsNullOrEmpty(alignment))
                    cssStyleBuilder.AddStyle("text-align", alignment);
            }

            if (Context == null)
            {
                return cssStyleBuilder.Build();
            }

            var hasExpandColumn = Table.HasExpandTemplate && !Table.TreeMode;
            var logicalColumnIndex = hasExpandColumn && ColIndex >= Table.ExpandIconColumnIndex ? ColIndex + 1 : ColIndex;
            var fixedPlacement = GetEffectiveFixed(this);
            if (this is ISelectionColumn && !fixedPlacement.HasValue && IsAutoFixedSelection(this))
            {
                fixedPlacement = ColumnFixPlacement.Left;
            }
            else
            {
                fixedPlacement ??= Context.Columns.FirstOrDefault(x => GetEffectiveFixed(x) != null && x.ColIndex >= ColIndex && x.ColIndex < ColEndIndex) is { } fixedColumn
                    ? GetEffectiveFixed(fixedColumn)
                    : null;
            }

            if (!fixedPlacement.HasValue)
            {
                return cssStyleBuilder.Build();
            }

            var fixedWidths = Array.Empty<string>();

            if (fixedPlacement == ColumnFixPlacement.Left && Context?.Columns.Count >= ColIndex)
            {
                for (int i = 0; i < ColIndex; i++)
                {
                    if (hasExpandColumn && i == Table.ExpandIconColumnIndex && IsExpandIconFixedLeft)
                    {
                        fixedWidths = fixedWidths.Append("50px");
                    }

                    var column = Context?.Columns[i];
                    if (column != null && (GetEffectiveFixed(column) != null || (column is ISelectionColumn && IsAutoFixedSelection(column))))
                    {
                        var width = column.Width ?? (column is ISelectionColumn ? "32px" : null);
                        if (width != null)
                            fixedWidths = fixedWidths.Append($"{(CssSizeLength)width}");
                    }
                }

                if (hasExpandColumn && Table.ExpandIconColumnIndex == ColIndex && IsExpandIconFixedLeft)
                {
                    fixedWidths = fixedWidths.Append("50px");
                }
            }
            else if (fixedPlacement == ColumnFixPlacement.Right)
            {
                for (int i = (Context?.Columns.Count ?? 1) - 1; i > ColIndex; i--)
                {
                    if (Context?.Columns[i] is { } rightColumn && GetEffectiveFixed(rightColumn) != null)
                    {
                        fixedWidths = fixedWidths.Append($"{(CssSizeLength)Context?.Columns[i].Width}");
                    }
                }
            }

            if (IsHeader && Table.ScrollY != null && Table.ScrollX != null && fixedPlacement == ColumnFixPlacement.Right)
            {
                fixedWidths = fixedWidths.Append($"{(CssSizeLength)Table.ScrollBarWidth}");
            }

            var fixedWidth = Table.ExpandedRowOffset.HasValue
                ? "0px"
                : fixedWidths.Length switch
                {
                    > 1 => $"calc({string.Join(" + ", fixedWidths)})",
                    1 => fixedWidths[0],
                    _ => "0px"
                };


            var columnCount = Context.Columns.Count + (hasExpandColumn ? 1 : 0);
            if (fixedPlacement == ColumnFixPlacement.Left)
            {
                cssStyleBuilder.AddStyle("inset-inline-start", fixedWidth);
                cssStyleBuilder.AddStyle("--z-offset", (2 * columnCount - logicalColumnIndex).ToString());
                cssStyleBuilder.AddStyle("--z-offset-reverse", (columnCount + logicalColumnIndex).ToString());
            }
            else if (fixedPlacement == ColumnFixPlacement.Right)
            {
                cssStyleBuilder.AddStyle("inset-inline-end", fixedWidth);
                cssStyleBuilder.AddStyle("--z-offset", ColIndex.ToString());
                cssStyleBuilder.AddStyle("--z-offset-reverse", (columnCount - ColIndex).ToString());
            }

            return cssStyleBuilder.Build().TrimEnd();
        }

        protected void ToggleTreeNode()
        {
            ToggleTreeNode(RowData);
        }

        protected void ToggleTreeNode(RowData rowData)
        {
            rowData.Expanded = !rowData.Expanded;
            Table?.OnExpandChange(rowData);
        }

        void IColumn.UpdateFixedStyle()
        {
            _fixedStyle = CalcFixedStyle();
            SetClass();
            StateHasChanged();
        }
    }
}
