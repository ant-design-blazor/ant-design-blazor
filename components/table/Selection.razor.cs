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
using OneOf;

namespace AntDesign
{
    public partial class Selection : ColumnBase, ISelectionColumn, IQuickRenderColumn
    {
        internal override bool RequiresColGroup => true;

        /// <summary>
        /// The type of input to use for the selection column (checkbox or radio)
        /// </summary>
        /// <default value="SelectionType.Checkbox"/>
        [Parameter]
        public SelectionType Type { get; set; } = SelectionType.Checkbox;

        /// <summary>
        /// Whether the selection column is disabled.
        /// </summary>
        [Parameter]
        public bool Disabled { get; set; }

        /// <summary>
        /// No use now.
        /// </summary>
        [Obsolete("Please use the RowKey of Table instead.")]
        [Parameter]
        public string Key { get; set; }

        /// <summary>
        /// Check table row precisely; parent row and children rows are not associated
        /// </summary>
        [Parameter] public bool CheckStrictly { get; set; } = true;

        /// <summary>
        /// Keep selected records when their keys are no longer present in the data source.
        /// </summary>
        [PublicApi("6.7.0")]
        [Parameter]
        public bool PreserveSelectedRowKeys { get; set; }

        /// <summary>
        /// Hide the select-all checkbox in the selection column header.
        /// </summary>
        [PublicApi("6.7.0")]
        [Parameter]
        public bool HideSelectAll { get; set; }

        /// <summary>
        /// Customize the selection column title. The fragment receives the default select-all checkbox.
        /// </summary>
        [PublicApi("6.7.0")]
        [Parameter]
        public RenderFragment ColumnTitle { get; set; }

        /// <summary>
        /// Customize the selection column title with access to the default select-all checkbox.
        /// </summary>
        [PublicApi("6.7.0")]
        [Parameter]
        public RenderFragment<RenderFragment> ColumnTitleTemplate { get; set; }

        /// <summary>
        /// Returns additional attributes for the select-all checkbox.
        /// </summary>
        [PublicApi("6.7.0")]
        [Parameter]
        public Func<IDictionary<string, object>> GetTitleCheckboxProps { get; set; }

        /// <summary>
        /// Returns additional attributes for a row selection checkbox, based on its source record.
        /// </summary>
        [Parameter]
        public Func<object, IDictionary<string, object>> GetCheckboxProps { get; set; }

        /// <summary>
        /// Runs when a row selection changes. The event includes the changed record,
        /// its new selected state, and all currently selected records. Browser-native
        /// event details are not exposed by Blazor's checkbox callback.
        /// </summary>
        [PublicApi("6.7.3")]
        [Parameter]
        public EventCallback<TableRowSelectionEventArgs> OnSelect { get; set; }

        /// <summary>Show the built-in select-all, invert, and clear actions, or provide custom selection actions.</summary>
        [PublicApi("6.7.0")]
        [Parameter]
        public OneOf<bool, IReadOnlyList<TableSelectionMenuItem>> Selections { get; set; }

        /// <summary>
        /// Customize the content of the cell.
        /// </summary>
        [Parameter]
        public virtual RenderFragment<CellData> CellRender { get; set; }

        private bool Indeterminate => IsHeader
                                   && Table.AnySelected
                                   && !Table.AllSelected;

        private IList<ISelectionColumn> _rowSelections = [];

        //private int[] _selectedIndexes;

        private bool IsHeaderDisabled => _rowSelections.Any() && _rowSelections.All(x => x.Disabled);

        public bool Selected => DataItem.Selected;

        IList<ISelectionColumn> ISelectionColumn.RowSelections => _rowSelections;

        private bool? _selected;

