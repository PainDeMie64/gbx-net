using System.Collections;
using System.Collections.Immutable;

namespace GBX.NET.Generators.Core;

internal readonly struct EquatableArray<T> : IEquatable<EquatableArray<T>>, IEnumerable<T>
    where T : IEquatable<T>
{
    public static readonly EquatableArray<T> Empty = new(ImmutableArray<T>.Empty);

    private readonly ImmutableArray<T> array;

    public EquatableArray(ImmutableArray<T> array) => this.array = array;

    public int Length => array.IsDefault ? 0 : array.Length;
    public bool IsDefaultOrEmpty => array.IsDefaultOrEmpty;
    public bool IsEmpty => array.IsDefault || array.IsEmpty;
    public T this[int index] => array[index];

    public bool Equals(EquatableArray<T> other)
    {
        if (array.IsDefault && other.array.IsDefault) return true;
        if (array.IsDefault || other.array.IsDefault) return false;
        if (array.Length != other.array.Length) return false;
        for (int i = 0; i < array.Length; i++)
        {
            if (!array[i].Equals(other.array[i])) return false;
        }
        return true;
    }

    public override bool Equals(object? obj) => obj is EquatableArray<T> other && Equals(other);

    public override int GetHashCode()
    {
        if (array.IsDefault) return 0;
        unchecked
        {
            int hash = 17;
            foreach (var item in array)
                hash = hash * 31 + item.GetHashCode();
            return hash;
        }
    }

    public ImmutableArray<T>.Enumerator GetEnumerator() => (array.IsDefault ? ImmutableArray<T>.Empty : array).GetEnumerator();
    IEnumerator<T> IEnumerable<T>.GetEnumerator() => ((IEnumerable<T>)(array.IsDefault ? ImmutableArray<T>.Empty : array)).GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => ((IEnumerable)(array.IsDefault ? ImmutableArray<T>.Empty : array)).GetEnumerator();

    public static implicit operator EquatableArray<T>(ImmutableArray<T> array) => new(array);
    public ImmutableArray<T> AsImmutableArray() => array.IsDefault ? ImmutableArray<T>.Empty : array;
}
