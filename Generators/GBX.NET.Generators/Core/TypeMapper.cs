using ChunkL.Structure;
using System.Collections.Immutable;
using System.Text;

namespace GBX.NET.Generators.Core;

internal static class TypeMapper
{
    private static readonly ImmutableHashSet<string> valueTypes =
    [
        "bool", "byte", "sbyte", "decimal", "double", "float",
        "int", "uint", "long", "ulong", "short", "ushort",
        "TimeSpan", "Color", "Vec2", "Vec3", "Vec4",
        "Int2", "Int3", "Int4", "Int128", "UInt128", "UInt256",
        "Byte3", "BoxAligned", "BoxInt3", "Quat", "Id",
        "TimeInt32", "TimeSingle", "Iso4", "Rect", "TransQuat"
    ];

    private static readonly ImmutableHashSet<string> keywords =
    [
        "return", "throw", "version", "versionb", "base"
    ];

    public static bool IsKeyword(PropertyType propertyType)
    {
        return keywords.Contains(propertyType.PrimaryType);
    }

    public static bool IsSimpleType(PropertyType propertyType)
    {
        return !propertyType.IsArray
            && !propertyType.IsDeprec
            && string.IsNullOrEmpty(propertyType.GenericType)
            && string.IsNullOrEmpty(propertyType.PrimaryTypeMarker)
            && string.IsNullOrEmpty(propertyType.GenericTypeMarker)
            && string.IsNullOrEmpty(propertyType.ArrayLength);
    }

    public static string ToCSharpType(PropertyType propertyType, bool isExternal)
    {
        var sb = new StringBuilder();
        if (isExternal && propertyType.IsArray) sb.Append("External<");
        sb.Append(MapPropertyType(propertyType.PrimaryType));
        if (!string.IsNullOrEmpty(propertyType.GenericType))
        {
            sb.Append('<');
            if (isExternal) sb.Append("External<");
            sb.Append(MapPropertyType(propertyType.GenericType));
            if (isExternal) sb.Append('>');
            sb.Append('>');
        }

        if (isExternal && propertyType.IsArray) sb.Append('>');

        if (propertyType.IsArray && propertyType.PrimaryType != "data")
        {
            if (propertyType.PrimaryTypeNullable)
            {
                sb.Append('?');
            }

            sb.Append("[]");
        }

        return sb.ToString();
    }

    public static bool IsReferenceType(PropertyType propertyType)
    {
        return propertyType.IsArray || !valueTypes.Contains(MapPropertyType(propertyType.PrimaryType));
    }

    public static bool IsValueType(string type)
    {
        return valueTypes.Contains(MapPropertyType(type));
    }

    public static string MapPropertyType(string type)
    {
        return type.ToLowerInvariant() switch
        {
            "int128" => "Int128",
            "uint128" => "UInt128",
            "uint256" => "UInt256",
            "int64" => "long",
            "uint64" => "ulong",
            "uint32" => "uint",
            "int32" => "int",
            "uint16" => "ushort",
            "int16" => "short",
            "uint8" => "byte",
            "int8" => "sbyte",
            "vec2" => "Vec2",
            "vec3" or "vec3_6" => "Vec3",
            "vec4" => "Vec4",
            "int2" => "Int2",
            "int3" => "Int3",
            "int4" => "Int4",
            "byte3" => "Byte3",
            "mat3" => "Mat3",
            "mat4" => "Mat4",
            "iso4" => "Iso4",
            "boxaligned" or "box" => "BoxAligned",
            "boxint3" => "BoxInt3",
            "quat" => "Quat",
            "color" => "Color",
            "rect" => "Rect",
            "transquat" => "TransQuat",
            "timeint" or "timeint32" => "TimeInt32",
            "timefloat" or "timesingle" => "TimeSingle",
            "timeofday" => nameof(TimeSpan),
            "filetime" or "systemtime" => nameof(DateTime),
            "unixtime" => nameof(DateTimeOffset),
            "ident" or "meta" => "Ident",
            "id" or "lookbackstring" => "string",
            "packdesc" or "fileref" => "PackDesc",
            "list" => "List",
            "data" => "byte[]",
            "datauint" => "uint",
            "dataint" => "int",
            "dataulong" => "ulong",
            "datalong" => "long",
            "boolbyte" or "booltext" => "bool",
            "optimizedint" => "int",
            "node" => "CMwNod",
            _ => type
        };
    }

    public static string MapSerializationType(string type, out bool noMatch)
    {
        noMatch = false;

        return type.ToLowerInvariant() switch
        {
            "int128" => "Int128",
            "uint128" => "UInt128",
            "uint256" => "UInt256",
            "int64" or "long" => nameof(Int64),
            "uint64" or "ulong" => nameof(UInt64),
            "uint32" or "uint" => nameof(UInt32),
            "int32" or "int" => nameof(Int32),
            "uint16" or "ushort" => nameof(UInt16),
            "int16" or "short" => nameof(Int16),
            "uint8" or "byte" => nameof(Byte),
            "int8" or "sbyte" => nameof(SByte),
            "float" => nameof(Single),
            "bool" or "boolbyte" or "booltext" => nameof(Boolean),
            "string" => nameof(String),
            "vec2" => "Vec2",
            "vec3" => "Vec3",
            "vec3_6" => "Vec3_6",
            "vec4" => "Vec4",
            "int2" => "Int2",
            "int3" => "Int3",
            "int4" => "Int4",
            "byte3" => "Byte3",
            "mat3" => "Mat3",
            "mat4" => "Mat4",
            "iso4" => "Iso4",
            "boxaligned" or "box" => "BoxAligned",
            "boxint3" => "BoxInt3",
            "quat" => "Quat",
            "color" => "Color",
            "rect" => "Rect",
            "transquat" => "TransQuat",
            "timeint" or "timeint32" => "TimeInt32",
            "timefloat" or "timesingle" => "TimeSingle",
            "timeofday" => "TimeOfDay",
            "filetime" => "FileTime",
            "systemtime" => "SystemTime",
            "unixtime" => "UnixTime",
            "ident" or "meta" => "Ident",
            "id" or "lookbackstring" => "IdAsString",
            "packdesc" or "fileref" => "PackDesc",
            "list" => "List",
            "data" => "Data",
            "datauint32" or "datauint" => "DataUInt32",
            "dataint32" or "dataint" => "DataInt32",
            "datauint64" or "dataulong" => "DataUInt64",
            "dataint64" or "datalong" => "DataInt64",
            "optimizedint" => "OptimizedInt",
            "node" => "NodeRef",
            _ => Default(type, out noMatch),
        };

        static string Default(string type, out bool noMatch)
        {
            noMatch = true;
            return type;
        }
    }
}
