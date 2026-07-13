using ECommerceAuction.FulfillmentService.Api.Extensions;
using ECommerceAuction.FulfillmentService.Api.Grpc;
using ECommerceAuction.FulfillmentService.Api.GrpcServices;
using ECommerceAuction.FulfillmentService.Api.Health;
using ECommerceAuction.FulfillmentService.Api.Middlewares;
using ECommerceAuction.FulfillmentService.Api.Services;
using ECommerceAuction.FulfillmentService.Infrastructure;
using ECommerceAuction.FulfillmentService.Persistence;
using ECommerceAuction.FulfillmentService.Application;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<CorrelationContext>();
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
builder.Services.AddSingleton<
    GrpcExceptionInterceptor>();
builder.Services.AddGrpc(options =>
{
    options.EnableDetailedErrors =
        builder.Environment.IsDevelopment();

    options.Interceptors.Add<
        GrpcExceptionInterceptor>();
});

builder.Services
    .AddApplication()
    .AddFulfillmentSecurity(builder.Configuration)
    .AddFulfillmentPersistence(builder.Configuration)
    .AddFulfillmentInfrastructure(builder.Configuration);

builder.Services.AddHealthChecks()
    .AddCheck(
        "self",
        () => HealthCheckResult.Healthy("Fulfillment API is running."),
        tags: new[] { "live" })
    .AddCheck<FulfillmentDbHealthCheck>(
        "database",
        tags: new[] { "ready" });

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<CorrelationMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/health/live", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("live")
});
app.MapHealthChecks("/health/ready", new HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready")
});
app.MapGrpcService<InternalHealthGrpcService>();

if (app.Configuration.GetValue<bool>(
        "Contracts:EnableGrpcStub"))
{
    app.MapGrpcService<
        ContractStubFulfillmentCommerceGrpcService>();

    app.MapGrpcService<
        ContractStubFulfillmentAuctionGrpcService>();
}

app.MapGet("/", () => Results.Ok(new
{
    service = "fulfillment-service",
    transport = new { publicApi = "REST", internalSync = "gRPC", async = "RabbitMQ+OutboxInbox" }
}));

app.Run();
