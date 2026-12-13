using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Safarni.API.Services;
using Safarni.Core.Common;
using Safarni.Core.Dtos;
using Safarni.Core.Entities;
using Safarni.Infrastructure.Data;

namespace Safarni.API.Controllers;

[Route("api/trips"), Authorize]
public class TripsController : ApiControllerBase
{
    private readonly SafarniDbContext _db;
    public TripsController(SafarniDbContext db) => _db = db;

    private IQueryable<Trip> OwnedTrips() =>
        _db.Trips.Where(t => t.UserId == UserId).Include(t => t.TripPlaces).ThenInclude(tp => tp.Place);

    private async Task<Trip> GetOwned(int id) =>
        await OwnedTrips().FirstOrDefaultAsync(t => t.Id == id) ?? throw new ApiException(404, "TRIP_NOT_FOUND");

    private async Task<TripDto> ToDto(Trip t)
    {
        var latest = await _db.Routes.AsNoTracking().Include(r => r.Segments)
            .Where(r => r.TripId == t.Id).OrderByDescending(r => r.CreatedAt).FirstOrDefaultAsync();
        // a stored route is only shown if it still matches the trip's current places
        RouteDto? route = null;
        if (latest != null)
        {
            var dto = RouteMapper.ToDto(latest);
            var current = t.TripPlaces.Select(tp => tp.PlaceId).OrderBy(x => x).ToList();
            if (dto.PlaceIds.OrderBy(x => x).SequenceEqual(current)) route = dto;
        }
        return new TripDto(t.Id, t.CityId, t.Name, t.StartDate, t.NumberOfDays, t.CreatedAt, t.TotalDistance, t.EstimatedTravelTime,
            t.EstimatedVisitTime, t.EstimatedBudget,
            t.TripPlaces.OrderBy(tp => tp.VisitOrder).Select(tp => new TripPlaceDto(tp.PlaceId, tp.VisitOrder, tp.PlannedVisitDuration, tp.Notes, tp.Place!.ToDto())).ToList(),
            route);
    }

    /// <summary>Visit time = sum of planned durations; budget = sum of KNOWN entry fees only. Route totals are cleared (they no longer match).</summary>
    private static void Recalculate(Trip t)
    {
        t.EstimatedVisitTime = t.TripPlaces.Sum(tp => tp.PlannedVisitDuration);
        var fees = t.TripPlaces.Where(tp => tp.Place?.EntryFee != null).Select(tp => tp.Place!.EntryFee!.Value).ToList();
        t.EstimatedBudget = fees.Count > 0 ? fees.Sum() : null;
        t.TotalDistance = null;
        t.EstimatedTravelTime = null;
    }

    [HttpPost]
    public async Task<ActionResult<TripDto>> Create(TripCreateRequest req)
    {
        if (!await _db.Cities.AnyAsync(c => c.Id == req.CityId)) throw new ApiException(404, "CITY_NOT_FOUND");
        var ids = req.PlaceIds.Distinct().ToList();
        var places = await _db.Places.Where(p => ids.Contains(p.Id)).ToListAsync();
        if (places.Count != ids.Count) throw new ApiException(404, "PLACE_NOT_FOUND");
        if (places.Any(p => p.CityId != req.CityId)) throw new ApiException(400, "PLACE_CITY_MISMATCH");

        var trip = new Trip { UserId = UserId, CityId = req.CityId, Name = req.Name.Trim(), StartDate = req.StartDate,
                              NumberOfDays = req.NumberOfDays, CreatedAt = DateTime.UtcNow };
        int order = 1;
        foreach (var id in ids)
        {
            var p = places.First(x => x.Id == id);
            trip.TripPlaces.Add(new TripPlace { PlaceId = id, Place = p, VisitOrder = order++, PlannedVisitDuration = p.AverageVisitDuration });
        }
        Recalculate(trip);
        _db.Trips.Add(trip);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = trip.Id }, await ToDto(trip));
    }

    [HttpGet]
    public async Task<ActionResult<List<TripDto>>> GetAll()
    {
        var trips = await OwnedTrips().OrderByDescending(t => t.CreatedAt).ToListAsync();
        var result = new List<TripDto>();
        foreach (var t in trips) result.Add(await ToDto(t));
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TripDto>> GetById(int id) => Ok(await ToDto(await GetOwned(id)));

    [HttpPut("{id:int}")]
    public async Task<ActionResult<TripDto>> Update(int id, TripUpdateRequest req)
    {
        var trip = await GetOwned(id);
        trip.Name = req.Name.Trim();
        trip.StartDate = req.StartDate;
        trip.NumberOfDays = req.NumberOfDays;

        if (req.PlaceOrder != null)
        {
            var current = trip.TripPlaces.Select(tp => tp.PlaceId).OrderBy(x => x).ToList();
            if (!req.PlaceOrder.OrderBy(x => x).SequenceEqual(current)) throw new ApiException(400, "INVALID_ORDER");
            for (int i = 0; i < req.PlaceOrder.Count; i++)
                trip.TripPlaces.First(tp => tp.PlaceId == req.PlaceOrder[i]).VisitOrder = i + 1;
            trip.TotalDistance = null;          // order changed: previous route totals no longer apply
            trip.EstimatedTravelTime = null;
        }
        await _db.SaveChangesAsync();
        return Ok(await ToDto(trip));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var trip = await _db.Trips.FirstOrDefaultAsync(t => t.Id == id && t.UserId == UserId) ?? throw new ApiException(404, "TRIP_NOT_FOUND");
        _db.Trips.Remove(trip);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("{id:int}/places")]
    public async Task<ActionResult<TripDto>> AddPlace(int id, AddTripPlaceRequest req)
    {
        var trip = await GetOwned(id);
        var place = await _db.Places.FirstOrDefaultAsync(p => p.Id == req.PlaceId) ?? throw new ApiException(404, "PLACE_NOT_FOUND");
        if (place.CityId != trip.CityId) throw new ApiException(400, "PLACE_CITY_MISMATCH");
        if (trip.TripPlaces.Any(tp => tp.PlaceId == place.Id)) throw new ApiException(409, "PLACE_ALREADY_IN_TRIP");
        trip.TripPlaces.Add(new TripPlace { PlaceId = place.Id, Place = place, VisitOrder = trip.TripPlaces.Count + 1,
            PlannedVisitDuration = req.PlannedVisitDuration ?? place.AverageVisitDuration, Notes = req.Notes });
        Recalculate(trip);
        await _db.SaveChangesAsync();
        return Ok(await ToDto(trip));
    }

    [HttpDelete("{id:int}/places/{placeId:int}")]
    public async Task<ActionResult<TripDto>> RemovePlace(int id, int placeId)
    {
        var trip = await GetOwned(id);
        var tp = trip.TripPlaces.FirstOrDefault(x => x.PlaceId == placeId) ?? throw new ApiException(404, "PLACE_NOT_IN_TRIP");
        trip.TripPlaces.Remove(tp);
        _db.TripPlaces.Remove(tp);
        int order = 1;
        foreach (var rest in trip.TripPlaces.OrderBy(x => x.VisitOrder)) rest.VisitOrder = order++;
        Recalculate(trip);
        await _db.SaveChangesAsync();
        return Ok(await ToDto(trip));
    }
}
