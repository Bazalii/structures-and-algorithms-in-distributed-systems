namespace Logoot.CrdtSimulation.Operations;

public record InsertOperation(int Index, char Value) : IOperation;