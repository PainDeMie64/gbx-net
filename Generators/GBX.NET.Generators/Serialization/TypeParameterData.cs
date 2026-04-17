using GBX.NET.Generators.Core;

namespace GBX.NET.Generators.Serialization;

internal sealed class TypeParameterData : IEquatable<TypeParameterData>
{
    public string Name { get; }
    public bool HasValueTypeConstraint { get; }
    public bool HasConstructorConstraint { get; }
    public EquatableArray<string> ConstraintTypeDisplays { get; }

    public TypeParameterData(
        string name,
        bool hasValueTypeConstraint,
        bool hasConstructorConstraint,
        EquatableArray<string> constraintTypeDisplays)
    {
        Name = name;
        HasValueTypeConstraint = hasValueTypeConstraint;
        HasConstructorConstraint = hasConstructorConstraint;
        ConstraintTypeDisplays = constraintTypeDisplays;
    }

    public bool Equals(TypeParameterData? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Name == other.Name
            && HasValueTypeConstraint == other.HasValueTypeConstraint
            && HasConstructorConstraint == other.HasConstructorConstraint
            && ConstraintTypeDisplays.Equals(other.ConstraintTypeDisplays);
    }

    public override bool Equals(object? obj) => Equals(obj as TypeParameterData);

    public override int GetHashCode()
    {
        var hash = Name.GetHashCode();
        hash = hash * 31 + HasValueTypeConstraint.GetHashCode();
        hash = hash * 31 + HasConstructorConstraint.GetHashCode();
        hash = hash * 31 + ConstraintTypeDisplays.GetHashCode();
        return hash;
    }
}
