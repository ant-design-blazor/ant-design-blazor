using System;
using System.Threading.Tasks;
using AntDesign.Docs.Services;

namespace AntDesign.Docs.Wasm;

internal sealed class AotDemoCompiler : IDemoCompiler
{
    public Task<Type> CompileAsync(string source) => Task.FromException<Type>(
        new NotSupportedException("Editing and compiling demo code isn't available in the AOT docs build."));
}
