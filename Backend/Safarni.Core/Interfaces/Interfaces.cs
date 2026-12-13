using Safarni.Core.Entities;
using Safarni.Core.Routing;
using Safarni.Core.Services;

namespace Safarni.Core.Interfaces;

public interface IRoutingProvider
{
    Task<RoutingMatrix> GetMatrixAsync(IReadOnlyList<GeoPoint> points, CancellationToken ct = default);
}

public interface IRouteOptimizationService
{
    OptimizationReport Analyze(RoutingMatrix matrix, int startIndex, IReadOnlyList<int> originalOrder, int maxIterations = 1000);
}

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string hash);
}

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) Create(User user);
}
