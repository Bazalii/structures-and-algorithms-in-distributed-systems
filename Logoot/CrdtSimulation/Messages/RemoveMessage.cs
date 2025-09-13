using Logoot.Entities;

namespace Logoot.CrdtSimulation.Messages;

public record RemoveMessage : IMessage
{
    public required string OriginReplicaId { get; init; }
    public required Position Position { get; init; }
}