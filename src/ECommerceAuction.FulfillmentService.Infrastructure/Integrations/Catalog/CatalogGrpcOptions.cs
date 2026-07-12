namespace ECommerceAuction.FulfillmentService
    .Infrastructure.Integrations.Catalog;

public sealed class CatalogGrpcOptions
{
    public const string SectionName =
        "Dependencies:CatalogGrpc";

    public string Address { get; init; } =
        "http://localhost:6102";

    public int TimeoutMilliseconds { get; init; } =
        3000;

    public int MaximumSnapshotAgeSeconds { get; init; } =
        300;
}