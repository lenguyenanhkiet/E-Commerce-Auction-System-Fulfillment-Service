using ECommerceAuction.FulfillmentService.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace ECommerceAuction.FulfillmentService.Api.Health;

public sealed class FulfillmentDbHealthCheck : IHealthCheck
{
    private readonly FulfillmentDbContext _dbContext;

    public FulfillmentDbHealthCheck(FulfillmentDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        bool canConnect = await _dbContext.Database.CanConnectAsync(cancellationToken);

        return canConnect
            ? HealthCheckResult.Healthy("Fulfillment database is reachable.")
            : HealthCheckResult.Unhealthy("Fulfillment database is not reachable.");
    }
}
