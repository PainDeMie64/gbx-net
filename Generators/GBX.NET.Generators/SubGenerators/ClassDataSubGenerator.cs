using ChunkL.Structure;
using GBX.NET.Generators.ChunkL;
using GBX.NET.Generators.Extensions;
using GBX.NET.Generators.Models;
using Microsoft.CodeAnalysis;
using System.Collections.Immutable;
using System.Globalization;
using System.Text;

namespace GBX.NET.Generators.SubGenerators;

internal class ClassDataSubGenerator
{
    public static void GenerateSource(SourceProductionContext context, ImmutableDictionary<string, ClassDataModel> classInfos)
    {
        var inheritanceInverted = new Dictionary<string, Dictionary<uint, ClassDataModel>>();

        foreach (var classInfoPair in classInfos)
        {
            var classInfo = classInfoPair.Value;

            if (classInfo.Inherits is null)
            {
                continue;
            }

            if (!inheritanceInverted.ContainsKey(classInfo.Inherits))
            {
                inheritanceInverted[classInfo.Inherits] = [];
            }

            inheritanceInverted[classInfo.Inherits].Add(classInfo.Id.GetValueOrDefault(), classInfo);
        }

        foreach (var classInfoPair in classInfos)
        {
            try
            {
                CreateClassCode(context, classInfoPair.Value, classInfos, inheritanceInverted);
            }
            catch (Exception ex)
            {
                context.ReportDiagnostic(Diagnostic.Create(
                    new DiagnosticDescriptor(
                    "GBXNETGEN010",
                    "Error while generating class",
                    "Error while generating class {0}: {1}",
                    "GBX.NET.Generators",
                    DiagnosticSeverity.Error,
                    isEnabledByDefault: true),
                    null,
                    classInfoPair.Value.Name,
                    ex));
            }
        }
    }

    private static void CreateClassCode(
        SourceProductionContext context,
        ClassDataModel classInfo,
        ImmutableDictionary<string, ClassDataModel> classInfos,
        Dictionary<string, Dictionary<uint, ClassDataModel>> inheritanceInverted)
    {
        var sb = new StringBuilder();

        sb.Append("namespace GBX.NET.Engines.");
        sb.Append(classInfo.Engine);
        sb.AppendLine(";");

        sb.AppendLine();

        if (classInfo.Id is null)
        {
            context.ReportDiagnostic(Diagnostic.Create(
                new DiagnosticDescriptor(
                "GBXNETGEN001",
                "Class has no ID",
                "{0} has no ID defined by ClassAttribute",
                "GBX.NET.Generators",
                DiagnosticSeverity.Error,
                isEnabledByDefault: true),
                null,
                classInfo.Name));
        }

        var archiveStructureKind = default(int?);
        var privateSet = false;

        if (classInfo.NamelessArchive is not null)
        {
            archiveStructureKind = (classInfo.TypeInfo.ArchiveGenOptions?.StructureKind).GetValueOrDefault();
            privateSet = classInfo.TypeInfo.ArchiveGenOptions?.PrivateSet ?? false;
        }

        AppendClassDefinitionLine(sb, classInfo, archiveStructureKind, classInfos, out var additionalCodePieces);

        sb.AppendLine("{");

        var typeInfo = classInfo.TypeInfo;

        if (classInfo.Id.HasValue)
        {
            AppendStaticIdMemberLine(sb, classInfo.Id.Value, typeInfo, context);
        }

        sb.AppendLine();
        foreach (var additionalCodePiece in additionalCodePieces)
        {
            sb.AppendLine(indent: 1, additionalCodePiece);
        }

        sb.AppendLine();
        var alreadyExistingProperties = typeInfo.Properties
            .ToDictionary(x => x.Name) ?? [];

        sb.AppendLine();

        var propWriter = new ChunkLPropertiesWriter(sb, classInfo, classInfo.NamelessArchive, alreadyExistingProperties, indent: 0, archiveStructureKind == 1, privateSet, context);
        propWriter.Append();

        if (!typeInfo.HasParameterlessCtor)
        {
            sb.AppendLine();
            AppendDefaultCtorLine(sb, classInfo.Name);
        }

        if (classInfo.NamelessArchive?.ChunkLDefinition?.Members.Count > 0)
        {
            AppendArchiveMethodsLine(sb, classInfo, classInfo.NamelessArchive, typeInfo, classInfos, classInfo.Archives, context, archiveStructureKind, indent: 0, null);
        }

        AppendChunksLine(sb, classInfo, typeInfo, classInfos, classInfo.Archives, context);

        sb.AppendLine();
        AppendArchivesLine(sb, classInfo, classInfos, classInfo.Archives, context);

        sb.AppendLine();
        AppendEnumsLine(sb, classInfo, context);

        sb.AppendLine();

        AppendChunkMethodsLine(sb, classInfo, typeInfo);

        sb.AppendLine("}");

        context.AddSource($"Engines/{classInfo.Name}", sb.ToString());
    }

