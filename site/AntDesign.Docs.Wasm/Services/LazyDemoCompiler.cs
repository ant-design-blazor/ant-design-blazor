using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading.Tasks;
using AntDesign.Docs.Services;
using Microsoft.AspNetCore.Components.WebAssembly.Services;
using Microsoft.Extensions.DependencyInjection;

namespace AntDesign.Docs.Wasm.Services;

internal sealed class LazyDemoCompiler : IDemoCompiler
{
    private static readonly string[] RoslynAssemblies =
    [
        "System.Reflection.Metadata.dll",
        "System.Private.Xml.dll",
        "System.Private.Xml.Linq.dll",
        "System.Data.Common.dll",
        "System.Text.Encoding.CodePages.dll",
        "Microsoft.CSharp.dll",
        "System.Runtime.Numerics.dll",
        "System.ComponentModel.Annotations.dll",
        "Microsoft.AspNetCore.Components.Forms.dll",
        "System.Drawing.Primitives.dll",
        "System.IO.Compression.dll",
        "System.IO.MemoryMappedFiles.dll",
        "System.Linq.Queryable.dll",
        "System.Threading.Tasks.Parallel.dll",
        "System.Diagnostics.TraceSource.dll",
        "System.Security.Claims.dll",
        "System.Web.HttpUtility.dll",
        "System.Runtime.Serialization.Formatters.dll",
        "System.Runtime.Serialization.Primitives.dll",
        "System.Transactions.Local.dll",
        "System.Xml.XPath.XDocument.dll",
        "System.Xml.ReaderWriter.dll",
        "System.Xml.XDocument.dll",
        "System.Xml.Linq.dll",
        "System.Diagnostics.Tracing.dll",
        "System.Diagnostics.StackTrace.dll",
        "Microsoft.Extensions.Validation.dll",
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

        return await _serviceProvider.GetRequiredService<CompilerService>().CompileAsync(source);
    }
}
