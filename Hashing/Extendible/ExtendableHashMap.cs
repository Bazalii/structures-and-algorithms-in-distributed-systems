namespace Hashing.Extendible;

public class ExtendableHashMap<TKey, TValue>
    where TKey : IBinarySerializable<TKey>
    where TValue : IBinarySerializable<TValue>
{
    private readonly Dictionary<string, Bucket<TKey, TValue>> _bucketCache = new();

    private readonly string _dirPath;
    private string MetaPath => Path.Combine(_dirPath, "directory.meta");
    private string DirFile => Path.Combine(_dirPath, "directory.bin");
    private string BucketDir => Path.Combine(_dirPath, "buckets");

    private int GlobalDepth { get; set; }

    private List<string> _directoryPointers = null!;

    public ExtendableHashMap(string directoryPath = "ExtendableHash")
    {
        _dirPath = directoryPath;
        Directory.CreateDirectory(BucketDir);

        if (File.Exists(MetaPath))
        {
            LoadMetadata();
            return;
        }

        Initialize();
    }

    private void Initialize()
    {
        GlobalDepth = 1;
        _directoryPointers = ["bucket_0.bin", "bucket_1.bin"];
        SaveMetadata();

        foreach (var bucketName in _directoryPointers.Distinct())
        {
            var path = Path.Combine(BucketDir, bucketName);
            new Bucket<TKey, TValue> { LocalDepth = 1 }.Save(path);
        }
    }

    public void Insert(TKey key, TValue value)
    {
        var hash = key.GetHashCode();
        var index = GetIndex(hash);
        var bucketPath = Path.Combine(BucketDir, _directoryPointers[index]);

        var bucket = GetBucket(bucketPath);

        if (bucket.Pairs.ContainsKey(key) ||
            bucket.Pairs.Count < Bucket<TKey, TValue>.MaxSize)
        {
            bucket.Pairs[key] = value;
            bucket.Save(bucketPath);
            return;
        }

        SplitBucket(index, bucket, key, value);
    }

    public TValue? Get(TKey key)
    {
        var hash = key.GetHashCode();
        var index = GetIndex(hash);
        var bucketPath = Path.Combine(BucketDir, _directoryPointers[index]);

        var bucket = GetBucket(bucketPath);

        return bucket.Pairs.GetValueOrDefault(key);
    }

    private void SplitBucket(
        int index, Bucket<TKey, TValue> bucket,
        TKey newKey, TValue newValue)
    {
        var oldDepth = bucket.LocalDepth;
        var newDepth = oldDepth + 1;

        if (newDepth > GlobalDepth)
        {
            DoubleDirectory();
        }

        var allPairs = new Dictionary<TKey, TValue>(bucket.Pairs)
        {
            [newKey] = newValue
        };

        var newBucket1 = new Bucket<TKey, TValue> { LocalDepth = newDepth };
        var newBucket2 = new Bucket<TKey, TValue> { LocalDepth = newDepth };

        var mask = 1 << (newDepth - 1);
        foreach (var kvp in allPairs)
        {
            var hash = kvp.Key.GetHashCode();
            var prefix = ExtractBits(hash, newDepth);

            if ((prefix & mask) == 0)
            {
                newBucket1.Pairs[kvp.Key] = kvp.Value;
            }
            else
            {
                newBucket2.Pairs[kvp.Key] = kvp.Value;
            }
        }

        var name1 = $"bucket_{Guid.NewGuid():N}.bin";
        var name2 = $"bucket_{Guid.NewGuid():N}.bin";

        newBucket1.Save(Path.Combine(BucketDir, name1));
        newBucket2.Save(Path.Combine(BucketDir, name2));

        var oldPrefix = ExtractBits(index, oldDepth);
        var oldBucketName = _directoryPointers[index];
        for (int i = 0; i < _directoryPointers.Count; i++)
        {
            // Только указатели, обслуживавшиеся этим bucket'ом
            if (_directoryPointers[i] != oldBucketName)
            {
                continue;
            }

            if (ExtractBits(i, oldDepth) != oldPrefix)
            {
                continue;
            }

            var prefix = ExtractBits(i, newDepth);
            if ((prefix & mask) == 0)
            {
                _directoryPointers[i] = name1;
            }
            else
            {
                _directoryPointers[i] = name2;
            }
        }

        SaveMetadata();
    }

    private void DoubleDirectory()
    {
        GlobalDepth++;

        var oldSize = _directoryPointers.Count;
        for (var i = 0; i < oldSize; i++)
        {
            _directoryPointers.Add(_directoryPointers[i]);
        }
    }

    private int GetIndex(int hash)
    {
        return ExtractBits(hash, GlobalDepth);
    }

    private int ExtractBits(int value, int bits)
    {
        return value & ((1 << bits) - 1);
    }

    private void SaveMetadata()
    {
        File.WriteAllText(MetaPath, GlobalDepth.ToString());

        using var stream = new FileStream(DirFile, FileMode.Create);
        using var writer = new BinaryWriter(stream);

        foreach (var ptr in _directoryPointers)
        {
            writer.Write(ptr);
        }
    }

    private void LoadMetadata()
    {
        GlobalDepth = int.Parse(File.ReadAllText(MetaPath));

        _directoryPointers = [];
        using var stream = new FileStream(DirFile, FileMode.Open);
        using var reader = new BinaryReader(stream);

        while (stream.Position < stream.Length)
        {
            _directoryPointers.Add(reader.ReadString());
        }
    }

    private Bucket<TKey, TValue> GetBucket(string path)
    {
        if (_bucketCache.TryGetValue(path, out var bucket))
        {
            return bucket;
        }

        bucket = Bucket<TKey, TValue>.Load(path);
        _bucketCache[path] = bucket;

        return bucket;
    }
}