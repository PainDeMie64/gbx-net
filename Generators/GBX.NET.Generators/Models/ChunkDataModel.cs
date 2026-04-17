using ChunkL.Structure;

namespace GBX.NET.Generators.Models;

internal record ChunkDataModel(
    uint Id,
    string? Description,
    bool IsSkippable,
    ChunkDefinition? ChunkLDefinition,
    ExtractedTypeInfo TypeInfo);
