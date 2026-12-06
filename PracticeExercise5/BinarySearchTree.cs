using System.Runtime.InteropServices;

namespace PracticeExercise5;


public class BinarySearchTree<T> : IBinarySearchTree<T>
{

    
    private BinarySearchTreeNode<T>? Root { get; set; }

    public bool IsEmpty => Root == null;

    public int Count {get; private set; }

    public int Height => IsEmpty ? 0 : HeightRecursive(Root);
    

    private int HeightRecursive( BinarySearchTreeNode<T>? node) {

        //base case
        if (node == null)
        {
            return -1;
        }

        return 1 + Math.Max(HeightRecursive(node.Left), HeightRecursive(node.Right));




    }

    public void Add(int key, T value)
    {
        if ( IsEmpty )
        {
            var newNode = new BinarySearchTreeNode<T>(key, value);
            Root = newNode;
            Root.Parent = null;
            Count++;
        }    

        AddRecursive(key, value, Root);
    }

    private void AddRecursive(int key, T value, BinarySearchTreeNode<T> parent) 
    {
        if (key == parent.Key)
        {
            parent.Value = value;
        }

        if (key < parent.Key)
        {
            // look left
            if (parent.Left == null)
            {
                var newNode = new BinarySearchTreeNode<T>(key, value);
                parent.Left = newNode;
                newNode.Parent = parent;
                Count++;
            }
            // go left
            else
            {
                AddRecursive(key, value, parent.Left);
            }
        }

        if (key > parent.Key)
        {
            // look right
            if (parent.Right == null)
            {
                var newNode = new BinarySearchTreeNode<T>(key, value);
                parent.Right = newNode;
                newNode.Parent = parent;
                Count++;

            }
            // go right
            else
            {
                AddRecursive(key, value, parent.Right);
            }
        }
    }

    public void Clear()
    {
        Root = null;
        Count = 0;
    }

    public void Remove(int key)
    { 

        var nodeToRemove = GetNode(key);

        if (nodeToRemove == null)
        {
            throw new KeyNotFoundException();
        }

        Remove(nodeToRemove);
    }

    private void Remove(BinarySearchTreeNode<T> nodeToRemove)
    {
        var parent = nodeToRemove.Parent;

        // case1: leaf node, just remove it
        if (nodeToRemove.Left == null && nodeToRemove.Right == null)
        {
            Count--;

            if (parent == null)
            {
                Root = null;
                return;
            }

            //is the node a left child
            if (parent.Left == nodeToRemove)
            {
                parent.Left = null;
                return;
            }

            //is the node a right child
            if (parent.Right == nodeToRemove)
            {
                parent.Right = null;
                return;
            }
        }

        // case 2: node with 1 child, promote the child replace the parent
        if (nodeToRemove.Left == null || nodeToRemove.Right == null)
        {
            Count--;

            var child = nodeToRemove.Left ?? nodeToRemove.Right;

            child.Parent = parent;

            if (parent == null)
            {
                Root = child;
                return;
            }

            // node to remove a left child?
            if (parent.Left == nodeToRemove)
            {
                parent.Left = child;

            }
            else
            {
                parent.Right = child;
            }
            return;


        }
            //case 3: 2 children; find and upgrade the successor
            BinarySearchTreeNode<T> successor = GetNode(NextKey(nodeToRemove.Key).Value);
            nodeToRemove.Key = successor.Key;
            nodeToRemove.Value = successor.Value;
            Remove(successor);

    }

    public T Search(int key)
    {
        var node = GetNode(key);

        if (node == null)
        {
            throw new KeyNotFoundException();
        }

        return node.Value;
    }

    public void Update(int key, T value)
    {
        Add(key,value);
    }

    private BinarySearchTreeNode<T>? GetNode(int key)
    {
        if ( IsEmpty )
        {
            return null;
        }

        return GetNodeRecursive(key, Root);
    }

    private BinarySearchTreeNode<T>? GetNodeRecursive(int key, BinarySearchTreeNode<T>? node) 
    {
        // base case:
        if ( node is null )
        {
            return null;
        }

        // base case: we found the key
        if (key == node.Key)
        {
            return node;
        }

        // recursive cases
        if (key < node.Key)
        {
            return GetNodeRecursive(key, node.Left);
        }

        if (key > node.Key)
        {
            return GetNodeRecursive(key, node.Right);
        }

        return null;
    }

    public bool Contains(int key)
    {
        return GetNode(key) != null;
    }

     public List<int> InOrderKeys {
        get {
            var keys = new List<int>();
            InOrderKeysRecursive(Root, keys);
            return keys;
        }
    }

