using System;
using System.Threading.Tasks;

namespace AntDesign.Docs.Services;

public interface IDemoCompiler
{
    Task<Type> CompileAsync(string source);
}
