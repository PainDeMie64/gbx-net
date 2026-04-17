using GBX.NET.Generators.Core;
using GBX.NET.Generators.Serialization;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using System.Collections.Immutable;
using System.Text;

namespace GBX.NET.Generators;

[Generator]
public class GbxReaderAndWriterArrayGenerator : IIncrementalGenerator
{
    public virtual void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var interfaceMethods = context.SyntaxProvider.CreateSyntaxProvider(
            predicate: static (node, _) => node is InterfaceDeclarationSyntax ids
                && (ids.Identifier.Text == "IGbxReader" || ids.Identifier.Text == "IGbxWriter"),
            transform: static (ctx, ct) =>
            {
                var interfaceSyntax = (InterfaceDeclarationSyntax)ctx.Node;
                var symbol = ctx.SemanticModel.GetDeclaredSymbol(interfaceSyntax, ct) as INamedTypeSymbol;
                if (symbol is null) return default(ArrayInterfaceData);

                var ns = symbol.ContainingNamespace?.ToDisplayString();
                if (ns != "GBX.NET.Serialization") return default(ArrayInterfaceData);

                if (symbol.Name == "IGbxReader")
                {
                    var methods = symbol.GetMembers()
                        .OfType<IMethodSymbol>()
                        .Where(x => !x.ReturnType.IsValueType
                            && x.Parameters.Length == 0
                            && x.Name.StartsWith("Read")
                            && !string.IsNullOrEmpty(x.ReturnType.Name)
                            && x.Name.Substring("Read".Length).StartsWith(x.ReturnType.Name)
                            && !x.Name.Substring("Read".Length).StartsWith("List"))
                        .Select(x => new ArrayMethodData(
                            x.Name,
                            x.ReturnType.Name,
                            x.ReturnType.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat)))
                        .ToImmutableArray();

                    return new ArrayInterfaceData("IGbxReader", new EquatableArray<ArrayMethodData>(methods));
                }
                else // IGbxWriter
                {
                    var methods = symbol.GetMembers()
                        .OfType<IMethodSymbol>()
                        .Where(x => x.Parameters.Length == 1
                            && !x.Parameters[0].Type.IsValueType
                            && x.Name.StartsWith("Write")
                            && !string.IsNullOrEmpty(x.Parameters[0].Type.Name)
                            && (string.IsNullOrEmpty(x.Name.Substring("Write".Length)) || x.Name.Substring("Write".Length).StartsWith(x.Parameters[0].Type.Name))
                            && !x.Name.Substring("Write".Length).StartsWith("List"))
                        .Select(x =>
                        {
                            var notAnnotatedDisplay = x.Parameters[0].Type
                                .WithNullableAnnotation(NullableAnnotation.NotAnnotated)
                                .ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat);
                            return new ArrayMethodData(x.Name, x.Parameters[0].Type.Name, notAnnotatedDisplay);
                        })
                        .ToImmutableArray();

                    return new ArrayInterfaceData("IGbxWriter", new EquatableArray<ArrayMethodData>(methods));
                }
            })
            .Where(static x => x is not null);

        var collected = interfaceMethods.Collect();

        var readerMethods = collected.Select(static (interfaces, ct) =>
        {
            foreach (var iface in interfaces)
            {
                if (iface!.InterfaceName == "IGbxReader")
                    return iface.Methods;
            }
            return new EquatableArray<ArrayMethodData>(ImmutableArray<ArrayMethodData>.Empty);
        });

        var writerMethods = collected.Select(static (interfaces, ct) =>
        {
            foreach (var iface in interfaces)
            {
                if (iface!.InterfaceName == "IGbxWriter")
                    return iface.Methods;
            }
            return new EquatableArray<ArrayMethodData>(ImmutableArray<ArrayMethodData>.Empty);
        });

        context.RegisterSourceOutput(readerMethods, GenerateReaderSource);
        context.RegisterSourceOutput(writerMethods, GenerateWriterSource);
    }

    private static void GenerateReaderSource(SourceProductionContext context, EquatableArray<ArrayMethodData> methods)
    {
        var sb = new StringBuilder();
        sb.AppendLine("namespace GBX.NET.Serialization;");
        sb.AppendLine();

        sb.AppendLine("partial interface IGbxReader");
        sb.AppendLine("{");
        foreach (var method in methods)
        {
            sb.AppendLine($"    {method.TypeDisplay}[] ReadArray{method.TypeName}(int length);");
            sb.AppendLine($"    {method.TypeDisplay}[] ReadArray{method.TypeName}();");
            sb.AppendLine($"    {method.TypeDisplay}[] ReadArray{method.TypeName}_deprec();");
            sb.AppendLine($"    List<{method.TypeDisplay}> ReadList{method.TypeName}(int length);");
            sb.AppendLine($"    List<{method.TypeDisplay}> ReadList{method.TypeName}();");
            sb.AppendLine($"    List<{method.TypeDisplay}> ReadList{method.TypeName}_deprec();");
        }
        sb.AppendLine("}");
        sb.AppendLine();

        sb.AppendLine("partial class GbxReader");
        sb.AppendLine("{");
        foreach (var method in methods)
            WriteReaderMethods(sb, method);
        sb.AppendLine("}");

        context.AddSource("GbxReader", sb.ToString());
    }

    private static void WriteReaderMethods(StringBuilder sb, ArrayMethodData method)
    {
        var typeName = method.TypeName;
        var returnType = method.TypeDisplay;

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
        sb.Append(method.Name);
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
        sb.Append(method.Name);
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

    private static void GenerateWriterSource(SourceProductionContext context, EquatableArray<ArrayMethodData> methods)
    {
        var sb = new StringBuilder();
        sb.AppendLine("namespace GBX.NET.Serialization;");
        sb.AppendLine();

        sb.AppendLine("partial interface IGbxWriter");
        sb.AppendLine("{");
        foreach (var method in methods)
        {
            var typeStr = method.TypeDisplay;
            sb.AppendLine($"    void WriteArray({typeStr}[]? value, int length);");
            sb.AppendLine($"    void WriteArray({typeStr}[]? value);");
            sb.AppendLine($"    void WriteArray_deprec({typeStr}[]? value);");
            sb.AppendLine($"    void WriteList(List<{typeStr}>? value, int length);");
            sb.AppendLine($"    void WriteList(List<{typeStr}>? value);");
            sb.AppendLine($"    void WriteList_deprec(List<{typeStr}>? value);");
        }
        sb.AppendLine("}");
        sb.AppendLine();

        sb.AppendLine("partial class GbxWriter");
        sb.AppendLine("{");
        foreach (var method in methods)
            WriteWriterMethods(sb, method);
        sb.AppendLine("}");

        context.AddSource("GbxWriter", sb.ToString());
    }

    private static void WriteWriterMethods(StringBuilder sb, ArrayMethodData method)
    {
        var typeStr = method.TypeDisplay;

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
        sb.Append(method.Name);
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
        sb.Append(method.Name);
        sb.AppendLine("(item);");
        sb.AppendLine("            }");
        sb.AppendLine("        }");
        sb.AppendLine();
        sb.AppendLine("        if (value is null || length > value.Length)");
        sb.AppendLine("        {");
        sb.AppendLine("            for (var i = value?.Length ?? 0; i < length; i++)");
        sb.AppendLine("            {");
        sb.Append("                ");
        sb.Append(method.Name);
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
        sb.Append(method.Name);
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
        sb.Append(method.Name);
        sb.AppendLine("(item);");
        sb.AppendLine("            }");
        sb.AppendLine("        }");
        sb.AppendLine();
        sb.AppendLine("        if (value is null || length > value.Count)");
        sb.AppendLine("        {");
        sb.AppendLine("            for (var i = value?.Count ?? 0; i < length; i++)");
        sb.AppendLine("            {");
        sb.Append("                ");
        sb.Append(method.Name);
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

internal sealed class ArrayInterfaceData : IEquatable<ArrayInterfaceData>
{
    public string InterfaceName { get; }
    public EquatableArray<ArrayMethodData> Methods { get; }

    public ArrayInterfaceData(string interfaceName, EquatableArray<ArrayMethodData> methods)
    {
        InterfaceName = interfaceName;
        Methods = methods;
    }

    public bool Equals(ArrayInterfaceData? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return InterfaceName == other.InterfaceName
            && Methods.Equals(other.Methods);
    }

    public override bool Equals(object? obj) => Equals(obj as ArrayInterfaceData);

    public override int GetHashCode()
    {
        var hash = InterfaceName.GetHashCode();
        hash = hash * 31 + Methods.GetHashCode();
        return hash;
    }
}
