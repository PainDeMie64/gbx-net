using GBX.NET.Generators.Serialization;
using Microsoft.CodeAnalysis;
using System.Text;

namespace GBX.NET.Generators;

[Generator]
public class GbxReaderWriterGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var readAndWriteSymbols = context.CompilationProvider.Select(ReaderWriterMethodMatcher.Match);
        context.RegisterSourceOutput(readAndWriteSymbols, GenerateReaderWriterSource);
    }

    private static void GenerateReaderWriterSource(SourceProductionContext context, IEnumerable<MethodPair> pairs)
    {
        var sb = new StringBuilder();
        sb.AppendLine("using System.Diagnostics.CodeAnalysis;");
        sb.AppendLine();
        sb.AppendLine("namespace GBX.NET.Serialization;");
        sb.AppendLine();

        var sbInterface = new StringBuilder();
        sbInterface.AppendLine("partial interface IGbxReaderWriter");
        sbInterface.AppendLine("{");

        var sbClass = new StringBuilder();
        sbClass.AppendLine("partial class GbxReaderWriter");
        sbClass.AppendLine("{");

        var interfaceWriter = new ReaderWriterInterfaceWriter(sbInterface);
        var classWriter = new ReaderWriterClassWriter(sbClass);

        foreach (var pair in pairs)
        {
            var isNonNullableValueType = pair.ReaderMethod.ReturnType.IsValueType
                && pair.ReaderMethod.ReturnType.NullableAnnotation != NullableAnnotation.Annotated
                && !pair.WriterMethod.Parameters.IsEmpty;

            var variantCount = isNonNullableValueType ? 2 : 1;

            for (var i = 0; i < variantCount; i++)
                interfaceWriter.WriteReturnMethod(pair, isNullableVariant: i == 1);

            if (!pair.WriterMethod.Parameters.IsEmpty)
            {
                for (var i = 0; i < variantCount; i++)
                    interfaceWriter.WriteRefMethod(pair, isNullableVariant: i == 1);
            }

            var isForArrayGenerator = IsForArrayGenerator(pair);
            if (isForArrayGenerator)
                interfaceWriter.WriteArrayInterfaceMethods(pair);

            sbInterface.AppendLine();

            for (var i = 0; i < variantCount; i++)
                classWriter.WriteReturnMethod(pair, isNullableVariant: i == 1);

            if (!pair.WriterMethod.Parameters.IsEmpty)
            {
                for (var i = 0; i < variantCount; i++)
                    classWriter.WriteRefMethod(pair, isNullableVariant: i == 1);
            }

            if (isForArrayGenerator)
                classWriter.WriteArrayMethods(pair);
        }

        sbInterface.AppendLine("}");
        sbClass.AppendLine("}");

        sb.Append(sbInterface.ToString());
        sb.AppendLine();
        sb.Append(sbClass.ToString());
        context.AddSource("GbxReaderWriter", sb.ToString());
    }

    private static bool IsForArrayGenerator(MethodPair pair)
    {
        var readerMethod = pair.ReaderMethod;
        var methodType = readerMethod.Name.Substring("Read".Length);
        return !readerMethod.ReturnType.IsValueType
            && readerMethod.Parameters.IsDefaultOrEmpty
            && readerMethod.TypeParameters.IsDefaultOrEmpty
            && !string.IsNullOrEmpty(readerMethod.ReturnType.Name)
            && methodType.StartsWith(readerMethod.ReturnType.Name)
            && !methodType.StartsWith("List");
    }
}
