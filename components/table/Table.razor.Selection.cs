// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AntDesign.TableModels;
using Microsoft.AspNetCore.Components;

namespace AntDesign
{
    public partial class Table<TItem> : ITable
    {
        IReadOnlyList<object> ITable.GetSelectedRows() => _selectedRows.Cast<object>().ToArray();

        IReadOnlyList<string> ITable.GetCurrentPageSelectionKeys(Func<RowData, bool> isDisabled)
        {
            var visited = new HashSet<RowData>();
            return _rootRowDataCache.Values
                .SelectMany(row => EnumerateRows(row, visited))
                .Where(row => !row.IsGrouping && !string.IsNullOrEmpty(row.DataKey) && !(isDisabled?.Invoke(row) ?? false))
                .Select(row => row.DataKey)
                .Distinct(StringComparer.Ordinal)
                .ToArray();
        }

        void ITable.ApplySelectionPreset(string action, Func<object, bool> isDisabled)
        {
            var selectionDataSource = _currentQueryModel == null || ServerSide
                ? _dataSource
                : _currentQueryModel.ExecuteQuery(_dataSource.AsQueryable()).ToArray();
            var allRecords = EnumerateSelectionRecords(selectionDataSource, new HashSet<string>(StringComparer.Ordinal)).ToArray();
            var allRecordsByKey = allRecords.ToDictionary(GetSelectionKey, StringComparer.Ordinal);
            var selectedKeys = _selectedRows.Select(GetSelectionKey).ToHashSet(StringComparer.Ordinal);
            HashSet<string> nextKeys;

            switch (action)
            {
                case "__selection_all":
                    nextKeys = allRecords
                        .Where(record => !(isDisabled?.Invoke(record) ?? false) || selectedKeys.Contains(GetSelectionKey(record)))
                        .Select(GetSelectionKey)
                        .ToHashSet(StringComparer.Ordinal);
                    if (_selection?.PreserveSelectedRowKeys == true)
                    {
                        nextKeys.UnionWith(selectedKeys.Except(allRecordsByKey.Keys));
                    }
                    break;
                case "__selection_invert":
                    nextKeys = new HashSet<string>(selectedKeys, StringComparer.Ordinal);
                    var visited = new HashSet<RowData>();
                    foreach (var row in _rootRowDataCache.Values.SelectMany(row => EnumerateRows(row, visited)))
                    {
                        if (row.IsGrouping || string.IsNullOrEmpty(row.DataKey) || (isDisabled?.Invoke(row.Record) ?? false))
                        {
                            continue;
                        }

                        if (!nextKeys.Add(row.DataKey))
                        {
                            nextKeys.Remove(row.DataKey);
                        }
                    }
                    break;
                case "__selection_none":
                    nextKeys = allRecords
                        .Where(record => selectedKeys.Contains(GetSelectionKey(record)) && (isDisabled?.Invoke(record) ?? false))
                        .Select(GetSelectionKey)
                        .ToHashSet(StringComparer.Ordinal);
                    if (_selection?.PreserveSelectedRowKeys == true)
                    {
                        foreach (var selected in _selectedRows.Where(record => !allRecordsByKey.ContainsKey(GetSelectionKey(record)) && (isDisabled?.Invoke(record) ?? false)))
                        {
                            nextKeys.Add(GetSelectionKey(selected));
                        }
                    }
                    break;
                default:
                    return;
            }

            var nextSelection = allRecords
                .Where(record => nextKeys.Contains(GetSelectionKey(record)))
                .ToList();
            if (_selection?.PreserveSelectedRowKeys == true)
            {
                nextSelection.AddRange(_selectedRows.Where(record => !allRecordsByKey.ContainsKey(GetSelectionKey(record)) && nextKeys.Contains(GetSelectionKey(record))));
            }

            UpdateSelection(nextSelection);
            SelectionChanged();
        }

        private IEnumerable<TItem> EnumerateSelectionRecords(IEnumerable<TItem> records, HashSet<string> visited)
        {
            foreach (var record in records ?? Enumerable.Empty<TItem>())
            {
                if (record is null)
                {
                    continue;
                }

                var key = GetSelectionKey(record);
                if (!visited.Add(key))
                {
                    continue;
                }

                yield return record;

                var children = GetTreeChildren(record);
                if (children != null)
                {
                    foreach (var child in EnumerateSelectionRecords(children, visited))
                    {
                        yield return child;
                    }
                }
            }
        }

