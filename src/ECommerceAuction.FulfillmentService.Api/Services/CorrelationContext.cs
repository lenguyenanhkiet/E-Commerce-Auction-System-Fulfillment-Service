namespace ECommerceAuction.FulfillmentService.Api.Services;

public sealed class CorrelationContext
{
    public const string HeaderName = "X-Correlation-Id";

    public string CorrelationId { get; internal set; } = string.Empty;
}

