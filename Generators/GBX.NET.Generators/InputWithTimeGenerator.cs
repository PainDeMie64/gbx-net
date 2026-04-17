using GBX.NET.Generators.Core;
using Microsoft.CodeAnalysis;
using System.Text;

namespace GBX.NET.Generators;

[Generator(LanguageNames.CSharp)]
public class InputWithTimeGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var namesAndContents = context.CompilationProvider.Select(GetTypeSymbols);
        context.RegisterSourceOutput(namesAndContents, GenerateSource);
    }

    private static IEnumerable<INamedTypeSymbol> GetTypeSymbols(Compilation compilation, CancellationToken token)
    {
        var inputsNs = NamespaceHelper.GetInputsNamespace(compilation);
        if (inputsNs is null) yield break;

        foreach (var typeSymbol in NamespaceHelper.RecurseNamespaces(inputsNs)
            .SelectMany(x => x.GetTypeMembers())
            .Where(x => x.IsValueType && x.Interfaces.Any(i => i.Name.StartsWith("IInput"))))
        {
            yield return typeSymbol;
        }
    }

    private static void GenerateSource(SourceProductionContext context, IEnumerable<INamedTypeSymbol> inputSymbols)
    {
        var builder = new StringBuilder();
        builder.AppendLine("namespace GBX.NET.Inputs;");

        foreach (var symbol in inputSymbols)
        {
            var members = symbol.GetMembers()
                .OfType<IMethodSymbol>()
                .Where(x => x.MethodKind is MethodKind.Constructor)
                .FirstOrDefault()
                .Parameters
                .Where(x => x.Name != "Time")
                .Select(x => ", " + x.Name);

            builder.AppendLine();
            builder.AppendLine($"public readonly partial record struct {symbol.Name}");
            builder.AppendLine("{");
            builder.AppendLine($"    IInput IInput.WithTime(TimeInt32 time) => new {symbol.Name}(time{string.Join("", members)});");
            builder.AppendLine("}");
        }

        context.AddSource("Input.WithTime", builder.ToString());
    }
}
