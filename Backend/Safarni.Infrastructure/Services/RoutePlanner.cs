using Microsoft.EntityFrameworkCore;
using Safarni.Core.Common;
using Safarni.Core.Dtos;
using Safarni.Core.Entities;
using Safarni.Core.Interfaces;
using Safarni.Core.Routing;
using Safarni.Core.Services;
using Safarni.Infrastructure.Data;

namespace Safarni.Infrastructure.Services;

/// <summary>Loads places, asks the routing provider for a cost matrix, runs the optimizer, persists routes.</summary>
public class RoutePlanner
{
    private readonly SafarniDbContext _db;
    private readonly IRoutingProvider _routing;
    private readonly IRouteOptimizationService _optimizer;

    public RoutePlanner(SafarniDbContext db, IRoutingProvider routing, IRouteOptimizationService optimizer)
    {
        _db = db; _routing = routing; _optimizer = optimizer;
    }

    private async Task<List<Place>> LoadPlacesAsync(List<int> ids)
    {
        if (ids.Count < 2) throw new ApiException(400, "MIN_TWO_PLACES");
        if (ids.Distinct().Count() != ids.Count) throw new ApiException(400, "DUPLICATE_PLACES");
        var found = await _db.Places.Where(p => ids.Contains(p.Id)).ToDictionaryAsync(p => p.Id);
        if (found.Count != ids.Count) throw new ApiException(404, "PLACE_NOT_FOUND");
        return ids.Select(id => found[id]).ToList();   // keep the caller's order
    }

    private static int StartIndex(List<Place> places, int? startPlaceId)
    {
        if (startPlaceId == null) return 0;
        int i = places.FindIndex(p => p.Id == startPlaceId);
        if (i < 0) throw new ApiException(400, "START_NOT_IN_SELECTION");
        return i;
    }

    private static AlgorithmRunDto ToDto(AlgorithmRun r, List<Place> places) =>
        new(r.Name, r.Order.Select(i => places[i].Id).ToList(), Math.Round(r.DistanceKm, 3), Math.Round(r.DurationMinutes, 1),
            r.Iterations, r.Improvements, r.ElapsedMs);

    private static ComparisonDto ToDto(OptimizationReport rep, List<Place> places, RoutingMatrix m)
    {
        if (double.IsInfinity(rep.TwoOpt.DistanceKm) || double.IsInfinity(rep.Original.DistanceKm))
            throw new ApiException(502, "ROUTE_UNREACHABLE");
        return new ComparisonDto(ToDto(rep.Original, places), ToDto(rep.NearestNeighbor, places), ToDto(rep.TwoOpt, places),
            Math.Round(rep.ImprovementOverNnPercent, 2), Math.Round(rep.ImprovementOverOriginalPercent, 2), m.IsEstimate, m.Provider);
    }

    public async Task<ComparisonDto> CompareAsync(CompareRequest req)
    {
        var places = await LoadPlacesAsync(req.PlaceIds);
        var matrix = await _routing.GetMatrixAsync(places.Select(p => new GeoPoint(p.Latitude, p.Longitude)).ToList());
        var report = _optimizer.Analyze(matrix, StartIndex(places, req.StartPlaceId), Enumerable.Range(0, places.Count).ToList());
        return ToDto(report, places, matrix);
    }

