using BallTree.Domain;
using BallTree.Generators;
using ScottPlot;

namespace BallTree.Visualisers;

public static class Visualizer
{
    public static void Visualize(KnnBallTreeClassifier model)
    {
        var (points, classes) = DatasetGenerator.Generate2dDataset(100);

        model.Fit(points, classes);

        var plt = new Plot();

        for (var i = 0; i < points.Count; i++)
        {
            var pointClass = classes[i];
            var pointColor = GetColorForClass(pointClass);

            plt.Add.Scatter(points[i][0], points[i][1], pointColor);
        }

        var testPoints = new List<double[]>
        {
            new[] { 2d, 1d },
            new[] { -2d, -2d },
            new[] { -3d, 4.5d },
            new[] { 0d, -1d }
        };

        Console.WriteLine("Test points:");
        foreach (var point in testPoints)
        {
            Console.WriteLine($"[{point[0]}, {point[1]}]");
        }

        var predictedClasses = model.PredictClasses(testPoints);
        var neighbors = model.FindKNeighbors(testPoints, 3);
        var probabilities = model.PredictProbabilities(testPoints);

        Console.WriteLine("Nearest neighbors:");
        foreach (var group in neighbors)
        {
            foreach (var point in group)
            {
                Console.Write($"[{point[0]}, {point[1]}] ");
            }

            Console.WriteLine();
        }

        Console.WriteLine("Predicted classes:");
        foreach (var pointClass in predictedClasses)
        {
            Console.WriteLine(pointClass);
        }

        Console.WriteLine("Class probabilities:");
        foreach (var probability in probabilities)
        {
            Console.WriteLine(string.Join(", ", probability.Select(p => $"{p:F2}%")));
        }

        for (var i = 0; i < testPoints.Count; i++)
        {
            plt.Add.Scatter(testPoints[i][0], testPoints[i][1], Colors.Red);
            var marker = plt.Add.Marker(testPoints[i][0], testPoints[i][1]);
            marker.LegendText = $"Test point {i}";
            marker.MarkerSize = 10;
            marker.Color = GetColorForClass(predictedClasses[i]);
        }

        plt.Title("Объекты и классы");
        plt.XLabel("X");
        plt.YLabel("Y");

        var outputPath = Path.Combine(Directory.GetCurrentDirectory(), "scatter_plot.png");
        plt.SavePng(outputPath, 800, 600);
    }

    private static Color GetColorForClass(int colorId) =>
        colorId switch
        {
            1 => Colors.Blue,
            2 => Colors.Red,
            3 => Colors.Green,
            4 => Colors.Purple,
            _ => Colors.Black
        };
}