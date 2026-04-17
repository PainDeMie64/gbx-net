using GBX.NET.Generators.Core;

namespace GBX.NET.Generators.Serialization;

/// <summary>
/// Holds the extracted methods from an interface (IGbxReader or IGbxWriter).
/// </summary>
internal sealed class InterfaceMethodsData : IEquatable<InterfaceMethodsData>
{
    public string InterfaceName { get; }
    public EquatableArray<MethodData> Methods { get; }

    public InterfaceMethodsData(string interfaceName, EquatableArray<MethodData> methods)
    {
        InterfaceName = interfaceName;
        Methods = methods;
    }

    public bool Equals(InterfaceMethodsData? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return InterfaceName == other.InterfaceName
            && Methods.Equals(other.Methods);
    }

    public override bool Equals(object? obj) => Equals(obj as InterfaceMethodsData);

    public override int GetHashCode()
    {
        var hash = InterfaceName.GetHashCode();
        hash = hash * 31 + Methods.GetHashCode();
        return hash;
    }
}
