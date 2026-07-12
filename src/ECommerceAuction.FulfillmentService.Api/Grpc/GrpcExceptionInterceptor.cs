using System.Diagnostics;
using Grpc.Core;
using Grpc.Core.Interceptors;

namespace ECommerceAuction.FulfillmentService.Api.Grpc;

public sealed class GrpcExceptionInterceptor(
    ILogger<GrpcExceptionInterceptor> logger)
    : Interceptor
{
    public override async Task<TResponse>
        UnaryServerHandler<TRequest, TResponse>(
            TRequest request,
            ServerCallContext context,
            UnaryServerMethod<TRequest, TResponse> continuation)
    {
        try
        {
            return await continuation(
                request,
                context);
        }
        catch (GrpcContractException exception)
        {
            throw CreateRpcException(
                exception.StatusCode,
                exception.ErrorCode,
                exception.Message,
                context);
        }
        catch (ArgumentException exception)
        {
            throw CreateRpcException(
                StatusCode.InvalidArgument,
                FulfillmentGrpcErrorCodes.ValidationError,
                exception.Message,
                context);
        }
        catch (UnauthorizedAccessException)
        {
            throw CreateRpcException(
                StatusCode.Unauthenticated,
                FulfillmentGrpcErrorCodes.InternalUnauthorized,
                "The caller is not authenticated.",
                context);
        }
        catch (RpcException)
        {
            // RpcException đã được định dạng ở nơi khác.
            throw;
        }
        catch (Exception exception)
        {
            logger.LogError(
                exception,
                "Unhandled gRPC error. Method: {Method}",
                context.Method);

            throw CreateRpcException(
                StatusCode.Internal,
                FulfillmentGrpcErrorCodes
                    .FulfillmentUnavailable,
                "An internal fulfillment error occurred.",
                context);
        }
    }

    private static RpcException CreateRpcException(
        StatusCode statusCode,
        string errorCode,
        string message,
        ServerCallContext context)
    {
        string traceId =
            Activity.Current?.TraceId.ToString()
            ?? Guid.NewGuid().ToString("N");

        string correlationId =
            context.RequestHeaders
                .FirstOrDefault(header =>
                    string.Equals(
                        header.Key,
                        GrpcContractMetadata.CorrelationId,
                        StringComparison.OrdinalIgnoreCase))
                ?.Value
            ?? traceId;

        var trailers = new Metadata
        {
            {
                GrpcContractMetadata.ErrorCode,
                errorCode
            },
            {
                GrpcContractMetadata.TraceId,
                traceId
            },
            {
                GrpcContractMetadata.CorrelationId,
                correlationId
            }
        };

        return new RpcException(
            new Status(
                statusCode,
                message),
            trailers);
    }
}