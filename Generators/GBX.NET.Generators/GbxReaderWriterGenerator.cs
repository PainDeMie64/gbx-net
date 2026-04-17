using GBX.NET.Generators.Core;
using GBX.NET.Generators.Serialization;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Collections.Immutable;
using System.Text;

namespace GBX.NET.Generators;

[Generator]
public class GbxReaderWriterGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var interfaceMethods = context.SyntaxProvider.CreateSyntaxProvider(
            predicate: static (node, _) => node is InterfaceDeclarationSyntax ids
                && (ids.Identifier.Text == "IGbxReader" || ids.Identifier.Text == "IGbxWriter"),
            transform: static (ctx, ct) =>
            {
                var interfaceSyntax = (InterfaceDeclarationSyntax)ctx.Node;
                var symbol = ctx.SemanticModel.GetDeclaredSymbol(interfaceSyntax, ct) as INamedTypeSymbol;
                if (symbol is null) return default(InterfaceMethodsData);

                var ns = symbol.ContainingNamespace?.ToDisplayString();
                if (ns != "GBX.NET.Serialization") return default(InterfaceMethodsData);

                var prefix = symbol.Name == "IGbxReader" ? "Read" : "Write";
                var methods = symbol.GetMembers()
                    .OfType<IMethodSymbol>()
                    .Where(x => !x.IsOverride && x.Name.StartsWith(prefix)
                        && !x.GetAttributes().Any(a => a.AttributeClass?.Name == "IgnoreForCodeGenerationAttribute"))
                    .Select(MethodDataExtractor.Extract)
                    .ToImmutableArray();

                return new InterfaceMethodsData(symbol.Name, new EquatableArray<MethodData>(methods));
            })
            .Where(static x => x is not null);

        var collected = interfaceMethods.Collect();

        var matchedPairs = collected.Select(static (interfaces, ct) =>
        {
            InterfaceMethodsData? readerData = null;
            InterfaceMethodsData? writerData = null;

            foreach (var iface in interfaces)
            {
                if (iface!.InterfaceName == "IGbxReader") readerData = iface;
                else if (iface!.InterfaceName == "IGbxWriter") writerData = iface;
            }

            if (readerData is null || writerData is null)
                return new EquatableArray<MethodPairData>(ImmutableArray<MethodPairData>.Empty);

            return MatchPairs(readerData.Methods, writerData.Methods);
        });

        context.RegisterSourceOutput(matchedPairs, GenerateReaderWriterSource);
    }

    private static EquatableArray<MethodPairData> MatchPairs(
        EquatableArray<MethodData> readerMethods,
        EquatableArray<MethodData> writerMethods)
    {
        var pairs = new List<MethodPairData>();

        foreach (var readerMethod in readerMethods)
        {
            var typeStr = readerMethod.Name.Substring("Read".Length);

            foreach (var writerMethod in writerMethods)
            {
                var writerTypeStr = writerMethod.Name.Substring("Write".Length);

                if (!string.IsNullOrEmpty(writerTypeStr))
                {
                    if (typeStr.Equals(writerTypeStr))
                    {
                        if (readerMethod.Parameters.Length == 0)
                        {
                            pairs.Add(new MethodPairData(readerMethod, writerMethod, isNamed: true));
                            break;
                        }
                        else if (readerMethod.TypeParameters.Length == writerMethod.TypeParameters.Length && readerMethod.Parameters.Length == writerMethod.Parameters.Length - 1)
                        {
                            for (int i = 0; i < readerMethod.Parameters.Length; i++)
                            {
                                var parameter = readerMethod.Parameters[i];
                                var parameterWriter = writerMethod.Parameters[i + 1];

                                if (parameter.TypeName != parameterWriter.TypeName)
                                {
                                    break;
                                }

                                if (i == readerMethod.Parameters.Length - 1)
                                {
                                    pairs.Add(new MethodPairData(readerMethod, writerMethod, isNamed: true));
                                    break;
                                }
                            }
                        }
                    }
                }
                else
                {
                    if (readerMethod.Parameters.IsDefaultOrEmpty && writerMethod.Parameters.Length > 0 && writerMethod.Parameters[0].TypeName == typeStr)
                    {
                        pairs.Add(new MethodPairData(readerMethod, writerMethod, isNamed: false));
                        break;
                    }
                    else
                    {
                        if (readerMethod.TypeParameters.Length == writerMethod.TypeParameters.Length && readerMethod.Parameters.Length == writerMethod.Parameters.Length - 1)
                        {
                            for (int i = 0; i < readerMethod.Parameters.Length; i++)
                            {
                                var parameter = readerMethod.Parameters[i];
                                var parameterWriter = writerMethod.Parameters[i + 1];

                                if (parameter.TypeName != parameterWriter.TypeName)
                                {
                                    break;
                                }

                                if (i == readerMethod.Parameters.Length - 1)
                                {
                                    pairs.Add(new MethodPairData(readerMethod, writerMethod, isNamed: false));
                                    break;
                                }
                            }
                        }
                    }
                }
            }
        }

        return new EquatableArray<MethodPairData>(pairs.ToImmutableArray());
    }

    private static void GenerateReaderWriterSource(SourceProductionContext context, EquatableArray<MethodPairData> pairs)
    {
        var sb = new StringBuilder();
        sb.AppendLine("using System.Diagnostics.CodeAnalysis;");
        sb.AppendLine();
        sb.AppendLine("namespace GBX.NET.Serialization;");
        sb.AppendLine();

        var sbInterface = new StringBuilder();
        sbInterface.AppendLine("partial interface IGbxReaderWriter");
        sbInterface.AppendLine("{");

        var sbClass = new StringBuilder();
        sbClass.AppendLine("partial class GbxReaderWriter");
        sbClass.AppendLine("{");

        var interfaceWriter = new ReaderWriterInterfaceWriter(sbInterface);
        var classWriter = new ReaderWriterClassWriter(sbClass);

        foreach (var pair in pairs)
        {
            var isNonNullableValueType = pair.ReaderMethod.ReturnTypeIsValueType
                && pair.ReaderMethod.ReturnNullableAnnotation != NullableAnnotation.Annotated
                && !pair.WriterMethod.Parameters.IsDefaultOrEmpty;

            var variantCount = isNonNullableValueType ? 2 : 1;

            for (var i = 0; i < variantCount; i++)
                interfaceWriter.WriteReturnMethod(pair, isNullableVariant: i == 1);

            if (!pair.WriterMethod.Parameters.IsDefaultOrEmpty)
            {
                for (var i = 0; i < variantCount; i++)
                    interfaceWriter.WriteRefMethod(pair, isNullableVariant: i == 1);
            }

            var isForArrayGenerator = IsForArrayGenerator(pair);
            if (isForArrayGenerator)
                interfaceWriter.WriteArrayInterfaceMethods(pair);

            sbInterface.AppendLine();

            for (var i = 0; i < variantCount; i++)
                classWriter.WriteReturnMethod(pair, isNullableVariant: i == 1);

            if (!pair.WriterMethod.Parameters.IsDefaultOrEmpty)
            {
                for (var i = 0; i < variantCount; i++)
                    classWriter.WriteRefMethod(pair, isNullableVariant: i == 1);
            }

            if (isForArrayGenerator)
                classWriter.WriteArrayMethods(pair);
        }

        sbInterface.AppendLine("}");
        sbClass.AppendLine("}");

        sb.Append(sbInterface.ToString());
        sb.AppendLine();
        sb.Append(sbClass.ToString());
        context.AddSource("GbxReaderWriter", sb.ToString());
    }

    private static bool IsForArrayGenerator(MethodPairData pair)
    {
        var readerMethod = pair.ReaderMethod;
        var methodType = readerMethod.Name.Substring("Read".Length);
        return !readerMethod.ReturnTypeIsValueType
            && readerMethod.Parameters.IsDefaultOrEmpty
            && readerMethod.TypeParameters.IsDefaultOrEmpty
            && !string.IsNullOrEmpty(readerMethod.ReturnTypeName)
            && methodType.StartsWith(readerMethod.ReturnTypeName)
            && !methodType.StartsWith("List");
    }
}
