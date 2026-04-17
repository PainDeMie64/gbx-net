using GBX.NET.Generators.Core;

namespace GBX.NET.Generators.Models;

internal sealed class ExtractedTypeInfo : IEquatable<ExtractedTypeInfo>
{
    public static readonly ExtractedTypeInfo Empty = new(
        null, false, false, true,
        EquatableArray<string>.Empty,
        EquatableArray<string>.Empty,
        EquatableArray<NameTypePair>.Empty,
        EquatableArray<NameTypePair>.Empty,
        EquatableArray<string>.Empty,
        EquatableArray<string>.Empty,
        false, false, null, null);

    public string? BaseTypeName { get; }
    public bool IsAbstract { get; }
    public bool IsValueType { get; }
    public bool HasParameterlessCtor { get; }
    public EquatableArray<string> InterfaceNames { get; }
    public EquatableArray<string> AllInterfaceNames { get; }
    public EquatableArray<NameTypePair> Properties { get; }
    public EquatableArray<NameTypePair> Fields { get; }
    public EquatableArray<string> NestedTypeNames { get; }
    public EquatableArray<string> MethodSignatures { get; }
    public bool HasClassAttribute { get; }
    public bool HasWriteNotSupportedAttribute { get; }
    public AttributeOptions? ArchiveGenOptions { get; }
    public AttributeOptions? ChunkGenOptions { get; }

    public ExtractedTypeInfo(
        string? baseTypeName, bool isAbstract, bool isValueType, bool hasParameterlessCtor,
        EquatableArray<string> interfaceNames, EquatableArray<string> allInterfaceNames,
        EquatableArray<NameTypePair> properties, EquatableArray<NameTypePair> fields,
        EquatableArray<string> nestedTypeNames,
        EquatableArray<string> methodSignatures,
        bool hasClassAttribute, bool hasWriteNotSupportedAttribute,
        AttributeOptions? archiveGenOptions, AttributeOptions? chunkGenOptions)
    {
        BaseTypeName = baseTypeName;
        IsAbstract = isAbstract;
        IsValueType = isValueType;
        HasParameterlessCtor = hasParameterlessCtor;
        InterfaceNames = interfaceNames;
        AllInterfaceNames = allInterfaceNames;
        Properties = properties;
        Fields = fields;
        NestedTypeNames = nestedTypeNames;
        MethodSignatures = methodSignatures;
        HasClassAttribute = hasClassAttribute;
        HasWriteNotSupportedAttribute = hasWriteNotSupportedAttribute;
        ArchiveGenOptions = archiveGenOptions;
        ChunkGenOptions = chunkGenOptions;
    }

    public bool HasStaticMember(string name) =>
        MethodSignatures.Any(s => s == "static:" + name);

    public bool HasMethod(string name, params string[] paramTypeNames)
    {
        var sig = name + "(" + string.Join(",", paramTypeNames) + ")";
        return MethodSignatures.Any(s => s == sig);
    }

    public bool HasVirtualOrOverrideMethod(string name, params string[] paramTypeNames)
    {
        var sig = "virtual:" + name + "(" + string.Join(",", paramTypeNames) + ")";
        return MethodSignatures.Any(s => s == sig);
    }

    public bool Equals(ExtractedTypeInfo? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return BaseTypeName == other.BaseTypeName
            && IsAbstract == other.IsAbstract
            && IsValueType == other.IsValueType
            && HasParameterlessCtor == other.HasParameterlessCtor
            && InterfaceNames.Equals(other.InterfaceNames)
            && AllInterfaceNames.Equals(other.AllInterfaceNames)
            && Properties.Equals(other.Properties)
            && Fields.Equals(other.Fields)
            && NestedTypeNames.Equals(other.NestedTypeNames)
            && MethodSignatures.Equals(other.MethodSignatures)
            && HasClassAttribute == other.HasClassAttribute
            && HasWriteNotSupportedAttribute == other.HasWriteNotSupportedAttribute
            && Equals(ArchiveGenOptions, other.ArchiveGenOptions)
            && Equals(ChunkGenOptions, other.ChunkGenOptions);
    }

    public override bool Equals(object? obj) => Equals(obj as ExtractedTypeInfo);

    public override int GetHashCode()
    {
        unchecked
        {
            int hash = 17;
            hash = hash * 31 + (BaseTypeName?.GetHashCode() ?? 0);
            hash = hash * 31 + IsAbstract.GetHashCode();
            hash = hash * 31 + IsValueType.GetHashCode();
            return hash;
        }
    }
}

internal sealed class NameTypePair : IEquatable<NameTypePair>
{
    public string Name { get; }
    public string TypeDisplayString { get; }

    public NameTypePair(string name, string typeDisplayString)
    {
        Name = name;
        TypeDisplayString = typeDisplayString;
    }

    public bool Equals(NameTypePair? other)
    {
        if (other is null) return false;
        return Name == other.Name && TypeDisplayString == other.TypeDisplayString;
    }

    public override bool Equals(object? obj) => Equals(obj as NameTypePair);
    public override int GetHashCode() => unchecked(Name.GetHashCode() * 31 + TypeDisplayString.GetHashCode());
}

internal sealed class AttributeOptions : IEquatable<AttributeOptions>
{
    public int StructureKind { get; }
    public bool PrivateSet { get; }

    public AttributeOptions(int structureKind, bool privateSet)
    {
        StructureKind = structureKind;
        PrivateSet = privateSet;
    }

    public bool Equals(AttributeOptions? other)
    {
        if (other is null) return false;
        return StructureKind == other.StructureKind && PrivateSet == other.PrivateSet;
    }

    public override bool Equals(object? obj) => Equals(obj as AttributeOptions);
    public override int GetHashCode() => unchecked(StructureKind * 31 + PrivateSet.GetHashCode());
}
