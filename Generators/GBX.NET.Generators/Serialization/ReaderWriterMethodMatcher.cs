using Microsoft.CodeAnalysis;
using System.Collections.Immutable;

namespace GBX.NET.Generators.Serialization;

internal static class ReaderWriterMethodMatcher
{
    public static IEnumerable<MethodPair> Match(Compilation compilation, CancellationToken token)
    {
        var serializationNamespace = compilation.GlobalNamespace.GetNamespaceMembers()
            .FirstOrDefault(x => x.Name == "GBX")
            .GetNamespaceMembers()
            .FirstOrDefault(x => x.Name == "NET")
            .GetNamespaceMembers()
            .FirstOrDefault(x => x.Name == "Serialization");

        var reader = default(ITypeSymbol);
        var writer = default(ITypeSymbol);

        foreach (var typeSymbol in serializationNamespace.GetTypeMembers())
        {
            if (typeSymbol.Name == "IGbxReader") reader = typeSymbol;
            else if (typeSymbol.Name == "IGbxWriter") writer = typeSymbol;
        }

        if (reader is null || writer is null) yield break;

        var readerMethods = reader.GetMembers()
            .OfType<IMethodSymbol>()
            .Where(x => !x.IsOverride && x.Name.StartsWith("Read") && !x.GetAttributes().Any(a => a.AttributeClass?.Name == "IgnoreForCodeGenerationAttribute"))
            .ToImmutableList();

        var writerMethods = writer.GetMembers()
            .OfType<IMethodSymbol>()
            .Where(x => !x.IsOverride && x.Name.StartsWith("Write") && !x.GetAttributes().Any(a => a.AttributeClass?.Name == "IgnoreForCodeGenerationAttribute"))
            .ToImmutableList();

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
                            yield return new MethodPair(readerMethod, writerMethod, IsNamed: true);
                            break;
                        }
                        else if (readerMethod.TypeParameters.Length == writerMethod.TypeParameters.Length && readerMethod.Parameters.Length == writerMethod.Parameters.Length - 1)
                        {
                            for (int i = 0; i < readerMethod.Parameters.Length; i++)
                            {
                                var parameter = readerMethod.Parameters[i];
                                var parameterWriter = writerMethod.Parameters[i + 1];

                                if (parameter.Type.Name != parameterWriter.Type.Name)
                                {
                                    break;
                                }

                                if (i == readerMethod.Parameters.Length - 1)
                                {
                                    yield return new MethodPair(readerMethod, writerMethod, IsNamed: true);
                                    break;
                                }
                            }
                        }
                    }
                }
                else
                {
                    if (readerMethod.Parameters.IsEmpty && writerMethod.Parameters.Length > 0 && writerMethod.Parameters[0].Type.Name == typeStr)
                    {
                        yield return new MethodPair(readerMethod, writerMethod, IsNamed: false);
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

                                if (parameter.Type.Name != parameterWriter.Type.Name)
                                {
                                    break;
                                }

                                if (i == readerMethod.Parameters.Length - 1)
                                {
                                    yield return new MethodPair(readerMethod, writerMethod, IsNamed: false);
                                    break;
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}
