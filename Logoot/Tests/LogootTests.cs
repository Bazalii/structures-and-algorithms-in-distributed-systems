using Logoot.CrdtSimulation;
using Logoot.CrdtSimulation.Operations;

namespace Logoot.Tests;

public static class LogootTests
{
    public static void Run()
    {
        TwoReplicasWorkInParallelTest();
        ThreeReplicasWorkInParallelWithPausesTest();
        ThreeReplicasInsertOnlyTest();
        
        OneReplicaTypesSecondAddsRandomChangesToWrittenTextTest();
        ThreeReplicasWorkInParallelRandomizedTest();
        OneWordParallelRewritingTest();

        ShuffledMessagesInsertOnlyTest();
        ShuffledMessagesInsertsAndRemovalsTest();
    }

    private static void TwoReplicasWorkInParallelTest()
    {
        var messageBroker = new MessageBroker();
        var synchronizer = new ReplicasSynchronizer();

        const int numberOfReplicas = 2;

        const string replicaId1 = "TwoReplicasWorkInParallel.1";
        const string replicaId2 = "TwoReplicasWorkInParallel.2";

        var replica1 = new Replica(replicaId1, messageBroker, synchronizer);
        var replica2 = new Replica(replicaId2, messageBroker, synchronizer);

        IOperation[] operations1 =
        [
            new InsertOperation(Index: 0, Value: 'a'),
            new SendMessagesOperation(),
            new InsertOperation(Index: 0, Value: 'b'),
            new SendMessagesOperation(),
        ];

        IOperation[] operations2 =
        [
            new InsertOperation(Index: 0, Value: 'f'),
            new SendMessagesOperation(),
            new InsertOperation(Index: 0, Value: 'q'),
            new SendMessagesOperation(),
            new WaitOperation(WaitTime: TimeSpan.FromSeconds(1)),
            new RemoveOperation(Index: 1),
            new SendMessagesOperation(),
        ];

        Task.Run(() => replica1.Work(numberOfReplicas, operations1));
        Task.Run(() => replica2.Work(numberOfReplicas, operations2));

        Thread.Sleep(TimeSpan.FromSeconds(3));

        var firstReplicaText = replica1.GetText();
        var secondReplicaText = replica2.GetText();

        var areTextsTheSame = firstReplicaText == secondReplicaText;

        Console.WriteLine("TwoReplicasWorkInParallel");
        Console.WriteLine(firstReplicaText);
        Console.WriteLine(secondReplicaText);
        Console.WriteLine($"Texts are the same: {areTextsTheSame}");
        Console.WriteLine();
    }

    private static void ThreeReplicasWorkInParallelWithPausesTest()
    {
        var messageBroker = new MessageBroker();
        var synchronizer = new ReplicasSynchronizer();

        const int numberOfReplicas = 3;

        const string replicaId1 = "ThreeReplicasWorkInParallel.1";
        const string replicaId2 = "ThreeReplicasWorkInParallel.2";
        const string replicaId3 = "ThreeReplicasWorkInParallel.3";

        var replica1 = new Replica(replicaId1, messageBroker, synchronizer);
        var replica2 = new Replica(replicaId2, messageBroker, synchronizer);
        var replica3 = new Replica(replicaId3, messageBroker, synchronizer);

        IOperation[] operations1 =
        [
            new InsertOperation(Index: 0, Value: 'a'),
            new SendMessagesOperation(),
            new InsertOperation(Index: 1, Value: 'a'),
            new SendMessagesOperation(),
        ];

        IOperation[] operations2 =
        [
            new InsertOperation(Index: 0, Value: 'f'),
            new SendMessagesOperation(),
            new InsertOperation(Index: 0, Value: 'q'),
            new SendMessagesOperation(),
            new WaitOperation(WaitTime: TimeSpan.FromSeconds(2)),
            new RemoveOperation(Index: 5),
            new SendMessagesOperation(),
        ];

        IOperation[] operations3 =
        [
            new WaitOperation(WaitTime: TimeSpan.FromSeconds(1)),
            new InsertOperation(Index: 0, Value: 'q'),
            new SendMessagesOperation(),
            new InsertOperation(Index: 2, Value: 'q'),
            new SendMessagesOperation(),
        ];

        Task.Run(() => replica1.Work(numberOfReplicas, operations1));
        Task.Run(() => replica2.Work(numberOfReplicas, operations2));
        Task.Run(() => replica3.Work(numberOfReplicas, operations3));

        Thread.Sleep(TimeSpan.FromSeconds(3));

        var firstReplicaText = replica1.GetText();
        var secondReplicaText = replica2.GetText();
        var thirdReplicaText = replica2.GetText();

        var areTextsTheSame = firstReplicaText == secondReplicaText && secondReplicaText == thirdReplicaText;

        Console.WriteLine("ThreeReplicasWorkInParallel");
        Console.WriteLine(firstReplicaText);
        Console.WriteLine(secondReplicaText);
        Console.WriteLine(thirdReplicaText);
        Console.WriteLine($"Texts are the same: {areTextsTheSame}");
        Console.WriteLine();
    }

