using Hashing.Lsh;

namespace Hashing.Benchmarks.Generators;

public static class VectorsGenerator
{
    public static Vector[] GenerateVectors(int number)
    {
        return Enumerable.Range(0, number)
            .Select(_ =>
            {
                var firstCoordinate = GenerateCoordinates();
                var secondCoordinate = GenerateCoordinates();
                var thirdCoordinate = GenerateCoordinates();

                (double X, double Y)[] coordinates = [firstCoordinate, secondCoordinate, thirdCoordinate];

                return new Vector(coordinates);
            })
            .ToArray();
    }

    private static (double X, double Y) GenerateCoordinates() =>
        (Random.Shared.NextDouble() * 2 - 1, Random.Shared.NextDouble() * 2 - 1);
}