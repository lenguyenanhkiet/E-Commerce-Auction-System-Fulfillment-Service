using ECommerceAuction.FulfillmentService.Application.Abstractions.Messaging;
using ECommerceAuction.FulfillmentService.Application.Abstractions.Security;
using ECommerceAuction.FulfillmentService.Application.Integration.Catalog;
using ECommerceAuction.FulfillmentService
    .Infrastructure.Integrations.Catalog;
using ECommerceAuction.FulfillmentService
    .Infrastructure.Integrations.Catalog.Grpc;
using ECommerceAuction.FulfillmentService.Infrastructure.Messaging;
using ECommerceAuction.FulfillmentService.Infrastructure.Options;
using ECommerceAuction.FulfillmentService.Infrastructure.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;

namespace ECommerceAuction.FulfillmentService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddFulfillmentInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSingleton(TimeProvider.System);

        services
            .AddOptions<InventoryOptions>()
            .Bind(configuration.GetSection(InventoryOptions.SectionName))
            .Validate(
                options =>
                    options.MaximumReservationQuantityPerLine is >= 1 and <= 10_000 &&
                    options.MaximumReservationLines is >= 1 and <= 100,
                "Fulfillment inventory options are outside the supported range.")
            .ValidateOnStart();

        services
            .AddOptions<ReservationOptions>()
            .Bind(configuration.GetSection(ReservationOptions.SectionName))
            .Validate(
                options =>
                    options.DefaultExpirationMinutes is >= 1 and <= 1440 &&
                    options.MaximumExtendCount is >= 1 and <= 100 &&
                    options.MaximumExpirationMinutes is >= 1 and <= 2880,
                "Fulfillment reservation options are outside the supported range.")
            .ValidateOnStart();

        services
            .AddOptions<ShippingOptions>()
            .Bind(configuration.GetSection(ShippingOptions.SectionName))
            .Validate(
                options =>
                    options.MaximumShipmentItems is >= 1 and <= 100 &&
                    options.ShippingQuoteTtlMinutes is >= 1 and <= 1440 &&
                    !string.IsNullOrWhiteSpace(options.DefaultCurrencyCode),
                "Fulfillment shipping options are invalid.")
            .ValidateOnStart();

        services
            .AddOptions<CarrierOptions>()
            .Bind(configuration.GetSection(CarrierOptions.SectionName))
            .Validate(
                options => options.CallbackReplayWindowMinutes is >= 1 and <= 300,
                "Fulfillment carrier options are outside the supported range.")
            .ValidateOnStart();

        services
            .AddOptions<MessagingOptions>()
            .Bind(configuration.GetSection(MessagingOptions.SectionName))
            .Validate(
                options => options.InboxMaximumRetryCount is >= 1 and <= 1000,
                "Fulfillment messaging options are outside the supported range.")
            .ValidateOnStart();

        services.AddSingleton<
            ICanonicalPayloadHasher,
            CanonicalPayloadHasher>();

        services.Configure<ServiceTokenOptions>(
            configuration.GetSection(
                ServiceTokenOptions.SectionName));

        services.AddHttpClient<
            ClientCredentialsServiceTokenProvider>();

        services.AddSingleton<IServiceTokenProvider>(
            serviceProvider =>
                serviceProvider.GetRequiredService<
                    ClientCredentialsServiceTokenProvider>());

        services.AddTransient<CatalogServiceTokenHandler>();

        services
    .AddOptions<CatalogGrpcOptions>()
    .Bind(
        configuration.GetSection(
            CatalogGrpcOptions.SectionName))
    .Validate(
        options =>
            Uri.TryCreate(
                options.Address,
                UriKind.Absolute,
                out _),
        "Dependencies:CatalogGrpc:Address must be a valid absolute URI.")
    .Validate(
        options =>
            options.TimeoutMilliseconds is > 0 and <= 30000,
        "Catalog gRPC timeout must be between 1 and 30000 milliseconds.")
    .Validate(
        options =>
            options.MaximumSnapshotAgeSeconds
                is > 0 and <= 3600,
        "Catalog snapshot maximum age must be between 1 and 3600 seconds.")
    .ValidateOnStart();

        CatalogGrpcOptions catalogOptions =
            configuration
                .GetSection(CatalogGrpcOptions.SectionName)
                .Get<CatalogGrpcOptions>()
            ?? new CatalogGrpcOptions();

        bool useFakeCatalog =
            configuration.GetValue<bool>(
                "Dependencies:CatalogGrpc:UseFake");

        if (useFakeCatalog)
        {
            services.AddSingleton<
                FakeCatalogFulfillmentClient>();

            services.AddSingleton<ICatalogFulfillmentClient>(
                serviceProvider =>
                    serviceProvider.GetRequiredService<
                        FakeCatalogFulfillmentClient>());
        }
        else
        {
            services
                .AddGrpcClient<
                    CatalogFulfillmentService
                        .CatalogFulfillmentServiceClient>(
                    options =>
                    {
                        options.Address =
                            new Uri(catalogOptions.Address);
                    })
                .AddHttpMessageHandler<
                    CatalogServiceTokenHandler>();

            services.AddScoped<
                ICatalogFulfillmentClient,
                GrpcCatalogFulfillmentClient>();
        }

        services.Configure<OutboxPublisherOptions>(
            configuration.GetSection(
                OutboxPublisherOptions.SectionName));

        bool useDevelopmentPublisher =
            configuration.GetValue<bool>(
                "Messaging:UseDevelopmentPublisher");

        if (useDevelopmentPublisher)
        {
            services.TryAddScoped<
                IIntegrationEventPublisher,
                DevelopmentIntegrationEventPublisher>();

            services.AddHostedService<OutboxPublisherWorker>();
        }

        return services;
    }
}
