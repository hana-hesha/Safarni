namespace Safarni.Core.DataStructures;

/// <summary>Binary min-heap implemented from scratch on top of a List (array-backed).</summary>
public class MinHeap<T>
{
    private readonly List<T> _items = new();
    private readonly Comparison<T> _compare;

    public MinHeap(Comparison<T> compare) => _compare = compare ?? throw new ArgumentNullException(nameof(compare));

    public int Count => _items.Count;
    public bool IsEmpty => _items.Count == 0;

    /// <summary>O(log n)</summary>
    public void Insert(T item)
    {
        _items.Add(item);
        SiftUp(_items.Count - 1);
    }

    /// <summary>O(1)</summary>
    public T Peek()
    {
        if (IsEmpty) throw new InvalidOperationException("Heap is empty.");
        return _items[0];
    }

    /// <summary>O(log n)</summary>
    public T ExtractMin()
    {
        if (IsEmpty) throw new InvalidOperationException("Heap is empty.");
        T min = _items[0];
        int last = _items.Count - 1;
        _items[0] = _items[last];
        _items.RemoveAt(last);
        if (_items.Count > 0) Heapify(0);
        return min;
    }

    /// <summary>Sift-down from index i. O(log n)</summary>
    public void Heapify(int i)
    {
        int n = _items.Count;
        while (true)
        {
            int left = 2 * i + 1, right = 2 * i + 2, smallest = i;
            if (left < n && _compare(_items[left], _items[smallest]) < 0) smallest = left;
            if (right < n && _compare(_items[right], _items[smallest]) < 0) smallest = right;
            if (smallest == i) return;
            (_items[i], _items[smallest]) = (_items[smallest], _items[i]);
            i = smallest;
        }
    }

    private void SiftUp(int i)
    {
        while (i > 0)
        {
            int parent = (i - 1) / 2;
            if (_compare(_items[i], _items[parent]) >= 0) return;
            (_items[i], _items[parent]) = (_items[parent], _items[i]);
            i = parent;
        }
    }
}
