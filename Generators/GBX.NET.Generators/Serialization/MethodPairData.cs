namespace GBX.NET.Generators.Serialization;

internal sealed class MethodPairData : IEquatable<MethodPairData>
{
    public MethodData ReaderMethod { get; }
    public MethodData WriterMethod { get; }
    public bool IsNamed { get; }

    public MethodPairData(MethodData readerMethod, MethodData writerMethod, bool isNamed)
    {
        ReaderMethod = readerMethod;
        WriterMethod = writerMethod;
        IsNamed = isNamed;
    }

    public bool Equals(MethodPairData? other)
    {
        if (other is null) return false;
        if (ReferenceEquals(this, other)) return true;
        return ReaderMethod.Equals(other.ReaderMethod)
            && WriterMethod.Equals(other.WriterMethod)
            && IsNamed == other.IsNamed;
    }

    public override bool Equals(object? obj) => Equals(obj as MethodPairData);

    public override int GetHashCode()
    {
        var hash = ReaderMethod.GetHashCode();
        hash = hash * 31 + WriterMethod.GetHashCode();
        hash = hash * 31 + IsNamed.GetHashCode();
        return hash;
    }
}
