namespace Logoot.CrdtSimulation;

public class ReplicasSynchronizer
{
    public volatile bool ShouldWork = true;
    public long ReadyReplicas = 0;
}