using System.Collections.Immutable;

namespace GBX.NET.Generators.Models;

internal record ClassDataModel(
    string Name,
    uint? Id,
    string Engine,
    string? Inherits,
    string? Description,
    ExtractedTypeInfo TypeInfo,
    ImmutableDictionary<uint, ChunkDataModel> HeaderChunks,
    ImmutableDictionary<uint, ChunkDataModel> Chunks,
    ArchiveDataModel? NamelessArchive,
    ImmutableDictionary<string, ArchiveDataModel> Archives,
    ImmutableDictionary<string, EnumDataModel> Enums,
    bool IsAbstract);
