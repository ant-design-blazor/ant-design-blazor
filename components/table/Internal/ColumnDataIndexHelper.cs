// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using AntDesign.Core.Helpers.MemberPath;
using AntDesign.TableModels;

namespace AntDesign.Internal
{
        internal static class ColumnDataIndexHelper<TProp>
    {
        private static readonly ConcurrentDictionary<ColumnCacheKey, ColumnCacheItem> _dataIndexCache = new();

        internal static ColumnCacheItem GetDataIndexConfig(Column<TProp> column)
        {
            if (column == null)
            {
                throw new ArgumentNullException(nameof(column));
            }

            var cacheKey = ColumnCacheKey.Create(column);
            return _dataIndexCache.GetOrAdd(cacheKey, CreateDataIndexConfig);
        }

        private static ColumnCacheItem CreateDataIndexConfig(ColumnCacheKey key)
        {
            var (itemType, propType, dataIndex) = key;

            if (!PathAccessorRegistry.TryGetExpression(itemType, dataIndex, propType, out var getFieldExpression))
            {
                getFieldExpression = PathHelper.GetLambda(dataIndex, itemType, itemType, propType, true);
            }

            Func<RowData, TProp> getValue;
            if (PathAccessorRegistry.TryGet(itemType, dataIndex, out var registeredGetter))
            {
                getValue = rowData => rowData == null
                    ? default
                    : (TProp)registeredGetter(rowData.TableDataItem?.UntypedData);
            }
            else
            {
                var itemGetter = (Func<object, TProp>)PathHelper.GetDelegate(dataIndex, itemType, typeof(object), propType, true);
                getValue = rowData => rowData == null ? default : itemGetter(rowData.TableDataItem?.UntypedData);
            }

            return new ColumnCacheItem(getValue, getFieldExpression);
        }

        internal readonly struct ColumnCacheKey
        {
#if NETCOREAPP3_1_OR_GREATER
            [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)]
#endif
            internal readonly Type ItemType;

            internal readonly Type PropType;

            internal readonly string DataIndex;

            internal static ColumnCacheKey Create(Column<TProp> column)
            {
                return new(column.ItemType, typeof(TProp), column.DataIndex);
            }

            internal ColumnCacheKey(
#if NETCOREAPP3_1_OR_GREATER
                [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)]
#endif
                Type itemType, Type propType, string dataIndex)
            {
                ItemType = itemType;
                PropType = propType;
                DataIndex = dataIndex;
            }

            internal void Deconstruct(
#if NETCOREAPP3_1_OR_GREATER
                [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)]
#endif
                out Type itemType, out Type propType, out string dataIndex)
            {
                itemType = ItemType;
                propType = PropType;
                dataIndex = DataIndex;
            }
        }

        internal readonly struct ColumnCacheItem
        {
            internal readonly Func<RowData, TProp> GetValue;

            internal readonly LambdaExpression GetFieldExpression;

            internal ColumnCacheItem(Func<RowData, TProp> getValue, LambdaExpression getFieldExpression)
            {
                GetValue = getValue;
                GetFieldExpression = getFieldExpression;
            }

            internal void Deconstruct(out Func<RowData, TProp> getValue, out LambdaExpression getFieldExpression)
            {
                getValue = GetValue;
                getFieldExpression = GetFieldExpression;
            }
        }
    }
}
