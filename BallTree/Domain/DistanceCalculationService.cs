namespace BallTree.Domain;

public static class DistanceCalculationService
{
    public static double CalculateDistance(double[] a, double[] b)
    {
        if (a.Length != b.Length)
        {
            throw new ArgumentException("Vector lengths do not match");
        }

        return Math.Sqrt(a.Zip(b, (x, y) => Math.Pow(x - y, 2)).Sum());
    }
}