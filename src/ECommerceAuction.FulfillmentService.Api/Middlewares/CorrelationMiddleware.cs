using ECommerceAuction.FulfillmentService.Api.Services;

namespace ECommerceAuction.FulfillmentService.Api.Middlewares;

public sealed class CorrelationMiddleware
{
    private readonly RequestDelegate _next;

    public CorrelationMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context,
        CorrelationContext correlationContext)
    {
        string correlationId = context.Request.Headers.TryGetValue(
                CorrelationContext.HeaderName,
                out var headerValue)
            && !string.IsNullOrWhiteSpace(headerValue.ToString())
                ? headerValue.ToString()
                : context.TraceIdentifier;

        correlationContext.CorrelationId = correlationId;
        context.Response.Headers[CorrelationContext.HeaderName] = correlationId;

        await _next(context);
    }
}

