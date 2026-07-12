using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using ECommerceAuction.FulfillmentService
    .Application.Abstractions.Messaging;
using ECommerceAuction.FulfillmentService
    .Application.Messaging;

namespace ECommerceAuction.FulfillmentService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddMediatR(configuration =>
        {
            configuration.RegisterServicesFromAssembly(assembly);
        });

        services.AddValidatorsFromAssembly(assembly);
        services.AddSingleton<
    IIdempotencyEvaluator,
    IdempotencyEvaluator>();

        return services;
    }
}

