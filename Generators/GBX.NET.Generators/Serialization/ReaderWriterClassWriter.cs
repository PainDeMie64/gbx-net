using Microsoft.CodeAnalysis;
using System.Text;

namespace GBX.NET.Generators.Serialization;

internal sealed class ReaderWriterClassWriter
{
    private readonly StringBuilder sb;

    public ReaderWriterClassWriter(StringBuilder sb)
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

        sb.Append("    public ");
        if (writerMethod.ReturnTypeName == "Task") sb.Append("async ");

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
        sb.AppendLine();
        sb.AppendLine("    {");

        if (writerMethod.Parameters.IsDefaultOrEmpty && !readerMethod.ReturnsVoid)
        {
            sb.Append("        ");
            sb.Append(readerMethod.ReturnTypeDisplay);
            sb.AppendLine(" value = default;");
        }

        WriteReaderCall(readerMethod, writerMethod);
        WriteWriterCall(readerMethod, writerMethod, isNullableVariant);

        if (!readerMethod.ReturnsVoid)
        {
            sb.Append("        return ");
            sb.Append(writerMethod.Parameters.IsDefaultOrEmpty ? "value" : writerMethod.Parameters[0].Name);
            sb.AppendLine(";");
        }

        sb.AppendLine("    }");
        sb.AppendLine();
    }

    public void WriteRefMethod(MethodPairData pair, bool isNullableVariant)
    {
        var readerMethod = pair.ReaderMethod;
        var writerMethod = pair.WriterMethod;
        var isNamed = pair.IsNamed;
        var methodType = readerMethod.Name.Substring("Read".Length);

        if (writerMethod.ReturnTypeName == "Task") return;

        sb.Append("    public void ");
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
        sb.Append(" => ");
        sb.Append(writerMethod.Parameters[0].Name);
        sb.Append(" = ");

        if (writerMethod.ReturnTypeName == "Task") sb.Append("await ");

        sb.Append(methodType);
        sb.Append('(');

        var first = true;
        foreach (var parameter in writerMethod.Parameters)
        {
            if (!first) sb.Append(", ");
            if (parameter.RefKind == RefKind.In) sb.Append("ref ");
            sb.Append(parameter.Name);
            first = false;
        }

        if (isNullableVariant) sb.Append(", defaultValue");

        sb.AppendLine(");");
        sb.AppendLine();
    }

    public void WriteArrayMethods(MethodPairData pair)
    {
        var readerMethod = pair.ReaderMethod;
        var writerMethod = pair.WriterMethod;
        var methodType = readerMethod.Name.Substring("Read".Length);

        for (var i = 0; i < 2; i++)
        {
            var isList = i == 1;
            for (var j = 0; j < 3; j++)
            {
                var isLengthVariant = j == 1;
                var isDeprecVariant = j == 2;

                if (!writerMethod.Parameters.IsDefaultOrEmpty)
                    sb.AppendLine("    [return: NotNullIfNotNull(nameof(value))]");

                sb.Append("    public ");
                if (isList) sb.Append("List<");
                sb.Append(readerMethod.ReturnTypeDisplay);
                sb.Append(isList ? ">? List" : "[]? Array");
                sb.Append(methodType);
                if (isDeprecVariant) sb.Append("_deprec");
                sb.Append('(');

                if (isList) sb.Append("List<");
                sb.Append(readerMethod.ReturnTypeDisplay);
                sb.Append(isList ? ">?" : "[]?");
                sb.Append(" value");
                sb.Append(isLengthVariant ? ", int length" : " = default");
                sb.AppendLine(")");
                sb.AppendLine("    {");

                sb.Append("        if (Reader is not null) ");
                sb.Append(writerMethod.Parameters.IsDefaultOrEmpty ? "value" : writerMethod.Parameters[0].Name);
                sb.Append(" = Reader.Read");
                sb.Append(isList ? "List" : "Array");
                sb.Append(methodType);
                if (isDeprecVariant) sb.Append("_deprec");
                sb.Append('(');
                if (isLengthVariant) sb.Append("length");
                sb.AppendLine(");");

                sb.Append("        Writer?.Write");
                sb.Append(isList ? "List" : "Array");
                if (isDeprecVariant) sb.Append("_deprec");
                sb.Append("(value");
                if (isLengthVariant) sb.Append(", length");
                sb.AppendLine(");");
                sb.AppendLine("        return value;");

                sb.AppendLine("    }");
                sb.AppendLine();
            }
        }

        for (var i = 0; i < 2; i++)
        {
            var isList = i == 1;
            for (var j = 0; j < 3; j++)
            {
                var isLengthVariant = j == 1;
                var isDeprecVariant = j == 2;

                sb.Append("    public void ");
                sb.Append(isList ? "List" : "Array");
                sb.Append(methodType);
                if (isDeprecVariant) sb.Append("_deprec");

                sb.Append("([NotNullIfNotNull(nameof(value))] ref ");
                if (isList) sb.Append("List<");
                sb.Append(readerMethod.ReturnTypeDisplay);
                sb.Append(isList ? ">?" : "[]?");
                sb.Append(" value");
                if (isLengthVariant) sb.Append(", int length");

                sb.Append(") => value = ");
                sb.Append(isList ? "List" : "Array");
                sb.Append(methodType);
                if (isDeprecVariant) sb.Append("_deprec");
                sb.Append("(value");
                if (isLengthVariant) sb.Append(", length");
                sb.AppendLine(");");
                sb.AppendLine();
            }
        }
    }

    private void WriteReaderCall(MethodData readerMethod, MethodData writerMethod)
    {
        if (readerMethod.ReturnsVoid)
        {
            sb.Append("        Reader?.");
        }
        else
        {
            sb.Append("        if (Reader is not null) ");
            sb.Append(writerMethod.Parameters.IsDefaultOrEmpty ? "value" : writerMethod.Parameters[0].Name);
            sb.Append(" = ");
            if (readerMethod.ReturnTypeName == "Task") sb.Append("await ");
            sb.Append("Reader.");
        }

        sb.Append(readerMethod.Name);
        ConstraintWriter.AppendTypeParameters(sb, readerMethod);
        sb.Append('(');

        var first = true;
        var skip = true;
        foreach (var parameter in writerMethod.Parameters)
        {
            if (skip) { skip = false; continue; }
            if (!first) sb.Append(", ");
            if (parameter.RefKind == RefKind.In) sb.Append("out ");
            sb.Append(parameter.Name);
            first = false;
        }

        sb.AppendLine(");");
    }

    private void WriteWriterCall(MethodData readerMethod, MethodData writerMethod, bool isNullableVariant)
    {
        if (writerMethod.ReturnTypeName == "Task")
            sb.Append("        if (Writer is not null) await Writer.");
        else
            sb.Append("        Writer?.");

        sb.Append(writerMethod.Name);
        sb.Append('(');

        var first = true;
        foreach (var parameter in writerMethod.Parameters)
        {
            if (!first) sb.Append(", ");
            sb.Append(parameter.Name);
            if (isNullableVariant && first)
                sb.Append(".GetValueOrDefault(defaultValue)");
            first = false;
        }

        sb.AppendLine(");");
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
