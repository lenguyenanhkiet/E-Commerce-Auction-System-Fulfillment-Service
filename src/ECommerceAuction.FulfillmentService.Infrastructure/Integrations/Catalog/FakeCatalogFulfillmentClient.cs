using System.Collections.Concurrent;
using ECommerceAuction.FulfillmentService.Application.Integration.Catalog;

namespace ECommerceAuction.FulfillmentService
    .Infrastructure.Integrations.Catalog;

public sealed class FakeCatalogFulfillmentClient
    : ICatalogFulfillmentClient
{
    private readonly ConcurrentDictionary<
        Guid,
        CatalogFulfillmentSnapshot> _snapshots = new();

    public void Seed(CatalogFulfillmentSnapshot snapshot)
    {
        _snapshots[snapshot.RequestedSkuId] = snapshot;
    }

    public Task<CatalogFulfillmentSnapshot> GetSkuAsync(
        Guid skuId,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        CatalogFulfillmentSnapshot result =
            _snapshots.TryGetValue(skuId, out var snapshot)
                ? snapshot
                : Missing(skuId);

        return Task.FromResult(result);
    }

    public Task<IReadOnlyList<CatalogFulfillmentSnapshot>> GetSkusAsync(
        Guid requestId,
        IReadOnlyCollection<Guid> skuIds,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (skuIds.Count is < 1 or > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(skuIds));
        }

        if (skuIds.Distinct().Count() != skuIds.Count)
        {
            throw new ArgumentException(
                "Duplicate SKU IDs are not allowed.",
                nameof(skuIds));
        }

        IReadOnlyList<CatalogFulfillmentSnapshot> result =
            skuIds
                .Select(skuId =>
                    _snapshots.TryGetValue(skuId, out var snapshot)
                        ? snapshot
                        : Missing(skuId))
                .ToArray();

        return Task.FromResult(result);
    }

    private static CatalogFulfillmentSnapshot Missing(
        Guid skuId)
    {
        return new CatalogFulfillmentSnapshot(
            Found: false,
            RequestedSkuId: skuId,
            ProductId: null,
            SkuId: null,
            SellerId: null,
            ProductStatus: null,
            SkuStatus: null,
            SalesChannel: null,
            IsFulfillmentEligible: false,
            CatalogVersion: 0,
            UpdatedAtUtc: DateTime.UnixEpoch,
            Issues:
            [
                new CatalogSnapshotIssue(
                    "SKU_NOT_FOUND",
                    "SKU does not exist or was deleted.")
            ]);
    }
}