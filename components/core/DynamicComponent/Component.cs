// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace AntDesign
{
    public class Component : ComponentBase
    {
        private static Assembly _antAssembly;

        [Parameter]
#if NET6_0_OR_GREATER
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)]
#endif
        public Type Type { get; set; }

        [Parameter]
        public string TypeName
        {
            set
            {
                if (Type != null) return;
                if (ComponentTypeRegistry.TryGet(value, out var registeredType))
                {
                    Type = registeredType;
                    return;
                }

                Type = ResolveLegacyType(value);
            }
        }

#if NET6_0_OR_GREATER
        [UnconditionalSuppressMessage("Trimming", "IL2026", Justification = "The legacy name-based resolver is retained for compatibility. Trimmed and Native AOT applications should register component types with ComponentTypeRegistry.")]
        [UnconditionalSuppressMessage("Trimming", "IL2057", Justification = "The legacy name-based resolver is retained for compatibility. Trimmed and Native AOT applications should register component types with ComponentTypeRegistry.")]
#endif
        private static Type ResolveLegacyType(string value)
        {
            _antAssembly ??= Assembly.GetExecutingAssembly();
            Type componentType =
                _antAssembly.GetType($"AntDesign.{value}") ??
                _antAssembly.GetType(value) ??
                Type.GetType(value);
            if (componentType == null)
            {
                throw new ArgumentException($"Not found the component with the name \"{value}\"", nameof(TypeName));
            }
            return componentType;
        }

        [Parameter(CaptureUnmatchedValues = true)]
        public IDictionary<string, object> Parameters { get; set; }

        protected override void BuildRenderTree(RenderTreeBuilder builder)
        {
            builder.OpenComponent(0, Type);
            if (Parameters != null)
            {
                builder.AddMultipleAttributes(1, Parameters);
            }
            builder.CloseComponent();
        }
    }

    /// <summary>
    /// Provides statically rooted component types for components selected by name at runtime.
    /// </summary>
    public static class ComponentTypeRegistry
    {
        private static readonly ConcurrentDictionary<string, Type> Types = new(StringComparer.Ordinal);

        /// <summary>
        /// Registers a component under its type name and optional additional name.
        /// </summary>
        public static void Register<
#if NET6_0_OR_GREATER
            [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)]
#endif
            TComponent>(string name = null)
            where TComponent : IComponent
        {
            var componentType = typeof(TComponent);
            Types[componentType.Name] = componentType;
            Types[componentType.FullName] = componentType;
            if (!string.IsNullOrEmpty(name))
            {
                Types[name] = componentType;
            }
        }

        internal static bool TryGet(string name,
#if NET6_0_OR_GREATER
            [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.All)]
#endif
            out Type componentType)
        {
            return Types.TryGetValue(name ?? string.Empty, out componentType);
        }
    }
}