    private static void AppendClassDefinitionLine(
        StringBuilder sb,
        ClassDataModel classInfo,
        int? archiveStructureKind,
        ImmutableDictionary<string, ClassDataModel> classInfos,
        out ImmutableList<string> additionalCodePieces)
    {
        if (!string.IsNullOrWhiteSpace(classInfo.Description))
        {
            sb.AppendLine("/// <summary>");
            sb.Append("/// ");
            sb.AppendLine(classInfo.Description);
            sb.AppendLine("/// </summary>");
        }

        if (classInfo.Id.HasValue)
        {
            sb.Append("/// <remarks>ID: 0x");
            sb.Append(classInfo.Id.Value.ToString("X8"));
            sb.AppendLine("</remarks>");

            if (!classInfo.TypeInfo.HasClassAttribute)
            {
                sb.Append($"[Class(0x");
                sb.Append(classInfo.Id.Value.ToString("X8"));
                sb.AppendLine(")]");
            }
        }

        sb.Append("public ");

        if (classInfo.IsAbstract)
        {
            sb.Append("abstract ");
        }

        sb.Append("partial class ");
        sb.Append(classInfo.Name);

        var inheritanceList = new List<string>();

        var typeInfo = classInfo.TypeInfo;
        var existingSymbolDoesNotInherit = typeInfo == ExtractedTypeInfo.Empty || typeInfo.BaseTypeName == nameof(Object);
        if (existingSymbolDoesNotInherit && classInfo.Name != "CMwNod")
        {
            inheritanceList.Add(classInfo.Inherits is null ? "CMwNod" : classInfo.Inherits);
        }

        var existingSymbolHasIClass = typeInfo.InterfaceNames.Any(x => x == "IClass");
        if (!existingSymbolHasIClass)
        {
            inheritanceList.Add("IClass");
        }

        if (archiveStructureKind.HasValue)
        {
            if (archiveStructureKind.Value == 1) // StructureKind == SeparateReadAndWrite
            {
                if (typeInfo == ExtractedTypeInfo.Empty || !typeInfo.AllInterfaceNames.Any(x => x == "IReadable"))
                {
                    inheritanceList.Add("IReadable");
                }

                if (typeInfo == ExtractedTypeInfo.Empty || !typeInfo.AllInterfaceNames.Any(x => x == "IWritable"))
                {
                    inheritanceList.Add("IWritable");
                }
            }
            else
            {
                if (typeInfo == ExtractedTypeInfo.Empty || !typeInfo.AllInterfaceNames.Any(x => x == "IReadableWritable"))
                {
                    inheritanceList.Add("IReadableWritable");
                }
            }
        }

        var inherits = classInfo.Inherits;
        while (inherits is not null && inherits != "CGameCtnMediaBlock")
        {
            if (classInfos.TryGetValue(inherits, out var inheritedClass))
            {
                inherits = inheritedClass.Inherits;
            }
        }
        var inheritsMediaBlock = inherits == "CGameCtnMediaBlock";

        var additionalCodePiecesBuilder = ImmutableList.CreateBuilder<string>();
        var timeSingleStartProp = default(ChunkProperty);
        var timeSingleEndProp = default(ChunkProperty);
        var keysProp = default(ChunkProperty);

        foreach (var chunk in classInfo.Chunks)
        {
            if (chunk.Value.ChunkLDefinition is null)
            {
                continue;
            }

            if (inheritsMediaBlock)
            {
                foreach (var member in RecurseMembers(chunk.Value.ChunkLDefinition))
                {
                    if (member is ChunkProperty { Name: "Start", Type.PrimaryType: "timefloat" } propStart)
                    {
                        timeSingleStartProp = propStart;
                    }

                    if (member is ChunkProperty { Name: "End", Type.PrimaryType: "timefloat" } propEnd)
                    {
                        timeSingleEndProp = propEnd;
                    }

                    if (member is ChunkProperty { Name: "Keys", Type.PrimaryType: "list", Type.GenericType: "Key" } propKeys)
                    {
                        keysProp = propKeys;
                    }
                }
            }

            static IEnumerable<IChunkMember> RecurseMembers(IChunkMemberBlock block)
            {
                foreach (var member in block.Members)
                {
                    yield return member;

                    if (member is IChunkMemberBlock b)
                    {
                        foreach (var m in RecurseMembers(b))
                        {
                            yield return m;
                        }
                    }
                }
            }
        }

        if (timeSingleStartProp is not null && timeSingleEndProp is not null)
        {
            if (typeInfo == ExtractedTypeInfo.Empty || !typeInfo.AllInterfaceNames.Any(x => x == "IHasTwoKeys"))
            {
                inheritanceList.Add("CGameCtnMediaBlock.IHasTwoKeys");
            }

            additionalCodePiecesBuilder.Add(timeSingleStartProp.IsNullable
                ? "TimeSingle IHasTwoKeys.Start { get => Start.GetValueOrDefault(); set => Start = value; }"
                : "TimeSingle IHasTwoKeys.Start { get => Start; set => Start = value; }");

            additionalCodePiecesBuilder.Add(timeSingleEndProp.IsNullable
                ? "TimeSingle IHasTwoKeys.End { get => End.GetValueOrDefault(); set => End = value; }"
                : "TimeSingle IHasTwoKeys.End { get => End; set => End = value; }");
        }

        if (keysProp is not null)
        {
            if (typeInfo == ExtractedTypeInfo.Empty || !typeInfo.AllInterfaceNames.Any(x => x == "IHasKeys"))
            {
                inheritanceList.Add("CGameCtnMediaBlock.IHasKeys");
            }

            additionalCodePiecesBuilder.Add("IEnumerable<IKey> IHasKeys.Keys => Keys ?? [];");
        }

        additionalCodePieces = additionalCodePiecesBuilder.ToImmutable();

        var first = true;

        foreach (var item in inheritanceList)
        {
            if (first)
            {
                sb.Append(" : ");
                first = false;
            }
            else
            {
                sb.Append(", ");
            }

            sb.Append(item);
        }

        sb.AppendLine();
    }

