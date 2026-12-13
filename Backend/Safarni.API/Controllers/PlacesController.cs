using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Safarni.API.Services;
using Safarni.Core.Common;
using Safarni.Core.Dtos;
using Safarni.Infrastructure.Data;

namespace Safarni.API.Controllers;

[Route("api/places")]
public class PlacesController : ApiControllerBase
{
    private readonly SafarniDbContext _db;
    private readonly PlaceQueryService _queries;
    public PlacesController(SafarniDbContext db, PlaceQueryService queries) { _db = db; _queries = queries; }

    /// <summary>sortBy: name | rating | fee | duration. lang (ar|en) picks which name is used for name sorting.</summary>
    [HttpGet]
    public async Task<ActionResult<List<PlaceDto>>> List(int? cityId, string? category, string? q, double? minRating, decimal? maxFee,
                                                         string? sortBy, bool desc = false, string lang = "en") =>
        Ok(await _queries.ListAsync(cityId, category, q, minRating, maxFee, sortBy, desc, lang));

    [HttpGet("search")]
    public async Task<ActionResult<List<PlaceDto>>> Search(string q, int? cityId, string lang = "en")
    {
        if (string.IsNullOrWhiteSpace(q)) throw new ApiException(400, "QUERY_REQUIRED");
        return Ok(await _queries.ListAsync(cityId, null, q, null, null, "name", false, lang));
    }

    /// <summary>Straight-line distances (not road distances).</summary>
    [HttpGet("nearby")]
    public async Task<ActionResult<List<NearbyPlaceDto>>> Nearby(double lat, double lng, double radiusKm = 10, int limit = 20, int? excludeId = null) =>
        Ok(await _queries.NearbyAsync(lat, lng, radiusKm, limit, excludeId));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PlaceDto>> GetById(int id)
    {
        var p = await _db.Places.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id) ?? throw new ApiException(404, "PLACE_NOT_FOUND");
        return Ok(p.ToDto());
    }
}