    private static void ThreeReplicasInsertOnlyTest()
    {
        var messageBroker = new MessageBroker();
        var synchronizer = new ReplicasSynchronizer();

        const int numberOfReplicas = 3;

        const string replicaId1 = "ThreeReplicasInsertOnly.1";
        const string replicaId2 = "ThreeReplicasInsertOnly.2";
        const string replicaId3 = "ThreeReplicasInsertOnly.3";

        var replica1 = new Replica(replicaId1, messageBroker, synchronizer);
        var replica2 = new Replica(replicaId2, messageBroker, synchronizer);
        var replica3 = new Replica(replicaId3, messageBroker, synchronizer);

        IOperation[] operations1 =
        [
            new InsertOperation(Index: 0, Value: 'a'),
            new SendMessagesOperation(),
            new InsertOperation(Index: 1, Value: 'b'),
            new SendMessagesOperation(),
        ];

        IOperation[] operations2 =
        [
            new InsertOperation(Index: 0, Value: 'c'),
            new SendMessagesOperation(),
            new InsertOperation(Index: 1, Value: 'd'),
            new SendMessagesOperation(),
        ];

        IOperation[] operations3 =
        [
            new InsertOperation(Index: 0, Value: 'e'),
            new SendMessagesOperation(),
            new InsertOperation(Index: 1, Value: 'f'),
            new SendMessagesOperation(),
        ];

        Task.Run(() => replica1.Work(numberOfReplicas, operations1));
        Task.Run(() => replica2.Work(numberOfReplicas, operations2));
        Task.Run(() => replica3.Work(numberOfReplicas, operations3));

        Thread.Sleep(TimeSpan.FromSeconds(3));

        var firstReplicaText = replica1.GetText();
        var secondReplicaText = replica2.GetText();
        var thirdReplicaText = replica2.GetText();

        var areTextsTheSame = firstReplicaText == secondReplicaText && secondReplicaText == thirdReplicaText;

        Console.WriteLine("ThreeReplicasInsertOnly");
        Console.WriteLine(firstReplicaText);
        Console.WriteLine(secondReplicaText);
        Console.WriteLine(thirdReplicaText);
        Console.WriteLine($"Texts are the same: {areTextsTheSame}");
        Console.WriteLine();
    }

