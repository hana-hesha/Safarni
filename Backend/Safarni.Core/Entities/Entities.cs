namespace Safarni.Core.Entities;

public class User
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public ICollection<Trip> Trips { get; set; } = new List<Trip>();
}

public class City
{
    public int Id { get; set; }
    public string NameAr { get; set; } = "";
    public string NameEn { get; set; } = "";
    public string DescriptionAr { get; set; } = "";
    public string DescriptionEn { get; set; } = "";
    public string Country { get; set; } = "";
    public string? ImageUrl { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public ICollection<Place> Places { get; set; } = new List<Place>();
}

public class Place
{
    public int Id { get; set; }
    public int CityId { get; set; }
    public City? City { get; set; }
    public string NameAr { get; set; } = "";
    public string NameEn { get; set; } = "";
    public string DescriptionAr { get; set; } = "";
    public string DescriptionEn { get; set; } = "";
    public string Category { get; set; } = "";
    public string? ImageUrl { get; set; }
    public string? AddressAr { get; set; }
    public string? AddressEn { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    /// <summary>EGP. Null = not verified yet.</summary>
    public decimal? EntryFee { get; set; }
    /// <summary>Minutes. Seed values are sample planning defaults, editable.</summary>
    public int AverageVisitDuration { get; set; }
    public string? OpeningHours { get; set; }
    /// <summary>Null = no verified rating.</summary>
    public double? Rating { get; set; }
}

public class Trip
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public int CityId { get; set; }
    public City? City { get; set; }
    public string Name { get; set; } = "";
    public DateTime StartDate { get; set; }
    public int NumberOfDays { get; set; }
    public DateTime CreatedAt { get; set; }
    /// <summary>km. Null until a route has been computed for the current set/order of places.</summary>
    public double? TotalDistance { get; set; }
    /// <summary>minutes</summary>
    public double? EstimatedTravelTime { get; set; }
    /// <summary>minutes (sum of planned visit durations)</summary>
    public int EstimatedVisitTime { get; set; }
    /// <summary>EGP, sum of KNOWN entry fees only. Null when no fee is known.</summary>
    public decimal? EstimatedBudget { get; set; }
    public ICollection<TripPlace> TripPlaces { get; set; } = new List<TripPlace>();
    public ICollection<Route> Routes { get; set; } = new List<Route>();
}

public class TripPlace
{
    public int Id { get; set; }
    public int TripId { get; set; }
    public Trip? Trip { get; set; }
    public int PlaceId { get; set; }
    public Place? Place { get; set; }
    public int VisitOrder { get; set; }
    public int PlannedVisitDuration { get; set; }
    public string? Notes { get; set; }
}

public class Route
{
    public int Id { get; set; }
    public int TripId { get; set; }
    public Trip? Trip { get; set; }
    public string AlgorithmUsed { get; set; } = "";
    public double TotalDistance { get; set; }       // km
    public double EstimatedDuration { get; set; }   // minutes
    public bool IsEstimate { get; set; }
    public string Provider { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public ICollection<RouteSegment> Segments { get; set; } = new List<RouteSegment>();
}

public class RouteSegment
{
    public int Id { get; set; }
    public int RouteId { get; set; }
    public Route? Route { get; set; }
    public int FromPlaceId { get; set; }
    public int ToPlaceId { get; set; }
    public double Distance { get; set; }            // km
    public double EstimatedDuration { get; set; }   // minutes
    public int SequenceNumber { get; set; }
}