    private static void AppendStaticIdMemberLine(
        StringBuilder sb,
        uint id,
        ExtractedTypeInfo typeInfo,
        SourceProductionContext context)
    {
        if (typeInfo.HasStaticMember("Id"))
        {
            context.ReportDiagnostic(Diagnostic.Create(
                new DiagnosticDescriptor(
                "GBXNETGEN003",
                "Id should not be implemented manually.",
                "Member called 'Id' should not be implemented manually.",
                "GBX.NET.Generators",
                DiagnosticSeverity.Error,
                isEnabledByDefault: true),
                null));

            return;
        }

        sb.Append("    [Hexadecimal] public static new uint Id => 0x");
        sb.Append(id.ToString("X8"));
        sb.AppendLine(";");
    }

    private static void AppendDefaultCtorLine(StringBuilder sb, string className)
    {
        sb.AppendLine("    /// <summary>");
        sb.Append("    /// Creates a new instance of <see cref=\"");
        sb.Append(className);
        sb.AppendLine("\"/> with no chunks inside (no data will be serialized).");
        sb.AppendLine("    /// </summary>");
        sb.Append("    public ");
        sb.Append(className);
        sb.AppendLine("() { }");
    }

    private static void AppendArchiveMethodsLine(
        StringBuilder sb,
        ClassDataModel classInfo,
        ArchiveDataModel archiveInfo,
        ExtractedTypeInfo archiveTypeInfo,
        ImmutableDictionary<string, ClassDataModel> classInfos,
        ImmutableDictionary<string, ArchiveDataModel> archiveInfos,
        SourceProductionContext context,
        int? archiveStructureKind,
        int indent,
        bool? overrideMethods)
    {
        if (archiveInfo.ChunkLDefinition is null)
        {
            return;
        }

        var kind = archiveStructureKind.GetValueOrDefault();

        var contextual = archiveInfo.ChunkLDefinition.Properties.ContainsKey("contextual") == true;

        var doReadMethod = false;
        var doWriteMethod = false;
        var doReadWriteMethod = false;

        if (kind == 1) // StructureKind == SeparateReadAndWrite
        {
            doReadMethod = true;
            doWriteMethod = true;

            foreach (var sig in archiveTypeInfo.MethodSignatures)
            {
                if (!doReadMethod && !doWriteMethod)
                {
                    break;
                }

                // Check for Read method
                if (sig.EndsWith(")") && (sig.Contains("Read(") || sig.Contains("virtual:Read(")))
                {
                    var paramPart = sig.Substring(sig.IndexOf('(') + 1, sig.Length - sig.IndexOf('(') - 2);
                    var parms = paramPart.Split(',');

                    if (!contextual && parms.Length == 2 && parms[0] == "GbxReader" && parms[1] == "Int32")
                    {
                        doReadMethod = false;
                    }

                    if (contextual && parms.Length == 3 && parms[0] == "GbxReader" && parms[1] == classInfo.Name && parms[2] == "Int32")
                    {
                        doReadMethod = false;
                    }
                }

                // Check for Write method
                if (sig.EndsWith(")") && (sig.Contains("Write(") || sig.Contains("virtual:Write(")))
                {
                    var paramPart = sig.Substring(sig.IndexOf('(') + 1, sig.Length - sig.IndexOf('(') - 2);
                    var parms = paramPart.Split(',');

                    if (!contextual && parms.Length == 2 && parms[0] == "GbxWriter" && parms[1] == "Int32")
                    {
                        doWriteMethod = false;
                    }

                    if (contextual && parms.Length == 3 && parms[0] == "GbxWriter" && parms[1] == classInfo.Name && parms[2] == "Int32")
                    {
                        doWriteMethod = false;
                    }
                }
            }
        }
        else
        {
            doReadWriteMethod = true;

            if (archiveTypeInfo.HasMethod("ReadWrite", "GbxReaderWriter", "Int32")
                || archiveTypeInfo.HasVirtualOrOverrideMethod("ReadWrite", "GbxReaderWriter", "Int32"))
            {
                doReadWriteMethod = false;
            }
        }

        var existingFieldsDict = archiveTypeInfo.Fields.ToDictionary(x => x.Name, x => x.TypeDisplayString);
        var existingPropsDict = archiveTypeInfo.Properties.ToDictionary(x => x.Name, x => x.TypeDisplayString);

        if (doReadMethod)
        {
            sb.AppendLine();
            sb.Append(indent, "    public ");

            if (overrideMethods.HasValue)
            {
                sb.Append(overrideMethods.Value ? "override " : "virtual ");
            }

            sb.Append("void Read(GbxReader r, ");

            if (contextual)
            {
                sb.Append(classInfo.Name);
                sb.Append(" n, ");
            }

            sb.Append("int v = 0)");
            sb.AppendLine();
            sb.AppendLine(indent, "    {");

            var memberWriter = new MemberSerializationWriter(
                sb, SerializationType.Read, archiveInfo, existingFieldsDict, existingPropsDict, classInfo, classInfos, archiveInfos, autoProperty: true, context);
            memberWriter.Append(indent + 2, archiveInfo.ChunkLDefinition.Members);

            sb.AppendLine(indent, "    }");
        }

        if (doWriteMethod)
        {
            sb.AppendLine();
            sb.Append(indent, "    public ");

            if (overrideMethods.HasValue)
            {
                sb.Append(overrideMethods.Value ? "override " : "virtual ");
            }

            sb.Append("void Write(GbxWriter w, ");

            if (contextual)
            {
                sb.Append(classInfo.Name);
                sb.Append(" n, ");
            }

            sb.Append("int v = 0)");
            sb.AppendLine();
            sb.AppendLine(indent, "    {");

            var memberWriter = new MemberSerializationWriter(
                sb, SerializationType.Write, archiveInfo, existingFieldsDict, existingPropsDict, classInfo, classInfos, archiveInfos, autoProperty: true, context);
            memberWriter.Append(indent + 2, archiveInfo.ChunkLDefinition.Members);

            sb.AppendLine(indent, "    }");
        }

        if (doReadWriteMethod)
        {
            sb.AppendLine();
            sb.Append(indent, "    public ");

            if (overrideMethods.HasValue)
            {
                sb.Append(overrideMethods.Value ? "override " : "virtual ");
            }

            sb.Append("void ReadWrite(GbxReaderWriter rw, int v = 0)");
            sb.AppendLine();
            sb.AppendLine(indent, "    {");

            var memberWriter = new MemberSerializationWriter(
                sb, SerializationType.ReadWrite, archiveInfo, existingFieldsDict, existingPropsDict, classInfo, classInfos, archiveInfos, autoProperty: false, context);
            memberWriter.Append(indent + 2, archiveInfo.ChunkLDefinition.Members);

            sb.AppendLine(indent, "    }");
        }
    }

