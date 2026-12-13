using Microsoft.EntityFrameworkCore;
using Safarni.Core.Algorithms;
using Safarni.Core.Common;
using Safarni.Core.Dtos;
using Safarni.Core.Entities;
using Safarni.Infrastructure.Data;

namespace Safarni.API.Services;

/// <summary>Filtering happens in SQL; ordering uses our own Merge Sort (not LINQ OrderBy).</summary>
public class PlaceQueryService
{
    private readonly SafarniDbContext _db;
    public PlaceQueryService(SafarniDbContext db) => _db = db;

    private static int CmpNullable<T>(T? a, T? b, bool desc) where T : struct, IComparable<T>
    {
        if (a == null && b == null) return 0;
        if (a == null) return 1;          // unknown values always last
        if (b == null) return -1;
        int c = a.Value.CompareTo(b.Value);
        return desc ? -c : c;
    }

    public static Comparison<Place> Comparer(string? sortBy, bool desc, string lang)
    {
        return (sortBy ?? "name").ToLowerInvariant() switch
        {
            "rating" => (a, b) => CmpNullable(a.Rating, b.Rating, desc),
            "fee" => (a, b) => CmpNullable(a.EntryFee, b.EntryFee, desc),
            "duration" => (a, b) => CmpNullable<int>(a.AverageVisitDuration, b.AverageVisitDuration, desc),
            _ => (a, b) =>
            {
                int c = string.Compare(lang == "ar" ? a.NameAr : a.NameEn, lang == "ar" ? b.NameAr : b.NameEn, StringComparison.CurrentCultureIgnoreCase);
                return desc ? -c : c;
            }
        };
    }

    public async Task<List<PlaceDto>> ListAsync(int? cityId, string? category, string? q, double? minRating, decimal? maxFee,
                                                string? sortBy, bool desc, string lang)
    {
        var query = _db.Places.AsNoTracking().AsQueryable();
        if (cityId != null) query = query.Where(p => p.CityId == cityId);
        if (!string.IsNullOrWhiteSpace(category)) query = query.Where(p => p.Category == category);
        if (!string.IsNullOrWhiteSpace(q)) query = query.Where(p => p.NameAr.Contains(q) || p.NameEn.Contains(q));
        if (minRating != null) query = query.Where(p => p.Rating != null && p.Rating >= minRating);
        if (maxFee != null) query = query.Where(p => p.EntryFee != null && p.EntryFee <= maxFee);
        var list = await query.ToListAsync();
        return MergeSort.Sort(list, Comparer(sortBy, desc, lang)).Select(p => p.ToDto()).ToList();
    }

    public async Task<List<NearbyPlaceDto>> NearbyAsync(double lat, double lng, double radiusKm, int limit, int? excludeId)
    {
        if (lat is < -90 or > 90 || lng is < -180 or > 180 || radiusKm <= 0) throw new ApiException(400, "INVALID_COORDINATES");
        var all = await _db.Places.AsNoTracking().Where(p => p.Id != excludeId).ToListAsync();
        var withDist = all.Select(p => (Place: p, Km: GeoMath.HaversineKm(lat, lng, p.Latitude, p.Longitude)))
                          .Where(x => x.Km <= radiusKm).ToList();
        var sorted = MergeSort.Sort(withDist, (a, b) => a.Km.CompareTo(b.Km));
        return sorted.Take(Math.Clamp(limit, 1, 50)).Select(x => new NearbyPlaceDto(x.Place.ToDto(), Math.Round(x.Km, 2))).ToList();
    }
}