    private static void OneReplicaTypesSecondAddsRandomChangesToWrittenTextTest()
    {
        var messageBroker = new MessageBroker();
        var synchronizer = new ReplicasSynchronizer();

        const int numberOfReplicas = 2;

        const string replicaId1 = "OneReplicaTypesSecondChangesWritten.1";
        const string replicaId2 = "OneReplicaTypesSecondChangesWritten.2";

        var replica1 = new Replica(replicaId1, messageBroker, synchronizer);
        var replica2 = new Replica(replicaId2, messageBroker, synchronizer);

        IOperation[] operations1 =
        [
            new InsertOperation(Index: 0, Value: 'a'),
            new InsertOperation(Index: 1, Value: 'b'),
            new InsertOperation(Index: 2, Value: 'c'),
            new InsertOperation(Index: 3, Value: 'd'),
            new SendMessagesOperation(),

            new WaitOperation(WaitTime: TimeSpan.FromMilliseconds(55)),
            new InsertOperation(Index: 4, Value: 'e'),
            new SendMessagesOperation(),

            new InsertOperation(Index: 5, Value: 'f'),
            new WaitOperation(WaitTime: TimeSpan.FromMilliseconds(5)),
            new SendMessagesOperation(),

            new InsertOperation(Index: 6, Value: 'g'),
            new SendMessagesOperation(),

            new InsertOperation(Index: 7, Value: 'h'),
            new SendMessagesOperation(),

            new InsertOperation(Index: 8, Value: 'j'),
            new SendMessagesOperation(),

            new InsertOperation(Index: 9, Value: 'k'),
            new SendMessagesOperation(),
        ];

        IOperation[] operationsForRandomization =
        [
            new InsertOperation(Index: 0, Value: 'p'),
            new InsertOperation(Index: 1, Value: 'q'),
            new RemoveOperation(Index: 1),
        ];
        IOperation[] operations2 =
        [
            new WaitOperation(WaitTime: TimeSpan.FromMilliseconds(50)),
            new ProcessMessagesOperation(),
            new RandomizedOperation(operationsForRandomization),
            new SendMessagesOperation(),

            new RandomizedOperation(operationsForRandomization),
            new SendMessagesOperation(),

            new WaitOperation(WaitTime: TimeSpan.FromMilliseconds(5)),
            new RandomizedOperation(operationsForRandomization),
            new SendMessagesOperation(),

            new RandomizedOperation(operationsForRandomization),
            new SendMessagesOperation(),
        ];

        Task.Run(() => replica1.Work(numberOfReplicas, operations1));
        Task.Run(() => replica2.Work(numberOfReplicas, operations2));

        Thread.Sleep(TimeSpan.FromSeconds(3));

        var firstReplicaText = replica1.GetText();
        var secondReplicaText = replica2.GetText();

        var areTextsTheSame = firstReplicaText == secondReplicaText;

        Console.WriteLine("OneReplicaTypesSecondChangesWritten");
        Console.WriteLine(firstReplicaText);
        Console.WriteLine(secondReplicaText);
        Console.WriteLine($"Texts are the same: {areTextsTheSame}");
        Console.WriteLine();
    }

    private static void ThreeReplicasWorkInParallelRandomizedTest()
    {
        var messageBroker = new MessageBroker();
        var synchronizer = new ReplicasSynchronizer();

        const int numberOfReplicas = 3;

        const string replicaId1 = "ThreeReplicasWorkInParallelRandomized.1";
        const string replicaId2 = "ThreeReplicasWorkInParallelRandomized.2";
        const string replicaId3 = "ThreeReplicasWorkInParallelRandomized.3";

        var replica1 = new Replica(replicaId1, messageBroker, synchronizer);
        var replica2 = new Replica(replicaId2, messageBroker, synchronizer);
        var replica3 = new Replica(replicaId3, messageBroker, synchronizer);

        IOperation[] operationsForRandomization1 =
        [
            new InsertOperation(Index: 0, Value: 'a'),
            new InsertOperation(Index: 1, Value: 'b'),
            new InsertOperation(Index: 2, Value: 'c'),
            new RemoveOperation(Index: 1),
        ];
        IOperation[] operations1 =
        [
            new RandomizedOperation(operationsForRandomization1),
            new SendMessagesOperation(),

            new InsertOperation(Index: 1, Value: 'b'),
            new SendMessagesOperation(),

            new RandomizedOperation(operationsForRandomization1),
            new SendMessagesOperation(),
        ];

        IOperation[] operationsForRandomization2 =
        [
            new InsertOperation(Index: 0, Value: 'd'),
            new InsertOperation(Index: 0, Value: 'e'),
            new InsertOperation(Index: 0, Value: 'f'),
            new RemoveOperation(Index: 0),
        ];
        IOperation[] operations2 =
        [
            new RandomizedOperation(operationsForRandomization2),
            new SendMessagesOperation(),

            new RandomizedOperation(operationsForRandomization2),
            new SendMessagesOperation(),

            new RandomizedOperation(operationsForRandomization2),
            new SendMessagesOperation(),
        ];

        IOperation[] operationsForRandomization3 =
        [
            new InsertOperation(Index: 0, Value: 'h'),
            new InsertOperation(Index: 1, Value: 'i'),
            new InsertOperation(Index: 2, Value: 'j'),
        ];
        IOperation[] operations3 =
        [
            new RandomizedOperation(operationsForRandomization3),
            new SendMessagesOperation(),

            new RandomizedOperation(operationsForRandomization3),
            new SendMessagesOperation(),

            new RandomizedOperation(operationsForRandomization3),
            new SendMessagesOperation(),

            new RandomizedOperation(operationsForRandomization3),
            new SendMessagesOperation(),
        ];

        Task.Run(() => replica1.Work(numberOfReplicas, operations1));
        Task.Run(() => replica2.Work(numberOfReplicas, operations2));
        Task.Run(() => replica3.Work(numberOfReplicas, operations3));

        Thread.Sleep(TimeSpan.FromSeconds(3));

        var firstReplicaText = replica1.GetText();
        var secondReplicaText = replica2.GetText();
        var thirdReplicaText = replica2.GetText();

        var areTextsTheSame = firstReplicaText == secondReplicaText && secondReplicaText == thirdReplicaText;

        Console.WriteLine("ThreeReplicasWorkInParallelRandomized");
        Console.WriteLine(firstReplicaText);
        Console.WriteLine(secondReplicaText);
        Console.WriteLine(thirdReplicaText);
        Console.WriteLine($"Texts are the same: {areTextsTheSame}");
        Console.WriteLine();
    }

