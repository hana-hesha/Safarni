using Safarni.Core.Algorithms;
using Safarni.Core.DataStructures;
using Xunit;

namespace Safarni.Tests;

public class MinHeapTests
{
    [Fact]
    public void ExtractMin_ReturnsAscendingOrder()
    {
        var h = new MinHeap<int>((a, b) => a.CompareTo(b));
        foreach (var x in new[] { 5, 3, 8, 1, 9, 2, 2 }) h.Insert(x);
        var result = new List<int>();
        while (!h.IsEmpty) result.Add(h.ExtractMin());
        Assert.Equal(new[] { 1, 2, 2, 3, 5, 8, 9 }, result);
    }

    [Fact]
    public void PeekAndExtract_OnEmpty_Throw()
    {
        var h = new MinHeap<int>((a, b) => a.CompareTo(b));
        Assert.Throws<InvalidOperationException>(() => h.Peek());
        Assert.Throws<InvalidOperationException>(() => h.ExtractMin());
    }

    [Fact]
    public void Peek_DoesNotRemove()
    {
        var h = new MinHeap<int>((a, b) => a.CompareTo(b));
        h.Insert(4); h.Insert(2);
        Assert.Equal(2, h.Peek());
        Assert.Equal(2, h.Count);
    }
}

public class GraphTests
{
    private static Graph Sample()
    {
        var g = new Graph();
        g.AddEdge(1, 2, 1); g.AddEdge(1, 3, 4); g.AddEdge(2, 4, 2); g.AddEdge(3, 4, 1);
        g.AddVertex(99); // isolated
        return g;
    }

    [Fact]
    public void AddEdge_Undirected_AddsBothDirections()
    {
        var g = Sample();
        Assert.Contains(g.GetNeighbors(2), e => e.To == 1);
        Assert.Contains(g.GetNeighbors(1), e => e.To == 2);
    }

    [Fact]
    public void AddEdge_NegativeWeight_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new Graph().AddEdge(1, 2, -1));

    [Fact]
    public void GetNeighbors_UnknownVertex_Throws() =>
        Assert.Throws<KeyNotFoundException>(() => Sample().GetNeighbors(1000));

    [Fact]
    public void Bfs_VisitsByLevel() => Assert.Equal(new[] { 1, 2, 3, 4 }, Sample().Bfs(1));

    [Fact]
    public void Dfs_GoesDeepFirst() => Assert.Equal(new[] { 1, 2, 4, 3 }, Sample().Dfs(1));

    [Fact]
    public void Traversal_DoesNotReachDisconnectedVertex()
    {
        Assert.DoesNotContain(99, Sample().Bfs(1));
        Assert.DoesNotContain(99, Sample().Dfs(1));
    }
}

public class DijkstraTests
{
    [Fact]
    public void FindsShortestPath()
    {
        var g = new Graph();
        g.AddEdge(1, 2, 1); g.AddEdge(1, 3, 4); g.AddEdge(2, 4, 2); g.AddEdge(3, 4, 1);
        var r = Dijkstra.ShortestPath(g, 1, 4);
        Assert.True(r.Found);
        Assert.Equal(new[] { 1, 2, 4 }, r.Path);
        Assert.Equal(3, r.TotalCost);
    }

    [Fact]
    public void Unreachable_ReturnsNotFound()
    {
        var g = new Graph();
        g.AddEdge(1, 2, 1); g.AddVertex(3);
        var r = Dijkstra.ShortestPath(g, 1, 3);
        Assert.False(r.Found);
        Assert.Empty(r.Path);
    }

    [Fact]
    public void SourceEqualsTarget_CostZero()
    {
        var g = new Graph(); g.AddVertex(1);
        var r = Dijkstra.ShortestPath(g, 1, 1);
        Assert.True(r.Found);
        Assert.Equal(0, r.TotalCost);
    }

    [Fact]
    public void UnknownVertex_Throws() =>
        Assert.Throws<KeyNotFoundException>(() => Dijkstra.ShortestPath(new Graph(), 1, 2));
}

public class RouteOptimizerTests
{
    // Points on a line at x = 0, 10, 1, 11 -> best open path from 0 is 0,2,1,3 (cost 1+9+1 = 11)
    private static double[,] LineMatrix()
    {
        double[] x = { 0, 10, 1, 11 };
        var m = new double[4, 4];
        for (int i = 0; i < 4; i++) for (int j = 0; j < 4; j++) m[i, j] = Math.Abs(x[i] - x[j]);
        return m;
    }

    [Fact]
    public void NearestNeighbor_VisitsAllOnce()
    {
        var r = RouteOptimizer.NearestNeighbor(LineMatrix(), 0);
        Assert.Equal(4, r.Order.Count);
        Assert.Equal(4, r.Order.Distinct().Count());
        Assert.Equal(0, r.Order[0]);
    }

    [Fact]
    public void TwoOpt_NeverWorsensRoute()
    {
        var m = LineMatrix();
        var bad = new[] { 0, 1, 2, 3 };           // cost 10 + 9 + 10 = 29
        var r = RouteOptimizer.TwoOpt(m, bad);
        Assert.True(r.TotalDistance <= RouteOptimizer.TotalCost(m, bad));
        Assert.Equal(11, r.TotalDistance, 6);
        Assert.True(r.Improvements > 0);
        Assert.Equal(0, r.Order[0]);               // start stays fixed
    }

