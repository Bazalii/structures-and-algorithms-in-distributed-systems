namespace Hashing.Lsh;

public class LshHasher
{
    private readonly List<Vector> _hyperplanes;

    public LshHasher(int numHashBits, int numPairs)
    {
        _hyperplanes = [];

        for (var i = 0; i < numHashBits; i++)
        {
            var components = new (double X, double Y)[numPairs];
            for (var j = 0; j < numPairs; j++)
            {
                components[j] = (Random.Shared.NextDouble() * 2 - 1, Random.Shared.NextDouble() * 2 - 1);
            }

            _hyperplanes.Add(new Vector(components));
        }
    }

    public string Hash(Vector v)
    {
        var bits = _hyperplanes.Select(h => v.Dot(h) >= 0 ? '1' : '0');

        return new string(bits.ToArray());
    }
}