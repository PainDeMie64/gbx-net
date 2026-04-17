using ChunkL.Structure;
using GBX.NET.Generators.Core;

namespace GBX.NET.Generators.ChunkL;

internal static class PropertyTypeExtensions
{
    public static bool IsKeyword(this PropertyType propertyType) => TypeMapper.IsKeyword(propertyType);
    public static bool IsSimpleType(this PropertyType propertyType) => TypeMapper.IsSimpleType(propertyType);
    public static string ToCSharpType(this PropertyType propertyType, bool isExternal) => TypeMapper.ToCSharpType(propertyType, isExternal);
    public static bool IsReferenceType(this PropertyType propertyType) => TypeMapper.IsReferenceType(propertyType);
    public static bool IsValueType(string type) => TypeMapper.IsValueType(type);
    public static string MapType(string type) => TypeMapper.MapPropertyType(type);
}
