using Safarni.Core.DataStructures;

namespace Safarni.Core.Algorithms;

public sealed record PathResult(bool Found, IReadOnlyList<int> Path, double TotalCost);

public static class Dijkstra
{
    /// <summary>
    /// Shortest path between two vertices using the custom MinHeap (lazy deletion).
    /// Time: O((V + E) log V). Space: O(V). Requires non-negative weights.
    /// </summary>
    public static PathResult ShortestPath(Graph graph, int source, int target)
    {
        if (!graph.HasVertex(source)) throw new KeyNotFoundException($"Vertex {source} not found.");
        if (!graph.HasVertex(target)) throw new KeyNotFoundException($"Vertex {target} not found.");

        var dist = new Dictionary<int, double>();
        var prev = new Dictionary<int, int>();
        foreach (var v in graph.Vertices) dist[v] = double.PositiveInfinity;
        dist[source] = 0;

        var heap = new MinHeap<(int Node, double Dist)>((a, b) => a.Dist.CompareTo(b.Dist));
        heap.Insert((source, 0));

        while (!heap.IsEmpty)
        {
            var (u, d) = heap.ExtractMin();
            if (d > dist[u]) continue;          // stale entry
            if (u == target) break;
            foreach (var e in graph.GetNeighbors(u))
            {
                double nd = d + e.Weight;
                if (nd < dist[e.To])
                {
                    dist[e.To] = nd;
                    prev[e.To] = u;
                    heap.Insert((e.To, nd));
                }
            }
        }

        if (double.IsPositiveInfinity(dist[target]))
            return new PathResult(false, Array.Empty<int>(), double.PositiveInfinity);

        var path = new List<int>();
        for (int at = target; ; at = prev[at])
        {
            path.Add(at);
            if (at == source) break;
        }
        path.Reverse();
        return new PathResult(true, path, dist[target]);
    }
}
