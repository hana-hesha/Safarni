using Microsoft.AspNetCore.Mvc;
using Safarni.Core.Dtos;
using Safarni.Infrastructure.Services;

namespace Safarni.API.Controllers;

[Route("api/analytics")]
public class AnalyticsController : ApiControllerBase
{
    private readonly RoutePlanner _planner;
    public AnalyticsController(RoutePlanner planner) => _planner = planner;

    /// <summary>Runs the algorithms on a city's real seeded places and returns measured (Stopwatch) timings. Nothing is hard-coded.</summary>
    [HttpGet("algorithm-performance")]
    public async Task<ActionResult<AlgorithmPerformanceDto>> AlgorithmPerformance(int cityId = 1) => Ok(await _planner.PerformanceAsync(cityId));
}
