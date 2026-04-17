using ChunkL.Structure;

namespace GBX.NET.Generators.Models;

internal record EnumDataModel(
    EnumDefinition ChunkLDefinition,
    ExtractedTypeInfo TypeInfo);
