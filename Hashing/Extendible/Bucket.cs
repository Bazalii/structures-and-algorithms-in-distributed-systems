namespace Hashing.Extendible;

public class Bucket<TKey, TValue>
    where TKey : IBinarySerializable<TKey>
    where TValue : IBinarySerializable<TValue>
{
    public int LocalDepth { get; set; }
    public Dictionary<TKey, TValue> Pairs { get; set; } = new();
    public const int MaxSize = 4;

    public static Bucket<TKey, TValue> Load(string path)
    {
        using var stream = new FileStream(path, FileMode.Open);
        using var reader = new BinaryReader(stream);

        var depth = reader.ReadInt32();
        var count = reader.ReadInt32();

        var pairs = new Dictionary<TKey, TValue>(count);
        for (var i = 0; i < count; i++)
        {
            var key = TKey.Deserialize(reader);
            var value = TValue.Deserialize(reader);
            pairs[key] = value;
        }

        return new Bucket<TKey, TValue>
        {
            LocalDepth = depth,
            Pairs = pairs
        };
    }

    public void Save(string path)
    {
        using var stream = new FileStream(path, FileMode.Create);
        using var writer = new BinaryWriter(stream);

        writer.Write(LocalDepth);
        writer.Write(Pairs.Count);

        foreach (var kvp in Pairs)
        {
            kvp.Key.Serialize(writer);
            kvp.Value.Serialize(writer);
        }
    }
}