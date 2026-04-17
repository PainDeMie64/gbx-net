using GBX.NET.Generators.Core;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using System.Collections.Immutable;
using System.Globalization;

namespace GBX.NET.Generators;

[Generator]
public class ClassFileExtensionGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var contents = context.AdditionalTextsProvider
            .Where(static file =>
                file.Path.EndsWith("Extensions.txt") && Path.GetDirectoryName(file.Path).EndsWith("Resources"))
            .Select(static (additionalText, cancellationToken) =>
            {
                var text = additionalText.GetText(cancellationToken) ?? throw new Exception("Could not get text from file.");
                return text.Lines;
            });

        context.RegisterSourceOutput(contents, GenerateSource);
    }

    private static void GenerateSource(SourceProductionContext context, TextLineCollection lines)
    {
        var classIdDict = ParseExtensions(lines);
        var w = new SourceWriter();

        w.WriteLine("namespace GBX.NET.Managers;");
        w.WriteLine();
        w.WriteLine("public static partial class ClassManager");
        w.OpenBlock();

        w.WriteLine("public static partial IEnumerable<string> GetFileExtensions(uint classId)");
        w.OpenBlock();
        w.WriteLine("return classId switch");
        w.OpenBlock();

        foreach (var pair in classIdDict)
        {
            w.WriteIndented("");
            w.WriteHex(pair.Key);
            w.Write(" => [");
            for (var i = 0; i < pair.Value.Count; i++)
            {
                if (i > 0) w.Write(", ");
                w.Write('"');
                w.Write(pair.Value[i]);
                w.Write('"');
            }
            w.WriteLineNoIndent("],");
        }

        w.WriteLine("_ => []");
        w.CloseBlock(";");
        w.CloseBlock();
        w.CloseBlock();

        context.AddSource("ClassManager.GetFileExtensions", w.ToString());
    }

    private static ImmutableDictionary<uint, List<string>> ParseExtensions(TextLineCollection lines)
    {
        var dict = ImmutableDictionary.CreateBuilder<uint, List<string>>();

        foreach (var line in lines)
        {
            var parts = line.ToString().Split(' ');
            if (parts.Length < 3) continue;

            if (!uint.TryParse(parts[0], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var classId))
                continue;

            dict[classId] = parts.Skip(2).ToList();
        }

        return dict.ToImmutable();
    }
}
