using BenchmarkDotNet.Attributes;
using Hashing.Benchmarks.Generators;
using Hashing.Lsh;

namespace Hashing.Benchmarks;

[HtmlExporter]
[MinInvokeCount(1), InvocationCount(5)]
[MinWarmupCount(1), MaxWarmupCount(5)]
[MinIterationCount(1), MaxIterationCount(5)]
[MemoryDiagnoser]
public class LshBenchmarks
{
    private readonly Vector[] _vectorsForBuckets = VectorsGenerator.GenerateVectors(1_000_000);

    private readonly Vector[] _vectorsForSearch;
    private readonly Dictionary<string, List<Vector>> _bucketsForSearch;

    public object[] VectorsForBenchmarks => [_vectorsForBuckets];

    public object[][] VectorsWithBucketsForSimilarityBenchmark => new object[][]
    {
        [_vectorsForSearch, _bucketsForSearch]
    };

    public LshBenchmarks()
    {
        _vectorsForSearch = VectorsGenerator.GenerateVectors(100_000);
        var vectorsForSearchBuckets = VectorsGenerator.GenerateVectors(100_000);
        _bucketsForSearch = LshBucketsCreator.Create(vectorsForSearchBuckets);
    }

    [Benchmark]
    [ArgumentsSource(nameof(VectorsForBenchmarks))]
    public Dictionary<string, List<Vector>> LshBucketsCreationBenchmark(
        Vector[] vectors)
    {
        var buckets = LshBucketsCreator.Create(vectors);
        return buckets;
    }

    [Benchmark]
    [ArgumentsSource(nameof(VectorsWithBucketsForSimilarityBenchmark))]
    public Dictionary<string, List<Vector>> FindSimilarVectorsBenchmark(
        Vector[] vectors,
        Dictionary<string, List<Vector>> buckets)
    {
        return LshBucketsCreator.FindSimilar(buckets, vectors);
    }
}