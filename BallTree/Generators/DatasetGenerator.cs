namespace BallTree.Generators;

public static class DatasetGenerator
{
    public static (List<double[]> points, List<int> classes) Generate2dDataset(int numberOfPoints)
    {
        var points = new List<double[]>();
        var classes = new List<int>();
        var rand = new Random();

        for (var i = 0; i < numberOfPoints; i++)
        {
            var x = rand.NextDouble() * 10 - 5;
            var y = rand.NextDouble() * 10 - 5;

            points.Add([x, y]);

            switch (x)
            {
                case <= 0 when y <= 0:
                    classes.Add(1);
                    break;
                case <= 0 when y >= 0:
                    classes.Add(2);
                    break;
                case >= 0 when y <= 0:
                    classes.Add(3);
                    break;
                case >= 0 when y >= 0:
                    classes.Add(4);
                    break;
            }
        }

        return (points, classes);
    }
}