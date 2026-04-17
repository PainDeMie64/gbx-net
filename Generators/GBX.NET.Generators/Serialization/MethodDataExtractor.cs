using GBX.NET.Generators.Core;
using Microsoft.CodeAnalysis;
using System.Collections.Immutable;

namespace GBX.NET.Generators.Serialization;

internal static class MethodDataExtractor
{

    public static MethodData Extract(IMethodSymbol method)
    {
        var parameters = method.Parameters.Select(ExtractParameter).ToImmutableArray();
        var typeParameters = method.TypeParameters.Select(ExtractTypeParameter).ToImmutableArray();

        return new MethodData(
            name: method.Name,
            returnTypeName: method.ReturnType.Name,
            returnTypeDisplay: method.ReturnType.ToDisplayString(),
            returnTypeIsValueType: method.ReturnType.IsValueType,
            returnNullableAnnotation: method.ReturnType.NullableAnnotation,
            returnsVoid: method.ReturnsVoid,
            parameters: new EquatableArray<ParameterData>(parameters),
            typeParameters: new EquatableArray<TypeParameterData>(typeParameters));
    }

    public static ParameterData ExtractParameter(IParameterSymbol parameter)
    {
        string? defaultValueDisplay = null;
        if (parameter.HasExplicitDefaultValue)
        {
            defaultValueDisplay = parameter.ExplicitDefaultValue switch
            {
                bool b => b ? "true" : "false",
                string s => $"\"{s}\"",
                null => "default",
                _ => parameter.ExplicitDefaultValue.ToString()
            };
        }

        return new ParameterData(
            name: parameter.Name,
            typeName: parameter.Type.Name,
            typeDisplay: parameter.Type.ToDisplayString(),
            typeIsValueType: parameter.Type.IsValueType,
            refKind: parameter.RefKind,
            hasExplicitDefaultValue: parameter.HasExplicitDefaultValue,
            defaultValueDisplay: defaultValueDisplay,
            parameterDisplay: parameter.ToDisplayString());
    }

    public static TypeParameterData ExtractTypeParameter(ITypeParameterSymbol typeParam)
    {
        var constraints = typeParam.ConstraintTypes
            .Select(ct => ct.ToDisplayString())
            .ToImmutableArray();

        return new TypeParameterData(
            name: typeParam.Name,
            hasValueTypeConstraint: typeParam.HasValueTypeConstraint,
            hasConstructorConstraint: typeParam.HasConstructorConstraint,
            constraintTypeDisplays: new EquatableArray<string>(constraints));
    }
}
