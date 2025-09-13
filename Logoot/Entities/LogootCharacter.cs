namespace Logoot.Entities;

public record LogootCharacter
{
    public required Position Position { get; init; }
    public required char Value { get; init; }
}