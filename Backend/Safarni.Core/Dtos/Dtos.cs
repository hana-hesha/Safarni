using System.ComponentModel.DataAnnotations;

namespace Safarni.Core.Dtos;

// ---- auth ----
public class RegisterRequest
{
    [Required(ErrorMessage = "REQUIRED"), StringLength(100, ErrorMessage = "TOO_LONG")] public string FullName { get; set; } = "";
    [Required(ErrorMessage = "REQUIRED"), EmailAddress(ErrorMessage = "INVALID_EMAIL"), StringLength(256, ErrorMessage = "TOO_LONG")] public string Email { get; set; } = "";
    [Required(ErrorMessage = "REQUIRED"), MinLength(8, ErrorMessage = "PASSWORD_TOO_SHORT"), StringLength(100, ErrorMessage = "TOO_LONG")] public string Password { get; set; } = "";
}
public class LoginRequest
{
    [Required(ErrorMessage = "REQUIRED"), EmailAddress(ErrorMessage = "INVALID_EMAIL")] public string Email { get; set; } = "";
    [Required(ErrorMessage = "REQUIRED")] public string Password { get; set; } = "";
}
public record UserDto(int Id, string FullName, string Email, DateTime CreatedAt);
public record AuthResponse(string Token, DateTime ExpiresAt, UserDto User);

// ---- catalog ----
public record CityDto(int Id, string NameAr, string NameEn, string DescriptionAr, string DescriptionEn, string Country,
                      string? ImageUrl, double Latitude, double Longitude, int PlacesCount);
public record PlaceDto(int Id, int CityId, string NameAr, string NameEn, string DescriptionAr, string DescriptionEn,
                       string Category, string? ImageUrl, string? AddressAr, string? AddressEn, double Latitude, double Longitude,
                       decimal? EntryFee, int AverageVisitDuration, string? OpeningHours, double? Rating);
/// <summary>Distance is straight-line (great-circle), NOT road distance.</summary>
public record NearbyPlaceDto(PlaceDto Place, double StraightLineDistanceKm);

// ---- trips ----
public class TripCreateRequest
{
    [Required(ErrorMessage = "REQUIRED"), StringLength(120, MinimumLength = 1, ErrorMessage = "TOO_LONG")] public string Name { get; set; } = "";
    [Range(1, int.MaxValue, ErrorMessage = "REQUIRED")] public int CityId { get; set; }
    public DateTime StartDate { get; set; }
    [Range(1, 30, ErrorMessage = "INVALID_DAYS")] public int NumberOfDays { get; set; } = 1;
    public List<int> PlaceIds { get; set; } = new();
}
public class TripUpdateRequest
{
    [Required(ErrorMessage = "REQUIRED"), StringLength(120, ErrorMessage = "TOO_LONG")] public string Name { get; set; } = "";
    public DateTime StartDate { get; set; }
    [Range(1, 30, ErrorMessage = "INVALID_DAYS")] public int NumberOfDays { get; set; } = 1;
    /// <summary>Optional manual order: must contain exactly the trip's current place ids.</summary>
    public List<int>? PlaceOrder { get; set; }
}
public class AddTripPlaceRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "REQUIRED")] public int PlaceId { get; set; }
    [Range(5, 1440, ErrorMessage = "INVALID_DURATION")] public int? PlannedVisitDuration { get; set; }
    [StringLength(500, ErrorMessage = "TOO_LONG")] public string? Notes { get; set; }
}
public record TripPlaceDto(int PlaceId, int VisitOrder, int PlannedVisitDuration, string? Notes, PlaceDto Place);
public record TripDto(int Id, int CityId, string Name, DateTime StartDate, int NumberOfDays, DateTime CreatedAt,
                      double? TotalDistanceKm, double? EstimatedTravelMinutes, int EstimatedVisitMinutes, decimal? EstimatedBudget,
                      List<TripPlaceDto> Places, RouteDto? LatestRoute);

// ---- routes ----
public class OptimizeRequest
{
    [Required(ErrorMessage = "REQUIRED"), MinLength(2, ErrorMessage = "MIN_TWO_PLACES"), MaxLength(25, ErrorMessage = "MAX_PLACES")]
    public List<int> PlaceIds { get; set; } = new();
    public int? StartPlaceId { get; set; }
    public int? TripId { get; set; }
}
public class CompareRequest
{
    [Required(ErrorMessage = "REQUIRED"), MinLength(2, ErrorMessage = "MIN_TWO_PLACES"), MaxLength(25, ErrorMessage = "MAX_PLACES")]
    public List<int> PlaceIds { get; set; } = new();
    public int? StartPlaceId { get; set; }
}
public record SegmentDto(int SequenceNumber, int FromPlaceId, int ToPlaceId, double DistanceKm, double DurationMinutes);
public record AlgorithmRunDto(string Name, List<int> PlaceIds, double DistanceKm, double DurationMinutes, int Iterations, int Improvements, double ElapsedMs);
public record ComparisonDto(AlgorithmRunDto Original, AlgorithmRunDto NearestNeighbor, AlgorithmRunDto TwoOpt,
                            double ImprovementOverNnPercent, double ImprovementOverOriginalPercent, bool IsEstimate, string Provider);
public record RouteDto(int? Id, int? TripId, string AlgorithmUsed, double TotalDistanceKm, double EstimatedDurationMinutes,
                       bool IsEstimate, string Provider, DateTime CreatedAt, List<int> PlaceIds, List<SegmentDto> Segments,
                       ComparisonDto? Comparison);

// ---- analytics ----
public record PerformancePointDto(int PlaceCount, double NearestNeighborKm, double TwoOptKm, double ImprovementPercent,
                                  double NearestNeighborMs, double TwoOptMs, int Iterations, int Improvements, int Repeats);
public record AlgorithmPerformanceDto(int CityId, bool IsEstimate, string Provider, int TimingRepeats, List<PerformancePointDto> Points);
