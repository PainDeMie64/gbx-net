using GBX.NET.Generators.Core;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Collections.Immutable;
using System.Text;

namespace GBX.NET.Generators;

[Generator(LanguageNames.CSharp)]
public class InputWithTimeGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var inputs = context.SyntaxProvider.CreateSyntaxProvider(
            predicate: static (node, _) => node is RecordDeclarationSyntax rds
                && rds.ClassOrStructKeyword.IsKind(SyntaxKind.StructKeyword)
                && rds.Modifiers.Any(SyntaxKind.ReadOnlyKeyword)
                && rds.Modifiers.Any(SyntaxKind.PartialKeyword),
            transform: static (ctx, ct) =>
            {
                var symbol = ctx.SemanticModel.GetDeclaredSymbol((RecordDeclarationSyntax)ctx.Node, ct) as INamedTypeSymbol;
                if (symbol is null) return default(InputTypeData);

                var ns = symbol.ContainingNamespace?.ToDisplayString();
                if (ns is null || !ns.StartsWith("GBX.NET.Inputs")) return default(InputTypeData);

                if (!symbol.Interfaces.Any(i => i.Name.StartsWith("IInput"))) return default(InputTypeData);

                // Extract constructor parameter names (excluding "Time")
                var ctor = symbol.GetMembers()
                    .OfType<IMethodSymbol>()
                    .FirstOrDefault(x => x.MethodKind is MethodKind.Constructor);

                if (ctor is null) return default(InputTypeData);

                var ctorParams = ctor.Parameters
                    .Where(x => x.Name != "Time")
                    .Select(x => x.Name)
                    .ToImmutableArray();

                return new InputTypeData(symbol.Name, new EquatableArray<string>(ctorParams));
            })
            .Where(static x => x is not null);

        var collected = inputs.Collect();

        context.RegisterImplementationSourceOutput(collected, GenerateSource);
    }

    private static void GenerateSource(SourceProductionContext context, ImmutableArray<InputTypeData?> inputTypes)
    {
        var builder = new StringBuilder();
        builder.AppendLine("namespace GBX.NET.Inputs;");

        foreach (var input in inputTypes)
        {
            if (input is null) continue;

            var members = string.Join("", input.CtorParamNames.AsImmutableArray().Select(x => ", " + x));

            builder.AppendLine();
            builder.AppendLine($"public readonly partial record struct {input.Name}");
            builder.AppendLine("{");
            builder.AppendLine($"    IInput IInput.WithTime(TimeInt32 time) => new {input.Name}(time{members});");
            builder.AppendLine("}");
        }

        context.AddSource("Input.WithTime", builder.ToString());
    }
}

internal sealed class InputTypeData : IEquatable<InputTypeData>
{
    public string Name { get; }
    public EquatableArray<string> CtorParamNames { get; }

    public InputTypeData(string name, EquatableArray<string> ctorParamNames)
    {
        Name = name;
        CtorParamNames = ctorParamNames;
    }

    public bool Equals(InputTypeData? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Name == other.Name
            && CtorParamNames.Equals(other.CtorParamNames);
    }

    public override bool Equals(object? obj) => Equals(obj as InputTypeData);

    public override int GetHashCode()
    {
        var hash = Name.GetHashCode();
        hash = hash * 31 + CtorParamNames.GetHashCode();
        return hash;
    }
}
