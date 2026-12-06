// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using AntDesign.Core.Documentation;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace AntDesign
{
#if NETCOREAPP3_1_OR_GREATER
    public partial class GenerateColumns<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] TItem> : ComponentBase
#else
    public partial class GenerateColumns<TItem> : ComponentBase
#endif
    {
        private static readonly PropertyInfo[] _typeProperties = typeof(TItem).GetProperties();
        private static readonly Dictionary<(string PropertyName, Type PropertyType), ColumnTypeInfo> _columnTypeCache = new();

        private class ColumnTypeInfo
        {
#if NETCOREAPP3_1_OR_GREATER
            [System.Diagnostics.CodeAnalysis.DynamicallyAccessedMembers(System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes.All)]
#endif
            public Type ColumnType { get; set; }
            public PropertyInfo[] Parameters { get; set; }
            public Func<IFieldColumn> CreateInstance { get; set; }
            public Action<RenderTreeBuilder, int, string, IFieldColumn> Render { get; set; }
        }

        /// <summary>
        /// Specific the range of the columns that need to display.
        /// </summary>
        [Parameter]
        public Range? Range { get; set; }

        /// <summary>
        /// Hide the columns by the property name.
        /// </summary>
        [Parameter]
        public IEnumerable<string> HideColumnsByName { get; set; } = new List<string>();

        /// <summary>
        /// An Action to defined each column
        /// </summary>
        /// <param name="propertyName">The name of the property binding the column. </param>
        /// <param name="column">The column instance, you need to explicitly cast to a concrete Column type. </param>
        [Parameter]
        public Action<string, IFieldColumn> Definitions { get; set; }

        /// <summary>
        /// Specify start column index, use it if auto indexes disabled and there are columns before generated ones
        /// </summary>
        [Parameter]
        [PublicApi("1.1.0")]
        public int StartColumnIndex { get; set; }

#if NETCOREAPP3_1_OR_GREATER
#if NET6_0_OR_GREATER
        [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("Trimming", "IL2110", Justification = "The fallback discovers parameter metadata on a runtime-closed Column<T>. TableColumnTypeRegistry supplies a statically closed renderer and bypasses this reflection path.")]
#endif
#if NET6_0_OR_GREATER
        [System.Diagnostics.CodeAnalysis.UnconditionalSuppressMessage("Trimming", "IL2111", Justification = "The fallback discovers parameter metadata on a runtime-closed Column<T>. TableColumnTypeRegistry supplies a statically closed renderer and bypasses this reflection path.")]
#endif
#endif
        private static ColumnTypeInfo GetColumnTypeInfo(string propertyName, Type propertyType)
        {
            var cacheKey = (propertyName, propertyType);
            if (_columnTypeCache.TryGetValue(cacheKey, out var cached))
            {
                return cached;
            }

            Type columnType;
            Func<IFieldColumn> createInstance;
            if (TableColumnTypeRegistry.TryGet(typeof(TItem), propertyName, out var registeredColumn))
            {
                return new ColumnTypeInfo
                {
                    CreateInstance = registeredColumn.CreateInstance,
                    Render = registeredColumn.Render
                };
            }
            else
            {
#if NET6_0_OR_GREATER
                if (!System.Runtime.CompilerServices.RuntimeFeature.IsDynamicCodeSupported)
                {
                    throw new NotSupportedException($"Register the generated column type for '{typeof(TItem)}.{propertyName}' with {nameof(TableColumnTypeRegistry)} before using GenerateColumns with trimming or Native AOT.");
                }
#endif
                var underlyingType = propertyType.GetUnderlyingType();
                columnType = typeof(Column<>).MakeGenericType(underlyingType);
                var constructor = columnType.GetConstructor(Type.EmptyTypes);
                createInstance = () => (IFieldColumn)constructor.Invoke(null);
            }
            var parameters = columnType.GetProperties()
                .Where(x => x.GetCustomAttribute<ParameterAttribute>() != null)
                .Where(x => !x.Name.IsIn("DataIndex"))
                .ToArray();

            var result = new ColumnTypeInfo
            {
                ColumnType = columnType,
                Parameters = parameters,
                CreateInstance = createInstance
            };

            _columnTypeCache[cacheKey] = result;
            return result;
        }

        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            var i = 0;
            var showProperties = Range != null ? _typeProperties[Range.Value] : _typeProperties;

            var colIndex = StartColumnIndex;
            foreach (var property in showProperties)
            {
                if (HideColumnsByName?.Contains(property.Name) == true) continue;

                var typeInfo = GetColumnTypeInfo(property.Name, property.PropertyType);
                var instance = typeInfo.CreateInstance();

                if (instance != null)
                {
                    instance.ColIndex = colIndex;
                }

                colIndex++;

                Definitions?.Invoke(property.Name, instance);

                if (typeInfo.Render != null)
                {
                    typeInfo.Render(builder, ++i, property.Name, instance);
                }
                else
                {
                    var attributes = typeInfo.Parameters
                        .ToDictionary(x => x.Name, x => x.GetValue(instance))
                        .Where(x => x.Value != null);
                    builder.OpenComponent(++i, typeInfo.ColumnType);
                    builder.AddAttribute(++i, "DataIndex", property.Name);
                    builder.AddMultipleAttributes(++i, attributes);
                    builder.CloseComponent();
                }
            }
        }
    }
}
