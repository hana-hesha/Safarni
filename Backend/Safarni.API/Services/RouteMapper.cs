using Safarni.Core.Dtos;
using RouteEntity = Safarni.Core.Entities.Route;

namespace Safarni.API.Services;

public static class RouteMapper
{
    /// <summary>Segments must be loaded. Place order is rebuilt from the segment sequence.</summary>
    public static RouteDto ToDto(RouteEntity r)
    {
        var segs = r.Segments.OrderBy(s => s.SequenceNumber).ToList();
        var ids = new List<int>();
        if (segs.Count > 0) { ids.Add(segs[0].FromPlaceId); ids.AddRange(segs.Select(s => s.ToPlaceId)); }
        return new RouteDto(r.Id, r.TripId, r.AlgorithmUsed, r.TotalDistance, r.EstimatedDuration, r.IsEstimate, r.Provider, r.CreatedAt,
            ids, segs.Select(s => new SegmentDto(s.SequenceNumber, s.FromPlaceId, s.ToPlaceId, s.Distance, s.EstimatedDuration)).ToList(), null);
    }
}
