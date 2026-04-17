using GBX.NET.Generators.Serialization;
using Microsoft.CodeAnalysis;
using System.Collections.Immutable;
using System.Text;

namespace GBX.NET.Generators;

[Generator]
public class GbxReaderAndWriterArrayGenerator : IIncrementalGenerator
{
    public virtual void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var readerRefTypeMethods = context.CompilationProvider
            .Select(static (compilation, token) =>
            {
                var serializationNamespace = compilation.GlobalNamespace.GetNamespaceMembers()
                    .FirstOrDefault(x => x.Name == "GBX")
                    .GetNamespaceMembers()
                    .FirstOrDefault(x => x.Name == "NET")
                    .GetNamespaceMembers()
                    .FirstOrDefault(x => x.Name == "Serialization");

                return serializationNamespace.GetTypeMembers()
                    .First(x => x.Name == "IGbxReader")
                    .GetMembers()
                    .OfType<IMethodSymbol>()
                    .Where(x => !x.ReturnType.IsValueType
                        && x.Parameters.Length == 0
                        && x.Name.StartsWith("Read")
                        && !string.IsNullOrEmpty(x.ReturnType.Name)
                        && x.Name.Substring("Read".Length).StartsWith(x.ReturnType.Name)
                        && !x.Name.Substring("Read".Length).StartsWith("List"))
                    .ToImmutableArray();
            });

        var writerRefTypeMethods = context.CompilationProvider
            .Select(static (compilation, token) =>
            {
                var serializationNamespace = compilation.GlobalNamespace.GetNamespaceMembers()
                    .FirstOrDefault(x => x.Name == "GBX")
                    .GetNamespaceMembers()
                    .FirstOrDefault(x => x.Name == "NET")
                    .GetNamespaceMembers()
                    .FirstOrDefault(x => x.Name == "Serialization");

                return serializationNamespace.GetTypeMembers()
                    .First(x => x.Name == "IGbxWriter")
                    .GetMembers()
                    .OfType<IMethodSymbol>()
                    .Where(x => x.Parameters.Length == 1
                        && !x.Parameters[0].Type.IsValueType
                        && x.Name.StartsWith("Write")
                        && !string.IsNullOrEmpty(x.Parameters[0].Type.Name)
                        && (string.IsNullOrEmpty(x.Name.Substring("Write".Length)) || x.Name.Substring("Write".Length).StartsWith(x.Parameters[0].Type.Name))
                        && !x.Name.Substring("Write".Length).StartsWith("List"))
                    .ToImmutableArray();
            });

