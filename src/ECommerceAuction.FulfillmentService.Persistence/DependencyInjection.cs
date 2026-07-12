using ECommerceAuction.FulfillmentService.Application.Abstractions.Messaging;
using ECommerceAuction.FulfillmentService.Persistence.Context;
using ECommerceAuction.FulfillmentService.Persistence.Messaging;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ECommerceAuction.FulfillmentService.Application.Abstractions.Persistence;

namespace ECommerceAuction.FulfillmentService.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddFulfillmentPersistence(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        string connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "ConnectionStrings:DefaultConnection is missing.");

        services.AddDbContext<FulfillmentDbContext>(options =>
            options.UseSqlServer(connectionString, sql =>
            {
                sql.MigrationsAssembly(typeof(FulfillmentDbContext).Assembly.FullName);
                sql.MigrationsHistoryTable("__EFMigrationsHistory", FulfillmentDbContext.Schema);
                sql.EnableRetryOnFailure(maxRetryCount: 3);
            }));

        services.AddScoped<IOutboxWriter, EfOutboxWriter>();
        services.AddScoped<IOutboxRepository, EfOutboxRepository>();
        services.AddScoped<IInboxStore, EfInboxStore>();
        services.AddScoped<IUnitOfWork>(serviceProvider =>
    serviceProvider.GetRequiredService<FulfillmentDbContext>());
        return services;
    }
}
