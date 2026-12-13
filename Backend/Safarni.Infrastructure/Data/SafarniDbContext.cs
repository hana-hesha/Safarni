using Microsoft.EntityFrameworkCore;
using Safarni.Core.Entities;

namespace Safarni.Infrastructure.Data;

public class SafarniDbContext : DbContext
{
    public SafarniDbContext(DbContextOptions<SafarniDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<Place> Places => Set<Place>();
    public DbSet<Trip> Trips => Set<Trip>();
    public DbSet<TripPlace> TripPlaces => Set<TripPlace>();
    public DbSet<Route> Routes => Set<Route>();
    public DbSet<RouteSegment> RouteSegments => Set<RouteSegment>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>(e =>
        {
            e.Property(x => x.FullName).HasMaxLength(100).IsRequired();
            e.Property(x => x.Email).HasMaxLength(256).IsRequired();
            e.Property(x => x.PasswordHash).HasMaxLength(512).IsRequired();
            e.HasIndex(x => x.Email).IsUnique();
        });

        b.Entity<City>(e =>
        {
            e.Property(x => x.NameAr).HasMaxLength(100).IsRequired();
            e.Property(x => x.NameEn).HasMaxLength(100).IsRequired();
            e.Property(x => x.DescriptionAr).HasMaxLength(2000);
            e.Property(x => x.DescriptionEn).HasMaxLength(2000);
            e.Property(x => x.Country).HasMaxLength(100).IsRequired();
            e.Property(x => x.ImageUrl).HasMaxLength(500);
            e.HasData(SeedData.Cities);
        });

        b.Entity<Place>(e =>
        {
            e.Property(x => x.NameAr).HasMaxLength(150).IsRequired();
            e.Property(x => x.NameEn).HasMaxLength(150).IsRequired();
            e.Property(x => x.DescriptionAr).HasMaxLength(4000);
            e.Property(x => x.DescriptionEn).HasMaxLength(4000);
            e.Property(x => x.Category).HasMaxLength(50).IsRequired();
            e.Property(x => x.ImageUrl).HasMaxLength(500);
            e.Property(x => x.AddressAr).HasMaxLength(300);
            e.Property(x => x.AddressEn).HasMaxLength(300);
            e.Property(x => x.OpeningHours).HasMaxLength(300);
            e.Property(x => x.EntryFee).HasPrecision(10, 2);
            e.HasOne(x => x.City).WithMany(c => c.Places).HasForeignKey(x => x.CityId).OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(x => x.CityId);
            e.HasIndex(x => x.Category);
            e.HasData(SeedData.Places);
        });

        b.Entity<Trip>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(120).IsRequired();
            e.Property(x => x.EstimatedBudget).HasPrecision(12, 2);
            e.HasOne(x => x.User).WithMany(u => u.Trips).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.City).WithMany().HasForeignKey(x => x.CityId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => x.UserId);
        });

        b.Entity<TripPlace>(e =>
        {
            e.Property(x => x.Notes).HasMaxLength(500);
            e.HasOne(x => x.Trip).WithMany(t => t.TripPlaces).HasForeignKey(x => x.TripId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Place).WithMany().HasForeignKey(x => x.PlaceId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => new { x.TripId, x.PlaceId }).IsUnique();
        });

        b.Entity<Route>(e =>
        {
            e.Property(x => x.AlgorithmUsed).HasMaxLength(100).IsRequired();
            e.Property(x => x.Provider).HasMaxLength(100).IsRequired();
            e.HasOne(x => x.Trip).WithMany(t => t.Routes).HasForeignKey(x => x.TripId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<RouteSegment>(e =>
        {
            e.HasOne(x => x.Route).WithMany(r => r.Segments).HasForeignKey(x => x.RouteId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne<Place>().WithMany().HasForeignKey(x => x.FromPlaceId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne<Place>().WithMany().HasForeignKey(x => x.ToPlaceId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
