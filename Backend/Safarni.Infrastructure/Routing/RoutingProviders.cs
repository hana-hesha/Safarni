using System.Globalization;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Safarni.Core.Common;
using Safarni.Core.Interfaces;
using Safarni.Core.Routing;

namespace Safarni.Infrastructure.Routing;

/// <summary>
/// Road routing via an OSRM "table" service. The public demo server (router.project-osrm.org) is for light use only,
/// has rate limits, and has no availability guarantee. For real use, host your own OSRM or use a commercial provider.
/// </summary>
public class OsrmRoutingProvider : IRoutingProvider
{
    private readonly HttpClient _http;
    private readonly string _baseUrl;

    public OsrmRoutingProvider(HttpClient http, string baseUrl)
    {
        _http = http;
        _baseUrl = baseUrl.TrimEnd('/');
    }

    public async Task<RoutingMatrix> GetMatrixAsync(IReadOnlyList<GeoPoint> points, CancellationToken ct = default)
    {
        var coords = string.Join(';', points.Select(p =>
            p.Longitude.ToString(CultureInfo.InvariantCulture) + "," + p.Latitude.ToString(CultureInfo.InvariantCulture)));
        var url = $"{_baseUrl}/table/v1/driving/{coords}?annotations=duration,distance";

        using var res = await _http.GetAsync(url, ct);
        res.EnsureSuccessStatusCode();
        using var doc = await JsonDocument.ParseAsync(await res.Content.ReadAsStreamAsync(ct), cancellationToken: ct);
        var root = doc.RootElement;
        if (root.GetProperty("code").GetString() != "Ok")
            throw new InvalidOperationException("OSRM returned a non-Ok code.");

        double[,] Parse(string name, double divisor)
        {
            int n = points.Count;
            var m = new double[n, n];
            int i = 0;
            foreach (var row in root.GetProperty(name).EnumerateArray())
            {
                int j = 0;
                foreach (var cell in row.EnumerateArray())
                    m[i, j++] = cell.ValueKind == JsonValueKind.Null ? double.PositiveInfinity : cell.GetDouble() / divisor;
                i++;
            }
            return m;
        }

        return new RoutingMatrix(Parse("distances", 1000.0), Parse("durations", 60.0), IsEstimate: false, Provider: "OSRM");
    }
}

/// <summary>
/// Fallback when no road data is available. Distance = straight-line (great-circle). Duration assumes a constant average speed.
/// Everything returned is an ESTIMATE and is flagged so (IsEstimate = true).
/// </summary>
public class EstimateRoutingProvider : IRoutingProvider
{
    private readonly double _assumedKmh;
    public EstimateRoutingProvider(double assumedKmh = 30) => _assumedKmh = assumedKmh;

    public Task<RoutingMatrix> GetMatrixAsync(IReadOnlyList<GeoPoint> points, CancellationToken ct = default)
    {
        int n = points.Count;
        var dist = new double[n, n];
        var dur = new double[n, n];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
            {
                if (i == j) continue;
                double km = GeoMath.HaversineKm(points[i].Latitude, points[i].Longitude, points[j].Latitude, points[j].Longitude);
                dist[i, j] = km;
                dur[i, j] = km / _assumedKmh * 60.0;
            }
        return Task.FromResult(new RoutingMatrix(dist, dur, IsEstimate: true, Provider: "Estimate (straight-line)"));
    }
}

/// <summary>Tries the primary provider; on any failure logs and returns the estimate (clearly flagged).</summary>
public class FallbackRoutingProvider : IRoutingProvider
{
    private readonly IRoutingProvider _primary, _fallback;
    private readonly ILogger _logger;

    public FallbackRoutingProvider(IRoutingProvider primary, IRoutingProvider fallback, ILogger logger)
    {
        _primary = primary; _fallback = fallback; _logger = logger;
    }

    public async Task<RoutingMatrix> GetMatrixAsync(IReadOnlyList<GeoPoint> points, CancellationToken ct = default)
    {
        try { return await _primary.GetMatrixAsync(points, ct); }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException
                                      or InvalidOperationException or KeyNotFoundException or IndexOutOfRangeException)
        {
            _logger.LogWarning(ex, "Primary routing provider failed; using straight-line estimate.");
            return await _fallback.GetMatrixAsync(points, ct);
        }
    }
}
