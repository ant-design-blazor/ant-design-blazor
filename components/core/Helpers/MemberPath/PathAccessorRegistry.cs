using System;
using System.Collections.Concurrent;
using System.Linq.Expressions;

namespace AntDesign.Core.Helpers.MemberPath;

/// <summary>
/// Stores compile-time typed property accessors for paths used by AOT applications.
/// </summary>
public static class PathAccessorRegistry
{
    private static readonly ConcurrentDictionary<(Type ItemType, string Path), object> Getters = new();
    private static readonly ConcurrentDictionary<(Type ItemType, string Path), object> DefaultGetters = new();
    private static readonly ConcurrentDictionary<(Type ItemType, string Path), Func<object, object>> UntypedGetters = new();
    private static readonly ConcurrentDictionary<(Type ItemType, string Path), Type> GetterValueTypes = new();
    private static readonly ConcurrentDictionary<(Type ItemType, string Path), object> GetExpressions = new();
    private static readonly ConcurrentDictionary<(Type ItemType, string Path), object> Setters = new();

    /// <summary>
    /// Registers a statically typed getter and expression for an item property path.
    /// </summary>
    public static void RegisterGet<TItem, TValue>(string path, Expression<Func<TItem, TValue>> expression, Func<TItem, TValue> getter)
    {
        if (path == null) throw new ArgumentNullException(nameof(path));
        if (expression == null) throw new ArgumentNullException(nameof(expression));
        if (getter == null) throw new ArgumentNullException(nameof(getter));
        var key = (typeof(TItem), path);
        GetExpressions[key] = expression;
        Getters[key] = getter;
        DefaultGetters[key] = (Func<TItem, TValue>)(item => item is null ? default : getter(item));
        UntypedGetters[key] = item => getter((TItem)item);
        GetterValueTypes[key] = typeof(TValue);
    }

    /// <summary>
    /// Registers a statically typed setter and expression for an item property path.
    /// </summary>
    public static void RegisterSet<TItem, TValue>(string path, Action<TItem, TValue> setter)
    {
        if (path == null) throw new ArgumentNullException(nameof(path));
        if (setter == null) throw new ArgumentNullException(nameof(setter));
        var key = (typeof(TItem), path);
        Setters[key] = setter;
    }

    internal static bool TryGet<TItem, TValue>(string path, out Func<TItem, TValue> getter)
        => TryGet(Getters, typeof(TItem), path, out getter);

    internal static bool TryGetDefault<TItem, TValue>(string path, out Func<TItem, TValue> getter)
        => TryGet(DefaultGetters, typeof(TItem), path, out getter);

    internal static bool TryGetExpression<TItem, TValue>(string path, out Expression<Func<TItem, TValue>> expression)
        => TryGet(GetExpressions, typeof(TItem), path, out expression);

    internal static bool TryGet(Type itemType, string path, out Func<object, object> getter)
    {
        if (path != null && UntypedGetters.TryGetValue((itemType, path), out getter))
        {
            return true;
        }

        getter = null;
        return false;
    }

    internal static bool TryGetValueType(Type itemType, string path, out Type valueType)
    {
        if (path != null && GetterValueTypes.TryGetValue((itemType, path), out valueType))
        {
            return true;
        }

        valueType = null;
        return false;
    }

    internal static bool TryGetExpression(Type itemType, string path, Type valueType, out LambdaExpression expression)
    {
        if (path != null && GetExpressions.TryGetValue((itemType, path), out var registered) &&
            registered is LambdaExpression lambda && lambda.ReturnType == valueType)
        {
            expression = lambda;
            return true;
        }

        expression = null;
        return false;
    }

    internal static bool TrySet<TItem, TValue>(string path, out Action<TItem, TValue> setter)
        => TryGet(Setters, typeof(TItem), path, out setter);

    private static bool TryGet<TAccessor>(ConcurrentDictionary<(Type ItemType, string Path), object> accessors, Type itemType, string path, out TAccessor accessor)
    {
        if (path != null && accessors.TryGetValue((itemType, path), out var value) && value is TAccessor typedAccessor)
        {
            accessor = typedAccessor;
            return true;
        }

        accessor = default;
        return false;
    }
}
