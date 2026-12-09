using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using AntDesign.Docs.Services;
using Microsoft.AspNetCore.Components.WebAssembly.Services;
using Microsoft.Extensions.DependencyInjection;

namespace AntDesign.Docs.Wasm.Services;

internal sealed class LazyDemoCompiler : IDemoCompiler
{
    private static readonly string[] RoslynAssemblies =
    [
        "AntDesign.Docs.Compiler.dll",
        "System.Reflection.Metadata.dll",
        "Microsoft.AspNetCore.Razor.Language.dll",
        "Microsoft.CodeAnalysis.dll",
        "Microsoft.CodeAnalysis.CSharp.dll",
        "Microsoft.CodeAnalysis.Razor.dll"
    ];

    private readonly LazyAssemblyLoader _assemblyLoader;
    private readonly IServiceProvider _serviceProvider;
    private Task _loadTask;
    private IDemoCompiler _compiler;

    public LazyDemoCompiler(LazyAssemblyLoader assemblyLoader, IServiceProvider serviceProvider)
    {
        _assemblyLoader = assemblyLoader;
        _serviceProvider = serviceProvider;
    }

    [UnconditionalSuppressMessage(
        "Trimming",
        "IL2026",
        Justification = "Every assembly passed to LazyAssemblyLoader is listed as BlazorWebAssemblyLazyLoad and TrimmerRootAssembly in the WASM project, preserving its code until the demo compiler loads it.")]
    public async Task<Type> CompileAsync(string source)
    {
        var loadedAssemblyNames = AppDomain.CurrentDomain.GetAssemblies()
            .Select(assembly => assembly.GetName().Name + ".dll")
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var missingAssemblies = RoslynAssemblies
            .Where(assemblyName => !loadedAssemblyNames.Contains(assemblyName))
            .ToArray();
        _loadTask ??= missingAssemblies.Length == 0
            ? Task.CompletedTask
            : _assemblyLoader.LoadAssembliesAsync(missingAssemblies);
        await _loadTask;

        _compiler ??= CreateCompiler();
        return await _compiler.CompileAsync(source);
    }

    [UnconditionalSuppressMessage(
        "Trimming",
        "IL2026",
        Justification = "The compiler assembly is rooted in the WASM project and is loaded before its public CompilerService type is created.")]
    private IDemoCompiler CreateCompiler()
    {
        var assembly = AppDomain.CurrentDomain.GetAssemblies()
            .Single(candidate => string.Equals(candidate.GetName().Name, "AntDesign.Docs.Compiler", StringComparison.Ordinal));
        var compilerType = assembly.GetType("AntDesign.Docs.Services.CompilerService", throwOnError: true);
        var httpClient = _serviceProvider.GetRequiredService<System.Net.Http.HttpClient>();
        var jsRuntime = _serviceProvider.GetRequiredService<Microsoft.JSInterop.IJSRuntime>();
        return (IDemoCompiler)Activator.CreateInstance(compilerType, httpClient, jsRuntime);
    }
}
