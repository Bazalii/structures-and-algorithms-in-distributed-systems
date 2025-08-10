using BallTree.Domain;
using BallTree.Generators;

namespace BallTree.Benchmarks;

public static class CorrectnessTests
{
    public static void RunCorrectnessTest()
    {
        var knnBallTreeClassifier = new KnnBallTreeClassifier();

        const int numberOfNeighbours = 3;
        
        double[] pointForChecking = [2d, 1d];
        var (points, classes) = DatasetGenerator.Generate2dDataset(1_000);
        knnBallTreeClassifier.Fit(points, classes);

        var naiveNeighbours = NaiveClassifier.FindKNeighbours([pointForChecking], points, numberOfNeighbours);
        var ballTreeNeighbours = knnBallTreeClassifier.FindKNeighbors([pointForChecking], numberOfNeighbours);

        if (naiveNeighbours.Count != ballTreeNeighbours.Count)
        {
            Console.WriteLine("Neighbours count mismatch!");
            return;
        }

        if (naiveNeighbours.Any(
                naiveNeighbour => ballTreeNeighbours.Any(neighbour =>
                    neighbour[0] == naiveNeighbour[0] && neighbour[1] == naiveNeighbour[1]) is false))
        {
            Console.WriteLine("Neighbours mismatch!");
            return;
        }

        Console.WriteLine("Algorithms returned the same results!");
    }
}