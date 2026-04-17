using GBX.NET.Generators.Models;
using Microsoft.CodeAnalysis;
using System.Collections.Immutable;

namespace GBX.NET.Generators.Core;

internal static class SymbolExtractor
{
    public static ExtractedTypeInfo Extract(INamedTypeSymbol? symbol)
    {
        if (symbol is null) return ExtractedTypeInfo.Empty;

        var members = symbol.GetMembers();

        var properties = members
            .OfType<IPropertySymbol>()
            .Select(p => new NameTypePair(p.Name, p.Type.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat)))
            .ToImmutableArray();

        var fields = members
            .OfType<IFieldSymbol>()
            .Select(f => new NameTypePair(f.Name, f.Type.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat)))
            .ToImmutableArray();

        var interfaceNames = symbol.Interfaces
            .Select(i => i.Name)
            .ToImmutableArray();

        var allInterfaceNames = symbol.AllInterfaces
            .Select(i => i.Name)
            .ToImmutableArray();

        var nestedTypeNames = symbol.GetTypeMembers()
            .Select(t => t.Name + (t.IsGenericType ? "<>" : ""))
            .ToImmutableArray();

        var methodSignatures = ExtractMethodSignatures(members);

        var hasClassAttribute = symbol.GetAttributes()
            .Any(a => a.AttributeClass?.Name == "ClassAttribute");

        var hasWriteNotSupportedAttribute = symbol.GetAttributes()
            .Any(a => a.AttributeClass?.Name == "WriteNotSupportedAttribute");

        var archiveGenOptions = ExtractAttributeOptions(symbol, "ArchiveGenerationOptionsAttribute");
        var chunkGenOptions = ExtractAttributeOptions(symbol, "ChunkGenerationOptionsAttribute");

        var hasParameterlessCtor = symbol.Constructors.Any(c => c.Parameters.Length == 0);

        return new ExtractedTypeInfo(
            symbol.BaseType?.Name,
            symbol.IsAbstract,
            symbol.IsValueType,
            hasParameterlessCtor,
            new EquatableArray<string>(interfaceNames),
            new EquatableArray<string>(allInterfaceNames),
            new EquatableArray<NameTypePair>(properties),
            new EquatableArray<NameTypePair>(fields),
            new EquatableArray<string>(nestedTypeNames),
            new EquatableArray<string>(methodSignatures),
            hasClassAttribute,
            hasWriteNotSupportedAttribute,
            archiveGenOptions,
            chunkGenOptions);
    }

    public static ExtractedTypeInfo ExtractNested(INamedTypeSymbol? symbol)
    {
        if (symbol is null) return ExtractedTypeInfo.Empty;

        var members = symbol.GetMembers();

        var properties = members
            .OfType<IPropertySymbol>()
            .Select(p => new NameTypePair(p.Name, p.Type.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat)))
            .ToImmutableArray();

        var fields = members
            .OfType<IFieldSymbol>()
            .Select(f => new NameTypePair(f.Name, f.Type.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat)))
            .ToImmutableArray();

        var allInterfaceNames = symbol.AllInterfaces
            .Select(i => i.Name)
            .ToImmutableArray();

        var methodSignatures = ExtractMethodSignatures(members);

        var hasChunkAttribute = symbol.GetAttributes()
            .Any(a => a.AttributeClass?.Name == "ChunkAttribute");

        var chunkGenOptions = ExtractAttributeOptions(symbol, "ChunkGenerationOptionsAttribute");

        return new ExtractedTypeInfo(
            symbol.BaseType?.Name,
            symbol.IsAbstract,
            symbol.IsValueType,
            symbol.Constructors.Any(c => c.Parameters.Length == 0),
            new EquatableArray<string>(symbol.Interfaces.Select(i => i.Name).ToImmutableArray()),
            new EquatableArray<string>(allInterfaceNames),
            new EquatableArray<NameTypePair>(properties),
            new EquatableArray<NameTypePair>(fields),
            new EquatableArray<string>(symbol.GetTypeMembers().Select(t => t.Name).ToImmutableArray()),
            new EquatableArray<string>(methodSignatures),
            hasChunkAttribute,
            false,
            ExtractAttributeOptions(symbol, "ArchiveGenerationOptionsAttribute"),
            chunkGenOptions);
    }

    private static ImmutableArray<string> ExtractMethodSignatures(ImmutableArray<ISymbol> members)
    {
        var builder = ImmutableArray.CreateBuilder<string>();

        foreach (var member in members)
        {
            if (member is IMethodSymbol method && method.MethodKind == MethodKind.Ordinary)
            {
                var paramTypes = string.Join(",", method.Parameters.Select(p => p.Type.Name));
                var sig = method.Name + "(" + paramTypes + ")";

                if (method.IsOverride || method.IsVirtual)
                {
                    builder.Add("virtual:" + sig);
                }
                else
                {
                    builder.Add(sig);
                }
            }

            if (member.IsStatic && member is IPropertySymbol or IFieldSymbol)
            {
                builder.Add("static:" + member.Name);
            }
        }

        return builder.ToImmutable();
    }

    private static AttributeOptions? ExtractAttributeOptions(INamedTypeSymbol symbol, string attributeName)
    {
        var attr = symbol.GetAttributes()
            .FirstOrDefault(a => a.AttributeClass?.Name == attributeName);

        if (attr is null) return null;

        var structureKind = (attr.NamedArguments
            .FirstOrDefault(x => x.Key == "StructureKind").Value.Value as int?).GetValueOrDefault();

        var privateSet = (attr.NamedArguments
            .FirstOrDefault(x => x.Key == "PrivateSet").Value.Value as bool?).GetValueOrDefault();

        return new AttributeOptions(structureKind, privateSet);
    }
}
