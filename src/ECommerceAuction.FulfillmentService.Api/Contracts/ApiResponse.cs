namespace ECommerceAuction.FulfillmentService.Api.Contracts;

public sealed record ApiResponse<T>(
    bool Success,
    T? Data,
    string? Message,
    string? ErrorCode,
    string? CorrelationId)
{
    public static ApiResponse<T> Ok(
        T data,
        string? message = null,
        string? correlationId = null) =>
        new(true, data, message, null, correlationId);

    public static ApiResponse<T> Fail(
        string message,
        string errorCode,
        string? correlationId = null) =>
        new(false, default, message, errorCode, correlationId);
}