        private IDictionary<string, object> GetRowCheckboxProps(RowData rowData, out bool disabled)
        {
            var properties = rowData != null
                ? GetCheckboxProps?.Invoke(rowData.Record)
                : null;

            disabled = Disabled || rowData?.TableDataItem.Disabled == true;
            if (properties == null)
            {
                return null;
            }

            var attributes = new Dictionary<string, object>();
            foreach (var property in properties)
            {
                if (string.Equals(property.Key, "disabled", StringComparison.OrdinalIgnoreCase))
                {
                    disabled |= property.Value is true;
                }
                else if (!IsControlledRowCheckboxProperty(property.Key))
                {
                    attributes[property.Key] = property.Value;
                }
            }

            return attributes;
        }

        private static bool IsControlledRowCheckboxProperty(string name)
        {
            return string.Equals(name, "checked", StringComparison.OrdinalIgnoreCase)
                || string.Equals(name, nameof(Checkbox.CheckedChange), StringComparison.OrdinalIgnoreCase)
                || string.Equals(name, "onChange", StringComparison.OrdinalIgnoreCase)
                || string.Equals(name, nameof(Checkbox.Indeterminate), StringComparison.OrdinalIgnoreCase);
        }

        private RenderFragment DefaultTitleCheckbox => builder =>
        {
            var checkboxProps = GetTitleCheckboxProps?.Invoke();
            var checkboxAttributes = checkboxProps?
                .Where(item => !IsControlledTitleCheckboxProperty(item.Key))
                .ToDictionary(item => item.Key, item => item.Value);
            var disabled = checkboxProps?.FirstOrDefault(item => string.Equals(item.Key, "disabled", StringComparison.OrdinalIgnoreCase)).Value;

            builder.OpenComponent<Checkbox>(0);
            builder.AddAttribute(1, "aria-label", "Select all");
            if (checkboxAttributes != null)
            {
                builder.AddMultipleAttributes(2, checkboxAttributes);
            }
            builder.AddAttribute(3, nameof(Checkbox.Checked), Table.AllSelected);
            builder.AddAttribute(4, nameof(Checkbox.CheckedChange), EventCallback.Factory.Create<bool>(this, selected => OnHeaderCheckboxChanged(selected, checkboxProps)));
            builder.AddAttribute(5, nameof(Checkbox.Indeterminate), Indeterminate);
            builder.AddAttribute(6, nameof(Checkbox.Disabled), disabled is bool isDisabled ? isDisabled : IsHeaderDisabled);
            builder.AddAttribute(7, nameof(Checkbox.HideEmptyLabel), true);
            builder.CloseComponent();
        };

        private static bool IsControlledTitleCheckboxProperty(string name)
        {
            return string.Equals(name, "checked", StringComparison.OrdinalIgnoreCase)
                || string.Equals(name, "defaultChecked", StringComparison.OrdinalIgnoreCase)
                || string.Equals(name, nameof(Checkbox.Checked), StringComparison.OrdinalIgnoreCase)
                || string.Equals(name, nameof(Checkbox.CheckedChange), StringComparison.OrdinalIgnoreCase)
                || string.Equals(name, "onChange", StringComparison.OrdinalIgnoreCase);
        }

        private async Task OnHeaderCheckboxChanged(bool selected, IDictionary<string, object> checkboxProps)
        {
            OnCheckedChange(selected);
            Table.Refresh();

            var changeHandler = checkboxProps?.FirstOrDefault(item =>
                string.Equals(item.Key, "onChange", StringComparison.OrdinalIgnoreCase)
                || string.Equals(item.Key, nameof(Checkbox.CheckedChange), StringComparison.OrdinalIgnoreCase)).Value;

            switch (changeHandler)
            {
                case EventCallback<bool> callback when callback.HasDelegate:
                    await callback.InvokeAsync(selected);
                    break;
                case Action<bool> callback:
                    callback(selected);
                    break;
                case Func<bool, Task> callback:
                    await callback(selected);
                    break;
            }
        }

