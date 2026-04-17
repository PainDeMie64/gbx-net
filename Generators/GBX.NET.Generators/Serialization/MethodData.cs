using GBX.NET.Generators.Core;
using Microsoft.CodeAnalysis;

namespace GBX.NET.Generators.Serialization;

internal sealed class MethodData : IEquatable<MethodData>
{
    public string Name { get; }
    public string ReturnTypeName { get; }
    public string ReturnTypeDisplay { get; }
    public bool ReturnTypeIsValueType { get; }
    public NullableAnnotation ReturnNullableAnnotation { get; }
    public bool ReturnsVoid { get; }
    public EquatableArray<ParameterData> Parameters { get; }
    public EquatableArray<TypeParameterData> TypeParameters { get; }

    public MethodData(
        string name,
        string returnTypeName,
        string returnTypeDisplay,
        bool returnTypeIsValueType,
        NullableAnnotation returnNullableAnnotation,
        bool returnsVoid,
        EquatableArray<ParameterData> parameters,
        EquatableArray<TypeParameterData> typeParameters)
    {
        Name = name;
        ReturnTypeName = returnTypeName;
        ReturnTypeDisplay = returnTypeDisplay;
        ReturnTypeIsValueType = returnTypeIsValueType;
        ReturnNullableAnnotation = returnNullableAnnotation;
        ReturnsVoid = returnsVoid;
        Parameters = parameters;
        TypeParameters = typeParameters;
    }

    public bool Equals(MethodData? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Name == other.Name
            && ReturnTypeName == other.ReturnTypeName
            && ReturnTypeDisplay == other.ReturnTypeDisplay
            && ReturnTypeIsValueType == other.ReturnTypeIsValueType
            && ReturnNullableAnnotation == other.ReturnNullableAnnotation
            && ReturnsVoid == other.ReturnsVoid
            && Parameters.Equals(other.Parameters)
            && TypeParameters.Equals(other.TypeParameters);
    }

    public override bool Equals(object? obj) => Equals(obj as MethodData);

    public override int GetHashCode()
    {
        var hash = Name.GetHashCode();
        hash = hash * 31 + ReturnTypeName.GetHashCode();
        hash = hash * 31 + ReturnTypeDisplay.GetHashCode();
        hash = hash * 31 + ReturnTypeIsValueType.GetHashCode();
        hash = hash * 31 + ReturnNullableAnnotation.GetHashCode();
        hash = hash * 31 + ReturnsVoid.GetHashCode();
        hash = hash * 31 + Parameters.GetHashCode();
        hash = hash * 31 + TypeParameters.GetHashCode();
        return hash;
    }
}
