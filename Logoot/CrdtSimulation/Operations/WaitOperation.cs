namespace Logoot.CrdtSimulation.Operations;

public record WaitOperation(TimeSpan WaitTime) : IOperation;