        private RenderFragment HeaderTitleContent => builder =>
        {
            if (ColumnTitleTemplate != null)
            {
                builder.AddContent(0, ColumnTitleTemplate(DefaultTitleCheckbox));
            }
            else if (ColumnTitle != null)
            {
                builder.AddContent(0, ColumnTitle);
            }
            else if (!HideSelectAll && Type == SelectionType.Checkbox)
            {
                builder.OpenElement(1, "div");
                builder.AddAttribute(2, "class", "ant-table-selection");
                builder.AddContent(3, DefaultTitleCheckbox);
                if (HasSelectionMenu)
                {
                    builder.OpenElement(4, "div");
                    builder.AddAttribute(5, "class", "ant-table-selection-extra");
                    builder.OpenComponent<Dropdown>(6);
                    builder.AddAttribute(7, nameof(Dropdown.Trigger), new[] { Trigger.Click, Trigger.Hover });
                    builder.AddAttribute(8, nameof(Dropdown.Menu), GetSelectionsMenu());
                    builder.AddAttribute(9, nameof(Dropdown.ChildContent), (RenderFragment)(contentBuilder =>
                    {
                        contentBuilder.OpenElement(0, "span");
                        contentBuilder.AddAttribute(1, "role", "button");
                        contentBuilder.AddAttribute(2, "tabindex", "0");
                        contentBuilder.AddAttribute(3, "aria-label", "Selection menu");
                        contentBuilder.AddAttribute(4, "aria-haspopup", "menu");
                        contentBuilder.OpenComponent<Icon>(5);
                        contentBuilder.AddAttribute(6, nameof(Icon.Type), "down");
                        contentBuilder.CloseComponent();
                        contentBuilder.CloseElement();
                    }));
                    builder.CloseComponent();
                    builder.CloseElement();
                }
                builder.CloseElement();
            }
        };

        private bool HasSelectionMenu => Selections.Match(
            showDefaults => showDefaults,
            items => items != null && items.Count > 0);

        private DropdownMenuOptions GetSelectionsMenu()
        {
            var items = Selections.Match(
                showDefaults => showDefaults
                    ? new[]
                    {
                        new DropdownMenuItem { Key = DefaultSelectAllKey, Label = Table.Locale.SelectionAll },
                        new DropdownMenuItem { Key = DefaultSelectInvertKey, Label = Table.Locale.SelectInvert },
                        new DropdownMenuItem { Key = DefaultSelectNoneKey, Label = Table.Locale.SelectNone },
                    }
                    : Array.Empty<DropdownMenuItem>(),
                selections => selections?
                .Select((item, index) => new { item, index })
                .Where(entry => entry.item != null)
                .Select(entry => new DropdownMenuItem
                {
                    Key = string.IsNullOrEmpty(entry.item.Key) ? entry.index.ToString() : entry.item.Key,
                    Label = entry.item.Text,
                })
                .ToArray() ?? Array.Empty<DropdownMenuItem>());

            return new DropdownMenuOptions
            {
                Selectable = false,
                Items = items,
                OnClick = EventCallback.Factory.Create<DropdownMenuClickInfo>(this, OnSelectionMenuItemClick),
            };
        }

        private async Task OnSelectionMenuItemClick(DropdownMenuClickInfo clickInfo)
        {
            if (Selections.IsT0 && Selections.AsT0)
            {
                switch (clickInfo.Key)
                {
                    case DefaultSelectAllKey:
                    case DefaultSelectInvertKey:
                    case DefaultSelectNoneKey:
                        Table.ApplySelectionPreset(clickInfo.Key, IsRecordSelectionDisabled);
                        return;
                }
            }

            TableSelectionMenuItem item = null;
            if (Selections.IsT1 && Selections.AsT1 != null)
            {
                for (var index = 0; index < Selections.AsT1.Count; index++)
                {
                    var candidate = Selections.AsT1[index];
                    var key = string.IsNullOrEmpty(candidate.Key) ? index.ToString() : candidate.Key;
                    if (string.Equals(key, clickInfo.Key, StringComparison.Ordinal))
                    {
                        item = candidate;
                        break;
                    }
                }
            }

            if (item?.OnSelect != null)
            {
                var currentPageKeys = Table.GetCurrentPageSelectionKeys(rowData => IsRecordSelectionDisabled(rowData.Record));
                await item.OnSelect(currentPageKeys);
            }
        }

