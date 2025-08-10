using BallTree.Domain;
using BallTree.Generators;
using BenchmarkDotNet.Attributes;

namespace BallTree.Benchmarks;

public class Benchmarks
{
    private readonly List<double[]> _points;
    private static readonly KnnBallTreeClassifier BallTreeClassifier = new();

    private readonly List<double[]> _pointsToFindNeighbours =
    [
        new[] { 2d, 1d },
        new[] { -2d, -2d },
        new[] { -3d, 4.5d },
        new[] { 0d, -1d }
    ];

    private const int NumberOfNeighbours = 3;

    public object[][] DataForBenchmarks =>
    [
        [_pointsToFindNeighbours, _points, NumberOfNeighbours]
    ];

    public Benchmarks()
    {
        var (points, classes) = DatasetGenerator.Generate2dDataset(1_000);
        _points = points;
        BallTreeClassifier.Fit(points, classes);
    }

    [Benchmark]
    [ArgumentsSource(nameof(DataForBenchmarks))]
    public List<List<double[]>> FindKNeighboursNaive(
        List<double[]> pointsToFindNeighbours,
        List<double[]> points,
        int numberOfNeighbours)
    {
        return NaiveClassifier.FindKNeighbours(pointsToFindNeighbours, points, numberOfNeighbours);
    }

    [Benchmark]
    [ArgumentsSource(nameof(DataForBenchmarks))]
    public List<List<double[]>> FindKNeighboursUsingTree(
        List<double[]> pointsToFindNeighbours,
        List<double[]> points,
        int numberOfNeighbours)
    {
        return BallTreeClassifier.FindKNeighbors(pointsToFindNeighbours, numberOfNeighbours);
    }
}