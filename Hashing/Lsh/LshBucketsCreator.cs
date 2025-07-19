namespace Hashing.Lsh;

public static class LshBucketsCreator
{
    private static readonly LshHasher Hasher = new(numHashBits: 10, numPairs: 3);

    public static Dictionary<string, List<Vector>> Create(Vector[] vectors)
    {
        var buckets = new Dictionary<string, List<Vector>>(vectors.Length / 4);

        foreach (var vector in vectors)
        {
            var hash = Hasher.Hash(vector);
            if (buckets.TryGetValue(hash, out var value) is false)
            {
                value = new List<Vector>(10);
                buckets[hash] = value;
            }

            value.Add(vector);
        }

        return buckets;
    }

    public static Dictionary<string, List<Vector>> FindSimilar(
        Dictionary<string, List<Vector>> currentBuckets,
        Vector[] vectors)
    {
        foreach (var vector in vectors)
        {
            var hash = Hasher.Hash(vector);
            if (currentBuckets.TryGetValue(hash, out var value) is false)
            {
                value = new List<Vector>(10);
                currentBuckets[hash] = value;
            }

            value.Add(vector);
        }

        return currentBuckets;
    }
}