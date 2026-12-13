using Safarni.Core.Algorithms;
using Safarni.Core.DataStructures;
using Safarni.Core.Interfaces;
using Safarni.Core.Routing;

namespace Safarni.Core.Services;

public sealed record AlgorithmRun(string Name, IReadOnlyList<int> Order, double DistanceKm, double DurationMinutes,
                                  int Iterations, int Improvements, double ElapsedMs);

public sealed record OptimizationReport(AlgorithmRun Original, AlgorithmRun NearestNeighbor, AlgorithmRun TwoOpt,
                                        double ImprovementOverNnPercent, double ImprovementOverOriginalPercent);

/// <summary>
/// 1) Builds a directed weighted Graph from the routing matrix and runs Dijkstra for every pair to get shortest-path
///    cost matrices (distance and duration). With road-routing data this rarely changes anything, but it keeps the
///    graph model honest when a provider matrix violates the triangle inequality.
/// 2) Nearest Neighbor builds an initial order; 2-opt improves it. Both are heuristics (not guaranteed optimal).
/// </summary>
public sealed class RouteOptimizationService : IRouteOptimizationService
{
    public OptimizationReport Analyze(RoutingMatrix matrix, int startIndex, IReadOnlyList<int> originalOrder, int maxIterations = 1000)
    {
        int n = matrix.DistanceKm.GetLength(0);
        if (n == 0) throw new ArgumentException("No stops.", nameof(matrix));

        double[,] dist = ShortestPaths(matrix.DistanceKm);
        double[,] dur = ShortestPaths(matrix.DurationMinutes);

        var nn = RouteOptimizer.NearestNeighbor(dist, startIndex);
        var two = RouteOptimizer.TwoOpt(dist, nn.Order, maxIterations);

        AlgorithmRun Make(string name, IReadOnlyList<int> order, int it, int imp, double ms) =>
            new(name, order, RouteOptimizer.TotalCost(dist, order), RouteOptimizer.TotalCost(dur, order), it, imp, ms);

        var original = Make("Original", originalOrder, 0, 0, 0);
        var nnRun = Make("NearestNeighbor", nn.Order, nn.Iterations, nn.Improvements, nn.ElapsedMilliseconds);
        var twoRun = Make("NearestNeighbor+2opt", two.Order, two.Iterations, two.Improvements, two.ElapsedMilliseconds);

        double vsNn = nnRun.DistanceKm > 0 ? (nnRun.DistanceKm - twoRun.DistanceKm) / nnRun.DistanceKm * 100 : 0;
        double vsOrig = original.DistanceKm > 0 ? (original.DistanceKm - twoRun.DistanceKm) / original.DistanceKm * 100 : 0;
        return new OptimizationReport(original, nnRun, twoRun, vsNn, vsOrig);
    }

    /// <summary>All-pairs shortest paths using Dijkstra on a complete directed graph. Infinite entries are skipped.</summary>
    public static double[,] ShortestPaths(double[,] m)
    {
        int n = m.GetLength(0);
        var g = new Graph(isDirected: true);
        for (int i = 0; i < n; i++) g.AddVertex(i);
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
            {
                double w = m[i, j];
                if (i != j && !double.IsNaN(w) && !double.IsInfinity(w) && w >= 0) g.AddEdge(i, j, w);
            }
        var result = new double[n, n];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                result[i, j] = i == j ? 0 : Dijkstra.ShortestPath(g, i, j).TotalCost;
        return result;
    }
}
