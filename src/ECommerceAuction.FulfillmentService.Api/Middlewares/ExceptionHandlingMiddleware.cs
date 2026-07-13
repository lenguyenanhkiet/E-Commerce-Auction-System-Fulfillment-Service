using System.Text.Json;
using ECommerceAuction.FulfillmentService.Api.Contracts;
using ECommerceAuction.FulfillmentService.Api.Exceptions;
using ECommerceAuction.FulfillmentService.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAuction.FulfillmentService.Api.Middlewares;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(
        HttpContext context,
        CorrelationContext correlationContext)
    {
        try
        {
            await _next(context);
        }
        catch (FulfillmentApiException exception)
        {
            await WriteProblemDetailsAsync(
                context,
                correlationContext,
                exception.StatusCode,
                exception.ErrorCode,
                exception.Message,
                exception);
        }
        catch (BadHttpRequestException exception)
        {
            await WriteProblemDetailsAsync(
                context,
                correlationContext,
                StatusCodes.Status400BadRequest,
                FulfillmentErrorCodes.ValidationError,
                exception.Message,
                exception);
        }
        catch (UnauthorizedAccessException exception)
        {
            await WriteProblemDetailsAsync(
                context,
                correlationContext,
                StatusCodes.Status401Unauthorized,
                FulfillmentErrorCodes.Unauthorized,
                "The request is not authenticated.",
                exception);
        }
        catch (Exception exception)
        {
            await WriteProblemDetailsAsync(
                context,
                correlationContext,
                StatusCodes.Status500InternalServerError,
                FulfillmentErrorCodes.InternalError,
                "An unexpected error occurred.",
                exception);
        }
    }

    private async Task WriteProblemDetailsAsync(
        HttpContext context,
        CorrelationContext correlationContext,
        int statusCode,
        string errorCode,
        string detail,
        Exception exception)
    {
        if (context.Response.HasStarted)
        {
            _logger.LogError(
                exception,
                "Exception occurred after the response started. CorrelationId={CorrelationId}",
                correlationContext.CorrelationId);

            return;
        }

        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(
                exception,
                "Fulfillment request failed. ErrorCode={ErrorCode}, CorrelationId={CorrelationId}",
                errorCode,
                correlationContext.CorrelationId);
        }
        else
        {
            _logger.LogWarning(
                exception,
                "Fulfillment request was rejected. ErrorCode={ErrorCode}, CorrelationId={CorrelationId}",
                errorCode,
                correlationContext.CorrelationId);
        }

        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json";

        var problemDetails = new ProblemDetails
        {
            Title = GetTitle(statusCode),
            Status = statusCode,
            Detail = detail,
            Instance = context.Request.Path
        };

        problemDetails.Extensions["errorCode"] = errorCode;
        problemDetails.Extensions["traceId"] = context.TraceIdentifier;
        problemDetails.Extensions["correlationId"] = correlationContext.CorrelationId;

        await context.Response.WriteAsync(
            JsonSerializer.Serialize(
                problemDetails,
                new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                }));
    }

    private static string GetTitle(int statusCode) =>
        statusCode switch
        {
            StatusCodes.Status400BadRequest => "Bad Request",
            StatusCodes.Status401Unauthorized => "Unauthorized",
            StatusCodes.Status403Forbidden => "Forbidden",
            StatusCodes.Status404NotFound => "Not Found",
            StatusCodes.Status409Conflict => "Conflict",
            StatusCodes.Status501NotImplemented => "Not Implemented",
            _ => "Server Error"
        };
}
