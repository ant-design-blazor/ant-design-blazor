using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Microsoft.AspNetCore.Components;

namespace AntDesign;

/// <summary>
/// Statically roots route page types and their ReuseTabs settings for trimmed applications.
/// </summary>
public static class ReuseTabsPageRegistry
{
    private static readonly ConcurrentDictionary<Type, PageOptions> Pages = new();
    private static readonly ConcurrentDictionary<(string TypeName, string AssemblyName), Func<IReadOnlyDictionary<string, object>, RouteData>> RouteFactories = new();

    /// <summary>
    /// Registers a page type for ReuseTabs without scanning assemblies or reflecting over attributes.
    /// Call from an application module initializer for every routed page used with ReuseTabs.
    /// </summary>
#if NETCOREAPP3_1_OR_GREATER
    public static void Register<[System.Diagnostics.CodeAnalysis.DynamicallyAccessedMembers(System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes.All)] TPage>(string title = null, bool ignore = false, bool closable = true,
#else
    public static void Register<TPage>(string title = null, bool ignore = false, bool closable = true,
#endif
        bool pin = false, string pinUrl = null, bool keepAlive = true, int order = 999,
        bool singleton = false, string routeTemplate = null) where TPage : IComponent
    {
        RegisterPage(typeof(TPage), title, ignore, closable, pin, pinUrl, keepAlive, order, singleton, routeTemplate, titleFactory: null);
    }

    /// <summary>
    /// Registers a page with a title factory for trimmed applications where the title is provided by the page instance.
    /// </summary>
#if NETCOREAPP3_1_OR_GREATER
    public static void RegisterWithTitleFactory<[System.Diagnostics.CodeAnalysis.DynamicallyAccessedMembers(System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes.All)] TPage>(Func<string> titleFactory,
#else
    public static void RegisterWithTitleFactory<TPage>(Func<string> titleFactory,
#endif
        string title = null, bool ignore = false, bool closable = true, bool pin = false, string pinUrl = null,
        bool keepAlive = true, int order = 999, bool singleton = false, string routeTemplate = null) where TPage : IComponent
    {
        if (titleFactory == null)
        {
            throw new ArgumentNullException(nameof(titleFactory));
        }

        RegisterPage(typeof(TPage), title, ignore, closable, pin, pinUrl, keepAlive, order, singleton, routeTemplate, titleFactory);
    }

    private static void RegisterPage(Type pageType, string title, bool ignore, bool closable, bool pin, string pinUrl,
        bool keepAlive, int order, bool singleton, string routeTemplate, Func<string> titleFactory)
    {
        Pages[pageType] = new PageOptions(title, ignore, closable, pin, pinUrl, keepAlive, order, singleton, routeTemplate, titleFactory);
        RouteFactories[(pageType.FullName, pageType.Assembly.FullName)] = routeValues => new RouteData(pageType, routeValues);
    }

    internal static bool TryGet(Type pageType, out PageOptions options) => Pages.TryGetValue(pageType, out options);

    internal static bool TryCreateRouteData(string typeName, string assemblyName,
        IReadOnlyDictionary<string, object> routeValues, out RouteData routeData)
    {
        if (RouteFactories.TryGetValue((typeName, assemblyName), out var factory))
        {
            routeData = factory(routeValues);
            return true;
        }

        routeData = null;
        return false;
    }

    internal static IEnumerable<KeyValuePair<Type, PageOptions>> GetPinnedPages()
    {
        foreach (var page in Pages)
        {
            if (page.Value.Pin) yield return page;
        }
    }

    internal sealed class PageOptions
    {
        internal PageOptions(string title, bool ignore, bool closable, bool pin, string pinUrl,
            bool keepAlive, int order, bool singleton, string routeTemplate, Func<string> titleFactory)
        {
            Title = title;
            Ignore = ignore;
            Closable = closable;
            Pin = pin;
            PinUrl = pinUrl;
            KeepAlive = keepAlive;
            Order = order;
            Singleton = singleton;
            RouteTemplate = routeTemplate;
            TitleFactory = titleFactory;
        }

        internal string Title { get; }
        internal bool Ignore { get; }
        internal bool Closable { get; }
        internal bool Pin { get; }
        internal string PinUrl { get; }
        internal bool KeepAlive { get; }
        internal int Order { get; }
        internal bool Singleton { get; }
        internal string RouteTemplate { get; }
        internal Func<string> TitleFactory { get; }
    }
}
