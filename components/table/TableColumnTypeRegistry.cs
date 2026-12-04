using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace AntDesign;

/// <summary>
/// Registers closed generic column components for models used with GenerateColumns in trimmed apps.
/// </summary>
public static class TableColumnTypeRegistry
{
    private static readonly ConcurrentDictionary<(Type ItemType, string PropertyName), ColumnInfo> Columns = new();

    /// <summary>
    /// Registers a statically closed column component for a model property.
    /// </summary>
#if NETCOREAPP3_1_OR_GREATER
    public static void Register<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)] TItem, TValue>(string propertyName,
#else
    public static void Register<TItem, TValue>(string propertyName,
#endif
        Func<Column<TValue>, IEnumerable<KeyValuePair<string, object>>> parameterSelector = null)
    {
        if (string.IsNullOrEmpty(propertyName)) throw new ArgumentException("A property name is required.", nameof(propertyName));
        Columns[(typeof(TItem), propertyName)] = new ColumnInfo(
            typeof(Column<TValue>),
            static () => new Column<TValue>(),
            CreateRenderer(parameterSelector));
    }

#if NET7_0_OR_GREATER
#if NET6_0_OR_GREATER
    [UnconditionalSuppressMessage("Trimming", "IL2110", Justification = "The typed OpenComponent call roots the closed Column<TValue>; the containing Table<TItem> preserves all model members for its ItemType cascading parameter.")]
#endif
#if NET6_0_OR_GREATER
    [UnconditionalSuppressMessage("Trimming", "IL2111", Justification = "The typed OpenComponent call roots the closed Column<TValue>; the containing Table<TItem> preserves all model members for its ItemType cascading parameter.")]
#endif
#endif
    private static Action<RenderTreeBuilder, int, string, IFieldColumn> CreateRenderer<TValue>(
        Func<Column<TValue>, IEnumerable<KeyValuePair<string, object>>> parameterSelector)
        => (builder, sequence, dataIndex, column) =>
        {
            builder.OpenComponent<Column<TValue>>(sequence++);
            builder.AddAttribute(sequence++, "DataIndex", dataIndex);
            if (parameterSelector != null)
            {
                var parameters = parameterSelector((Column<TValue>)column);
                if (parameters != null)
                {
                    foreach (var parameter in parameters)
                    {
                        if (parameter.Value != null)
                        {
                            builder.AddAttribute(sequence++, parameter.Key, parameter.Value);
                        }
                    }
                }
            }
            builder.CloseComponent();
        };

    internal static bool TryGet(Type itemType, string propertyName, out ColumnInfo columnInfo)
        => Columns.TryGetValue((itemType, propertyName), out columnInfo);

    internal sealed class ColumnInfo
    {
        internal ColumnInfo(Type componentType, Func<IFieldColumn> createInstance,
            Action<RenderTreeBuilder, int, string, IFieldColumn> render)
        {
            ComponentType = componentType;
            CreateInstance = createInstance;
            Render = render;
        }

        internal Type ComponentType { get; }
        internal Func<IFieldColumn> CreateInstance { get; }
        internal Action<RenderTreeBuilder, int, string, IFieldColumn> Render { get; }
    }
}
