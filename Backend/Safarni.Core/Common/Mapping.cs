using Safarni.Core.Dtos;
using Safarni.Core.Entities;

namespace Safarni.Core.Common;

public static class Mapping
{
    public static PlaceDto ToDto(this Place p) => new(p.Id, p.CityId, p.NameAr, p.NameEn, p.DescriptionAr, p.DescriptionEn,
        p.Category, p.ImageUrl, p.AddressAr, p.AddressEn, p.Latitude, p.Longitude, p.EntryFee, p.AverageVisitDuration,
        p.OpeningHours, p.Rating);

    public static CityDto ToDto(this City c, int placesCount) => new(c.Id, c.NameAr, c.NameEn, c.DescriptionAr, c.DescriptionEn,
        c.Country, c.ImageUrl, c.Latitude, c.Longitude, placesCount);

    public static UserDto ToDto(this User u) => new(u.Id, u.FullName, u.Email, u.CreatedAt);
}
