using System.Diagnostics;
using static BTree.Extensions.ComparisonExtensions;

namespace BTree.Entities;

public class 
    BTree<TK, TV> where TK : IComparable<TK>
{
    public BTree(int degree)
    {
        if (degree < 2)
        {
            throw new ArgumentException("BTree degree must be at least 2", nameof(degree));
        }

        Root = new Node<TK, TV>(degree);
        Degree = degree;
        Height = 1;
    }

    public BTree(int degree, (TK key, TV value)[] inputData) : this(degree)
    {
        foreach (var (key, value) in inputData)
        {
            Insert(key, value);
        }
    }

    private Node<TK, TV> Root { get; set; }

    private int Degree { get; }

    private int Height { get; set; }

    public Entry<TK, TV>? Find(TK key)
    {
        return SearchInternal(Root, key);
    }

    public void Insert(TK newKey, TV newValue)
    {
        if (Root.HasReachedMaxEntries() is false)
        {
            InsertToNodeWithEmptySpace(Root, newKey, newValue);
            return;
        }

        var oldRoot = Root;

        Root = new Node<TK, TV>(Degree);
        Root.Children.Add(oldRoot);

        SplitChild(Root, 0, oldRoot);
        InsertToNodeWithEmptySpace(Root, newKey, newValue);

        Height++;
    }

    public void Delete(TK keyToDelete)
    {
        DeleteInternal(Root, keyToDelete);

        // if root's last entry was moved to a child node, remove it
        if (Root.Entries.Count == 0 && !Root.IsLeaf())
        {
            Root = Root.Children.Single();
            Height--;
        }
    }

    private void DeleteInternal(Node<TK, TV> node, TK keyToDelete)
    {
        var i = node.Entries
            .TakeWhile(entry => keyToDelete.IsGreater(entry.Key))
            .Count();

        // found key in node, so delete if from it
        if (i < node.Entries.Count && node.Entries[i].Key.IsEqual(keyToDelete))
        {
            DeleteKeyFromNode(node, keyToDelete, i);
            return;
        }

        // delete key from subtree
        if (node.IsLeaf() is false)
        {
            DeleteKeyFromSubtree(node, keyToDelete, i);
        }
    }

    private void DeleteKeyFromSubtree(
        Node<TK, TV> parentNode,
        TK keyToDelete,
        int subtreeIndexInNode)
    {
        var childNode = parentNode.Children[subtreeIndexInNode];

        // node has reached min number of entries, and removing any from it will break the btree property,
        // so this block makes sure that the "child" has at least "degree" # of nodes by moving an 
        // entry from a sibling node or merging nodes
        if (childNode.HasReachedMinEntries())
        {
            var leftIndex = subtreeIndexInNode - 1;
            var leftSibling = subtreeIndexInNode > 0 ? parentNode.Children[leftIndex] : null;

            var rightIndex = subtreeIndexInNode + 1;
            var rightSibling = subtreeIndexInNode < parentNode.Children.Count - 1
                ? parentNode.Children[rightIndex]
                : null;

            if (leftSibling is not null && leftSibling.Entries.Count > Degree - 1)
            {
                // left sibling has a node to spare, so this moves one node from left sibling 
                // into parent's node and one node from parent into this current node child
                childNode.Entries.Insert(0, parentNode.Entries[subtreeIndexInNode]);
                parentNode.Entries[subtreeIndexInNode] = leftSibling.Entries.Last();
                leftSibling.Entries.RemoveAt(leftSibling.Entries.Count - 1);

                if (leftSibling.IsLeaf() is false)
                {
                    childNode.Children.Insert(0, leftSibling.Children.Last());
                    leftSibling.Children.RemoveAt(leftSibling.Children.Count - 1);
                }
            }
            else if (rightSibling is not null && rightSibling.Entries.Count > Degree - 1)
            {
                // right sibling has a node to spare, so this moves one node from right sibling 
                // into parent's node and one node from parent into this current node child
                childNode.Entries.Add(parentNode.Entries[subtreeIndexInNode]);
                parentNode.Entries[subtreeIndexInNode] = rightSibling.Entries.First();
                rightSibling.Entries.RemoveAt(0);

                if (rightSibling.IsLeaf() is false)
                {
                    childNode.Children.Add(rightSibling.Children.First());
                    rightSibling.Children.RemoveAt(0);
                }
            }
            else
            {
                // this block merges either left or right sibling into the current node child
                if (leftSibling is not null)
                {
                    childNode.Entries.Insert(0, parentNode.Entries[subtreeIndexInNode]);
                    var oldEntries = childNode.Entries;
                    childNode.Entries = leftSibling.Entries;
                    childNode.Entries.AddRange(oldEntries);
                    if (leftSibling.IsLeaf() is false)
                    {
                        var oldChildren = childNode.Children;
                        childNode.Children = leftSibling.Children;
                        childNode.Children.AddRange(oldChildren);
                    }

                    parentNode.Children.RemoveAt(leftIndex);
                    parentNode.Entries.RemoveAt(subtreeIndexInNode);
                }
                else
                {
                    Debug.Assert(rightSibling != null, "Node should have at least one sibling");
                    childNode.Entries.Add(parentNode.Entries[subtreeIndexInNode]);
                    childNode.Entries.AddRange(rightSibling.Entries);
                    if (rightSibling.IsLeaf() is false)
                    {
                        childNode.Children.AddRange(rightSibling.Children);
                    }

                    parentNode.Children.RemoveAt(rightIndex);
                    parentNode.Entries.RemoveAt(subtreeIndexInNode);
                }
            }
        }

        // at this point, we know that "child" has at least "degree" nodes, so we can
        // move on - this guarantees that if any node needs to be removed from it to
        // guarantee BTree's property, we will be fine with that
        DeleteInternal(childNode, keyToDelete);
    }

    private void DeleteKeyFromNode(
        Node<TK, TV> node,
        TK keyToDelete,
        int keyIndexInNode)
    {
        // if leaf, remove it from the list of entries (we're guaranteed to have
        // at least "degree" of entries, to BTree property is maintained
        if (node.IsLeaf())
        {
            node.Entries.RemoveAt(keyIndexInNode);
            return;
        }

        var predecessorChild = node.Children[keyIndexInNode];
        if (predecessorChild.Entries.Count >= Degree)
        {
            var predecessor = DeletePredecessor(predecessorChild);
            node.Entries[keyIndexInNode] = predecessor;
        }
        else
        {
            var successorChild = node.Children[keyIndexInNode + 1];
            if (successorChild.Entries.Count >= Degree)
            {
                var successor = DeleteSuccessor(predecessorChild);
                node.Entries[keyIndexInNode] = successor;
            }
            else
            {
                predecessorChild.Entries.Add(node.Entries[keyIndexInNode]);
                predecessorChild.Entries.AddRange(successorChild.Entries);
                predecessorChild.Children.AddRange(successorChild.Children);

                node.Entries.RemoveAt(keyIndexInNode);
                node.Children.RemoveAt(keyIndexInNode + 1);

                DeleteInternal(predecessorChild, keyToDelete);
            }
        }
    }

    private Entry<TK, TV> DeletePredecessor(Node<TK, TV> node)
    {
        if (node.IsLeaf())
        {
            var result = node.Entries[^1];
            node.Entries.RemoveAt(node.Entries.Count - 1);
            return result;
        }

        return DeletePredecessor(node.Children.Last());
    }

    private Entry<TK, TV> DeleteSuccessor(Node<TK, TV> node)
    {
        if (node.IsLeaf())
        {
            var result = node.Entries[0];
            node.Entries.RemoveAt(0);

            return result;
        }

        return DeletePredecessor(node.Children.First());
    }

    private Entry<TK, TV>? SearchInternal(Node<TK, TV> node, TK key)
    {
        // Finds the first entry which key is bigger or equal than the key that is wanted to be found
        var biggerOrEqualKeyIndex = node.Entries
            .TakeWhile(entry => key.IsGreater(entry.Key))
            .Count();

        if (biggerOrEqualKeyIndex < node.Entries.Count &&
            node.Entries[biggerOrEqualKeyIndex].Key.IsEqual(key))
        {
            return node.Entries[biggerOrEqualKeyIndex];
        }

        return node.IsLeaf()
            ? null
            : SearchInternal(node.Children[biggerOrEqualKeyIndex], key);
    }

    private void SplitChild(
        Node<TK, TV> parentNode,
        int nodeToBeSplitIndex,
        Node<TK, TV> nodeToBeSplit)
    {
        var newNode = new Node<TK, TV>(Degree);

        parentNode.Entries.Insert(nodeToBeSplitIndex, nodeToBeSplit.Entries[Degree - 1]);
        parentNode.Children.Insert(nodeToBeSplitIndex + 1, newNode);

        newNode.Entries.AddRange(nodeToBeSplit.Entries.GetRange(Degree, Degree - 1));

        // remove also Entries[this.Degree - 1], which is the one to move up to the parent
        nodeToBeSplit.Entries.RemoveRange(Degree - 1, Degree);

        if (nodeToBeSplit.IsLeaf() is false)
        {
            newNode.Children.AddRange(nodeToBeSplit.Children.GetRange(Degree, Degree));
            nodeToBeSplit.Children.RemoveRange(Degree, Degree);
        }
    }

    private void InsertToNodeWithEmptySpace(
        Node<TK, TV> node,
        TK newKey,
        TV newValue)
    {
        var positionToInsert = node.Entries
            .TakeWhile(entry => newKey.IsGreaterOrEqual(entry.Key))
            .Count();

        if (node.IsLeaf())
        {
            node.Entries.Insert(positionToInsert, new Entry<TK, TV> { Key = newKey, Value = newValue });
            return;
        }

        var child = node.Children[positionToInsert];
        if (child.HasReachedMaxEntries())
        {
            SplitChild(node, positionToInsert, child);

            if (newKey.IsGreater(node.Entries[positionToInsert].Key))
            {
                positionToInsert++;
            }
        }

        InsertToNodeWithEmptySpace(node.Children[positionToInsert], newKey, newValue);
    }
}