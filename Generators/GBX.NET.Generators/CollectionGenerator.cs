using GBX.NET.Generators.Core;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace GBX.NET.Generators;

[Generator]
public class CollectionGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var contents = context.AdditionalTextsProvider
            .Where(static file =>
                file.Path.EndsWith("CollectionId.txt") && Path.GetDirectoryName(file.Path).EndsWith("Resources"))
            .Select(static (additionalText, cancellationToken) =>
            {
                var text = additionalText.GetText(cancellationToken) ?? throw new Exception("Could not get text from file.");
                return text.Lines;
            });

        context.RegisterSourceOutput(contents, GenerateSource);
    }

    private static void GenerateSource(SourceProductionContext context, TextLineCollection lines)
    {
        var entries = ParseEntries(lines);
        var w = new SourceWriter();

        w.WriteLine("using System.Collections.Immutable;");
        w.WriteLine();
        w.WriteLine("namespace GBX.NET.Managers;");
        w.WriteLine();
        w.WriteLine("public static partial class CollectionManager");
        w.OpenBlock();

        w.WriteLine("public static ImmutableDictionary<int, string> Collections { get; } = new Dictionary<int, string>()");
        w.OpenBlock();
        foreach (var (id, name) in entries)
        {
            w.WriteIndented("[");
            w.Write(id);
            w.Write("] = \"");
            w.Write(name);
            w.WriteLineNoIndent("\",");
        }
        w.CloseBlock(".ToImmutableDictionary();");
        w.WriteLine();

        w.WriteLine("public static partial string? GetName(int id) => id switch");
        w.OpenBlock();
        foreach (var (id, name) in entries)
        {
            w.WriteIndented("");
            w.Write(id);
            w.Write(" => \"");
            w.Write(name);
            w.WriteLineNoIndent("\",");
        }
        w.WriteLine("_ => CustomCollections.TryGetValue(id, out var v) ? v : null");
        w.CloseBlock(";");

        w.CloseBlock();

        context.AddSource("CollectionManager", w.ToString());
    }

    private static List<(int Id, string Name)> ParseEntries(TextLineCollection lines)
    {
        var entries = new List<(int, string)>();
        foreach (var line in lines)
        {
            var parts = line.ToString().Split(' ');
            entries.Add((int.Parse(parts[0]), parts[1]));
        }
        return entries;
    }
}
