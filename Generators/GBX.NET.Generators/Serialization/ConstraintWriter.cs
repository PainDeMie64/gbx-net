using Microsoft.CodeAnalysis;
using System.Text;

namespace GBX.NET.Generators.Serialization;

internal static class ConstraintWriter
{
    public static void AppendConstraints(StringBuilder sb, IMethodSymbol methodSymbol)
    {
        if (methodSymbol.TypeParameters.Length <= 0) return;

        foreach (var typeParameter in methodSymbol.TypeParameters)
        {
            if (!typeParameter.HasValueTypeConstraint && typeParameter.ConstraintTypes.IsDefaultOrEmpty && !typeParameter.HasConstructorConstraint)
                continue;

            sb.Append(" where ");
            sb.Append(typeParameter);
            sb.Append(" : ");

            if (typeParameter.HasValueTypeConstraint)
            {
                sb.Append("struct");
            }
            else
            {
                var firstType = true;
                foreach (var constraintType in typeParameter.ConstraintTypes)
                {
                    if (!firstType) sb.Append(", ");
                    sb.Append(constraintType);
                    firstType = false;
                }
            }

            if (typeParameter.HasConstructorConstraint)
            {
                sb.Append(", new()");
            }
        }
    }

    public static void AppendTypeParameters(StringBuilder sb, IMethodSymbol method)
    {
        if (method.TypeParameters.Length == 0) return;

        sb.Append('<');
        var first = true;
        foreach (var tp in method.TypeParameters)
        {
            if (!first) sb.Append(", ");
            sb.Append(tp);
            first = false;
        }
        sb.Append('>');
    }
}
