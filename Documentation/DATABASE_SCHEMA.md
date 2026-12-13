# Database Schema (SQL Server, EF Core)

| Table | Columns (key ones) | Relationships / constraints |
|---|---|---|
| Users | Id, FullName(100), Email(256, **unique**), PasswordHash(512), CreatedAt | 1—N Trips (cascade) |
| Cities | Id, NameAr, NameEn, DescriptionAr, DescriptionEn, Country, ImageUrl?, Latitude, Longitude | 1—N Places (cascade) |
| Places | Id, CityId, NameAr, NameEn, DescriptionAr, DescriptionEn, Category, ImageUrl?, AddressAr?, AddressEn?, Latitude, Longitude, EntryFee? (decimal 10,2), AverageVisitDuration (min), OpeningHours?, Rating? | FK CityId; indexes on CityId, Category |
| Trips | Id, UserId, CityId, Name, StartDate, NumberOfDays, CreatedAt, TotalDistance? (km), EstimatedTravelTime? (min), EstimatedVisitTime (min), EstimatedBudget? | FK User (cascade), City (restrict); index UserId |
| TripPlaces | Id, TripId, PlaceId, VisitOrder, PlannedVisitDuration, Notes? | FK Trip (cascade), Place (restrict); **unique (TripId, PlaceId)** |
| Routes | Id, TripId, AlgorithmUsed, TotalDistance (km), EstimatedDuration (min), IsEstimate, Provider, CreatedAt | FK Trip (cascade) |
| RouteSegments | Id, RouteId, FromPlaceId, ToPlaceId, Distance (km), EstimatedDuration (min), SequenceNumber | FK Route (cascade), Places (restrict) |

Additions to the original spec: `Routes.IsEstimate`, `Routes.Provider` (so estimates are never presented as road data); trip totals are nullable (unknown until a route exists).

## Bilingual content
Separate `...Ar` / `...En` columns. The API returns both; the frontend picks one with `I18n.pick(obj, "name")`.

## Seed data (SAMPLE)
2 cities (Cairo, Alexandria) and 18 places (10 + 8). Only names, categories and **approximate** coordinates of well-known landmarks, plus sample visit-duration defaults. **Rating, EntryFee, OpeningHours, addresses and images are NULL on purpose** until verified from an official source. Verify coordinates before relying on them.

## Migrations
No migration files are included (they must be generated with the SDK). Until you create one, the API calls `EnsureCreated()` on startup (see SETUP_GUIDE.md). Once migrations exist, it uses `Migrate()`.
