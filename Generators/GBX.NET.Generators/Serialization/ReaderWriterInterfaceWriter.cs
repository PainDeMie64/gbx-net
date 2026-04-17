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

    public void WriteReturnMethod(MethodPairData pair, bool isNullableVariant)
    {
        var readerMethod = pair.ReaderMethod;
        var writerMethod = pair.WriterMethod;
        var isNamed = pair.IsNamed;
        var methodType = readerMethod.Name.Substring("Read".Length);

        if (!writerMethod.Parameters.IsDefaultOrEmpty)
            sb.AppendLine("    [return: NotNullIfNotNull(nameof(value))]");

        sb.Append("    ");
        sb.Append(writerMethod.Parameters.Length > 0 && writerMethod.Parameters[0].TypeName == readerMethod.ReturnTypeName
            ? writerMethod.Parameters[0].TypeDisplay : readerMethod.ReturnTypeDisplay);

        if (isNullableVariant) sb.Append('?');
        sb.Append(' ');
        sb.Append(isNamed ? methodType : readerMethod.ReturnTypeName);

        ConstraintWriter.AppendTypeParameters(sb, readerMethod);
        sb.Append('(');

        WriteParameters(writerMethod, isNullableVariant);

        if (isNullableVariant && !writerMethod.Parameters.IsDefaultOrEmpty)
        {
            sb.Append(", ");
            sb.Append(writerMethod.Parameters[0].TypeDisplay);
            sb.Append(" defaultValue");
        }

        if (writerMethod.Parameters.Length == 1)
            sb.Append(" = default");

        sb.Append(')');
        ConstraintWriter.AppendConstraints(sb, readerMethod);
        sb.AppendLine(";");
    }

    public void WriteRefMethod(MethodPairData pair, bool isNullableVariant)
    {
        var readerMethod = pair.ReaderMethod;
        var writerMethod = pair.WriterMethod;
        var isNamed = pair.IsNamed;
        var methodType = readerMethod.Name.Substring("Read".Length);

        if (writerMethod.ReturnTypeName == "Task") return;

        sb.Append("    void ");
        sb.Append(isNamed ? methodType : readerMethod.ReturnTypeName);
        ConstraintWriter.AppendTypeParameters(sb, readerMethod);

        sb.Append("([NotNullIfNotNull(nameof(value))] ref ");

        WriteParameters(writerMethod, isNullableVariant);

        if (isNullableVariant && !writerMethod.Parameters.IsDefaultOrEmpty)
        {
            sb.Append(", ");
            sb.Append(writerMethod.Parameters[0].TypeDisplay);
            sb.Append(" defaultValue = default");
        }

        sb.Append(')');
        ConstraintWriter.AppendConstraints(sb, readerMethod);
        sb.AppendLine(";");
    }

    public void WriteArrayInterfaceMethods(MethodPairData pair)
    {
        var readerMethod = pair.ReaderMethod;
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
                        sb.Append(readerMethod.ReturnTypeDisplay);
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
                        sb.Append(readerMethod.ReturnTypeDisplay);
                        sb.Append(">?");
                    }
                    else
                    {
                        sb.Append(readerMethod.ReturnTypeDisplay);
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

    private void WriteParameters(MethodData writerMethod, bool isNullableVariant)
    {
        var first = true;
        foreach (var parameter in writerMethod.Parameters)
        {
            if (!first) sb.Append(", ");

            if (isNullableVariant && first)
            {
                sb.Append(parameter.TypeDisplay);
                sb.Append("? ");
                sb.Append(parameter.Name);
            }
            else if (parameter.RefKind == RefKind.In)
            {
                sb.Append("ref ");
                sb.Append(parameter.TypeDisplay);
                sb.Append(' ');
                sb.Append(parameter.Name);
            }
            else
            {
                sb.Append(parameter.ParameterDisplay);
            }

            WriteDefaultValue(parameter);
            first = false;
        }
    }

    private void WriteDefaultValue(ParameterData parameter)
    {
        if (!parameter.HasExplicitDefaultValue) return;

        sb.Append(" = ");
        sb.Append(parameter.DefaultValueDisplay);
    }
}
