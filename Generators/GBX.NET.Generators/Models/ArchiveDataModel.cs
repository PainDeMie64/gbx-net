using ChunkL.Structure;

namespace GBX.NET.Generators.Models;

internal record ArchiveDataModel(
    ArchiveDefinition? ChunkLDefinition,
    ExtractedTypeInfo TypeInfo);
