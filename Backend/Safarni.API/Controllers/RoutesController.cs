using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Safarni.API.Services;
using Safarni.Core.Common;
using Safarni.Core.Dtos;
using Safarni.Infrastructure.Data;
using Safarni.Infrastructure.Services;

namespace Safarni.API.Controllers;

[Route("api/routes")]
public class RoutesController : ApiControllerBase
{
    private readonly RoutePlanner _planner;
    private readonly SafarniDbContext _db;
    public RoutesController(RoutePlanner planner, SafarniDbContext db) { _planner = planner; _db = db; }

    /// <summary>Optimizes the order (Nearest Neighbor + 2-opt, heuristic). With tripId (requires login) the route is saved on that trip.</summary>
    [HttpPost("optimize"), AllowAnonymous]
    public async Task<ActionResult<RouteDto>> Optimize(OptimizeRequest req) => Ok(await _planner.OptimizeAsync(req, UserIdOrNull));

    /// <summary>Compares the order as given vs Nearest Neighbor vs Nearest Neighbor + 2-opt.</summary>
    [HttpPost("compare"), AllowAnonymous]
    public async Task<ActionResult<ComparisonDto>> Compare(CompareRequest req) => Ok(await _planner.CompareAsync(req));

    [HttpGet("{id:int}"), Authorize]
    public async Task<ActionResult<RouteDto>> GetById(int id)
    {
        var route = await _db.Routes.AsNoTracking().Include(r => r.Segments).Include(r => r.Trip)
            .FirstOrDefaultAsync(r => r.Id == id && r.Trip!.UserId == UserId) ?? throw new ApiException(404, "ROUTE_NOT_FOUND");
        return Ok(RouteMapper.ToDto(route));
    }
}
