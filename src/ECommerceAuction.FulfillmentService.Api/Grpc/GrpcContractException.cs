using Grpc.Core;

namespace ECommerceAuction.FulfillmentService.Api.Grpc;

public sealed class GrpcContractException : Exception
{
    public GrpcContractException(
        StatusCode statusCode,
        string errorCode,
        string message)
        : base(message)
    {
        StatusCode = statusCode;
        ErrorCode = errorCode;
    }

    public StatusCode StatusCode { get; }

    public string ErrorCode { get; }
}