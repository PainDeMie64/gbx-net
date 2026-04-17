using Microsoft.CodeAnalysis;
using System.Text;

namespace GBX.NET.Generators.Serialization;

internal sealed class ReaderWriterInterfaceWriter
{
    private readonly StringBuilder sb;

    public ReaderWriterInterfaceWriter(StringBuilder sb)
    {
        this.sb = sb;
    }

    public void WriteReturnMethod(MethodPair pair, bool isNullableVariant)
    {
        var (readerMethod, writerMethod, isNamed) = pair;
        var methodType = readerMethod.Name.Substring("Read".Length);

        if (!writerMethod.Parameters.IsEmpty)
            sb.AppendLine("    [return: NotNullIfNotNull(nameof(value))]");

        sb.Append("    ");
        sb.Append(writerMethod.Parameters.Length > 0 && writerMethod.Parameters[0].Type.Name == readerMethod.ReturnType.Name
            ? writerMethod.Parameters[0].Type : readerMethod.ReturnType);

        if (isNullableVariant) sb.Append('?');
        sb.Append(' ');
        sb.Append(isNamed ? methodType : readerMethod.ReturnType.Name);

        ConstraintWriter.AppendTypeParameters(sb, readerMethod);
        sb.Append('(');

        WriteParameters(writerMethod, isNullableVariant);

        if (isNullableVariant && !writerMethod.Parameters.IsEmpty)
        {
            sb.Append(", ");
            sb.Append(writerMethod.Parameters[0].Type);
            sb.Append(" defaultValue");
        }

        if (writerMethod.Parameters.Length == 1)
            sb.Append(" = default");

        sb.Append(')');
        ConstraintWriter.AppendConstraints(sb, readerMethod);
        sb.AppendLine(";");
    }

    public void WriteRefMethod(MethodPair pair, bool isNullableVariant)
    {
        var (readerMethod, writerMethod, isNamed) = pair;
        var methodType = readerMethod.Name.Substring("Read".Length);

        if (writerMethod.ReturnType.Name == "Task") return;

        sb.Append("    void ");
        sb.Append(isNamed ? methodType : readerMethod.ReturnType.Name);
        ConstraintWriter.AppendTypeParameters(sb, readerMethod);

        sb.Append("([NotNullIfNotNull(nameof(value))] ref ");

        WriteParameters(writerMethod, isNullableVariant);

        if (isNullableVariant && !writerMethod.Parameters.IsEmpty)
        {
            sb.Append(", ");
            sb.Append(writerMethod.Parameters[0].Type);
            sb.Append(" defaultValue = default");
        }

        sb.Append(')');
        ConstraintWriter.AppendConstraints(sb, readerMethod);
        sb.AppendLine(";");
    }

    public void WriteArrayInterfaceMethods(MethodPair pair)
    {
        var (readerMethod, _, _) = pair;
        var methodType = readerMethod.Name.Substring("Read".Length);

        for (var i = 0; i < 2; i++)
        {
            var isRef = i == 1;
            for (var j = 0; j < 2; j++)
            {
                var isList = j == 1;
                for (var k = 0; k < 3; k++)
                {
                    sb.Append("    ");

                    if (isRef)
                    {
                        sb.Append("void ");
                    }
                    else
                    {
                        if (isList) sb.Append("List<");
                        sb.Append(readerMethod.ReturnType);
                        sb.Append(isList ? ">? " : "[]? ");
                    }

                    sb.Append(isList ? "List" : "Array");
                    sb.Append(methodType);
                    if (k == 2) sb.Append("_deprec");
                    sb.Append('(');

                    if (isRef) sb.Append("ref ");

                    if (isList)
                    {
                        sb.Append("List<");
                        sb.Append(readerMethod.ReturnType);
                        sb.Append(">?");
                    }
                    else
                    {
                        sb.Append(readerMethod.ReturnType);
                        sb.Append("[]?");
                    }

                    sb.Append(" value");

                    if (k == 0 && !isRef) sb.Append(" = default");
                    else if (k == 1) sb.Append(", int length");

                    sb.AppendLine(");");
                }
            }
        }
    }

    private void WriteParameters(IMethodSymbol writerMethod, bool isNullableVariant)
    {
        var first = true;
        foreach (var parameter in writerMethod.Parameters)
        {
            if (!first) sb.Append(", ");

            if (isNullableVariant && first)
            {
                sb.Append(parameter.Type);
                sb.Append("? ");
                sb.Append(parameter.Name);
            }
            else if (parameter.RefKind == RefKind.In)
            {
                sb.Append("ref ");
                sb.Append(parameter.Type);
                sb.Append(' ');
                sb.Append(parameter.Name);
            }
            else
            {
                sb.Append(parameter);
            }

            WriteDefaultValue(parameter);
            first = false;
        }
    }

    private void WriteDefaultValue(IParameterSymbol parameter)
    {
        if (!parameter.HasExplicitDefaultValue) return;

        sb.Append(" = ");
        sb.Append(parameter.ExplicitDefaultValue switch
        {
            bool b => b ? "true" : "false",
            string s => $"\"{s}\"",
            null => "default",
            _ => parameter.ExplicitDefaultValue
        });
    }
}
