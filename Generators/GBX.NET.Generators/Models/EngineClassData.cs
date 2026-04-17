using System.Collections.Immutable;

namespace GBX.NET.Generators.Models;

internal sealed class EngineClassData : IEquatable<EngineClassData>
{
    public ExtractedTypeInfo ClassInfo { get; }
    public ImmutableDictionary<string, ExtractedTypeInfo> NestedTypes { get; }

    public EngineClassData(ExtractedTypeInfo classInfo, ImmutableDictionary<string, ExtractedTypeInfo> nestedTypes)
    {
        ClassInfo = classInfo;
        NestedTypes = nestedTypes;
    }

    public bool Equals(EngineClassData? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        if (!ClassInfo.Equals(other.ClassInfo)) return false;
        if (NestedTypes.Count != other.NestedTypes.Count) return false;

        foreach (var pair in NestedTypes)
        {
            if (!other.NestedTypes.TryGetValue(pair.Key, out var otherVal) || !pair.Value.Equals(otherVal))
                return false;
        }

        return true;
    }

    public override bool Equals(object? obj) => Equals(obj as EngineClassData);

    public override int GetHashCode()
    {
        unchecked
        {
            return ClassInfo.GetHashCode() * 31 + NestedTypes.Count;
        }
    }
}
