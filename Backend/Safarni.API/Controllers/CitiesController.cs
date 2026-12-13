using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Safarni.Core.Common;
using Safarni.Core.Dtos;
using Safarni.Infrastructure.Data;

namespace Safarni.API.Controllers;

[Route("api/cities")]
public class CitiesController : ApiControllerBase
{
    private readonly SafarniDbContext _db;
    public CitiesController(SafarniDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<List<CityDto>>> GetAll()
    {
        var rows = await _db.Cities.AsNoTracking().OrderBy(c => c.Id).Select(c => new { City = c, Count = c.Places.Count }).ToListAsync();
        return Ok(rows.Select(r => r.City.ToDto(r.Count)).ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CityDto>> GetById(int id)
    {
        var row = await _db.Cities.AsNoTracking().Where(c => c.Id == id).Select(c => new { City = c, Count = c.Places.Count }).FirstOrDefaultAsync()
                  ?? throw new ApiException(404, "CITY_NOT_FOUND");
        return Ok(row.City.ToDto(row.Count));
    }

    [HttpGet("{id:int}/places")]
    public async Task<ActionResult<List<PlaceDto>>> GetPlaces(int id)
    {
        if (!await _db.Cities.AnyAsync(c => c.Id == id)) throw new ApiException(404, "CITY_NOT_FOUND");
        var places = await _db.Places.AsNoTracking().Where(p => p.CityId == id).OrderBy(p => p.Id).ToListAsync();
        return Ok(places.Select(p => p.ToDto()).ToList());
    }
}
