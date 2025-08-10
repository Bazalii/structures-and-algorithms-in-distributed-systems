namespace Hashing.Lsh;

public record Vector((double X, double Y)[] Components)
{
    public double Dot(Vector other)
    {
        return Components.Zip(other.Components, (a, b) => a.X * b.X + a.Y * b.Y).Sum();
    }
}