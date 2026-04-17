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

    public void WriteReturnMethod(MethodPair pair, bool isNullableVariant)
    {
        var (readerMethod, writerMethod, isNamed) = pair;
        var methodType = readerMethod.Name.Substring("Read".Length);

        if (!writerMethod.Parameters.IsEmpty)
            sb.AppendLine("    [return: NotNullIfNotNull(nameof(value))]");

        sb.Append("    public ");
        if (writerMethod.ReturnType.Name == "Task") sb.Append("async ");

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
        sb.AppendLine();
        sb.AppendLine("    {");

        if (writerMethod.Parameters.IsEmpty && !readerMethod.ReturnsVoid)
        {
            sb.Append("        ");
            sb.Append(readerMethod.ReturnType);
            sb.AppendLine(" value = default;");
        }

        WriteReaderCall(readerMethod, writerMethod);
        WriteWriterCall(readerMethod, writerMethod, isNullableVariant);

        if (!readerMethod.ReturnsVoid)
        {
            sb.Append("        return ");
            sb.Append(writerMethod.Parameters.IsEmpty ? "value" : writerMethod.Parameters[0].Name);
            sb.AppendLine(";");
        }

        sb.AppendLine("    }");
        sb.AppendLine();
    }

    public void WriteRefMethod(MethodPair pair, bool isNullableVariant)
    {
        var (readerMethod, writerMethod, isNamed) = pair;
        var methodType = readerMethod.Name.Substring("Read".Length);

        if (writerMethod.ReturnType.Name == "Task") return;

        sb.Append("    public void ");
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
        sb.Append(" => ");
        sb.Append(writerMethod.Parameters[0].Name);
        sb.Append(" = ");

        if (writerMethod.ReturnType.Name == "Task") sb.Append("await ");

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

    public void WriteArrayMethods(MethodPair pair)
    {
        var (readerMethod, writerMethod, _) = pair;
        var methodType = readerMethod.Name.Substring("Read".Length);

        for (var i = 0; i < 2; i++)
        {
            var isList = i == 1;
            for (var j = 0; j < 3; j++)
            {
                var isLengthVariant = j == 1;
                var isDeprecVariant = j == 2;

                if (!writerMethod.Parameters.IsEmpty)
                    sb.AppendLine("    [return: NotNullIfNotNull(nameof(value))]");

                sb.Append("    public ");
                if (isList) sb.Append("List<");
                sb.Append(readerMethod.ReturnType);
                sb.Append(isList ? ">? List" : "[]? Array");
                sb.Append(methodType);
                if (isDeprecVariant) sb.Append("_deprec");
                sb.Append('(');

                if (isList) sb.Append("List<");
                sb.Append(readerMethod.ReturnType);
                sb.Append(isList ? ">?" : "[]?");
                sb.Append(" value");
                sb.Append(isLengthVariant ? ", int length" : " = default");
                sb.AppendLine(")");
                sb.AppendLine("    {");

                sb.Append("        if (Reader is not null) ");
                sb.Append(writerMethod.Parameters.IsEmpty ? "value" : writerMethod.Parameters[0].Name);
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
                sb.Append(readerMethod.ReturnType);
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

    private void WriteReaderCall(IMethodSymbol readerMethod, IMethodSymbol writerMethod)
    {
        if (readerMethod.ReturnsVoid)
        {
            sb.Append("        Reader?.");
        }
        else
        {
            sb.Append("        if (Reader is not null) ");
            sb.Append(writerMethod.Parameters.IsEmpty ? "value" : writerMethod.Parameters[0].Name);
            sb.Append(" = ");
            if (readerMethod.ReturnType.Name == "Task") sb.Append("await ");
            sb.Append("Reader.");
        }

        sb.Append(readerMethod.Name);
        ConstraintWriter.AppendTypeParameters(sb, readerMethod);
        sb.Append('(');

        var first = true;
        foreach (var parameter in writerMethod.Parameters.Skip(1))
        {
            if (!first) sb.Append(", ");
            if (parameter.RefKind == RefKind.In) sb.Append("out ");
            sb.Append(parameter.Name);
            first = false;
        }

        sb.AppendLine(");");
    }

    private void WriteWriterCall(IMethodSymbol readerMethod, IMethodSymbol writerMethod, bool isNullableVariant)
    {
        if (writerMethod.ReturnType.Name == "Task")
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
