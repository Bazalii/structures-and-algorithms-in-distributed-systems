using BenchmarkDotNet.Attributes;
using Hashing.Benchmarks.Generators;
using Hashing.Perfect;

namespace Hashing.Benchmarks;

[HtmlExporter]
[MinInvokeCount(5), InvocationCount(20)]
[MinWarmupCount(5), MaxWarmupCount(10)]
[MinIterationCount(5), MaxIterationCount(10)]
[MemoryDiagnoser]
public class PerfectHashingBenchmarks
{
    private static readonly Dictionary<string, int> KeyValuePairs = DataForHashMapsGenerator.GenerateKeyValuePairs(
        numberOfKeys: 1_000_000);

    private static readonly HashSet<string> Keys = KeyValuePairs.Keys.ToHashSet();

    public object[] KeysForBenchmarks => [Keys];
    public object[] KeyValuePairsForBenchmarks => [KeyValuePairs];

    private static readonly Func<string, int> HashFunction = key => key.GetHashCode();

    private static PerfectHashMap<string, int> _perfectHashMap = new(Keys, HashFunction);

    [Benchmark]
    [ArgumentsSource(nameof(KeysForBenchmarks))]
    public PerfectHashMap<string, int> PerfectHashMapCreationBenchmark(
        HashSet<string> keys)
    {
        return new PerfectHashMap<string, int>(keys, HashFunction);
    }

    [Benchmark]
    [ArgumentsSource(nameof(KeyValuePairsForBenchmarks))]
    public void PerfectHashMapInsertionBenchmark(
        Dictionary<string, int> keyValuePairs)
    {
        foreach (var (key, value) in keyValuePairs)
        {
            _perfectHashMap.InsertValue(key, value);
        }
    }

    [Benchmark]
    [ArgumentsSource(nameof(KeysForBenchmarks))]
    public void PerfectHashMapGettingBenchmark(
        HashSet<string> keys)
    {
        foreach (var key in keys)
        {
            _perfectHashMap.GetValue(key);
        }
    }
}