using Microsoft.CodeAnalysis;

namespace GBX.NET.Generators.Serialization;

internal sealed class ParameterData : IEquatable<ParameterData>
{
    public string Name { get; }
    public string TypeName { get; }
    public string TypeDisplay { get; }
    public bool TypeIsValueType { get; }
    public RefKind RefKind { get; }
    public bool HasExplicitDefaultValue { get; }
    public string? DefaultValueDisplay { get; }

    /// <summary>
    /// The full display of the parameter as it appears in a declaration (e.g. "int value" or "in int value").
    /// This matches IParameterSymbol.ToString().
    /// </summary>
    public string ParameterDisplay { get; }

    public ParameterData(
        string name,
        string typeName,
        string typeDisplay,
        bool typeIsValueType,
        RefKind refKind,
        bool hasExplicitDefaultValue,
        string? defaultValueDisplay,
        string parameterDisplay)
    {
        Name = name;
        TypeName = typeName;
        TypeDisplay = typeDisplay;
        TypeIsValueType = typeIsValueType;
        RefKind = refKind;
        HasExplicitDefaultValue = hasExplicitDefaultValue;
        DefaultValueDisplay = defaultValueDisplay;
        ParameterDisplay = parameterDisplay;
    }

    public bool Equals(ParameterData? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Name == other.Name
            && TypeName == other.TypeName
            && TypeDisplay == other.TypeDisplay
            && TypeIsValueType == other.TypeIsValueType
            && RefKind == other.RefKind
            && HasExplicitDefaultValue == other.HasExplicitDefaultValue
            && DefaultValueDisplay == other.DefaultValueDisplay
            && ParameterDisplay == other.ParameterDisplay;
    }

    public override bool Equals(object? obj) => Equals(obj as ParameterData);

    public override int GetHashCode()
    {
        var hash = Name.GetHashCode();
        hash = hash * 31 + TypeName.GetHashCode();
        hash = hash * 31 + TypeDisplay.GetHashCode();
        hash = hash * 31 + TypeIsValueType.GetHashCode();
        hash = hash * 31 + RefKind.GetHashCode();
        hash = hash * 31 + HasExplicitDefaultValue.GetHashCode();
        hash = hash * 31 + (DefaultValueDisplay?.GetHashCode() ?? 0);
        hash = hash * 31 + ParameterDisplay.GetHashCode();
        return hash;
    }
}
