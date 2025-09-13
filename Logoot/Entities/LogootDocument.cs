namespace Logoot.Entities;

public class LogootDocument
{
    private readonly List<LogootCharacter> _characters = [];
    private readonly string _replicaId;
    private int _localClock;

    public LogootDocument(string replicaId)
    {
        _replicaId = replicaId;

        _characters.Add(new LogootCharacter
        {
            Position = new Position([(0, "0", 0)]),
            Value = '\0',
        });

        _characters.Add(new LogootCharacter
        {
            Position = new Position([(int.MaxValue, "\uFFFF", 0)]),
            Value = '\0',
        });
    }

    public Position GetPositionByIndex(int index)
    {
        if (index <= 0 || index >= _characters.Count - 1)
        {
            throw new IndexOutOfRangeException($"Не удалось получить позицию для индекса: {index}");
        }

        return _characters[index].Position;
    }

    public LogootCharacter? Insert(int index, char value)
    {
        if (index < 0 || index > _characters.Count - 2)
        {
            return null;
        }

        var prevId = _characters[index].Position;
        var nextId = _characters[index + 1].Position;

        var newId = GenerateIdBetween(prevId, nextId);

        var logootCharacter = new LogootCharacter
        {
            Position = newId,
            Value = value,
        };

        _characters.Insert(index + 1, logootCharacter);

        return logootCharacter;
    }

    public void ApplyInsert(LogootCharacter character)
    {
        var index = _characters.FindIndex(c => c.Position.CompareTo(character.Position) > 0);

        if (_characters.All(logootCharacter => logootCharacter.Position.CompareTo(character.Position) != 0))
        {
            _characters.Insert(index, character);
        }
    }

    public Position? RemoveByIndex(int index)
    {
        try
        {
            var position = GetPositionByIndex(index);

            RemoveByPosition(position);

            return position;
        }
        catch (IndexOutOfRangeException indexOutOfRangeException)
        {
            return null;
        }
    }

    public Position? RemoveByPosition(Position position)
    {
        var index = _characters.FindIndex(logootCharacter => logootCharacter.Position.CompareTo(position) == 0);

        // Keep markers
        if (index <= 0 || index >= _characters.Count - 1)
        {
            return null;
        }

        _characters.RemoveAt(index);

        return position;
    }

    public string GetText()
    {
        var text = _characters
            .Skip(1)
            .Take(_characters.Count - 2)
            .Select(c => c.Value);

        return string.Concat(text);
    }

    public ICollection<LogootCharacter> GetAllCharacters()
    {
        return _characters;
    }

    private Position GenerateIdBetween(
        Position prev,
        Position next)
    {
        var depth = 0;

        var newPath = new List<(int, string, int)>();
        const int baseMin = 0;
        const int baseMax = 10;

        while (true)
        {
            var prevDigit = depth < prev.Path.Count
                ? prev.Path[depth].Digit
                : baseMin;
            var nextDigit = depth < next.Path.Count
                ? next.Path[depth].Digit
                : baseMax;

            if (nextDigit - prevDigit > 1)
            {
                _localClock++;

                var newDigit = Random.Shared.Next(prevDigit + 1, nextDigit);
                newPath.AddRange(prev.Path.Take(depth));
                newPath.Add((newDigit, _replicaId, _localClock));

                return new Position(newPath);
            }

            var baseNewPath = depth < prev.Path.Count
                ? prev.Path[depth]
                : (baseMin, _replicaId, _localClock);
            newPath.Add(baseNewPath);

            depth++;
        }
    }
}