    private static void AppendEnumsLine(StringBuilder sb, ClassDataModel classInfo, SourceProductionContext context)
    {
        foreach (var enumInfo in classInfo.Enums)
        {
            if (enumInfo.Value.TypeInfo != ExtractedTypeInfo.Empty)
            {
                // TypeInfo exists for this nested type name -- it collides
                context.ReportDiagnostic(Diagnostic.Create(
                    new DiagnosticDescriptor(
                    "GBXNETGEN009",
                    "Name collision with nested type.",
                    "Name collision with nested type: {0}",
                    "GBX.NET.Generators",
                    DiagnosticSeverity.Error,
                    isEnabledByDefault: true),
                    null,
                    enumInfo.Key));

                continue;
            }

            sb.AppendLine();

            if (!string.IsNullOrEmpty(enumInfo.Value.ChunkLDefinition.Description))
            {
                sb.AppendLine("    /// <summary>");
                sb.Append("    /// ");
                sb.AppendLine(enumInfo.Value.ChunkLDefinition.Description);
                sb.AppendLine("    /// </summary>");
            }

            sb.Append("    public enum ");
            sb.Append(enumInfo.Key);
            sb.AppendLine();
            sb.AppendLine("    {");

            foreach (var member in enumInfo.Value.ChunkLDefinition.Values)
            {
                if (!string.IsNullOrEmpty(member.Description))
                {
                    sb.AppendLine("        /// <summary>");
                    sb.Append("        /// ");
                    sb.AppendLine(member.Description);
                    sb.AppendLine("        /// </summary>");
                }

                sb.Append("        ");
                sb.Append(member.Name);

                if (!string.IsNullOrWhiteSpace(member.ExplicitValue))
                {
                    sb.Append(" = ");
                    sb.Append(member.ExplicitValue);
                }

                sb.AppendLine(",");
            }

            sb.AppendLine("    }");
        }
    }

