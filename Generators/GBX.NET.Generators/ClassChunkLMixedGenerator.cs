using ChunkL;
using GBX.NET.Generators.Core;
using GBX.NET.Generators.Models;
using GBX.NET.Generators.SubGenerators;
using Microsoft.CodeAnalysis;
using System.Collections.Immutable;

namespace GBX.NET.Generators;

[Generator]
public partial class ClassChunkLMixedGenerator : IIncrementalGenerator
{
    public virtual void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var chunklFiles = context.AdditionalTextsProvider
            .Where(static file => file.Path.EndsWith(".chunkl", StringComparison.OrdinalIgnoreCase))
            .Select(static (chunklFile, token) =>
            {
                if (chunklFile.GetText(token)?.ToString() is not string chunklText)
                    throw new Exception("Could not get text from file.");

                using var reader = new StringReader(chunklText);

                try
                {
                    return new ChunkLFile(
                        DataModel: ChunkLSerializer.Deserialize(reader),
                        Engine: Path.GetFileName(Path.GetDirectoryName(chunklFile.Path)));
                }
                catch (Exception ex)
                {
                    throw new Exception($"Failed to parse chunkl file: {chunklFile.Path}", ex);
                }
            });

        // Build a class index from compilation: maps class name -> EngineClassData (with nested types).
        // This is a SINGLE value that changes when any engine class changes.
        var classIndex = context.CompilationProvider
            .Select(static (compilation, token) =>
            {
                var builder = ImmutableDictionary.CreateBuilder<string, EngineClassData>();

                foreach (var engineClass in NamespaceHelper.GetAllEngineClasses(compilation))
                {
                    token.ThrowIfCancellationRequested();

                    var classInfo = SymbolExtractor.Extract(engineClass);

                    var nestedBuilder = ImmutableDictionary.CreateBuilder<string, ExtractedTypeInfo>();
                    foreach (var nested in engineClass.GetTypeMembers())
                    {
                        var key = nested.Name + (nested.IsGenericType ? "<>" : "");
                        nestedBuilder[key] = SymbolExtractor.ExtractNested(nested);
                    }

                    builder[engineClass.Name] = new EngineClassData(classInfo, nestedBuilder.ToImmutable());
                }

                return (ImmutableDictionary<string, EngineClassData>)builder.ToImmutable();
            });

        // Each chunkl file is combined individually with classIndex then transformed into a ClassDataModel.
        var chunklModels = chunklFiles
            .Combine(classIndex)
            .Select(static (pair, token) =>
            {
                var chunklFile = pair.Left;
                var index = pair.Right;
                return BuildChunkLClassModel(chunklFile, index);
            });

        // Collect all models for cross-class outputs.
        var allModels = chunklModels.Collect()
            .Select(static (models, token) =>
            {
                var builder = ImmutableDictionary.CreateBuilder<string, ClassDataModel>();
                foreach (var model in models)
                {
                    builder[model.Name] = model;
                }
                return (ImmutableDictionary<string, ClassDataModel>)builder.ToImmutable();
            });

        var classIdContents = context.AdditionalTextsProvider
            .Where(static file =>
                (file.Path.EndsWith("ClassId.txt") || file.Path.EndsWith("ClassIdManual.txt"))
                && Path.GetDirectoryName(file.Path).EndsWith("Resources"))
            .Select(static (additionalText, cancellationToken) =>
            {
                var text = additionalText.GetText(cancellationToken) ?? throw new Exception("Could not get text from file.");
                return text.ToString();
            });

        var allModelsWithClassIdTxt = allModels.Combine(classIdContents.Collect());

        context.RegisterSourceOutput(allModelsWithClassIdTxt, ClassManagerGetNameIdSubGenerator.GenerateGetNameSource);
        context.RegisterSourceOutput(allModelsWithClassIdTxt, ClassManagerGetNameIdSubGenerator.GenerateGetIdSource);
        context.RegisterSourceOutput(allModels, ClassDataSubGenerator.GenerateSource);
        context.RegisterSourceOutput(allModels, ClassManagerSubGenerator.GenerateSource);
    }

    private static ClassDataModel BuildChunkLClassModel(
        ChunkLFile chunklFile,
        ImmutableDictionary<string, EngineClassData> classIndex)
    {
        var name = chunklFile.DataModel.Header.Name;
        var id = chunklFile.DataModel.Header.Id;

        var engineClassData = classIndex.GetValueOrDefault(name);
        var classInfo = engineClassData?.ClassInfo ?? ExtractedTypeInfo.Empty;

        _ = chunklFile.DataModel.Header.Features.TryGetValue("inherits", out var inherits);
        inherits ??= classInfo.BaseTypeName ?? "CMwNod";
        if (inherits == nameof(Object)) inherits = "CMwNod";
        if (name == "CMwNod") inherits = null;

        var nestedTypes = engineClassData?.NestedTypes
            ?? ImmutableDictionary<string, ExtractedTypeInfo>.Empty;

        var headerChunkDict = ImmutableDictionary.CreateBuilder<uint, ChunkDataModel>();
        var chunkDict = ImmutableDictionary.CreateBuilder<uint, ChunkDataModel>();
        var archiveDict = ImmutableDictionary.CreateBuilder<string, ArchiveDataModel>();

        foreach (var chunkDef in chunklFile.DataModel.Body.ChunkDefinitions)
        {
            var fullChunkId = chunkDef.Id > 0xFFF ? chunkDef.Id : id | chunkDef.Id;
            var isSkippable = chunkDef.Properties.ContainsKey("skippable");
            var description = chunkDef.Description;

            if (chunkDef.Properties.ContainsKey("header"))
            {
                var chunkTypeInfo = nestedTypes.GetValueOrDefault($"HeaderChunk{fullChunkId:X8}") ?? ExtractedTypeInfo.Empty;
                headerChunkDict.Add(fullChunkId, new ChunkDataModel(fullChunkId, description, isSkippable, chunkDef, chunkTypeInfo));
            }
            else
            {
                var chunkTypeInfo = nestedTypes.GetValueOrDefault($"Chunk{fullChunkId:X8}") ?? ExtractedTypeInfo.Empty;
                chunkDict.Add(fullChunkId, new ChunkDataModel(fullChunkId, description, isSkippable, chunkDef, chunkTypeInfo));
            }
        }

        var namelessArchive = default(ArchiveDataModel);
        foreach (var archiveDef in chunklFile.DataModel.Body.ArchiveDefinitions)
        {
            if (string.IsNullOrEmpty(archiveDef.Name))
            {
                namelessArchive = new ArchiveDataModel(archiveDef, classInfo);
                continue;
            }
            var archiveTypeInfo = nestedTypes.GetValueOrDefault(archiveDef.Name) ?? ExtractedTypeInfo.Empty;
            archiveDict.Add(archiveDef.Name, new ArchiveDataModel(archiveDef, archiveTypeInfo));
        }

        var enums = chunklFile.DataModel.Body.EnumDefinitions
            .ToImmutableDictionary(
                x => x.Name,
                def => new EnumDataModel(def, nestedTypes.GetValueOrDefault(def.Name) ?? ExtractedTypeInfo.Empty));

        var isAbstract = chunklFile.DataModel.Header.Features.TryGetValue("abstract", out _) || classInfo.IsAbstract;

        return new ClassDataModel(
            name, id, chunklFile.Engine, inherits,
            chunklFile.DataModel.Header.Description, classInfo,
            headerChunkDict.ToImmutable(), chunkDict.ToImmutable(),
            namelessArchive, archiveDict.ToImmutable(), enums, isAbstract);
    }
}
