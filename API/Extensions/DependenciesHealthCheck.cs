using Infrastructure.Data;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using StackExchange.Redis;

namespace API.Extensions;

public class DependenciesHealthCheck(StoreContext db, IConnectionMultiplexer redis) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        if (!await db.Database.CanConnectAsync(cancellationToken)) return HealthCheckResult.Unhealthy("database unreachable");
        if (!redis.IsConnected) return HealthCheckResult.Unhealthy("redis unreachable");
        return HealthCheckResult.Healthy();
    }
}
