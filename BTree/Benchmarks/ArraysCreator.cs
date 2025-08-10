namespace BTree.Benchmarks;

public static class ArraysCreator
{
    private static readonly Random Random = new();

    public static (int key, int value)[] CreateArray(int length) =>
        Enumerable
            .Range(0, length)
            .Select(_ => (Random.Next(), Random.Next()))
            .ToArray();

    public static int[] GetKeysFromArray((int key, int value)[] array, int numberOfKeys) =>
        Enumerable
            .Range(0, numberOfKeys)
            .Select(
                _ =>
                {
                    var index = Random.Next(0, array.Length);

                    return array[index].key;
                })
            .ToArray();
}