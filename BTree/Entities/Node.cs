namespace BTree.Entities;

public class Node<TK, TV>
{
    /// <summary>
    /// Maximal degree for the number of entries
    /// </summary>
    private readonly int _degree;

    public Node(int degree)
    {
        _degree = degree;

        Children = new List<Node<TK, TV>>(degree);
        Entries = new List<Entry<TK, TV>>(degree);
    }

    public List<Node<TK, TV>> Children { get; set; }

    public List<Entry<TK, TV>> Entries { get; set; }

    public bool IsLeaf() => Children.Count == 0;

    public bool HasReachedMaxEntries() => Entries.Count == 2 * _degree - 1;

    public bool HasReachedMinEntries() => Entries.Count == _degree - 1;
}