    private void InOrderKeysRecursive(BinarySearchTreeNode<T>? node, List<int> keys)
    {
        // base case:
        if (node is null)
        {
            return;
        }
        // recursive case:
        // left, root, right
        InOrderKeysRecursive(node.Left, keys);
        keys.Add(node.Key);
        InOrderKeysRecursive(node.Right, keys);

    }

    public List<int> PreOrderKeys => PreOrderKey();

    private List<int> PreOrderKey()
    {
        List<int> keys = new List<int>();

        PreOrderKeysRecursive(Root, keys);
        return keys;

    }

    private void PreOrderKeysRecursive(BinarySearchTreeNode<T>? node, List<int> keys)
    {
        if (node is null) return;

        keys.Add(node.Key);                        // root first
        PreOrderKeysRecursive(node.Left, keys);    // then left
        PreOrderKeysRecursive(node.Right, keys);   // then right
    }
    

    public List<int> PostOrderKeys => PostOrderKey();

    private List<int> PostOrderKey()
    {
        List<int> keys = new List<int>();
        PostOrderKeysRecursive(Root, keys);
        return keys;
    }

    private void PostOrderKeysRecursive(BinarySearchTreeNode<T>? node, List<int> keys)
    {
        if (node is null) return;

        PostOrderKeysRecursive(node.Left, keys);    // left first
        PostOrderKeysRecursive(node.Right, keys);   // then right
        keys.Add(node.Key);                        // then root
    }

    

    /* ADVANCED METHODS and PROPERTIES */ 

    public int? MinKey => MinNode(Root)?.Key;

    public int? MaxKey => MaxNode(Root)?.Key;

    public Tuple<int, T>? Min
{
    get
    {
        var node = Root == null ? null : MinNode(Root);
        return node == null ? null : Tuple.Create(node.Key, node.Value);
    }
}

    public Tuple<int, T>? Max {
    get
    {
        var node = Root == null ? null : MaxNode(Root);
        return node == null ? null : Tuple.Create(node.Key, node.Value);
    }
    }

    public double? MedianKey => IsEmpty? null: Median();

    private double? Median()
    {
        
        if (InOrderKeys.Count % 2 == 1)
        {
            return InOrderKeys[InOrderKeys.Count/2];
        }
        else
        {
            return (InOrderKeys[(InOrderKeys.Count-1)/2] + InOrderKeys[(InOrderKeys.Count+1)/2])/2.0;
        }
    }
    

    private BinarySearchTreeNode<T> MaxNode(BinarySearchTreeNode<T> node)
    {
        if (node == null)
        {
            return null;
        }

        if (node.Right == null)
        {
            return node;
        }

        return MaxNode(node.Right);
    }

    private BinarySearchTreeNode<T>? MinNode(BinarySearchTreeNode<T> node)
    {
        if (node == null)
        {
            return null;
        }

        if (node.Left == null)
        {
            return node;
        }
        


        return MinNode(node.Left);
    }


    public int? NextKey(int key)
    {


        var currentNode = GetNode(key);

       if (currentNode == null)
        {
            throw new KeyNotFoundException();
        }

        if (currentNode.Right != null)
        {
            return currentNode.Right.Key;
        }

        while (currentNode.Parent != null)
        {
            if (currentNode.Parent.Left == currentNode)
            {
                return currentNode.Parent.Key;
            }

            currentNode = currentNode.Parent;
        }

        return null;
    }

    public int? PrevKey(int key)
    {
        var currentNode = GetNode(key);

        if (currentNode == null)
        {
            throw new KeyNotFoundException();
        }

        if (currentNode.Left != null)
        {
            currentNode = currentNode.Left;
            while (currentNode.Right != null)
            {
                currentNode = currentNode.Right;
            }
            return currentNode.Key;
        }

        while (currentNode.Parent != null)
        {
            if (currentNode.Parent.Right == currentNode)
            {
                return currentNode.Parent.Key;
            }
            currentNode = currentNode.Parent;
        }

        return null;
    }

    /// <summary>
    /// Return all keys between min and max (inclusive), in ascending order.
    /// Returns an empty list if no keys match, including when min is greater than max.
    /// </summary>
    /// <param name="min"> The minimum key</param>
    /// <param name="max">The maximum key</param>
    /// <returns></returns>
    public List<int> RangeSearch(int min, int max)
    {

        List<int> keys = new List<int>();
        if (min > max)
        {
            return keys;
        }

        for (int i = min; i< max+1; i++)
        {
            keys.Append(i);
        }

        return keys;
    }

    
}


