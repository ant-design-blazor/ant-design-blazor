using System;
using System.Collections.Concurrent;
using Microsoft.AspNetCore.Components;

namespace AntDesign;

/// <summary>
/// Provides statically typed templates for GenerateFormItem when model members must not be discovered by reflection.
/// </summary>
public static class GenerateFormItemTemplateRegistry
{
    private static readonly ConcurrentDictionary<Type, object> Templates = new();

    /// <summary>
    /// Registers a typed form template for a model. The template owns the controls and labels it renders.
    /// </summary>
    public static void Register<TModel>(RenderFragment<TModel> template)
    {
        if (template == null) throw new ArgumentNullException(nameof(template));
        Templates[typeof(TModel)] = template;
    }

    internal static bool TryGet<TModel>(out RenderFragment<TModel> template)
    {
        if (Templates.TryGetValue(typeof(TModel), out var registered) && registered is RenderFragment<TModel> typed)
        {
            template = typed;
            return true;
        }

        template = null;
        return false;
    }
}