    private static void AppendArchivesLine(
        StringBuilder sb,
        ClassDataModel classInfo,
        ImmutableDictionary<string, ClassDataModel> classInfos,
        ImmutableDictionary<string, ArchiveDataModel> archiveInfos,
        SourceProductionContext context)
    {
        foreach (var archiveInfo in classInfo.Archives)
        {
            AppendArchiveLine(sb, archiveInfo.Key, archiveInfo.Value, classInfo, classInfos, archiveInfos, context);
        }
    }

    private static void AppendArchiveLine(
        StringBuilder sb,
        string archiveName,
        ArchiveDataModel archiveInfo,
        ClassDataModel classInfo,
        ImmutableDictionary<string, ClassDataModel> classInfos,
        ImmutableDictionary<string, ArchiveDataModel> archiveInfos,
        SourceProductionContext context)
    {
        sb.AppendLine();
        sb.Append("    public ");

        var sealedArchive = !archiveInfos.Any(x => x.Value
            .ChunkLDefinition?
            .Properties
            .TryGetValue("inherits", out var otherInherits) == true
                && otherInherits == archiveName);

        if (sealedArchive)
        {
            sb.Append("sealed ");
        }

        sb.Append("partial class ");
        sb.Append(archiveName);
        sb.Append(" : ");

        bool? overrideMethods = sealedArchive;

        if (archiveInfo.ChunkLDefinition?.Properties.TryGetValue("inherits", out var inherits) == true)
        {
            sb.Append(inherits);
            sb.Append(", ");

            if (inherits.StartsWith("I")) // kinda weird
            {
                overrideMethods = null;
            }
        }
        else if (sealedArchive)
        {
            overrideMethods = null;
        }

        var contextual = archiveInfo.ChunkLDefinition?.Properties.ContainsKey("contextual") == true;

        var archiveTypeInfo = archiveInfo.TypeInfo;

        var archiveStructureKind = archiveTypeInfo.ArchiveGenOptions?.StructureKind ?? 0;
        var privateSet = archiveTypeInfo.ArchiveGenOptions?.PrivateSet ?? false;

        var autoProperty = false;

        if (archiveStructureKind == 1) // StructureKind == SeparateReadAndWrite
        {
            sb.Append("IReadable");

            if (contextual)
            {
                sb.Append("<");
                sb.Append(classInfo.Name);
                sb.Append(">");
            }

            sb.Append(", IWritable");

            if (contextual)
            {
                sb.Append("<");
                sb.Append(classInfo.Name);
                sb.Append(">");
            }

            autoProperty = true;
        }
        else
        {
            sb.Append("IReadableWritable");
        }

        sb.AppendLine();
        sb.AppendLine("    {");

        var alreadyExistingProperties = archiveTypeInfo.Properties
            .ToDictionary(x => x.Name) ?? [];

        var propWriter = new ChunkLPropertiesWriter(sb, classInfo: null, archiveInfo, alreadyExistingProperties, indent: 1, autoProperty, privateSet, context);
        propWriter.Append();

        AppendArchiveMethodsLine(sb, classInfo, archiveInfo, archiveTypeInfo, classInfos, archiveInfos, context, archiveStructureKind, indent: 1, overrideMethods);

        sb.AppendLine("    }");
    }

    private static void AppendChunksLine(
        StringBuilder sb,
        ClassDataModel classInfo,
        ExtractedTypeInfo classTypeInfo,
        ImmutableDictionary<string, ClassDataModel> classInfos,
        ImmutableDictionary<string, ArchiveDataModel> archiveInfos,
        SourceProductionContext context)
    {
        foreach (var chunk in classInfo.HeaderChunks.OrderBy(x => x.Key))
        {
            AppendChunkLine(sb, chunk.Value, isHeaderChunk: true, classTypeInfo, classInfo, classInfos, archiveInfos, context);
        }

        sb.AppendLine();

        foreach (var chunk in classInfo.Chunks.OrderBy(x => x.Key))
        {
            AppendChunkLine(sb, chunk.Value, isHeaderChunk: false, classTypeInfo, classInfo, classInfos, archiveInfos, context);
        }
    }

