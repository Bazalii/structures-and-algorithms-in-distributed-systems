namespace BallTree.Domain.Models;

public sealed record Node(
    Point Pivot,
    List<Point> Points,
    double Radius = 0);