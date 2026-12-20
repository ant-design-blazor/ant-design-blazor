using System;

namespace AntDesign.Core.Helpers.MemberPath;

/// <summary>
/// Generates statically typed path getters, setter delegates, and expression trees for public properties.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, Inherited = false)]
public sealed class GeneratePathAccessorsAttribute : Attribute
{
}