        private string GetSelectionKey(TItem record)
        {
            var hashCode = GetHashCode(record);
            return RowKey?.Invoke(record)?.ToString() ?? hashCode.ToString();
        }

        private IEnumerable<TItem> _outerSelectedRows;

        /// <summary>
        /// Rows that are selected across pages
        /// </summary>
        [Parameter]
        public IEnumerable<TItem> SelectedRows
        {
            get => _selectedRows;
            set
            {
                _selectedRowsParameterSupplied = true;
                _outerSelectedRows = value ?? [];
            }
        }

        private bool _selectedRowsParameterSupplied;

        /// <summary>
        /// Callback executed when the selected rows change
        /// </summary>
        [Parameter]
        public EventCallback<IEnumerable<TItem>> SelectedRowsChanged { get; set; }

        /// <summary>
        /// Callback executed when the SelectAll button is clicked. <br/>
        /// This is useful for selecting all rows when the table is virtualized or not only shown on current page.
        /// <para>
        /// The argument is true when selecting all rows, false when unselecting all rows.
        /// </para>
        /// </summary>
        [Parameter]
        public EventCallback<bool> OnSelectAll { get; set; }

        private ISelectionColumn _selection;
        private readonly HashSet<TItem> _selectedRows;
        private bool _preventRowDataTriggerSelectedRowsChanged;

        internal void DataItemSelectedChanged(TableDataItem<TItem> dataItem, bool selected)
        {
            if (selected)
            {
                _selectedRows.Add(dataItem.Data);
            }
            else
            {
                _selectedRows.Remove(dataItem.Data);
            }

            SelectionChanged();
            _selection?.StateHasChanged();
        }

        ISelectionColumn ITable.Selection
        {
            get => _selection;
            set => _selection = value;
        }

        bool ITable.AllSelected => _selectedRows.Any() && _dataSourceCache.Values.All(x => x.Disabled || x.Selected);

        bool ITable.AnySelected => _dataSourceCache.Values.Any(x => !x.Disabled && x.Selected);

        /// <summary>
        /// Select all rows of current page
        /// </summary>
        public void SelectAll()
        {
            _preventRowDataTriggerSelectedRowsChanged = true;

            if (OnSelectAll.HasDelegate)
            {
                OnSelectAll.InvokeAsync(true);
            }

            foreach (var select in _rootRowDataCache.Values)
            {
                if (select.DataItem.Disabled)
                    continue;

                select.SetSelected(true, _selection.CheckStrictly);
            }

            _preventRowDataTriggerSelectedRowsChanged = false;

            _selection?.StateHasChanged();
            SelectionChanged();
        }

        /// <summary>
        /// Unselect all rows of current page
        /// </summary>
        public void UnselectAll()
        {
            _preventRowDataTriggerSelectedRowsChanged = true;

            if (OnSelectAll.HasDelegate)
            {
                OnSelectAll.InvokeAsync(false);
            }

            foreach (var select in _rootRowDataCache.Values)
            {
                if (select.DataItem.Disabled)
                    continue;

                select.SetSelected(false, _selection.CheckStrictly);
            }

            _preventRowDataTriggerSelectedRowsChanged = false;

            _selection?.StateHasChanged();
            SelectionChanged();
        }

        /// <summary>
        /// Please use <see cref="SetSelection(IEnumerable{TItem})"/> instead if possible,
        /// as this method won't correctly select items from invisible rows when virtualization is enabled.
        /// </summary>
        public void SetSelection(ICollection<string> keys)
        {
            _preventRowDataTriggerSelectedRowsChanged = true;

            ClearSelectedRows();
            if (keys?.Count > 0)
            {
                _selection?.RowSelections.ForEach(x => x.RowData.SetSelected(keys.Contains(x.Key), x.CheckStrictly));
            }

            _preventRowDataTriggerSelectedRowsChanged = false;
            _selection?.StateHasChanged();
            SelectionChanged();
        }

        // Only select the given row (for radio selection)
        void ITable.SetSelection(ISelectionColumn selectItem)
        {
            _preventRowDataTriggerSelectedRowsChanged = true;

            ClearSelectedRows();
            selectItem.RowData.SetSelected(true, selectItem.Type == SelectionType.Radio || selectItem.CheckStrictly);

            _preventRowDataTriggerSelectedRowsChanged = false;

            _selection?.StateHasChanged();
            SelectionChanged();
        }

