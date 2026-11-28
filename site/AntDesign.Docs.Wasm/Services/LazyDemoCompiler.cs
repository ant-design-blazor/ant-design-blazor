using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AntDesign.Docs.Services;
using Microsoft.AspNetCore.Components.WebAssembly.Services;
using Microsoft.Extensions.DependencyInjection;

namespace AntDesign.Docs.Wasm.Services;

internal sealed class LazyDemoCompiler : IDemoCompiler
{
    private static readonly string[] RoslynAssemblies =
    [
        "System.Memory.dll",
        "System.Collections.Immutable.dll",
        "System.Reflection.Metadata.dll",
        "Microsoft.AspNetCore.Razor.Language.dll",
        "Microsoft.CodeAnalysis.dll",
        "Microsoft.CodeAnalysis.CSharp.dll",
        "Microsoft.CodeAnalysis.Razor.dll"
    ];

    private readonly LazyAssemblyLoader _assemblyLoader;
    private readonly IServiceProvider _serviceProvider;
    private Task _loadTask;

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
        _loadTask ??= _assemblyLoader.LoadAssembliesAsync(RoslynAssemblies);
        await _loadTask;

        return await _serviceProvider.GetRequiredService<CompilerService>().CompileAsync(source);
    }
}
