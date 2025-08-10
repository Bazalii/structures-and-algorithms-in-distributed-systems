using BallTree.Domain.Models;

namespace BallTree.Domain;

public class KnnBallTreeClassifier
{
    private readonly int _nNeighbors;
    private readonly int _leafSize;

    private readonly Dictionary<int, Node> _nodes = new();
    private readonly SortedSet<(double, int)> _kNSet = [];
    private List<Point> _points = [];
    private List<int> _classes = [];
    private List<double[]> _pointsOriginal = [];

    public KnnBallTreeClassifier(int nNeighbors = 1, int leafSize = 30)
    {
        if (nNeighbors <= 0)
        {
            throw new ArgumentException("Number of neighbors must be at least 1");
        }

        _nNeighbors = nNeighbors;
        _leafSize = leafSize;
    }

    private double GetMaxDistance(Point point, List<Point> points)
    {
        return points.Max(p => DistanceCalculationService.CalculateDistance(point.Coordinates, p.Coordinates));
    }

    private int GetMaxSpreadDimension(List<Point> x)
    {
        var dim = x[0].Coordinates.Length;
        var maxSpread = 0.0;
        var maxDim = 0;

        for (var i = 0; i < dim; i++)
        {
            var min = x.Min(p => p.Coordinates[i]);
            var max = x.Max(p => p.Coordinates[i]);
            var spread = max - min;

            if (spread > maxSpread)
            {
                maxSpread = spread;
                maxDim = i;
            }
        }

        return maxDim;
    }

    private List<Point> SortByDimension(
        List<Point> points,
        int start,
        int end,
        int dimension)
    {
        var sortedPart = points
            .Skip(start)
            .Take(end - start)
            .OrderBy(p => p.Coordinates[dimension])
            .ToList();

        var left = points
            .Take(start)
            .ToList();
        var right = points
            .Skip(end)
            .ToList();
        left.AddRange(sortedPart);
        left.AddRange(right);

        return left;
    }

    private int GetCentroidIndex(List<Point> points, int dimension)
    {
        var sum = points.Sum(p => p.Coordinates[dimension]);
        var mean = sum / points.Count;

        return points
            .Select((p, i) => new { Index = i, Diff = Math.Abs(p.Coordinates[dimension] - mean) })
            .OrderBy(p => p.Diff)
            .First()
            .Index;
    }

    private void ConstructTree(
        int leafSize,
        int vertexIndex,
        int start,
        int end)
    {
        if (end - start <= 0)
        {
            return;
        }

        var dimension = GetMaxSpreadDimension(_points.GetRange(start, end - start));
        _points = SortByDimension(_points, start, end, dimension);

        var centroidIndex = GetCentroidIndex(_points.GetRange(start, end - start), dimension) + start;
        var radius = GetMaxDistance(_points[centroidIndex], _points.GetRange(start, end - start));

        var node = new Node(_points[centroidIndex], [], radius);
        _nodes[vertexIndex] = node;

        if (end - start <= leafSize)
        {
            for (var i = start; i < end; i++)
            {
                node.Points.Add(_points[i]);
            }

            return;
        }

        node.Points.Add(_points[centroidIndex]);

        ConstructTree(leafSize, vertexIndex * 2, start, centroidIndex);
        ConstructTree(leafSize, vertexIndex * 2 + 1, centroidIndex + 1, end);
    }

    private void SearchBallSubtree(
        int vertexIndex,
        double[] newPoint,
        int kN)
    {
        var node = _nodes[vertexIndex];

        if (node.Points.Count > 1)
        {
            foreach (var point in node.Points)
            {
                var dist = DistanceCalculationService.CalculateDistance(newPoint, point.Coordinates);

                if (_kNSet.Count >= kN && _kNSet.Max.Item1 > dist)
                {
                    _kNSet.Remove(_kNSet.Max);
                }

                if (_kNSet.Count < kN)
                {
                    _kNSet.Add((dist, point.Index));
                }
            }

            return;
        }

        var leftChild = vertexIndex * 2;
        var rightChild = vertexIndex * 2 + 1;

        var distanceToPivot = DistanceCalculationService.CalculateDistance(newPoint, node.Pivot.Coordinates);

        if (_kNSet.Count >= kN && _kNSet.Max.Item1 > distanceToPivot)
        {
            _kNSet.Remove(_kNSet.Max);
        }

        if (_kNSet.Count < kN)
        {
            _kNSet.Add((distanceToPivot, node.Pivot.Index));
        }

        if (_nodes.TryGetValue(leftChild, out var leftValue) && leftValue.Points.Count != 0)
        {
            var distance = DistanceCalculationService.CalculateDistance(newPoint, leftValue.Pivot.Coordinates);

            if (_kNSet.Count < kN || _kNSet.Max.Item1 > distance - leftValue.Radius)
            {
                SearchBallSubtree(leftChild, newPoint, kN);
            }
        }

        if (_nodes.TryGetValue(rightChild, out var rightValue) && rightValue.Points.Count != 0)
        {
            var distance = DistanceCalculationService.CalculateDistance(newPoint, rightValue.Pivot.Coordinates);

            if (_kNSet.Count < kN || _kNSet.Max.Item1 > distance - rightValue.Radius)
            {
                SearchBallSubtree(rightChild, newPoint, kN);
            }
        }
    }

    public void Fit(List<double[]> points, List<int> classes)
    {
        if (points.Count != classes.Count)
        {
            throw new ArgumentException("Mismatch between samples and labels count");
        }

        _points.Clear();
        _pointsOriginal = points;
        _classes = classes;

        for (var i = 0; i < points.Count; i++)
        {
            _points.Add(new Point(points[i], i));
        }

        ConstructTree(_leafSize, 1, 0, _points.Count);
    }

    public int[] PredictClasses(List<double[]> points)
    {
        var predictions = new List<int>();

        foreach (var point in points)
        {
            _kNSet.Clear();

            SearchBallSubtree(1, point, _nNeighbors);

            var neighbors = _kNSet
                .Select(t => _classes[t.Item2])
                .ToList();
            var resultClass = neighbors
                .GroupBy(c => c)
                .OrderByDescending(g => g.Count())
                .First()
                .Key;

            predictions.Add(resultClass);
        }

        return predictions.ToArray();
    }

    public double[][] PredictProbabilities(List<double[]> points)
    {
        var classLabels = _classes
            .Distinct()
            .OrderBy(c => c)
            .ToArray();

        return points
            .Select(GetKNeighborsClasses)
            .Select(
                neighborClasses => classLabels
                    .Select(cls => neighborClasses.Count(c => c == cls) / (double)_nNeighbors * 100)
                    .ToArray())
            .ToArray();
    }

    private List<int> GetKNeighborsClasses(double[] x)
    {
        _kNSet.Clear();
        SearchBallSubtree(1, x, _nNeighbors);

        return _kNSet
            .Select(t => _classes[t.Item2])
            .ToList();
    }

    public List<List<double[]>> FindKNeighbors(
        List<double[]> points,
        int numberOfNeighbours)
    {
        var results = new List<List<double[]>>();

        foreach (var point in points)
        {
            _kNSet.Clear();
            SearchBallSubtree(1, point, numberOfNeighbours);
            var result = _kNSet
                .Select(t => _pointsOriginal[t.Item2])
                .ToList();
            results.Add(result);
        }

        return results;
    }
}