using Microsoft.CodeAnalysis;

namespace GBX.NET.Generators.Core;

internal static class NamespaceHelper
{
    public static INamespaceSymbol? GetGbxNetNamespace(Compilation compilation, string name)
    {
        return compilation.GlobalNamespace
            .GetNamespaceMembers().FirstOrDefault(x => x.Name == "GBX")?
            .GetNamespaceMembers().FirstOrDefault(x => x.Name == "NET")?
            .GetNamespaceMembers().FirstOrDefault(x => x.Name == name);
    }

    public static INamespaceSymbol? GetEnginesNamespace(Compilation compilation)
    {
        return GetGbxNetNamespace(compilation, "Engines");
    }

    public static INamespaceSymbol? GetSerializationNamespace(Compilation compilation)
    {
        return GetGbxNetNamespace(compilation, "Serialization");
    }

    public static INamespaceSymbol? GetInputsNamespace(Compilation compilation)
    {
        return GetGbxNetNamespace(compilation, "Inputs");
    }

    public static IEnumerable<INamedTypeSymbol> GetAllEngineClasses(Compilation compilation)
    {
        var engines = GetEnginesNamespace(compilation);
        if (engines is null) yield break;

        foreach (var engineNs in engines.GetNamespaceMembers())
        {
            foreach (var type in engineNs.GetTypeMembers())
            {
                yield return type;
            }
        }
    }

    public static IEnumerable<INamespaceSymbol> RecurseNamespaces(INamespaceSymbol ns)
    {
        yield return ns;
        foreach (var child in ns.GetNamespaceMembers())
        {
            foreach (var nested in RecurseNamespaces(child))
            {
                yield return nested;
            }
        }
    }
}
