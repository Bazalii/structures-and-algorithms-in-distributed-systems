namespace Logoot.Entities;

public record Position : IComparable<Position>
{
    public List<(int Digit, string ReplicaId, int Clock)> Path { get; }

    public Position(List<(int, string, int)> path)
    {
        Path = path;
    }

    public int CompareTo(Position other)
    {
        for (var i = 0; i < Math.Min(Path.Count, other.Path.Count); i++)
        {
            var cmp = Path[i].Digit.CompareTo(other.Path[i].Digit);
            if (cmp != 0)
            {
                return cmp;
            }

            cmp = string.Compare(Path[i].ReplicaId, other.Path[i].ReplicaId, StringComparison.Ordinal);
            if (cmp != 0)
            {
                return cmp;
            }

            cmp = Path[i].Clock.CompareTo(other.Path[i].Clock);
            if (cmp != 0)
            {
                return cmp;
            }
        }

        return Path.Count.CompareTo(other.Path.Count);
    }

    public override string ToString() => 
        string.Join(",", Path.Select(p => $"({p.Digit},{p.ReplicaId},{p.Clock})"));
}