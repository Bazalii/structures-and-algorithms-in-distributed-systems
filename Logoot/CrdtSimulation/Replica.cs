using System.Collections.Concurrent;
using Logoot.CrdtSimulation.Messages;
using Logoot.CrdtSimulation.Operations;
using Logoot.Entities;
using Serilog;
using Serilog.Core;

namespace Logoot.CrdtSimulation;

public class Replica
{
    private readonly string _replicaId;
    private readonly MessageBroker _broker;
    private readonly ReplicasSynchronizer _synchronizer;
    private readonly LogootDocument _document;
    private readonly Logger _logger;

    private readonly ConcurrentQueue<IMessage> _incomingMessages;
    private readonly List<IMessage> _messages = [];

    private readonly List<RemoveMessage> _unorderedRemovals = [];

    public Replica(
        string replicaId,
        MessageBroker broker,
        ReplicasSynchronizer synchronizer)
    {
        _replicaId = replicaId;
        _broker = broker;
        _synchronizer = synchronizer;
        _document = new LogootDocument(replicaId);
        _logger = new LoggerConfiguration()
            .WriteTo.File($"{replicaId}")
            .CreateLogger();
        _incomingMessages = new ConcurrentQueue<IMessage>();

        _broker.Register(replicaId, _incomingMessages);
    }

    public string GetText() => _document.GetText();

    public void Work(
        int numberOfReplicas,
        IOperation[] operations)
    {
        try
        {
            // Replica is ready
            Interlocked.Increment(ref _synchronizer.ReadyReplicas);

            // Waiting for all the replicas to become ready so that operations are parallel
            while (Interlocked.Read(ref _synchronizer.ReadyReplicas) < numberOfReplicas)
            {
            }

            foreach (var operation in operations)
            {
                HandleOperation(operation);
                ProcessMessage();
            }

            while (_synchronizer.ShouldWork)
            {
                ProcessMessages();
                Thread.Sleep(100);
            }
        }
        catch (Exception exception)
        {
            Console.WriteLine(exception);
        }
    }

    private void HandleOperation(IOperation operation)
    {
        switch (operation)
        {
            case InsertOperation insert:
                var character = _document.Insert(insert.Index, insert.Value);
                if (character is null)
                {
                    return;
                }

                _messages.Add(new InsertMessage
                {
                    OriginReplicaId = _replicaId,
                    Character = character
                });

                _logger.Information($"text: {_document.GetText()} | operation: {insert}");
                break;
            case RemoveOperation remove:
                var removedPosition = _document.RemoveByIndex(remove.Index);
                if (removedPosition is null)
                {
                    return;
                }

                _messages.Add(new RemoveMessage
                {
                    OriginReplicaId = _replicaId,
                    Position = removedPosition
                });

                _logger.Information($"text: {_document.GetText()} | operation: {remove}");
                break;
            case SendMessagesOperation send:
                foreach (var message in _messages)
                {
                    _broker.SendToAll(_replicaId, message);
                }

                _messages.Clear();
                break;
            case SendMessagesWithShuffleOperation sendWithShuffle:
                foreach (var message in _messages.OrderBy(_ => Random.Shared.Next()))
                {
                    _broker.SendToAll(_replicaId, message);
                }

                _messages.Clear();
                break;
            case WaitOperation wait:
                Thread.Sleep(wait.WaitTime);
                break;
            case ProcessMessagesOperation process:
                ProcessMessages();
                break;
            case RandomizedOperation randomize:
                var randomOperation = randomize.GetRandomOperation();
                HandleOperation(randomOperation);
                break;
        }
    }

    private void ProcessMessage()
    {
        _incomingMessages.TryDequeue(out var message);

        if (message is not null)
        {
            HandleMessage(message);
        }
    }

    private void ProcessMessages()
    {
        while (_incomingMessages.TryDequeue(out var message))
        {
            HandleMessage(message);
        }
    }

    private void HandleMessage(IMessage message)
    {
        switch (message)
        {
            case InsertMessage insert:
                _document.ApplyInsert(insert.Character);

                _logger.Information($"text: {_document.GetText()} | operation: {insert}");

                ApplyUnorderedRemovals(insert.Character.Position);
                break;
            case RemoveMessage remove:
                var removedPosition = _document.RemoveByPosition(remove.Position);
                if (removedPosition is null)
                {
                    _logger.Information($"Received unordered removal: {remove}");

                    _unorderedRemovals.Add(remove);
                    return;
                }

                _logger.Information($"text: {_document.GetText()} | operation: {remove}");
                break;
        }
    }

    private void ApplyUnorderedRemovals(Position position)
    {
        var unorderedRemoval = _unorderedRemovals.FirstOrDefault(deletion => deletion.Position == position);
        if (unorderedRemoval is null)
        {
            return;
        }

        _unorderedRemovals.Remove(unorderedRemoval);

        _document.RemoveByPosition(unorderedRemoval.Position);
        _logger.Information($"text: {_document.GetText()} | operation: {unorderedRemoval}");
    }
}