    private static void OneWordParallelRewritingTest()
    {
        var messageBroker = new MessageBroker();
        var synchronizer = new ReplicasSynchronizer();

        const int numberOfReplicas = 2;

        const string replicaId1 = "OneWordParallelRewriting.1";
        const string replicaId2 = "OneWordParallelRewriting.2";

        var replica1 = new Replica(replicaId1, messageBroker, synchronizer);
        var replica2 = new Replica(replicaId2, messageBroker, synchronizer);

        IOperation[] operations1 =
        [
            new InsertOperation(Index: 0, Value: 'd'),
            new InsertOperation(Index: 1, Value: 'o'),
            new InsertOperation(Index: 2, Value: 'g'),
            new SendMessagesOperation(),

            new WaitOperation(WaitTime: TimeSpan.FromMilliseconds(50)),

            new RemoveOperation(Index: 1),
            new SendMessagesOperation(),

            new InsertOperation(Index: 0, Value: 'S'),
            new SendMessagesOperation(),

            new RemoveOperation(Index: 2),
            new SendMessagesOperation(),

            new InsertOperation(Index: 1, Value: 'a'),
            new SendMessagesOperation(),

            new RemoveOperation(Index: 3),
            new SendMessagesOperation(),

            new InsertOperation(Index: 2, Value: 'm'),
            new SendMessagesOperation(),
        ];

        IOperation[] operations2 =
        [
            new WaitOperation(WaitTime: TimeSpan.FromMilliseconds(30)),
            new ProcessMessagesOperation(),
            
            new WaitOperation(WaitTime: TimeSpan.FromMilliseconds(19)),
            
            new RemoveOperation(Index: 1),
            new SendMessagesOperation(),
            
            new InsertOperation(Index: 0, Value: 'L'),
            new SendMessagesOperation(),
            
            new RemoveOperation(Index: 2),
            new SendMessagesOperation(),
            
            new InsertOperation(Index: 1, Value: 'e'),
            new SendMessagesOperation(),
            
            new RemoveOperation(Index: 3),
            new SendMessagesOperation(),
            
            new InsertOperation(Index: 2, Value: 'a'),
            new SendMessagesOperation(),
        ];

        Task.Run(() => replica1.Work(numberOfReplicas, operations1));
        Task.Run(() => replica2.Work(numberOfReplicas, operations2));

        Thread.Sleep(TimeSpan.FromSeconds(3));

        var firstReplicaText = replica1.GetText();
        var secondReplicaText = replica2.GetText();

        var areTextsTheSame = firstReplicaText == secondReplicaText;

        Console.WriteLine("OneWordParallelRewritingTest");
        Console.WriteLine(firstReplicaText);
        Console.WriteLine(secondReplicaText);
        Console.WriteLine($"Texts are the same: {areTextsTheSame}");
        Console.WriteLine();
    }

