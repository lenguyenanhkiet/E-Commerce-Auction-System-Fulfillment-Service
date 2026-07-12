using ECommerceAuction.FulfillmentService.Api.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAuction.FulfillmentService.Api.Controllers;

[ApiController]
[Route("api/health")]
public sealed class HealthCheckController : ControllerBase
{
    [HttpGet]
    public Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var response = new
        {
            status = "Healthy",
            service = "ECommerceAuction.FulfillmentService.Api",
            timestampUtc = DateTime.UtcNow,
            liveEndpoint = "/health/live",
            readyEndpoint = "/health/ready"
        };

        return Task.FromResult<IActionResult>(Ok(ApiResponse<object>.Ok(response)));
    }
}
