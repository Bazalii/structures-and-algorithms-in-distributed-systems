namespace Logoot.CrdtSimulation.Operations;

public class RandomizedOperation(IOperation[] operations) : IOperation
{
    public IOperation GetRandomOperation() => operations[Random.Shared.Next(operations.Length)];
}