    private static void ShuffledMessagesInsertOnlyTest()
    {
        var messageBroker = new MessageBroker();
        var synchronizer = new ReplicasSynchronizer();

        const int numberOfReplicas = 2;

        const string replicaId1 = "ShuffledMessagesInsertOnly.1";
        const string replicaId2 = "ShuffledMessagesInsertOnly.2";

        var replica1 = new Replica(replicaId1, messageBroker, synchronizer);
        var replica2 = new Replica(replicaId2, messageBroker, synchronizer);

        IOperation[] operations1 =
        [
            new InsertOperation(Index: 0, Value: 'H'),
            new InsertOperation(Index: 1, Value: 'i'),
            new InsertOperation(Index: 2, Value: ','),
            new InsertOperation(Index: 3, Value: ' '),
            new InsertOperation(Index: 4, Value: 'I'),
            new InsertOperation(Index: 5, Value: '\''),
            new InsertOperation(Index: 6, Value: 'm'),
            new InsertOperation(Index: 7, Value: ' '),
            new InsertOperation(Index: 8, Value: 'T'),
            new InsertOperation(Index: 9, Value: 'o'),
            new InsertOperation(Index: 10, Value: 'm'),
            new SendMessagesWithShuffleOperation(),
        ];

        IOperation[] operations2 =
        [
            new WaitOperation(WaitTime: TimeSpan.FromSeconds(2)),
            new ProcessMessagesOperation(),
        ];

        Task.Run(() => replica1.Work(numberOfReplicas, operations1));
        Task.Run(() => replica2.Work(numberOfReplicas, operations2));

        Thread.Sleep(TimeSpan.FromSeconds(5));

        var firstReplicaText = replica1.GetText();
        var secondReplicaText = replica2.GetText();

        var areTextsTheSame = firstReplicaText == secondReplicaText;

        Console.WriteLine("ShuffledMessagesInsertOnlyTest");
        Console.WriteLine(firstReplicaText);
        Console.WriteLine(secondReplicaText);
        Console.WriteLine($"Texts are the same: {areTextsTheSame}");
        Console.WriteLine();
    }

    private static void ShuffledMessagesInsertsAndRemovalsTest()
    {
        var messageBroker = new MessageBroker();
        var synchronizer = new ReplicasSynchronizer();

        const int numberOfReplicas = 2;

        const string replicaId1 = "ShuffledMessagesInsertsAndDeletes.1";
        const string replicaId2 = "ShuffledMessagesInsertsAndDeletes.2";

        var replica1 = new Replica(replicaId1, messageBroker, synchronizer);
        var replica2 = new Replica(replicaId2, messageBroker, synchronizer);

        IOperation[] operations1 =
        [
            new InsertOperation(Index: 0, Value: 'H'),
            new InsertOperation(Index: 1, Value: 'i'),
            new InsertOperation(Index: 2, Value: ','),
            new InsertOperation(Index: 3, Value: ' '),
            new InsertOperation(Index: 4, Value: 'I'),
            new InsertOperation(Index: 5, Value: '\''),
            new InsertOperation(Index: 6, Value: 'm'),
            new InsertOperation(Index: 7, Value: ' '),
            new InsertOperation(Index: 8, Value: 'T'),
            new InsertOperation(Index: 9, Value: 'o'),
            new InsertOperation(Index: 10, Value: 'm'),
            new RemoveOperation(Index: 10),
            new RemoveOperation(Index: 9),
            new RemoveOperation(Index: 8),
            new RemoveOperation(Index: 7),
            new SendMessagesWithShuffleOperation(),
        ];

        IOperation[] operations2 =
        [
            new WaitOperation(WaitTime: TimeSpan.FromSeconds(2)),
            new ProcessMessagesOperation(),
        ];

        Task.Run(() => replica1.Work(numberOfReplicas, operations1));
        Task.Run(() => replica2.Work(numberOfReplicas, operations2));

        Thread.Sleep(TimeSpan.FromSeconds(5));

        var firstReplicaText = replica1.GetText();
        var secondReplicaText = replica2.GetText();

        var areTextsTheSame = firstReplicaText == secondReplicaText;

        Console.WriteLine("ShuffledMessagesInsertsAndDeletesTest");
        Console.WriteLine(firstReplicaText);
        Console.WriteLine(secondReplicaText);
        Console.WriteLine($"Texts are the same: {areTextsTheSame}");
        Console.WriteLine();
    }
}