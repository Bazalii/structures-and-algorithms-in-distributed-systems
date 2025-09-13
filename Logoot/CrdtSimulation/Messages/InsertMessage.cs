using Logoot.Entities;

namespace Logoot.CrdtSimulation.Messages;

public record InsertMessage : IMessage
{
    public required string OriginReplicaId { get; init; }
    public required LogootCharacter Character { get; init; }
}