        void ITable.SetSelection(ISelectionColumn selectItem, RowData rowData)
        {
            _preventRowDataTriggerSelectedRowsChanged = true;

            ClearSelectedRows();
            rowData.SetSelected(true, selectItem.Type == SelectionType.Radio || selectItem.CheckStrictly);

            _preventRowDataTriggerSelectedRowsChanged = false;

            _selection?.StateHasChanged();
            SelectionChanged();
        }

        void ITable.UnSelectSelection(ISelectionColumn selectItem)
        {
            _preventRowDataTriggerSelectedRowsChanged = true;

            ClearSelectedRows();
            selectItem.RowData.SetSelected(false, selectItem.Type == SelectionType.Radio || selectItem.CheckStrictly);

            _preventRowDataTriggerSelectedRowsChanged = false;

            _selection?.StateHasChanged();
            SelectionChanged();
        }

        private void SelectItem(TItem item)
        {
            _preventRowDataTriggerSelectedRowsChanged = true;

            _selectedRows.Add(item);
            if (_dataSourceCache.TryGetValue(GetHashCode(item), out var rowData))
            {
                rowData.SetSelected(true);
            }

            _preventRowDataTriggerSelectedRowsChanged = false;
        }

        /// <summary>
        /// Scroll the item into view
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public async Task ScrollItemIntoView(TItem item)
        {
            if (_rootRowDataCache.TryGetValue(GetHashCode(item), out var rowData))
            {
                await JsInvokeAsync(JSInteropConstants.ScrollTo, rowData.RowElementRef);
            }
        }


        /// <summary>
        /// Set all selected items
        /// </summary>
        /// <param name="items"></param>
        public void SetSelection(IEnumerable<TItem> items)
        {
            UpdateSelection(items);
            SelectionChanged();
        }

        private void UpdateSelection(IEnumerable<TItem> items)
        {
            if (items.SequenceEqual(_selectedRows, this))
                return;

            if (items is not null and not IReadOnlyCollection<TItem>)
                // Ensure that the given enumerable doesn't change when we clear the current collection
                // (which would happen when the given enumerable is based on _selectedRows with linq methods)
                items = items.ToArray();

            _preventRowDataTriggerSelectedRowsChanged = true;

            ClearAllSelectedRows();
            items?.ForEach(SelectItem);

            _preventRowDataTriggerSelectedRowsChanged = false;

            _selection?.StateHasChanged();
        }

        /// <summary>
        /// Select one item
        /// </summary>
        /// <param name="item"></param>
        public void SetSelection(TItem item)
        {
            _preventRowDataTriggerSelectedRowsChanged = true;

            ClearSelectedRows();
            if (item != null)
            {
                SelectItem(item);
            }
            _preventRowDataTriggerSelectedRowsChanged = false;

            _selection?.StateHasChanged();
            SelectionChanged();
        }

        /// <summary>
        /// clear current pages' selected rows
        /// </summary>
        private void ClearSelectedRows()
        {
            foreach (TableDataItem<TItem> dataItem in _dataSourceCache.Values)
            {
                dataItem.SetSelected(false);
                _selectedRows.Remove(dataItem.Data);
            }
        }

        private void ClearAllSelectedRows()
        {
            foreach (TableDataItem<TItem> dataItem in _dataSourceCache.Values)
            {
                dataItem.SetSelected(false);
            }
            _selectedRows.Clear();
        }

        private void SelectionChanged()
        {
            if (SelectedRowsChanged.HasDelegate && !_preventRowDataTriggerSelectedRowsChanged)
            {
                _outerSelectedRows = _selectedRows;
                SelectedRowsChanged.InvokeAsync(_selectedRows);
            }
        }

        private void RemoveMissingSelectedRows()
        {
            if (ServerSide || _selectedRowsParameterSupplied || _selection?.PreserveSelectedRowKeys == true)
            {
                return;
            }

            var availableKeys = GetShowItemsIncludeChildren(_dataSource)
                .Select(GetHashCode)
                .ToHashSet();
            var removed = _selectedRows
                .Where(row => !availableKeys.Contains(GetHashCode(row)))
                .ToArray();

            if (removed.Length == 0)
            {
                return;
            }

            foreach (var row in removed)
            {
                _selectedRows.Remove(row);
            }

            SelectionChanged();
        }
    }
}
