using BenchmarkDotNet.Attributes;
using Hashing.Benchmarks.Generators;
using Hashing.Extendible;

namespace Hashing.Benchmarks;

[HtmlExporter]
[MinInvokeCount(1), InvocationCount(5)]
[MinWarmupCount(1), MaxWarmupCount(5)]
[MinIterationCount(1), MaxIterationCount(5)]
[MemoryDiagnoser]
public class ExtendableHashingBenchmarks
{
    private string _mapPath = null!;
    private ExtendableHashMap<Key, Value> _map = null!;

    private static readonly (Key key, Value value)[] KeyValuePairs =
        DataForHashMapsGenerator.GenerateKeyValuePairsForExtendable(
            numberOfKeys: 50_000);

    private static readonly HashSet<Key> Keys = KeyValuePairs
        .Select(element => element.key)
        .ToHashSet();

    public object[] KeysForBenchmarks => [Keys];
    public object[] KeyValuePairsForBenchmarks => [KeyValuePairs];

    [GlobalSetup(Targets = [nameof(ExtendableHashMapGettingBenchmark)])]
    public void SetupFilledMap()
    {
        _mapPath = $"ExtendableHashMap.Filled.{Guid.NewGuid()}";
        Console.WriteLine(_mapPath);

        _map = new ExtendableHashMap<Key, Value>(_mapPath);

        foreach (var (key, value) in KeyValuePairs)
        {
            _map.Insert(key, value);
        }
    }

    [Benchmark]
    [ArgumentsSource(nameof(KeyValuePairsForBenchmarks))]
    public void ExtendableHashMapInsertionBenchmark(
        (Key key, Value value)[] keyValuePairs)
    {
        var extendableHashMap = new ExtendableHashMap<Key, Value>($"ExtendableHashMap.{Guid.NewGuid()}");

        foreach (var (key, value) in keyValuePairs)
        {
            extendableHashMap.Insert(key, value);
        }
    }

    [Benchmark]
    [ArgumentsSource(nameof(KeysForBenchmarks))]
    public void ExtendableHashMapGettingBenchmark(
        HashSet<Key> keys)
    {
        foreach (var key in keys)
        {
            _map.Get(key);
        }
    }
}