        private bool IsRecordSelectionDisabled(object record)
        {
            if (Disabled)
            {
                return true;
            }

            var properties = record != null ? GetCheckboxProps?.Invoke(record) : null;
            return properties?.Any(property =>
                string.Equals(property.Key, "disabled", StringComparison.OrdinalIgnoreCase)
                && property.Value is true) == true;
        }

        private const string DefaultSelectAllKey = "__selection_all";
        private const string DefaultSelectInvertKey = "__selection_invert";
        private const string DefaultSelectNoneKey = "__selection_none";

        private async Task OnCheckedChange(bool selected)
        {
            if (IsHeader)
            {
                if (selected)
                {
                    Table.SelectAll();
                }
                else
                {
                    Table.UnselectAll();
                }
            }
            else if (IsBody)
            {
                if (Type == SelectionType.Radio)
                {
                    Table.SetSelection(this);
                }
                else
                {
                    RowData.SetSelected(selected, CheckStrictly);
                }

                await NotifyRowSelectionChanged(RowData, selected);
            }
        }

        private Task NotifyRowSelectionChanged(RowData rowData, bool selected)
        {
            if (!OnSelect.HasDelegate || rowData?.Record == null)
            {
                return Task.CompletedTask;
            }

            return OnSelect.InvokeAsync(new TableRowSelectionEventArgs(rowData.Record, selected, Table.GetSelectedRows()));
        }

        private async Task OnQuickRowCheckedChange(RowData rowData, bool selected)
        {
            rowData.SetSelected(selected, CheckStrictly);
            Table.Refresh();
            await NotifyRowSelectionChanged(rowData, selected);
        }

        void IQuickRenderColumn.RenderQuickBody(RenderTreeBuilder builder, RowData rowData)
        {
            if (Hidden || RowSpan == 0 || ColSpan == 0)
            {
                return;
            }

            var cellData = new CellData(rowData);
            builder.OpenElement(0, "td");
            builder.AddMultipleAttributes(1, GetAdditionalAttributes(null));
            builder.AddAttribute(2, "class", Table.GetSemanticClass("body.cell", $"{ClassMapper.Class} ant-table-selection-column"));
            builder.AddAttribute(3, "style", Table.GetSemanticStyle("body.cell", $"{QuickFixedStyle} {Style}"));
            builder.AddAttribute(4, "rowspan", RowSpan > 1 ? RowSpan : null);
            builder.AddAttribute(5, "colspan", ColSpan > 1 ? ColSpan : null);
            if (CellRender != null)
            {
                builder.AddContent(6, CellRender(cellData));
            }
            else if (ChildContent != null)
            {
                builder.AddContent(6, ChildContent);
            }
            else if (Type == SelectionType.Checkbox)
            {
                var checkboxProps = GetRowCheckboxProps(rowData, out var disabled);
                builder.OpenComponent<Checkbox>(7);
                builder.AddAttribute(8, "aria-label", rowData.Selected ? $"Row {rowData.RowIndex} selected" : $"Select row {rowData.RowIndex}");
                if (checkboxProps != null)
                {
                    builder.AddMultipleAttributes(9, checkboxProps);
                }
                builder.AddAttribute(10, nameof(Checkbox.Checked), rowData.Selected);
                builder.AddAttribute(11, nameof(Checkbox.Disabled), disabled);
                builder.AddAttribute(12, nameof(Checkbox.CheckedChange), EventCallback.Factory.Create<bool>(this, selected => OnQuickRowCheckedChange(rowData, selected)));
                builder.AddAttribute(13, nameof(Checkbox.HideEmptyLabel), true);
                builder.CloseComponent();
            }
            else if (Type == SelectionType.Radio)
            {
                builder.OpenComponent<Radio<bool>>(7);
                builder.AddAttribute(8, nameof(Radio<bool>.Checked), rowData.Selected);
                builder.AddAttribute(9, nameof(Radio<bool>.Disabled), Disabled || rowData.TableDataItem.Disabled);
                builder.AddAttribute(10, nameof(Radio<bool>.CheckedChanged), EventCallback.Factory.Create<bool>(this, async selected =>
                {
                    if (selected)
                    {
                        Table.SetSelection(this, rowData);
                        Table.Refresh();
                        await NotifyRowSelectionChanged(rowData, true);
                    }
                }));
                builder.CloseComponent();
            }
            builder.CloseElement();
        }

