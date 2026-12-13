using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Safarni.API.Services;
using Safarni.Core.Common;
using Safarni.Core.Dtos;
using Safarni.Infrastructure.Data;

namespace Safarni.API.Controllers;

[Route("api/recommendations")]
public class RecommendationsController : ApiControllerBase
{
    private readonly PlaceQueryService _queries;
    private readonly SafarniDbContext _db;
    public RecommendationsController(PlaceQueryService queries, SafarniDbContext db) { _queries = queries; _db = db; }

    [HttpGet("nearby")]
    public async Task<ActionResult<List<NearbyPlaceDto>>> Nearby(double lat, double lng, double radiusKm = 5, int limit = 10) =>
        Ok(await _queries.NearbyAsync(lat, lng, radiusKm, limit, null));

    /// <summary>Featured places: highest verified rating first; places with no rating follow (ties keep stable database order).</summary>
    [HttpGet("city/{cityId:int}")]
    public async Task<ActionResult<List<PlaceDto>>> ForCity(int cityId, int limit = 6, string lang = "en")
    {
        if (!await _db.Cities.AnyAsync(c => c.Id == cityId)) throw new ApiException(404, "CITY_NOT_FOUND");
        var all = await _queries.ListAsync(cityId, null, null, null, null, "rating", true, lang);
        return Ok(all.Take(Math.Clamp(limit, 1, 50)).ToList());
    }
}
