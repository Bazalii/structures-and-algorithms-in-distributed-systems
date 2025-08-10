using BenchmarkDotNet.Attributes;
using BTree.Entities;

namespace BTree.Benchmarks;

[HtmlExporter]
public class Benchmarks
{
    private static readonly (int key, int value)[] Array1 = ArraysCreator.CreateArray(10_000);
    private static readonly (int key, int value)[] Array2 = ArraysCreator.CreateArray(100_000);

    private const int NumberOfKeys = 50;
    private static readonly int[] KeysFromArray2 = ArraysCreator.GetKeysFromArray(Array2, NumberOfKeys);

    private const int TreeDegree = 25;
    private static readonly BTree<int, int> BtreeForSearchBenchmark = new(TreeDegree, Array2);
    private static readonly BTree<int, int> BtreeForInsertBenchmark = new(TreeDegree, Array2);

    public static object[] ArraysForBenchmarks =>
    [
        Array1,
        Array2,
    ];

    [Benchmark]
    [ArgumentsSource(nameof(ArraysForBenchmarks))]
    public BTree<int, int> BTreeCreationBenchmark((int key, int value)[] input)
    {
        var btree = new BTree<int, int>(TreeDegree, input);

        return btree;
    }

    [Benchmark]
    public List<int> BTreeSearchBenchmark()
    {
        var values = new List<int>(NumberOfKeys);

        foreach (var key in KeysFromArray2)
        {
            var entry = BtreeForSearchBenchmark.Find(key);

            values.Add(entry!.Value);
        }

        return values;
    }

    [Benchmark]
    public List<int> ArraySearchBenchmark()
    {
        var values = new List<int>(NumberOfKeys);

        foreach (var key in KeysFromArray2)
        {
            var (_, value) = Array2.First(element => element.key == key);

            values.Add(value);
        }

        return values;
    }

    [Benchmark]
    public BTree<int, int> BTreeInsertBenchmark()
    {
        foreach (var (key, value) in Array1)
        {
            BtreeForInsertBenchmark.Insert(key, value);
        }

        return BtreeForInsertBenchmark;
    }
}