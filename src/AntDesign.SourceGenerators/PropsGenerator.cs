using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace AntDesign.SourceGenerators;

[Generator]
public sealed class PropsGenerator : ISourceGenerator
{
    public void Initialize(GeneratorInitializationContext context)
        => context.RegisterForSyntaxNotifications(static () => new Receiver());

    public void Execute(GeneratorExecutionContext context)
    {
        if (!context.AnalyzerConfigOptions.GlobalOptions.TryGetValue("build_property.AntDesignComponentProps", out var componentFilter) ||
            string.IsNullOrWhiteSpace(componentFilter) ||
            string.Equals(componentFilter.Trim(), "None", System.StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var selectedComponents = string.IsNullOrWhiteSpace(componentFilter) ||
            string.Equals(componentFilter.Trim(), "All", System.StringComparison.OrdinalIgnoreCase)
            ? null
            : new HashSet<string>(componentFilter.Split(new[] { ',', ';' }, System.StringSplitOptions.RemoveEmptyEntries)
                .Select(name => name.Trim())
                .Where(name => name.Length > 0), System.StringComparer.Ordinal);

        if (context.SyntaxReceiver is not Receiver receiver)
        {
            return;
        }

        var components = new HashSet<INamedTypeSymbol>(SymbolEqualityComparer.Default);
        foreach (var declaration in receiver.Candidates)
        {
            var model = context.Compilation.GetSemanticModel(declaration.SyntaxTree);
            if (model.GetDeclaredSymbol(declaration) is INamedTypeSymbol component)
            {
                components.Add(component);
            }
        }

        foreach (var assembly in context.Compilation.SourceModule.ReferencedAssemblySymbols)
        {
            AddReferencedComponents(assembly.GlobalNamespace, components);
        }

        foreach (var component in components)
        {
            if (
                component.IsAbstract ||
                component.DeclaredAccessibility != Accessibility.Public ||
                component.ContainingType is not null ||
                (selectedComponents is not null && !selectedComponents.Contains(component.Name) && !selectedComponents.Contains(component.ToDisplayString())) ||
                component.GetAttributes().Any(attribute => attribute.AttributeClass?.ToDisplayString() == "AntDesign.SkipComponentPropsGenerationAttribute") ||
                (component.Locations.Any(location => location.IsInSource) && !component.DeclaringSyntaxReferences.All(reference =>
                    reference.GetSyntax() is ClassDeclarationSyntax typeDeclaration &&
                    typeDeclaration.Modifiers.Any(modifier => modifier.IsKind(Microsoft.CodeAnalysis.CSharp.SyntaxKind.PartialKeyword)))) ||
                !InheritsAntComponentBase(component))
            {
                continue;
            }

            var properties = GetParameterProperties(component);

            var propsName = component.Name + "Props";
            var generatedNamespace = component.ContainingNamespace.IsGlobalNamespace
                ? "AntDesign.Generated." + propsName
                : "AntDesign.Generated." + component.ContainingNamespace.ToDisplayString() + "." + propsName;
            var propsMetadataName = generatedNamespace;
            if (properties.Length == 0 || context.Compilation.GetTypeByMetadataName(propsMetadataName) is not null)
            {
                continue;
            }

            var sourceModel = component.Locations.Any(location => location.IsInSource)
                ? context.Compilation.GetSemanticModel(component.Locations.First(location => location.IsInSource).SourceTree)
                : null;
            context.AddSource($"{component.ContainingNamespace.ToDisplayString().Replace('.', '_')}_{component.Name}_{component.Arity}.Props.g.cs", Source(sourceModel, component, propsName, properties));
        }
    }

    private static void AddReferencedComponents(INamespaceSymbol ns, HashSet<INamedTypeSymbol> components)
    {
        foreach (var type in ns.GetTypeMembers())
        {
            components.Add(type);
        }

        foreach (var child in ns.GetNamespaceMembers())
        {
            AddReferencedComponents(child, components);
        }
    }

    private static IPropertySymbol[] GetParameterProperties(INamedTypeSymbol component)
    {
        var properties = new List<IPropertySymbol>();
        var propertyNames = new HashSet<string>();

        for (var type = component; type is not null; type = type.BaseType)
        {
            foreach (var property in type.GetMembers().OfType<IPropertySymbol>())
            {
                if (propertyNames.Add(property.Name) &&
                    property.DeclaredAccessibility == Accessibility.Public &&
                    !property.IsStatic &&
                    property.SetMethod is not null &&
                    property.GetAttributes().Any(attribute =>
                        attribute.AttributeClass?.ToDisplayString() == "Microsoft.AspNetCore.Components.ParameterAttribute"))
                {
                    properties.Add(property);
                }
            }
        }

        return properties.ToArray();
    }

    private static bool InheritsAntComponentBase(INamedTypeSymbol component)
    {
        for (var type = component.BaseType; type is not null; type = type.BaseType)
        {
            if (type.ToDisplayString() == "AntDesign.AntComponentBase")
            {
                return true;
            }
        }

        return false;
    }

    private static string Source(SemanticModel model, INamedTypeSymbol component, string propsName, IEnumerable<IPropertySymbol> properties)
    {
        var generatedNamespace = component.ContainingNamespace.IsGlobalNamespace
            ? "AntDesign.Generated"
            : "AntDesign.Generated." + component.ContainingNamespace.ToDisplayString();
        var source = new StringBuilder();
        source.AppendLine("// <auto-generated />");
        source.AppendLine("#nullable enable");
        source.Append("namespace ").Append(generatedNamespace).AppendLine();
        source.AppendLine("{");
        source.Append("    /// <summary>Props that can be cascaded to a ").Append(component.Name).AppendLine(" component.</summary>");
        source.Append("    public sealed class ").Append(propsName);
        AppendTypeParameters(source, component);
        source.AppendLine(" : global::AntDesign.ComponentProps");
        AppendConstraints(source, component);
        source.AppendLine("    {");
        var componentTypeName = component.ContainingNamespace.IsGlobalNamespace
            ? component.MetadataName
            : component.ContainingNamespace.ToDisplayString() + "." + component.MetadataName;
        source.Append("        /// <inheritdoc />\n        public override string ComponentTypeName => \"").Append(componentTypeName).AppendLine("\";");
        foreach (var property in properties)
        {
            var type = property.Type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
            var field = "_" + char.ToLowerInvariant(property.Name[0]) + property.Name.Substring(1);
            var initializer = property.DeclaringSyntaxReferences
                .Select(reference => reference.GetSyntax())
                .OfType<PropertyDeclarationSyntax>()
                .Select(declaration => declaration.Initializer?.Value)
                .FirstOrDefault(value => value is not null);
            var defaultValue = model is null ? null : GetDefaultValueExpression(model, initializer);
            if (defaultValue is null)
            {
                defaultValue = "default!";
            }
            source.Append("        private ").Append(type).Append(' ').Append(field);
            if (defaultValue is not null)
            {
                source.Append(" = ").Append(defaultValue);
            }
            source.AppendLine(";");
            source.Append("        /// <summary>Gets or sets the ").Append(property.Name).AppendLine(" value.</summary>");
            source.Append("        public ").Append(type).Append(' ').Append(property.Name)
                .Append(" { get => ").Append(field).Append("; set => SetProperty(ref ").Append(field)
                .Append(", value, nameof(").Append(property.Name).AppendLine(")); }");
        }
        source.AppendLine("    }");
        source.AppendLine("}");
        return source.ToString();
    }

    private static string GetDefaultValueExpression(SemanticModel model, ExpressionSyntax initializer)
    {
        if (initializer is null || !model.GetConstantValue(initializer).HasValue)
        {
            return null;
        }

        if (model.GetSymbolInfo(initializer).Symbol is IFieldSymbol field && field.HasConstantValue)
        {
            return field.DeclaredAccessibility is Accessibility.Public or Accessibility.Internal or Accessibility.ProtectedOrInternal
                ? $"{field.ContainingType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)}.{field.Name}"
                : null;
        }

        return initializer is LiteralExpressionSyntax
            ? initializer.WithoutTrivia().ToFullString()
            : null;
    }

    private static void AppendTypeParameters(StringBuilder source, INamedTypeSymbol component)
    {
        if (component.TypeParameters.Length > 0)
        {
            source.Append('<').Append(string.Join(", ", component.TypeParameters.Select(parameter => parameter.Name))).Append('>');
        }
    }

    private static void AppendConstraints(StringBuilder source, INamedTypeSymbol component)
    {
        foreach (var parameter in component.TypeParameters)
        {
            var constraints = new List<string>();
            if (parameter.HasReferenceTypeConstraint) constraints.Add("class");
            if (parameter.HasValueTypeConstraint) constraints.Add("struct");
            constraints.AddRange(parameter.ConstraintTypes.Select(type => type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)));
            if (parameter.HasConstructorConstraint) constraints.Add("new()");
            if (constraints.Count > 0)
            {
                source.Append(" where ").Append(parameter.Name).Append(" : ").Append(string.Join(", ", constraints));
            }
        }
        source.AppendLine();
    }

    private sealed class Receiver : ISyntaxReceiver
    {
        public List<ClassDeclarationSyntax> Candidates { get; } = new();

        public void OnVisitSyntaxNode(SyntaxNode syntaxNode)
        {
            if (syntaxNode is ClassDeclarationSyntax declaration)
            {
                Candidates.Add(declaration);
            }
        }
    }
}
