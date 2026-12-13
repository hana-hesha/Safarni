namespace Safarni.Core.Routing;

public sealed record GeoPoint(double Latitude, double Longitude);

/// <summary>Pairwise costs between stops. Distances in km, durations in minutes. IsEstimate=true means NOT road routing data.</summary>
public sealed record RoutingMatrix(double[,] DistanceKm, double[,] DurationMinutes, bool IsEstimate, string Provider);