        void IQuickRenderColumn.RenderQuickHeader(RenderTreeBuilder builder)
        {
            var initialize = !QuickHeaderInitialized;
            InitializeQuickHeader();
            if (initialize)
            {
                Context.HeaderColumnInitialized(this);
                Table.Selection = this;
            }
            if (Hidden || HeaderColSpan == 0)
            {
                return;
            }
            builder.OpenElement(0, "th");
            builder.AddMultipleAttributes(1, AdditionalAttributes);
            builder.AddAttribute(2, "class", $"{ClassMapper.Class} ant-table-selection-column");
            builder.AddAttribute(3, "style", $"{FixedStyle} {HeaderStyle}");
            builder.SetKey(Key);
            builder.AddAttribute(4, "colspan", HeaderColSpan);
            builder.AddContent(5, HeaderTitleContent);
            builder.CloseElement();
        }

        void IQuickRenderColumn.RenderQuickColGroup(RenderTreeBuilder builder)
        {
            Context?.AddColGroup(this);
            if (Hidden)
            {
                return;
            }
            builder.OpenElement(0, "col");
            builder.AddAttribute(1, "class", "ant-table-selection-col");
            if (Width != null)
            {
                builder.AddAttribute(2, "style", $"width: {(CssSizeLength)Width}; min-width: {(CssSizeLength)Width};");
            }
            builder.CloseElement();
        }

        protected override void OnInitialized()
        {
            base.OnInitialized();

            if (Table == null)
            {
                return;
            }

            if (IsHeader)
            {
                Table.Selection = this;
                Context.HeaderColumnInitialized(this);
            }
            else if (IsBody)
            {
                Table?.Selection?.RowSelections.Add(this);
                DataItem.Disabled = Disabled;
            }
        }

        protected override void OnParametersSet()
        {
            base.OnParametersSet();

            if (IsBody && DataItem != null)
            {
                DataItem.Disabled = Disabled;
            }

            // Ant Design fixes the selection column to the left when a
            // following data column is fixed to the left. Keep the selection
            // column in the fixed-column offset chain as well.
            if (!Fixed.HasValue && Context?.Columns.Any(column =>
                    !ReferenceEquals(column, this)
                    && column.ColIndex > ColIndex
                    && column.Fixed == ColumnFixPlacement.Left) == true)
            {
                Fixed = ColumnFixPlacement.Left;
                ((IColumn)this).UpdateFixedStyle();
            }
        }

        // fixed https://github.com/ant-design-blazor/ant-design-blazor/issues/4320
        void ISelectionColumn.ResetSelected()
        {
            _selected = null;
        }

        // fixed https://github.com/ant-design-blazor/ant-design-blazor/issues/3312
        // fixed https://github.com/ant-design-blazor/ant-design-blazor/issues/3417
        private void HandleSelected()
        {
            // avoid check the disabled one but allow default checked
            if (Disabled && _selected.HasValue)
            {
                DataItem.SetSelected(_selected.Value);
            }

            _selected = DataItem.Selected;
        }

        void ISelectionColumn.OnDataSourceChange()
        {
            _rowSelections.ForEach(x => x.ResetSelected());
        }

        void ISelectionColumn.StateHasChanged()
        {
            if (IsHeader && Type == SelectionType.Checkbox)
            {
                StateHasChanged();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (!IsHeader)
            {
                if (Table?.Selection?.Type == SelectionType.Radio && Table.ServerSide != true && RowData != null)
                {
                    Table.UnSelectSelection(this);
                }
                Table?.Selection?.RowSelections?.Remove(this);
            }

            base.Dispose(disposing);
        }
    }
}
