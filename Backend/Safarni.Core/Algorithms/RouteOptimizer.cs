using System.Diagnostics;

namespace Safarni.Core.Algorithms;

public sealed record OptimizationResult(
    IReadOnlyList<int> Order,
    double TotalDistance,
    int Iterations,
    int Improvements,
    double ElapsedMilliseconds);

/// <summary>
/// Heuristics for ordering several stops. These are heuristics: they do NOT guarantee the globally
/// optimal route (the problem is NP-hard). Operates on a pairwise cost matrix (distance or time) that the
/// caller obtains from a routing provider. The route is an OPEN path (no return to the start).
/// </summary>
public static class RouteOptimizer
{
    public static double TotalCost(double[,] m, IReadOnlyList<int> order)
    {
        double sum = 0;
        for (int i = 0; i < order.Count - 1; i++) sum += m[order[i], order[i + 1]];
        return sum;
    }

    /// <summary>Nearest Neighbor. Time O(n^2), space O(n).</summary>
    public static OptimizationResult NearestNeighbor(double[,] m, int start = 0)
    {
        Validate(m, start);
        var sw = Stopwatch.StartNew();
        int n = m.GetLength(0);
        var order = new List<int>(n);
        var visited = new bool[n];
        int current = start;
        visited[current] = true;
        order.Add(current);
        for (int step = 1; step < n; step++)
        {
            int best = -1;
            double bestCost = double.PositiveInfinity;
            for (int j = 0; j < n; j++)
                if (!visited[j] && m[current, j] < bestCost) { bestCost = m[current, j]; best = j; }
            if (best == -1) best = Array.FindIndex(visited, v => !v); // all remaining costs are infinite: keep the stop anyway
            visited[best] = true;
            order.Add(best);
            current = best;
        }
        sw.Stop();
        return new OptimizationResult(order, TotalCost(m, order), 0, 0, sw.Elapsed.TotalMilliseconds);
    }

    /// <summary>
    /// 2-opt on an open path with a fixed first stop. Each pass tries reversing every segment [i..j];
    /// the full path cost is recomputed so it stays correct even for asymmetric matrices.
    /// Worst case O(maxIterations * n^3) with this simple cost recomputation; fine for trip-sized inputs (n &lt; ~30).
    /// </summary>
    public static OptimizationResult TwoOpt(double[,] m, IReadOnlyList<int> initialOrder, int maxIterations = 1000)
    {
        if (initialOrder == null) throw new ArgumentNullException(nameof(initialOrder));
        var sw = Stopwatch.StartNew();
        var order = initialOrder.ToList();
        int n = order.Count;
        double best = TotalCost(m, order);
        int iterations = 0, improvements = 0;
        bool improved = n > 2;

        while (improved && iterations < maxIterations)
        {
            improved = false;
            iterations++;
            for (int i = 1; i < n - 1 && !improved; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    order.Reverse(i, j - i + 1);
                    double cost = TotalCost(m, order);
                    if (cost < best - 1e-9)
                    {
                        best = cost;
                        improvements++;
                        improved = true;   // restart scan from the improved route
                        break;
                    }
                    order.Reverse(i, j - i + 1); // undo
                }
            }
        }
        sw.Stop();
        return new OptimizationResult(order, best, iterations, improvements, sw.Elapsed.TotalMilliseconds);
    }

    /// <summary>Nearest Neighbor followed by 2-opt.</summary>
    public static (OptimizationResult Initial, OptimizationResult Improved) Optimize(double[,] m, int start = 0, int maxIterations = 1000)
    {
        var nn = NearestNeighbor(m, start);
        var improved = TwoOpt(m, nn.Order, maxIterations);
        return (nn, improved);
    }

    private static void Validate(double[,] m, int start)
    {
        if (m == null) throw new ArgumentNullException(nameof(m));
        int n = m.GetLength(0);
        if (n == 0) throw new ArgumentException("Cost matrix is empty.", nameof(m));
        if (m.GetLength(1) != n) throw new ArgumentException("Cost matrix must be square.", nameof(m));
        if (start < 0 || start >= n) throw new ArgumentOutOfRangeException(nameof(start));
    }
}
