using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace ECommerceAuction.FulfillmentService.Persistence.Context;

public sealed class FulfillmentDbContextFactory
    : IDesignTimeDbContextFactory<FulfillmentDbContext>
{
    public FulfillmentDbContext CreateDbContext(string[] args)
    {
        string apiDirectory = ResolveApiDirectory();

        IConfiguration configuration = new ConfigurationBuilder()
            .SetBasePath(apiDirectory)
            .AddJsonFile(
                "appsettings.json",
                optional: false,
                reloadOnChange: false)
            .AddJsonFile(
                "appsettings.Development.json",
                optional: true,
                reloadOnChange: false)
            .AddEnvironmentVariables()
            .Build();

        string connectionString =
            configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "ConnectionStrings:DefaultConnection is required.");

        var optionsBuilder =
            new DbContextOptionsBuilder<FulfillmentDbContext>();

        optionsBuilder.UseSqlServer(
            connectionString,
            sqlOptions =>
            {
                sqlOptions.MigrationsAssembly(
                    typeof(FulfillmentDbContext).Assembly.FullName);

                sqlOptions.MigrationsHistoryTable(
                    "__EFMigrationsHistory",
                    FulfillmentDbContext.Schema);

                sqlOptions.EnableRetryOnFailure(
                    maxRetryCount: 3);
            });

        return new FulfillmentDbContext(optionsBuilder.Options);
    }

    private static string ResolveApiDirectory()
    {
        string currentDirectory = Directory.GetCurrentDirectory();

        // Trường hợp chạy lệnh từ thư mục gốc fulfillment-service.
        string pathFromSolutionRoot = Path.Combine(
            currentDirectory,
            "src",
            "ECommerceAuction.FulfillmentService.Api");

        if (Directory.Exists(pathFromSolutionRoot))
        {
            return pathFromSolutionRoot;
        }

        // Trường hợp chạy lệnh từ project Persistence.
        string pathFromPersistenceProject = Path.GetFullPath(
            Path.Combine(
                currentDirectory,
                "..",
                "ECommerceAuction.FulfillmentService.Api"));

        if (Directory.Exists(pathFromPersistenceProject))
        {
            return pathFromPersistenceProject;
        }

        throw new DirectoryNotFoundException(
            "Could not locate ECommerceAuction.FulfillmentService.Api.");
    }
}