    private static void AppendChunkLine(
        StringBuilder sb,
        ChunkDataModel chunk,
        bool isHeaderChunk,
        ExtractedTypeInfo classTypeInfo,
        ClassDataModel classInfo,
        ImmutableDictionary<string, ClassDataModel> classInfos,
        ImmutableDictionary<string, ArchiveDataModel> archiveInfos,
        SourceProductionContext context)
    {
        if (isHeaderChunk && chunk.IsSkippable)
        {
            context.ReportDiagnostic(Diagnostic.Create(
                new DiagnosticDescriptor(
                "GBXNETGEN004",
                "Header chunk cannot be skippable",
                "Header chunk cannot be skippable",
                "GBX.NET.Generators",
                DiagnosticSeverity.Error,
                isEnabledByDefault: true),
                null));
        }

        var expectedChunkName = (isHeaderChunk ? "HeaderChunk" : "Chunk") + chunk.Id.ToString("X8");
        var chunkTypeInfo = chunk.TypeInfo;

        sb.AppendLine();
        sb.AppendLine("    /// <summary>");
        sb.Append("    /// ");

        var structName = default(string);
        _ = chunk.ChunkLDefinition?.Properties.TryGetValue("struct", out structName);

        if (!string.IsNullOrWhiteSpace(structName))
        {
            sb.Append('[');
            sb.Append(structName);
            sb.Append("] ");
        }

        sb.Append(classInfo.Name);
        sb.Append(" 0x");
        sb.Append((chunk.Id & 0xFFF).ToString("X3"));

        if (isHeaderChunk)
        {
            sb.Append(" header");
        }
        else if (chunk.IsSkippable)
        {
            sb.Append(" skippable");
        }

        sb.Append(" chunk");

        if (!string.IsNullOrWhiteSpace(chunk.Description))
        {
            sb.Append(" (");
            sb.Append(chunk.Description);
            sb.Append(')');
        }

        sb.AppendLine();

        sb.AppendLine("    /// </summary>");

        var hasChunkAttribute = chunkTypeInfo.HasClassAttribute; // HasClassAttribute is overloaded for ChunkAttribute in ExtractNested

        if (!hasChunkAttribute)
        {
            sb.Append("    [Chunk(0x");
            sb.Append(chunk.Id.ToString("X8"));

            if (!string.IsNullOrWhiteSpace(chunk.Description))
            {
                sb.Append(", \"");
                sb.Append(chunk.Description);
                sb.Append('\"');
            }

            sb.AppendLine(")]");
        }

        if (chunk.ChunkLDefinition?.Versions.Count > 0)
        {
            sb.Append("    [ChunkGameVersion(");

            var first = true;

            foreach (var pair in chunk.ChunkLDefinition.Versions)
            {
                if (first)
                {
                    first = false;
                }
                else
                {
                    sb.Append(" | ");
                }

                sb.Append("GameVersion.");
                sb.Append(pair.Key);
            }

            if (chunk.ChunkLDefinition.Versions.Any(x => x.Value.HasValue))
            {
                foreach (var pair in chunk.ChunkLDefinition.Versions)
                {
                    sb.Append(", ");
                    sb.Append(pair.Value ?? -1);
                }
            }

            sb.AppendLine(")]");
        }

        sb.Append("    public partial ");

        var isStructChunk = chunkTypeInfo.IsValueType;
        sb.Append(isStructChunk ? "struct " : "class ");

        if (isHeaderChunk)
        {
            sb.Append("Header");
        }

        sb.Append("Chunk");
        sb.Append(chunk.Id.ToString("X8"));

        var hasImplementedIChunk = chunkTypeInfo.AllInterfaceNames.Any(x => x == "IChunk");

        if (chunk.ChunkLDefinition is not null && hasImplementedIChunk)
        {
            context.ReportDiagnostic(Diagnostic.Create(
                new DiagnosticDescriptor(
                "GBXNETGEN006",
                "Do not implement any type of IChunk.",
                "Do not implement any type of IChunk. It should be automatically generated. Specify the type in .chunkl file instead.",
                "GBX.NET.Generators",
                DiagnosticSeverity.Error,
                isEnabledByDefault: true),
                null));
        }

        var isVersionableAutomated = chunk.ChunkLDefinition?.IsVersionable == true;

        if (!hasImplementedIChunk || isVersionableAutomated)
        {
            sb.Append(" : ");
        }

        if (!hasImplementedIChunk)
        {
            if (chunk.ChunkLDefinition?.Properties.TryGetValue("base", out var baseChunkIdStr) == true)
            {
                if (classTypeInfo.IsValueType)
                {
                    context.ReportDiagnostic(Diagnostic.Create(
                        new DiagnosticDescriptor(
                        "GBXNETGEN007",
                        "Struct chunk cannot have base chunk",
                        "Struct chunk cannot have base chunk",
                        "GBX.NET.Generators",
                        DiagnosticSeverity.Error,
                        isEnabledByDefault: true),
                        null));
                }

                sb.Append("Chunk");
                if (baseChunkIdStr.StartsWith("0x")) baseChunkIdStr = baseChunkIdStr.Substring(2);
                var baseChunkId = uint.Parse(baseChunkIdStr, NumberStyles.HexNumber);
                if (baseChunkId <= 0xFFF)
                {
                    baseChunkId = classInfo.Id.GetValueOrDefault() | baseChunkId;
                }
                sb.Append(baseChunkId.ToString("X8"));
            }
            else
            {
                if (chunkTypeInfo.IsValueType)
                {
                    sb.Append("I");
                }

                if (isHeaderChunk)
                {
                    sb.Append("Header");
                }
                else if (chunk.IsSkippable)
                {
                    sb.Append("Skippable");
                }

                sb.Append("Chunk<");
                sb.Append(classInfo.Name);
                sb.Append(">");
            }
        }

        var isSelfContained = chunk.ChunkLDefinition?.Properties.ContainsKey("self-contained") == true;

        if (isSelfContained)
        {
            sb.Append(", ISelfContainedChunk<");
            sb.Append(classInfo.Name);
            sb.Append(">");
        }

        if (isVersionableAutomated)
        {
            sb.Append(", IVersionable");
        }

        sb.AppendLine();
        sb.AppendLine("    {");

        AppendChunkIdMemberLine(sb, chunkTypeInfo, chunk.Id, chunkTypeInfo.IsValueType, context);

        if (isStructChunk)
        {
            if (isHeaderChunk)
            {
                sb.AppendLine();
                sb.AppendLine("        /// <inheritdoc />");
                sb.AppendLine("        public bool IsHeavy { get; set; }");
            }

            sb.AppendLine();
            sb.AppendLine("        /// <inheritdoc />");
            sb.AppendLine("        public bool Ignore => false;");
            sb.AppendLine();
            sb.AppendLine("        /// <inheritdoc />");
            sb.AppendLine("        public GameVersion GameVersion => GameVersion.Unspecified;");
        }
        else
        {
            if (isSelfContained)
            {
                sb.AppendLine();
                sb.AppendLine("        /// <inheritdoc />");
                sb.Append("        public ");
                sb.Append(classInfo.Name);
                sb.AppendLine(" Node { get; set; } = new();");
                sb.AppendLine();
                sb.AppendLine("        /// <inheritdoc />");
                sb.Append("        IClass ISelfContainedChunk.Node { get => Node; set => Node = (");
                sb.Append(classInfo.Name);
                sb.AppendLine("?)value; }");
            }

            if (chunk.ChunkLDefinition?.Properties.ContainsKey("ignore") == true)
            {
                sb.AppendLine();
                sb.AppendLine("        /// <inheritdoc />");
                sb.AppendLine("        public override bool Ignore => true;");
            }

            if (chunk.ChunkLDefinition?.Versions.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("        /// <inheritdoc />");
                sb.Append("        public override GameVersion GameVersion => ");

                var first = true;

                foreach (var pair in chunk.ChunkLDefinition.Versions)
                {
                    if (first)
                    {
                        first = false;
                    }
                    else
                    {
                        sb.Append(" | ");
                    }

                    sb.Append("GameVersion.");
                    sb.Append(pair.Key);
                }

                sb.AppendLine(";");
            }
        }

        if (isVersionableAutomated)
        {
            AppendVersionPropertyLine(sb, chunk);
        }

        sb.AppendLine();
        var fieldsWriter = new ChunkLFieldsWriter(sb, chunk, context);
        fieldsWriter.Append();

        if (chunk.ChunkLDefinition?.Members.Count > 0 && !chunk.ChunkLDefinition.Properties.ContainsKey("demonstration"))
        {
            var structureKind = chunkTypeInfo.ChunkGenOptions?.StructureKind;

            var existingFieldsDict = classTypeInfo.Fields.ToDictionary(x => x.Name, x => x.TypeDisplayString);
            var existingPropsDict = classTypeInfo.Properties.ToDictionary(x => x.Name, x => x.TypeDisplayString);

            if (isStructChunk || structureKind == 1) // StructureKind == SeparateReadAndWrite
            {
                sb.AppendLine();
                sb.Append("        public ");

                if (!isStructChunk)
                {
                    sb.Append("override ");
                }

                sb.Append("void Read(");
                sb.Append(classInfo.Name);
                sb.AppendLine(" n, GbxReader r)");
                sb.AppendLine("        {");

                var readMemberWriter = new MemberSerializationWriter(
                    sb, SerializationType.Read, archive: null, existingFieldsDict, existingPropsDict, classInfo, classInfos, archiveInfos, autoProperty: true, context);
                readMemberWriter.Append(indent: 3, chunk.ChunkLDefinition.Members);

                sb.AppendLine("        }");
                sb.AppendLine();
                sb.Append("        public ");

                if (!isStructChunk)
                {
                    sb.Append("override ");
                }

                sb.Append("void Write(");
                sb.Append(classInfo.Name);
                sb.AppendLine(" n, GbxWriter w)");
                sb.AppendLine("        {");

                var writeMemberWriter = new MemberSerializationWriter(
                    sb, SerializationType.Write, archive: null, existingFieldsDict, existingPropsDict, classInfo, classInfos, archiveInfos, autoProperty: true, context);
                writeMemberWriter.Append(indent: 3, chunk.ChunkLDefinition.Members);

                sb.AppendLine("        }");

                if (isStructChunk)
                {
                    sb.AppendLine();
                    sb.AppendLine("        public IChunk DeepClone() => throw new NotImplementedException();");
                }
            }
            else if (structureKind.GetValueOrDefault() == 0)
            {
                var doReadWriteMethod = !chunkTypeInfo.HasMethod("ReadWrite", classInfo.Name, "GbxReaderWriter")
                    && !chunkTypeInfo.HasVirtualOrOverrideMethod("ReadWrite", classInfo.Name, "GbxReaderWriter");

                if (doReadWriteMethod)
                {
                    sb.AppendLine();
                    sb.Append("        public override void ReadWrite(");
                    sb.Append(classInfo.Name);
                    sb.AppendLine(" n, GbxReaderWriter rw)");
                    sb.AppendLine("        {");

                    var memberWriter = new MemberSerializationWriter(
                        sb, SerializationType.ReadWrite, archive: null, existingFieldsDict, existingPropsDict, classInfo, classInfos, archiveInfos, autoProperty: false, context);
                    memberWriter.Append(indent: 3, chunk.ChunkLDefinition.Members);

                    sb.AppendLine("        }");
                }
            }
        }

        sb.AppendLine("    }");
    }