    public async Task<RouteDto> OptimizeAsync(OptimizeRequest req, int? userId)
    {
        Trip? trip = null;
        if (req.TripId != null)
        {
            if (userId == null) throw new ApiException(401, "UNAUTHORIZED");
            trip = await _db.Trips.Include(t => t.TripPlaces).FirstOrDefaultAsync(t => t.Id == req.TripId && t.UserId == userId)
                   ?? throw new ApiException(404, "TRIP_NOT_FOUND");
        }

        var places = await LoadPlacesAsync(req.PlaceIds);
        var matrix = await _routing.GetMatrixAsync(places.Select(p => new GeoPoint(p.Latitude, p.Longitude)).ToList());
        var report = _optimizer.Analyze(matrix, StartIndex(places, req.StartPlaceId), Enumerable.Range(0, places.Count).ToList());
        var comparison = ToDto(report, places, matrix);

        var order = report.TwoOpt.Order;
        var (dist, dur) = SegmentCosts(matrix, order);
        var segments = new List<SegmentDto>();
        for (int k = 0; k < order.Count - 1; k++)
            segments.Add(new SegmentDto(k + 1, places[order[k]].Id, places[order[k + 1]].Id, Math.Round(dist[k], 3), Math.Round(dur[k], 1)));

        double totalKm = Math.Round(report.TwoOpt.DistanceKm, 3), totalMin = Math.Round(report.TwoOpt.DurationMinutes, 1);
        const string algo = "NearestNeighbor+2opt";
        int? routeId = null;
        var now = DateTime.UtcNow;

        if (trip != null)
        {
            var route = new Route { TripId = trip.Id, AlgorithmUsed = algo, TotalDistance = totalKm, EstimatedDuration = totalMin,
                                    IsEstimate = matrix.IsEstimate, Provider = matrix.Provider, CreatedAt = now,
                                    Segments = segments.Select(s => new RouteSegment { FromPlaceId = s.FromPlaceId, ToPlaceId = s.ToPlaceId,
                                        Distance = s.DistanceKm, EstimatedDuration = s.DurationMinutes, SequenceNumber = s.SequenceNumber }).ToList() };
            _db.Routes.Add(route);
            for (int k = 0; k < order.Count; k++)
            {
                var tp = trip.TripPlaces.FirstOrDefault(x => x.PlaceId == places[order[k]].Id);
                if (tp != null) tp.VisitOrder = k + 1;
            }
            trip.TotalDistance = totalKm;
            trip.EstimatedTravelTime = totalMin;
            await _db.SaveChangesAsync();
            routeId = route.Id;
        }

        return new RouteDto(routeId, trip?.Id, algo, totalKm, totalMin, matrix.IsEstimate, matrix.Provider, now,
                            order.Select(i => places[i].Id).ToList(), segments, comparison);
    }

    /// <summary>Per-segment cost uses the direct provider values for consecutive stops.</summary>
    private static (double[] dist, double[] dur) SegmentCosts(RoutingMatrix m, IReadOnlyList<int> order)
    {
        var d = new double[Math.Max(0, order.Count - 1)];
        var t = new double[d.Length];
        for (int k = 0; k < d.Length; k++) { d[k] = m.DistanceKm[order[k], order[k + 1]]; t[k] = m.DurationMinutes[order[k], order[k + 1]]; }
        return (d, t);
    }

    /// <summary>
    /// Real measurements: for growing subsets of a city's places, runs Nearest Neighbor and 2-opt several times and averages
    /// the Stopwatch timings measured inside the algorithms. Nothing here is hard-coded.
    /// </summary>
    public async Task<AlgorithmPerformanceDto> PerformanceAsync(int cityId)
    {
        const int repeats = 20;
        var places = await _db.Places.Where(p => p.CityId == cityId).OrderBy(p => p.Id).Take(12).ToListAsync();
        if (places.Count < 3) throw new ApiException(404, "NOT_ENOUGH_PLACES");

        var matrix = await _routing.GetMatrixAsync(places.Select(p => new GeoPoint(p.Latitude, p.Longitude)).ToList());
        var points = new List<PerformancePointDto>();

        foreach (int k in new[] { 4, 6, 8, 10, 12 }.Where(size => size <= places.Count).Append(places.Count).Distinct().OrderBy(x => x))
        {
            var sub = Slice(matrix, k);
            var order = Enumerable.Range(0, k).ToList();
            OptimizationReport? last = null;
            double nnMs = 0, twoMs = 0;
            for (int r = 0; r < repeats; r++)
            {
                last = _optimizer.Analyze(sub, 0, order);
                nnMs += last.NearestNeighbor.ElapsedMs;
                twoMs += last.TwoOpt.ElapsedMs;
            }
            if (double.IsInfinity(last!.TwoOpt.DistanceKm)) throw new ApiException(502, "ROUTE_UNREACHABLE");
            points.Add(new PerformancePointDto(k, Math.Round(last.NearestNeighbor.DistanceKm, 3), Math.Round(last.TwoOpt.DistanceKm, 3),
                Math.Round(last.ImprovementOverNnPercent, 2), nnMs / repeats, twoMs / repeats,
                last.TwoOpt.Iterations, last.TwoOpt.Improvements, repeats));
        }
        return new AlgorithmPerformanceDto(cityId, matrix.IsEstimate, matrix.Provider, repeats, points);
    }

    private static RoutingMatrix Slice(RoutingMatrix m, int k)
    {
        var d = new double[k, k]; var t = new double[k, k];
        for (int i = 0; i < k; i++) for (int j = 0; j < k; j++) { d[i, j] = m.DistanceKm[i, j]; t[i, j] = m.DurationMinutes[i, j]; }
        return new RoutingMatrix(d, t, m.IsEstimate, m.Provider);
    }
}
