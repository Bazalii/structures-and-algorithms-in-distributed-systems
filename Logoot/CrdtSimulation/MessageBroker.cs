using System.Collections.Concurrent;
using Logoot.CrdtSimulation.Messages;

namespace Logoot.CrdtSimulation;

public class MessageBroker
{
    private readonly ConcurrentDictionary<string, ConcurrentQueue<IMessage>> _queues = new();

    public void Register(
        string replicaId,
        ConcurrentQueue<IMessage> queue)
    {
        _queues[replicaId] = queue;
    }

    public void SendToReplica(
        string receiverReplicaId,
        IMessage message)
    {
        _queues[receiverReplicaId].Enqueue(message);
    }

    public void SendToAll(
        string senderReplicaId,
        IMessage message)
    {
        foreach (var (replicaId, queue) in _queues)
        {
            if (replicaId == senderReplicaId)
            {
                continue;
            }

            queue.Enqueue(message);
        }
    }
}