    private static void AppendVersionPropertyLine(StringBuilder sb, ChunkDataModel chunk)
    {
        sb.AppendLine();
        sb.Append("        public int Version { get; set; }");

        var versionProp = chunk.ChunkLDefinition?.Members
            .OfType<ChunkProperty>()
            .FirstOrDefault(p => p.Type.IsSimpleType() && p.Type.PrimaryType is "version" or "versionb");

        if (versionProp is not null && !string.IsNullOrEmpty(versionProp.DefaultValue))
        {
            sb.Append(" = ");
            sb.Append(versionProp.DefaultValue);
            sb.Append(';');
        }

        sb.AppendLine();
    }

    private static void AppendChunkIdMemberLine(StringBuilder sb, ExtractedTypeInfo chunkTypeInfo, uint id, bool isStruct, SourceProductionContext context)
    {
        if (chunkTypeInfo.HasStaticMember("Id") || chunkTypeInfo.Properties.Any(p => p.Name == "Id") || chunkTypeInfo.Fields.Any(f => f.Name == "Id"))
        {
            context.ReportDiagnostic(Diagnostic.Create(
                new DiagnosticDescriptor(
                "GBXNETGEN003",
                "Id should not be implemented manually.",
                "Member called 'Id' should not be implemented manually.",
                "GBX.NET.Generators",
                DiagnosticSeverity.Error,
                isEnabledByDefault: true),
                null));

            return;
        }

        sb.AppendLine("        /// <inheritdoc />");
        sb.Append("        public ");
        sb.Append(isStruct ? "readonly" : "override");
        sb.Append(" uint Id => 0x");
        sb.Append(id.ToString("X8"));
        sb.AppendLine(";");
    }

    private static void AppendChunkMethodsLine(StringBuilder sb, ClassDataModel classInfo, ExtractedTypeInfo typeInfo)
    {
        var hasNewChunkMethod = typeInfo.HasVirtualOrOverrideMethod("NewChunk", "UInt32");

        if (hasNewChunkMethod || classInfo.Chunks.Count == 0)
        {
            return;
        }

        sb.AppendLine();
        sb.AppendLine("    internal override IChunk? NewChunk(uint chunkId) => chunkId switch");
        sb.AppendLine("    {");

        foreach (var chunk in classInfo.Chunks)
        {
            sb.Append("        0x");
            sb.Append(chunk.Value.Id.ToString("X8"));
            sb.Append(" => new Chunk");
            sb.Append(chunk.Value.Id.ToString("X8"));
            sb.AppendLine("(),");
        }

        sb.AppendLine("        _ => base.NewChunk(chunkId),");
        sb.AppendLine("    };");
    }
}
