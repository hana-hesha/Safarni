using Safarni.Core.Entities;

namespace Safarni.Infrastructure.Data;

/// <summary>
/// Brings an EXISTING database up to date with SeedData without deleting anything:
///  - adds seed cities/places that are missing (matched by English name, and by city for places);
///  - fills ImageUrl only where it is still empty (never overwrites a value you changed).
/// Safe to run on every start. Users, trips and routes are not touched.
/// </summary>
public static class SeedSync
{
    public static void Apply(SafarniDbContext db)
    {
        var cities = db.Cities.ToList();
        foreach (var sc in SeedData.Cities)
        {
            var existing = cities.FirstOrDefault(c => c.NameEn == sc.NameEn);
            if (existing == null)
            {
                var created = new City
                {
                    NameAr = sc.NameAr, NameEn = sc.NameEn, DescriptionAr = sc.DescriptionAr, DescriptionEn = sc.DescriptionEn,
                    Country = sc.Country, ImageUrl = sc.ImageUrl, Latitude = sc.Latitude, Longitude = sc.Longitude
                };
                db.Cities.Add(created);
                cities.Add(created);
            }
            else if (string.IsNullOrEmpty(existing.ImageUrl)) existing.ImageUrl = sc.ImageUrl;
        }
        db.SaveChanges();

        var cityIdByEnglishName = db.Cities.ToList().ToDictionary(c => c.NameEn, c => c.Id);
        var seedCityName = SeedData.Cities.ToDictionary(c => c.Id, c => c.NameEn);

        var places = db.Places.ToList();
        foreach (var sp in SeedData.Places)
        {
            int cityId = cityIdByEnglishName[seedCityName[sp.CityId]];
            var existing = places.FirstOrDefault(p => p.CityId == cityId && p.NameEn == sp.NameEn);
            if (existing == null)
            {
                var created = new Place
                {
                    CityId = cityId, NameAr = sp.NameAr, NameEn = sp.NameEn, DescriptionAr = sp.DescriptionAr, DescriptionEn = sp.DescriptionEn,
                    Category = sp.Category, ImageUrl = sp.ImageUrl, AddressAr = sp.AddressAr, AddressEn = sp.AddressEn,
                    Latitude = sp.Latitude, Longitude = sp.Longitude, EntryFee = sp.EntryFee,
                    AverageVisitDuration = sp.AverageVisitDuration, OpeningHours = sp.OpeningHours, Rating = sp.Rating
                };
                db.Places.Add(created);
                places.Add(created);
            }
            else if (string.IsNullOrEmpty(existing.ImageUrl)) existing.ImageUrl = sp.ImageUrl;
        }
        db.SaveChanges();
    }
}
