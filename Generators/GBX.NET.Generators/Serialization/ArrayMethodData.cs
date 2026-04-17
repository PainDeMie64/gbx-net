namespace GBX.NET.Generators.Serialization;

/// <summary>
/// Simplified method data for the array generator, which only needs a few properties.
/// </summary>
internal sealed class ArrayMethodData : IEquatable<ArrayMethodData>
{
    /// <summary>Method name (e.g. "ReadString", "WriteString")</summary>
    public string Name { get; }

    /// <summary>
    /// For reader methods: the return type name (e.g. "String").
    /// For writer methods: the first parameter's type name (e.g. "String").
    /// </summary>
    public string TypeName { get; }

    /// <summary>
    /// For reader methods: the return type display (e.g. "string").
    /// For writer methods: the first parameter's type display with NotAnnotated nullable annotation.
    /// </summary>
    public string TypeDisplay { get; }

    public ArrayMethodData(string name, string typeName, string typeDisplay)
    {
        Name = name;
        TypeName = typeName;
        TypeDisplay = typeDisplay;
    }

    public bool Equals(ArrayMethodData? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return Name == other.Name
            && TypeName == other.TypeName
            && TypeDisplay == other.TypeDisplay;
    }

    public override bool Equals(object? obj) => Equals(obj as ArrayMethodData);

    public override int GetHashCode()
    {
        var hash = Name.GetHashCode();
        hash = hash * 31 + TypeName.GetHashCode();
        hash = hash * 31 + TypeDisplay.GetHashCode();
        return hash;
    }
}
