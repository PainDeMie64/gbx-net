using System.Text;

namespace GBX.NET.Generators.Serialization;

internal static class ConstraintWriter
{
    public static void AppendConstraints(StringBuilder sb, MethodData method)
    {
        if (method.TypeParameters.Length <= 0) return;

        foreach (var typeParameter in method.TypeParameters)
        {
            if (!typeParameter.HasValueTypeConstraint && typeParameter.ConstraintTypeDisplays.IsDefaultOrEmpty && !typeParameter.HasConstructorConstraint)
                continue;

            sb.Append(" where ");
            sb.Append(typeParameter.Name);
            sb.Append(" : ");

            if (typeParameter.HasValueTypeConstraint)
            {
                sb.Append("struct");
            }
            else
            {
                var firstType = true;
                foreach (var constraintTypeDisplay in typeParameter.ConstraintTypeDisplays)
                {
                    if (!firstType) sb.Append(", ");
                    sb.Append(constraintTypeDisplay);
                    firstType = false;
                }
            }

            if (typeParameter.HasConstructorConstraint)
            {
                sb.Append(", new()");
            }
        }
    }

    public static void AppendTypeParameters(StringBuilder sb, MethodData method)
    {
        if (method.TypeParameters.Length == 0) return;

        sb.Append('<');
        var first = true;
        foreach (var tp in method.TypeParameters)
        {
            if (!first) sb.Append(", ");
            sb.Append(tp.Name);
            first = false;
        }
        sb.Append('>');
    }
}
