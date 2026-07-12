using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceAuction.FulfillmentService.Application.Integration.Catalog
{
    public sealed record CatalogSnapshotIssue(string Code, string Message);

    public sealed record CatalogFulfillmentSnapshot(
        bool Found,
        Guid RequestedSkuId,
        Guid? ProductId,
        Guid? SkuId,
        Guid? SellerId,
        string? ProductStatus,
        string? SkuStatus,
        string? SalesChannel,
        bool IsFulfillmentEligible,
        long CatalogVersion,
        DateTime UpdatedAtUtc,
        IReadOnlyList<CatalogSnapshotIssue> Issues)
    {
        public void EnsureUsableForWrite(
    Guid expectedSellerId,
    DateTime utcNow,
    TimeSpan maximumAge)
        {
            if (maximumAge <= TimeSpan.Zero)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(maximumAge));
            }

            if (!Found || SkuId is null)
            {
                throw new CatalogFulfillmentDependencyException(
                    "SKU_NOT_FOUND",
                    RequestedSkuId);
            }

            if (SellerId != expectedSellerId)
            {
                throw new CatalogFulfillmentDependencyException(
                    "SKU_OWNERSHIP_MISMATCH",
                    RequestedSkuId);
            }

            if (!IsFulfillmentEligible)
            {
                throw new CatalogFulfillmentDependencyException(
                    "SKU_NOT_FULFILLABLE",
                    RequestedSkuId);
            }

            DateTime currentUtc =
                utcNow.Kind == DateTimeKind.Utc
                    ? utcNow
                    : utcNow.ToUniversalTime();

            DateTime oldestAcceptedUtc =
                currentUtc.Subtract(maximumAge);

            if (CatalogVersion < 1 ||
                UpdatedAtUtc <= DateTime.UnixEpoch ||
                UpdatedAtUtc < oldestAcceptedUtc)
            {
                throw new CatalogFulfillmentDependencyException(
                    "CATALOG_SNAPSHOT_STALE",
                    RequestedSkuId);
            }
        }
    }

    public sealed class CatalogFulfillmentDependencyException(
        string code,
        Guid skuId,
        Exception? innerException = null)
        : Exception($"Catalog fulfillment validation failed for SKU {skuId}: {code}.", innerException)
    {
        public string Code { get; } = code;
        public Guid SkuId { get; } = skuId;
    }

    public interface ICatalogFulfillmentClient
    {
        Task<CatalogFulfillmentSnapshot> GetSkuAsync(
            Guid skuId,
            CancellationToken cancellationToken);

        Task<IReadOnlyList<CatalogFulfillmentSnapshot>> GetSkusAsync(
            Guid requestId,
            IReadOnlyCollection<Guid> skuIds,
            CancellationToken cancellationToken);
    }

}
