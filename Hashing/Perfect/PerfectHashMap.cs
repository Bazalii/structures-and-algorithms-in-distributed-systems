namespace Hashing.Perfect;

using System;
using System.Collections.Generic;

public class PerfectHashMap<TK, TV>
{
    private readonly Bucket<TK, TV>[] _buckets;
    private readonly Func<TK, int> _hashFunction;
    private readonly Dictionary<TK, int> _calculatedHashes = new();

    public PerfectHashMap(HashSet<TK> keys, Func<TK, int> hashFunction)
    {
        if (keys.Count == 0)
        {
            throw new ArgumentException("PerfectHashMap must not be empty!");
        }

        _hashFunction = hashFunction;
        _buckets = new Bucket<TK, TV>[keys.Count];

        InsertKeys(keys);
    }

    public void InsertValue(TK key, TV value)
    {
        var hash = GetKeyHash(key);
        _buckets[hash].InsertValue(key, value);
    }

    public TV GetValue(TK key)
    {
        var hash = GetKeyHash(key);

        return _buckets[hash].GetValue(key);
    }

    private void InsertKeys(HashSet<TK> keys)
    {
        var hashToKeys = new Dictionary<int, List<TK>>();

        foreach (var key in keys)
        {
            var hash = GetKeyHash(key);
            if (hashToKeys.TryGetValue(hash, out var value) is false)
            {
                value = [];
                hashToKeys[hash] = value;
            }

            value.Add(key);
        }

        foreach (var (key, value) in hashToKeys)
        {
            _buckets[key] = new Bucket<TK, TV>(value, _hashFunction);
        }
    }

    private int GetKeyHash(TK key)
    {
        if (_calculatedHashes.TryGetValue(key, out var value))
        {
            return value;
        }

        var rawHash = Math.Abs(key!.GetHashCode());
        value = rawHash % _buckets.Length;
        _calculatedHashes[key] = value;

        return value;
    }
}