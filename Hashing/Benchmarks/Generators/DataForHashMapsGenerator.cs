using Hashing.Extendible;

namespace Hashing.Benchmarks.Generators;

public static class DataForHashMapsGenerator
{
    public static ICollection<int> GenerateKeysInts(int count)
    {
        var keys = new List<int>(count);
        while (keys.Count < count)
        {
            var key = Random.Shared.Next(0, 100_000_000);

            keys.Add(key);
        }

        return keys;
    }

    public static HashSet<string> GenerateUniqueKeysStrings(int count)
    {
        var keys = new HashSet<string>(count);
        while (keys.Count < count)
        {
            var key = Guid.NewGuid().ToString("N");

            keys.Add(key);
        }

        return keys;
    }

    public static Dictionary<string, int> GenerateKeyValuePairs(int numberOfKeys)
    {
        return GenerateUniqueKeysStrings(numberOfKeys)
            .ToDictionary(key => key, _ => Random.Shared.Next(0, 1_000_000));
    }

    public static (Key key, Value value)[] GenerateKeyValuePairsForExtendable(int numberOfKeys)
    {
        return GenerateKeysInts(numberOfKeys)
            .Select(key => (new Key(key), new Value(Guid.NewGuid().ToString("N"))))
            .ToArray();
    }
}