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
    public partial class ColumnBase : AntDomComponentBase, IColumn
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

        [CascadingParameter(Name = "IsInitialize")]
        public bool IsInitialize { get; set; }

        [CascadingParameter(Name = "IsHeader")]
        public bool IsHeader { get; set; }

        [CascadingParameter(Name = "IsColGroup")]
        public bool IsColGroup { get; set; }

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
        public bool Ellipsis { get; set; }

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
        /// Alignment for column contents
        /// </summary>
        [Parameter]
        public ColumnAlign Align
        {
            get => _align;
            set
            {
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

        protected bool RowExpandable => Table.RowExpandable(RowData);

        private string _fixedStyle;

        private bool _quickHeaderInitialized;

        protected bool QuickHeaderInitialized => _quickHeaderInitialized;

        private ColumnAlign _align = ColumnAlign.Left;

        protected string FixedStyle => _fixedStyle;

        // Quick rendering reuses each registered column instance for both the
        // header and body. InitializeQuickHeader leaves IsHeader set on that
        // instance, so calculate body sticky offsets explicitly without the
        // extra scrollbar gutter that only belongs to the fixed header.
        protected string QuickFixedStyle => CalcFixedStyle(isHeader: false);

        private int ActualColumnSpan => IsHeader ? HeaderColSpan : ColSpan;

        private int ColEndIndex => ColIndex + ActualColumnSpan;

        protected bool ShouldShowEllipsis => Ellipsis || EllipsisShowTitle.HasValue;

        private bool IsFixRight => Context.Columns.Any(x => x.Fixed == ColumnFixPlacement.Right && x.ColIndex >= ColIndex && x.ColIndex < ColEndIndex);

        private bool IsFixLeft => Context.Columns.Any(x => x.Fixed == ColumnFixPlacement.Left && x.ColIndex >= ColIndex && x.ColIndex < ColEndIndex);

        private void SetClass()
        {
            ClassMapper
                .Add("ant-table-cell")
                .If("ant-table-cell-fix-right", () => IsFixRight)
                .If("ant-table-cell-fix-left", () => IsFixLeft)
                .If($"ant-table-cell-fix-right-first", () => Context?.Columns.FirstOrDefault(x => x.Fixed == ColumnFixPlacement.Right) is var column && column?.ColIndex >= ColIndex && column?.ColIndex < ColEndIndex)
                .If($"ant-table-cell-fix-left-last", () => Context?.Columns.LastOrDefault(x => x.Fixed == ColumnFixPlacement.Left) is var column && column?.ColIndex >= ColIndex && column?.ColIndex < ColEndIndex)
                .If($"ant-table-cell-with-append", () => IsBody && Table.TreeMode && Table.TreeExpandIconColumnIndex >= ColIndex && Table.TreeExpandIconColumnIndex < ColEndIndex)
                .If($"ant-table-cell-ellipsis", () => ShouldShowEllipsis)
                .If("ant-table-cell-fix-sticky", () => Table.IsSticky && (IsFixRight || IsFixLeft))
                ;
        }

        protected override void OnInitialized()
        {
            base.OnInitialized();

            // Render Pipeline: Initialize -> ColGroup -> Header ...
            if (IsInitialize && !IsSummary)
            {
                if (Table?.RebuildColumns(true) ?? false)
                {
                    return;
                }

                Context?.AddColumn(this);

                if (Fixed == ColumnFixPlacement.Left)
                {
                    Table?.HasFixLeft();
                }
                else if (Fixed == ColumnFixPlacement.Right)
                {
                    Table?.HasFixRight();
                }

                if (ShouldShowEllipsis)
                {
                    Table?.TableLayoutIsFixed();
                }
            }
            else if (IsSummary)
            {
                // Summary cells render outside the normal table column pipeline.
                // Registering them as columns corrupts column indexes and spans.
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
        }

        protected override void OnParametersSet()
        {
            base.OnParametersSet();

            // ColumnRegistrationHost starts a fresh registration pass whenever
            // the column definition fragment changes. Re-register existing
            // component instances as they receive their updated parameters so
            // removed and reordered dynamic columns are reflected in Quick mode.
            if (IsInitialize && !IsSummary)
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

            builder.OpenElement(2, "col");
            if (Width != null)
            {
                builder.AddAttribute(3, "style", $"width: {(CssSizeLength)Width}; min-width: {(CssSizeLength)Width};");
            }
            builder.CloseElement();
        }

        protected override void Dispose(bool disposing)
        {
            Context?.RemoveColumn(this);
            if (IsInitialize && !IsSummary)
            {
                Table?.RebuildColumns(false);
            }
            base.Dispose(disposing);
        }

        private string CalcFixedStyle(bool? isHeader = null)
        {
            CssStyleBuilder cssStyleBuilder = new CssStyleBuilder();
            if (Align != ColumnAlign.Left)
            {
                string alignment = Align switch
                {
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

            Fixed ??= Context.Columns.FirstOrDefault(x => x.Fixed != null && x.ColIndex >= ColIndex && x.ColIndex < ColEndIndex)?.Fixed;
            if (!Fixed.HasValue)
            {
                return cssStyleBuilder.Build();
            }

            var renderAsHeader = isHeader ?? IsHeader;
            var fixedWidths = Array.Empty<string>();

            if (Fixed == ColumnFixPlacement.Left && Context?.Columns.Count >= ColIndex)
            {
                for (int i = 0; i < ColIndex; i++)
                {
                    if (Context?.Columns[i].Fixed != null)
                    {
                        fixedWidths = fixedWidths.Append($"{(CssSizeLength)Context?.Columns[i].Width}");
                    }
                }
            }
            else if (Fixed == ColumnFixPlacement.Right)
            {
                var lastColumn = renderAsHeader ? Math.Max(ColIndex, ColEndIndex - 1) : ColIndex;
                for (int i = (Context?.Columns.Count ?? 1) - 1; i > lastColumn; i--)
                {
                    if (Context?.Columns[i].Fixed != null)
                    {
                        fixedWidths = fixedWidths.Append($"{(CssSizeLength)Context?.Columns[i].Width}");
                    }
                }
            }

            if (renderAsHeader && Table.ScrollY != null && Table.ScrollX != null && Fixed == ColumnFixPlacement.Right)
            {
                fixedWidths = fixedWidths.Append($"{(CssSizeLength)Table.ScrollBarWidth}");
            }

            var fixedWidth = fixedWidths.Length switch
            {
                > 1 => $"calc({string.Join(" + ", fixedWidths)})",
                1 => fixedWidths[0],
                _ => "0px"
            };


            cssStyleBuilder.AddStyle("position", "sticky");

            if (Fixed == ColumnFixPlacement.Left)
                cssStyleBuilder.AddStyle("left", fixedWidth);
            else if (Fixed == ColumnFixPlacement.Right)
                cssStyleBuilder.AddStyle("right", fixedWidth);

            return cssStyleBuilder.Build();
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
            if (_quickHeaderInitialized)
            {
                Table?.Refresh();
            }
            else
            {
                StateHasChanged();
            }
        }
    }
}
