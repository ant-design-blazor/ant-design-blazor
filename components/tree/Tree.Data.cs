// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using Microsoft.AspNetCore.Components;

namespace AntDesign
{
    public partial class Tree<TItem>
    {
        /// <summary>
        /// Render only the visible portion of a data-bound tree (.NET 5 or later).
        /// Use uniform row heights and a scrollable container.
        /// </summary>
        [Parameter]
        public bool EnableVirtualization { get; set; }

        private Dictionary<(long Parent, TItem Item), TreeNode<TItem>> _dataNodes = new();
        private bool _syncing;

        internal void RefreshDataNodes()
        {
            if (!_syncing)
                StateHasChanged();
        }

        // Keep the complete hierarchy for selection, search and checkbox propagation,
        // independent of which rows Blazor has mounted.
        private void SyncDataNodes()
        {
            var next = new Dictionary<(long Parent, TItem Item), TreeNode<TItem>>(_dataNodes.Count);
            var added = false;
            _syncing = true;
            try
            {
                ChildNodes.Clear();
                _allNodes.Clear();
                if (DataSource != null)
                    AddItems(DataSource, null);

                if (added || next.Count != _dataNodes.Count)
                {
                    NotifyNodesChanged();
                    if (!string.IsNullOrWhiteSpace(SearchValue))
                        _searchChanged = true;
                }
                _dataNodes = next;
            }
            finally
            {
                _syncing = false;
            }

            void AddItems(IEnumerable<TItem> items, TreeNode<TItem> parent)
            {
                foreach (var item in items)
                {
                    var key = (parent?.NodeId ?? 0, item);
                    var isNew = !_dataNodes.TryGetValue(key, out var node);
                    if (isNew)
                    {
                        added = true;
                        node = new TreeNode<TItem>(this, parent, item);
                    }
                    else
                    {
                        node.UpdateDataItem(item);
                    }

                    next.Add(key, node);
                    (parent?.ChildNodes ?? ChildNodes).Add(node);
                    _allNodes.Add(node);
                    if (isNew)
                        node.InitializeState();

                    var children = ChildrenExpression?.Invoke(node);
                    if (children != null)
                        AddItems(children, node);
                    node.UpdateLeaf();
                }
            }
        }

        private IEnumerable<TreeNode<TItem>> GetVisibleNodes()
        {
            var pending = new Stack<TreeNode<TItem>>();
            PushChildren(ChildNodes);
            while (pending.Count > 0)
            {
                var node = pending.Pop();
                if (node.Hidden) continue;
                yield return node;
                if (node.Expanded)
                    PushChildren(node.ChildNodes);
            }

            void PushChildren(List<TreeNode<TItem>> children)
            {
                for (var i = children.Count - 1; i >= 0; i--)
                    pending.Push(children[i]);
            }
        }
    }
}
