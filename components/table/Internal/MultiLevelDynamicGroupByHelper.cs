// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using AntDesign.TableModels;

namespace AntDesign.Internal;

internal static class DynamicGroupByHelper
{
    public static List<GroupResult<TEntity>> DynamicGroupBy<TEntity>(
        IEnumerable<TEntity> source,
        params Expression<Func<TEntity, object>>[] keySelectors)
    {
        return DynamicGroupByInternal(source, keySelectors.Select(x => x.Compile()).ToArray(), 0);
    }

    private static List<GroupResult<TEntity>> DynamicGroupByInternal<TEntity>(
        IEnumerable<TEntity> source,
        Func<TEntity, object>[] keySelectors,
        int level)
    {
        if (level >= keySelectors.Length)
        {
            return new List<GroupResult<TEntity>>
            {
                new GroupResult<TEntity>
                {
                    Level = level,
                    Key = null,
                    Items = source.ToList()
                }
            };
        }

        var groupedData = source.GroupBy(keySelectors[level]);

        var result = new List<GroupResult<TEntity>>();

        foreach (var group in groupedData)
        {
            var groupKey = group.Key;
            var children = DynamicGroupByInternal(group.AsQueryable(), keySelectors, level + 1);

            result.Add(new GroupResult<TEntity>
            {
                Level = level + 1,
                Key = groupKey,
                Children = children,
                Items = group.ToList()
            });
        }

        return result;
    }
}
