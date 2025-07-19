namespace Hashing.Perfect;

using System;
using System.Collections.Generic;

public class Bucket<TK, TV>
{
    private readonly int _size;
    private readonly TV[] _valueElements;
    private readonly TK[] _keyElements;
    private readonly Func<TK, int> _hashFunction;
    private readonly Dictionary<TK, int> _calculatedHashes = new();

    public Bucket(ICollection<TK> keys, Func<TK, int> hashFunction)
    {
        if (keys.Count == 0)
        {
            throw new ArgumentException("Bucket must not be empty!");
        }

        _hashFunction = hashFunction;
        _size = keys.Count * keys.Count;
        _keyElements = new TK[_size];
        _valueElements = new TV[_size];

        InsertKeys(keys);
    }

    public bool Contains(TK key)
    {
        var hash = GetKeyHash(key);
        
        return !EqualityComparer<TK>.Default.Equals(_keyElements[hash], default);
    }

    public void InsertValue(TK key, TV value)
    {
        if (Contains(key))
        {
            _valueElements[GetKeyHash(key)] = value;
            return;
        }

        throw new ArgumentException($"Bucket does not contain key: {key}");
    }

    public TV GetValue(TK key)
    {
        if (Contains(key))
        {
            return _valueElements[GetKeyHash(key)];
        }

        throw new ArgumentException($"Bucket does not contain key: {key}");
    }

    private void InsertKeys(ICollection<TK> keys)
    {
        foreach (var key in keys)
        {
            var hash = GetKeyHash(key);
            _keyElements[hash] = key;
        }
    }

    private int GetKeyHash(TK key)
    {
        if (_calculatedHashes.TryGetValue(key, out var value))
        {
            return value;
        }

        var rawHash = Math.Abs(_hashFunction(key));
        value = rawHash % _size;
        _calculatedHashes[key] = value;

        return value;
    }
}