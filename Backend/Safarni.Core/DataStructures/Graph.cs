namespace Safarni.Core.DataStructures;

public readonly record struct Edge(int To, double Weight);

/// <summary>Weighted graph stored as an adjacency list. Vertices are integer ids (e.g. Place ids).</summary>
public class Graph
{
    private readonly Dictionary<int, List<Edge>> _adj = new();
    public bool IsDirected { get; }

    public Graph(bool isDirected = false) => IsDirected = isDirected;

    public IEnumerable<int> Vertices => _adj.Keys;
    public int VertexCount => _adj.Count;

    public bool HasVertex(int v) => _adj.ContainsKey(v);

    public void AddVertex(int v)
    {
        if (!_adj.ContainsKey(v)) _adj[v] = new List<Edge>();
    }

    /// <summary>Adds an edge (and its reverse if undirected). Missing vertices are created. Weight must be non-negative.</summary>
    public void AddEdge(int from, int to, double weight)
    {
        if (double.IsNaN(weight) || weight < 0) throw new ArgumentOutOfRangeException(nameof(weight), "Weight must be non-negative.");
        AddVertex(from);
        AddVertex(to);
        _adj[from].Add(new Edge(to, weight));
        if (!IsDirected && from != to) _adj[to].Add(new Edge(from, weight));
    }

    public IReadOnlyList<Edge> GetNeighbors(int v) =>
        _adj.TryGetValue(v, out var list) ? list : throw new KeyNotFoundException($"Vertex {v} not found.");

    /// <summary>Breadth-first traversal using a Queue. O(V + E)</summary>
    public List<int> Bfs(int start)
    {
        if (!HasVertex(start)) throw new KeyNotFoundException($"Vertex {start} not found.");
        var order = new List<int>();
        var visited = new HashSet<int> { start };
        var queue = new Queue<int>();
        queue.Enqueue(start);
        while (queue.Count > 0)
        {
            int v = queue.Dequeue();
            order.Add(v);
            foreach (var e in _adj[v])
                if (visited.Add(e.To)) queue.Enqueue(e.To);
        }
        return order;
    }

    /// <summary>Depth-first traversal using an explicit Stack. O(V + E)</summary>
    public List<int> Dfs(int start)
    {
        if (!HasVertex(start)) throw new KeyNotFoundException($"Vertex {start} not found.");
        var order = new List<int>();
        var visited = new HashSet<int>();
        var stack = new Stack<int>();
        stack.Push(start);
        while (stack.Count > 0)
        {
            int v = stack.Pop();
            if (!visited.Add(v)) continue;
            order.Add(v);
            var nbrs = _adj[v];
            // push in reverse so the first neighbor is visited first
            for (int i = nbrs.Count - 1; i >= 0; i--)
                if (!visited.Contains(nbrs[i].To)) stack.Push(nbrs[i].To);
        }
        return order;
    }
}
