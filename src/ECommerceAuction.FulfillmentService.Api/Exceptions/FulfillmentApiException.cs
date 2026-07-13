namespace ECommerceAuction.FulfillmentService.Api.Exceptions;

public sealed class FulfillmentApiException : Exception
{
    public FulfillmentApiException(
        int statusCode,
        string errorCode,
        string message)
        : base(message)
    {
        StatusCode = statusCode;
        ErrorCode = errorCode;
    }

    public int StatusCode { get; }

    public string ErrorCode { get; }
}