    [Fact]
    public void SingleStop_ReturnsItself()
    {
        var r = RouteOptimizer.Optimize(new double[,] { { 0 } });
        Assert.Equal(new[] { 0 }, r.Improved.Order);
        Assert.Equal(0, r.Improved.TotalDistance);
    }

    [Fact]
    public void EmptyOrNonSquareMatrix_Throws()
    {
        Assert.Throws<ArgumentException>(() => RouteOptimizer.NearestNeighbor(new double[0, 0]));
        Assert.Throws<ArgumentException>(() => RouteOptimizer.NearestNeighbor(new double[2, 3]));
    }

    [Fact]
    public void InvalidStart_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => RouteOptimizer.NearestNeighbor(LineMatrix(), 7));

    [Fact]
    public void MaxIterations_IsRespected()
    {
        var r = RouteOptimizer.TwoOpt(LineMatrix(), new[] { 0, 1, 2, 3 }, maxIterations: 1);
        Assert.True(r.Iterations <= 1);
    }
}

public class MergeSortTests
{
    [Fact]
    public void SortsNumbers() =>
        Assert.Equal(new[] { 1, 2, 3, 5, 8 }, MergeSort.Sort(new[] { 5, 2, 8, 1, 3 }, (a, b) => a.CompareTo(b)));

    [Fact]
    public void EmptyAndSingle_Work()
    {
        Assert.Empty(MergeSort.Sort(Array.Empty<int>(), (a, b) => a.CompareTo(b)));
        Assert.Equal(new[] { 7 }, MergeSort.Sort(new[] { 7 }, (a, b) => a.CompareTo(b)));
    }

    [Fact]
    public void IsStable()
    {
        var items = new[] { ("a", 2), ("b", 1), ("c", 2), ("d", 1) };
        var sorted = MergeSort.Sort(items, (x, y) => x.Item2.CompareTo(y.Item2));
        Assert.Equal(new[] { "b", "d", "a", "c" }, sorted.Select(t => t.Item1));
    }

    [Fact]
    public void DoesNotMutateInput()
    {
        var input = new[] { 3, 1, 2 };
        MergeSort.Sort(input, (a, b) => a.CompareTo(b));
        Assert.Equal(new[] { 3, 1, 2 }, input);
    }

    [Fact]
    public void Null_Throws() =>
        Assert.Throws<ArgumentNullException>(() => MergeSort.Sort<int>(null!, (a, b) => a.CompareTo(b)));
}

public class RouteOptimizationServiceTests
{
    private static Safarni.Core.Routing.RoutingMatrix Matrix(double[] x)
    {
        int n = x.Length;
        var d = new double[n, n]; var t = new double[n, n];
        for (int i = 0; i < n; i++) for (int j = 0; j < n; j++) { d[i, j] = Math.Abs(x[i] - x[j]); t[i, j] = d[i, j] * 2; }
        return new Safarni.Core.Routing.RoutingMatrix(d, t, false, "test");
    }

    [Fact]
    public void Analyze_TwoOptIsNeverWorseThanNearestNeighbor()
    {
        var svc = new Safarni.Core.Services.RouteOptimizationService();
        var r = svc.Analyze(Matrix(new double[] { 0, 10, 1, 11, 5 }), 0, new[] { 0, 1, 2, 3, 4 });
        Assert.True(r.TwoOpt.DistanceKm <= r.NearestNeighbor.DistanceKm + 1e-9);
        Assert.True(r.TwoOpt.DistanceKm <= r.Original.DistanceKm + 1e-9);
        Assert.Equal(r.TwoOpt.DistanceKm * 2, r.TwoOpt.DurationMinutes, 6);
    }

    [Fact]
    public void ShortestPaths_FixesTriangleInequalityViolation()
    {
        // direct 0->2 costs 100, but 0->1->2 costs 2
        var m = new double[,] { { 0, 1, 100 }, { 1, 0, 1 }, { 100, 1, 0 } };
        var sp = Safarni.Core.Services.RouteOptimizationService.ShortestPaths(m);
        Assert.Equal(2, sp[0, 2], 6);
    }

    [Fact]
    public void NearestNeighbor_KeepsStopsWhenCostsAreInfinite()
    {
        var inf = double.PositiveInfinity;
        var m = new double[,] { { 0, inf, inf }, { inf, 0, inf }, { inf, inf, 0 } };
        var r = RouteOptimizer.NearestNeighbor(m, 0);
        Assert.Equal(3, r.Order.Distinct().Count());
    }
}

public class GeoMathTests
{
    [Fact]
    public void Haversine_SamePointIsZero() => Assert.Equal(0, Safarni.Core.Common.GeoMath.HaversineKm(30, 31, 30, 31), 6);

    [Fact]
    public void Haversine_OneDegreeLatitudeIsAbout111Km() =>
        Assert.InRange(Safarni.Core.Common.GeoMath.HaversineKm(30, 31, 31, 31), 110.5, 111.8);
}
