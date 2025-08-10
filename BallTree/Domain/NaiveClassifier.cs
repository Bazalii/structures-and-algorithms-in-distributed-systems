namespace BallTree.Domain;

public class NaiveClassifier
{
    public static List<List<double[]>> FindKNeighbours(
        List<double[]> pointsToFindNeighbours,
        List<double[]> points,
        int numberOfNeighbours) =>
        pointsToFindNeighbours
            .Select(point1 => points
                .OrderBy(point => DistanceCalculationService.CalculateDistance(point1, point))
                .Take(numberOfNeighbours)
                .ToList())
            .ToList();
}