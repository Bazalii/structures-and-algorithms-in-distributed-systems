namespace BTree.Entities;

public class Entry<TK, TV> : IEquatable<Entry<TK, TV>>
{
    /// <summary>
    /// Key of the entry
    /// </summary>
    public required TK Key { get; init; }

    /// <summary>
    /// Value of the entry
    /// </summary>
    public required TV Value { get; init; }

    public bool Equals(Entry<TK, TV>? other)
    {
        if (other is null)
        {
            return false;
        }

        return Key.Equals(other.Key) && Value.Equals(other.Value);
    }

    public override bool Equals(object? obj)
    {
        if (obj is not Entry<TK, TV> entry)
        {
            return false;
        }

        return Equals(entry);
    }
}