        context.RegisterSourceOutput(readerRefTypeMethods, GenerateReaderSource);
        context.RegisterSourceOutput(writerRefTypeMethods, GenerateWriterSource);
    }

    private static void GenerateReaderSource(SourceProductionContext context, ImmutableArray<IMethodSymbol> methodSymbols)
    {
        var sb = new StringBuilder();
        sb.AppendLine("namespace GBX.NET.Serialization;");
        sb.AppendLine();

        sb.AppendLine("partial interface IGbxReader");
        sb.AppendLine("{");
        foreach (var symbol in methodSymbols)
        {
            sb.AppendLine($"    {symbol.ReturnType}[] ReadArray{symbol.ReturnType.Name}(int length);");
            sb.AppendLine($"    {symbol.ReturnType}[] ReadArray{symbol.ReturnType.Name}();");
            sb.AppendLine($"    {symbol.ReturnType}[] ReadArray{symbol.ReturnType.Name}_deprec();");
            sb.AppendLine($"    List<{symbol.ReturnType}> ReadList{symbol.ReturnType.Name}(int length);");
            sb.AppendLine($"    List<{symbol.ReturnType}> ReadList{symbol.ReturnType.Name}();");
            sb.AppendLine($"    List<{symbol.ReturnType}> ReadList{symbol.ReturnType.Name}_deprec();");
        }
        sb.AppendLine("}");
        sb.AppendLine();

        sb.AppendLine("partial class GbxReader");
        sb.AppendLine("{");
        foreach (var symbol in methodSymbols)
            WriteReaderMethods(sb, symbol);
        sb.AppendLine("}");

        context.AddSource("GbxReader", sb.ToString());
    }

    private static void WriteReaderMethods(StringBuilder sb, IMethodSymbol symbol)
    {
        var typeName = symbol.ReturnType.Name;
        var returnType = symbol.ReturnType.ToString();

        sb.Append("    public ");
        sb.Append(returnType);
        sb.Append("[] ReadArray");
        sb.Append(typeName);
        sb.AppendLine("(int length)");
        sb.AppendLine("    {");
        sb.AppendLine("        if (length == 0)");
        sb.AppendLine("        {");
        sb.AppendLine("            return [];");
        sb.AppendLine("        }");
        sb.AppendLine();
        sb.AppendLine("        EnsureValidLength(length);");
        sb.AppendLine();
        sb.Append("        var array = new ");
        sb.Append(returnType);
        sb.AppendLine("[length];");
        sb.AppendLine();
        sb.AppendLine("        for (int i = 0; i < length; i++)");
        sb.AppendLine("        {");
        sb.Append("            array[i] = ");
        sb.Append(symbol.Name);
        sb.AppendLine("();");
        sb.AppendLine("        }");
        sb.AppendLine();
        sb.AppendLine("        return array;");
        sb.AppendLine("    }");
        sb.AppendLine();

        sb.Append("    public ");
        sb.Append(returnType);
        sb.Append("[] ReadArray");
        sb.Append(typeName);
        sb.Append("() => ReadArray");
        sb.Append(typeName);
        sb.AppendLine("(ReadInt32());");
        sb.AppendLine();

        sb.Append("    public ");
        sb.Append(returnType);
        sb.Append("[] ReadArray");
        sb.Append(typeName);
        sb.AppendLine("_deprec()");
        sb.AppendLine("    {");
        sb.AppendLine("        ReadDeprecVersion();");
        sb.Append("        return ReadArray");
        sb.Append(typeName);
        sb.AppendLine("();");
        sb.AppendLine("    }");
        sb.AppendLine();

        sb.Append("    public List<");
        sb.Append(returnType);
        sb.Append("> ReadList");
        sb.Append(typeName);
        sb.AppendLine("(int length)");
        sb.AppendLine("    {");
        sb.AppendLine("        if (length == 0)");
        sb.AppendLine("        {");
        sb.Append("            return new List<");
        sb.Append(returnType);
        sb.AppendLine(">();");
        sb.AppendLine("        }");
        sb.AppendLine();
        sb.AppendLine("        EnsureValidLength(length);");
        sb.AppendLine();
        sb.Append("        var list = new List<");
        sb.Append(returnType);
        sb.AppendLine(">(length);");
        sb.AppendLine();
        sb.AppendLine("        for (int i = 0; i < length; i++)");
        sb.AppendLine("        {");
        sb.Append("            list.Add(");
        sb.Append(symbol.Name);
        sb.AppendLine("());");
        sb.AppendLine("        }");
        sb.AppendLine();
        sb.AppendLine("        return list;");
        sb.AppendLine("    }");
        sb.AppendLine();

        sb.Append("    public List<");
        sb.Append(returnType);
        sb.Append("> ReadList");
        sb.Append(typeName);
        sb.Append("() => ReadList");
        sb.Append(typeName);
        sb.AppendLine("(ReadInt32());");
        sb.AppendLine();

        sb.Append("    public List<");
        sb.Append(returnType);
        sb.Append("> ReadList");
        sb.Append(typeName);
        sb.AppendLine("_deprec()");
        sb.AppendLine("    {");
        sb.AppendLine("        ReadDeprecVersion();");
        sb.Append("        return ReadList");
        sb.Append(typeName);
        sb.AppendLine("();");
        sb.AppendLine("    }");
        sb.AppendLine();
    }

    private static void GenerateWriterSource(SourceProductionContext context, ImmutableArray<IMethodSymbol> methodSymbols)
    {
        var sb = new StringBuilder();
        sb.AppendLine("namespace GBX.NET.Serialization;");
        sb.AppendLine();

        sb.AppendLine("partial interface IGbxWriter");
        sb.AppendLine("{");
        foreach (var symbol in methodSymbols)
        {
            var type = symbol.Parameters[0].Type.WithNullableAnnotation(NullableAnnotation.NotAnnotated);
            sb.AppendLine($"    void WriteArray({type}[]? value, int length);");
            sb.AppendLine($"    void WriteArray({type}[]? value);");
            sb.AppendLine($"    void WriteArray_deprec({type}[]? value);");
            sb.AppendLine($"    void WriteList(List<{type}>? value, int length);");
            sb.AppendLine($"    void WriteList(List<{type}>? value);");
            sb.AppendLine($"    void WriteList_deprec(List<{type}>? value);");
        }
        sb.AppendLine("}");
        sb.AppendLine();

        sb.AppendLine("partial class GbxWriter");
        sb.AppendLine("{");
        foreach (var symbol in methodSymbols)
            WriteWriterMethods(sb, symbol);
        sb.AppendLine("}");

        context.AddSource("GbxWriter", sb.ToString());
    }

    private static void WriteWriterMethods(StringBuilder sb, IMethodSymbol symbol)
    {
        var type = symbol.Parameters[0].Type.WithNullableAnnotation(NullableAnnotation.NotAnnotated);
        var typeStr = type.ToString();

        // WriteArray(T[]? value)
        sb.Append("    public void WriteArray(");
        sb.Append(typeStr);
        sb.AppendLine("[]? value)");
        sb.AppendLine("    {");
        sb.AppendLine("        if (value is null)");
        sb.AppendLine("        {");
        sb.AppendLine("            Write(0);");
        sb.AppendLine("            return;");
        sb.AppendLine("        }");
        sb.AppendLine();
        sb.AppendLine("        Write(value.Length);");
        sb.AppendLine();
        sb.AppendLine("        foreach (var item in value)");
        sb.AppendLine("        {");
        sb.Append("            ");
        sb.Append(symbol.Name);
        sb.AppendLine("(item);");
        sb.AppendLine("        }");
        sb.AppendLine("    }");
        sb.AppendLine();

        // WriteArray(T[]? value, int length)
        sb.Append("    public void WriteArray(");
        sb.Append(typeStr);
        sb.AppendLine("[]? value, int length)");
        sb.AppendLine("    {");
        sb.AppendLine("        if (value is not null)");
        sb.AppendLine("        {");
        sb.AppendLine("            foreach (var item in value)");
        sb.AppendLine("            {");
        sb.Append("                ");
        sb.Append(symbol.Name);
        sb.AppendLine("(item);");
        sb.AppendLine("            }");
        sb.AppendLine("        }");
        sb.AppendLine();
        sb.AppendLine("        if (value is null || length > value.Length)");
        sb.AppendLine("        {");
        sb.AppendLine("            for (var i = value?.Length ?? 0; i < length; i++)");
        sb.AppendLine("            {");
        sb.Append("                ");
        sb.Append(symbol.Name);
        sb.Append("(default(");
        sb.Append(typeStr);
        sb.AppendLine("));");
        sb.AppendLine("            }");
        sb.AppendLine("        }");
        sb.AppendLine("    }");
        sb.AppendLine();

        // WriteArray_deprec
        sb.Append("    public void WriteArray_deprec(");
        sb.Append(typeStr);
        sb.AppendLine("[]? value)");
        sb.AppendLine("    {");
        sb.AppendLine("        WriteDeprecVersion();");
        sb.AppendLine("        WriteArray(value);");
        sb.AppendLine("    }");
        sb.AppendLine();

        // WriteList(List<T>? value)
        sb.Append("    public void WriteList(List<");
        sb.Append(typeStr);
        sb.AppendLine(">? value)");
        sb.AppendLine("    {");
        sb.AppendLine("        if (value is null)");
        sb.AppendLine("        {");
        sb.AppendLine("            Write(0);");
        sb.AppendLine("            return;");
        sb.AppendLine("        }");
        sb.AppendLine();
        sb.AppendLine("        Write(value.Count);");
        sb.AppendLine();
        sb.AppendLine("        foreach (var item in value)");
        sb.AppendLine("        {");
        sb.Append("            ");
        sb.Append(symbol.Name);
        sb.AppendLine("(item);");
        sb.AppendLine("        }");
        sb.AppendLine("    }");
        sb.AppendLine();

        // WriteList(List<T>? value, int length)
        sb.Append("    public void WriteList(List<");
        sb.Append(typeStr);
        sb.AppendLine(">? value, int length)");
        sb.AppendLine("    {");
        sb.AppendLine("        if (value is not null)");
        sb.AppendLine("        {");
        sb.AppendLine("            foreach (var item in value)");
        sb.AppendLine("            {");
        sb.Append("                ");
        sb.Append(symbol.Name);
        sb.AppendLine("(item);");
        sb.AppendLine("            }");
        sb.AppendLine("        }");
        sb.AppendLine();
        sb.AppendLine("        if (value is null || length > value.Count)");
        sb.AppendLine("        {");
        sb.AppendLine("            for (var i = value?.Count ?? 0; i < length; i++)");
        sb.AppendLine("            {");
        sb.Append("                ");
        sb.Append(symbol.Name);
        sb.Append("(default(");
        sb.Append(typeStr);
        sb.AppendLine("));");
        sb.AppendLine("            }");
        sb.AppendLine("        }");
        sb.AppendLine("    }");
        sb.AppendLine();

        // WriteList_deprec
        sb.Append("    public void WriteList_deprec(List<");
        sb.Append(typeStr);
        sb.AppendLine(">? value)");
        sb.AppendLine("    {");
        sb.AppendLine("        WriteDeprecVersion();");
        sb.AppendLine("        WriteList(value);");
        sb.AppendLine("    }");
        sb.AppendLine();
    }
}
