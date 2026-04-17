using GBX.NET.Generators.Core;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using System.Collections.Immutable;
using System.Globalization;

namespace GBX.NET.Generators;

[Generator]
public class ClassWrapUnwrapGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var wrapContents = context.AdditionalTextsProvider
            .Where(static file =>
                file.Path.EndsWith("Wrap.txt") && Path.GetDirectoryName(file.Path).EndsWith("Resources"))
            .Select(static (additionalText, cancellationToken) =>
            {
                var text = additionalText.GetText(cancellationToken) ?? throw new Exception("Could not get text from file.");
                return text.Lines;
            });

        var unwrapContents = context.AdditionalTextsProvider
            .Where(static file =>
                file.Path.EndsWith("Unwrap.txt") && Path.GetDirectoryName(file.Path).EndsWith("Resources"))
            .Select(static (additionalText, cancellationToken) =>
            {
                var text = additionalText.GetText(cancellationToken) ?? throw new Exception("Could not get text from file.");
                return text.Lines;
            });

        context.RegisterSourceOutput(wrapContents, (ctx, lines) => GenerateSource(ctx, lines, "Wrap"));
        context.RegisterSourceOutput(unwrapContents, (ctx, lines) => GenerateSource(ctx, lines, "Unwrap"));
    }

    private static void GenerateSource(SourceProductionContext context, TextLineCollection lines, string name)
    {
        var classIdDict = ParseMappings(lines);
        var w = new SourceWriter();

        w.WriteLine("namespace GBX.NET.Managers;");
        w.WriteLine();
        w.WriteLine("public static partial class ClassManager");
        w.OpenBlock();

        w.WriteIndented("internal static partial uint ");
        w.Write(name);
        w.WriteLineNoIndent("(uint classId)");
        w.OpenBlock();
        w.WriteLine("var chunkPart = classId & 0x00000FFF;");
        w.WriteLine("var classPart = classId & 0xFFFFF000;");
        w.WriteLine();
        w.WriteLine("switch (classPart)");
        w.OpenBlock();

        foreach (var pair in classIdDict)
        {
            w.WriteIndented("case ");
            w.WriteHex(pair.Key);
            w.Write(": classPart = ");
            w.WriteHex(pair.Value);
            w.WriteLineNoIndent("; break;");
        }

        w.CloseBlock();
        w.WriteLine();
        w.WriteLine("return classPart | chunkPart;");
        w.CloseBlock();
        w.CloseBlock();

        context.AddSource($"ClassManager.{name}", w.ToString());
    }

    private static ImmutableDictionary<uint, uint> ParseMappings(TextLineCollection lines)
    {
        var dict = ImmutableDictionary.CreateBuilder<uint, uint>();

        foreach (var line in lines)
        {
            var split = line.ToString().Split(' ');
            if (split.Length != 2) continue;

            if (!uint.TryParse(split[0], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var from)) continue;
            if (!uint.TryParse(split[1], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var to)) continue;

            dict.Add(from, to);
        }

        return dict.ToImmutable();
    }
}
