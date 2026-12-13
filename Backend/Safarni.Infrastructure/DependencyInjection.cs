using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Safarni.Core.Interfaces;
using Safarni.Core.Services;
using Safarni.Infrastructure.Data;
using Safarni.Infrastructure.Routing;
using Safarni.Infrastructure.Security;
using Safarni.Infrastructure.Services;

namespace Safarni.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<SafarniDbContext>(o => o.UseSqlServer(config.GetConnectionString("DefaultConnection")));

        services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();
        services.AddSingleton<IRouteOptimizationService, RouteOptimizationService>();

        string baseUrl = config["Routing:OsrmBaseUrl"] ?? "https://router.project-osrm.org";
        bool useOsrm = !string.Equals(config["Routing:Provider"], "Estimate", StringComparison.OrdinalIgnoreCase);
        double kmh = double.TryParse(config["Routing:EstimateSpeedKmh"], System.Globalization.NumberStyles.Float,
                                     System.Globalization.CultureInfo.InvariantCulture, out var s) ? s : 30;

        services.AddHttpClient("osrm", c =>
        {
            c.Timeout = TimeSpan.FromSeconds(10);
            c.DefaultRequestHeaders.UserAgent.ParseAdd("Safarni-University-Project/1.0");
        });

        services.AddScoped<IRoutingProvider>(sp =>
        {
            var estimate = new EstimateRoutingProvider(kmh);
            if (!useOsrm) return estimate;
            var http = sp.GetRequiredService<IHttpClientFactory>().CreateClient("osrm");
            var osrm = new OsrmRoutingProvider(http, baseUrl);
            return new FallbackRoutingProvider(osrm, estimate, sp.GetRequiredService<ILoggerFactory>().CreateLogger<FallbackRoutingProvider>());
        });

        services.AddScoped<RoutePlanner>();
        return services;
    }
}
