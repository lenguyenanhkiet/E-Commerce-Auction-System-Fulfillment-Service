using ECommerceAuction.FulfillmentService.Application.Integration.Catalog;
using ECommerceAuction.FulfillmentService
    .Infrastructure.Integrations.Catalog.Grpc;
using Grpc.Core;
using Microsoft.Extensions.Options;

namespace ECommerceAuction.FulfillmentService
    .Infrastructure.Integrations.Catalog;

public sealed class GrpcCatalogFulfillmentClient
    : ICatalogFulfillmentClient
{
    private readonly CatalogFulfillmentService
        .CatalogFulfillmentServiceClient _client;

    private readonly CatalogGrpcOptions _options;

    private readonly TimeProvider _timeProvider;

    public GrpcCatalogFulfillmentClient(
        CatalogFulfillmentService
            .CatalogFulfillmentServiceClient client,
        IOptions<CatalogGrpcOptions> options,
        TimeProvider timeProvider)
    {
        _client = client;
        _options = options.Value;
        _timeProvider = timeProvider;
    }
    public async Task<CatalogFulfillmentSnapshot> GetSkuAsync(
        Guid skuId,
        CancellationToken cancellationToken)
    {
        try
        {
            SkuFulfillmentSnapshotReply reply =
                await _client.GetSkuFulfillmentSnapshotAsync(
                    new GetSkuFulfillmentSnapshotRequest
                    {
                        SkuId = skuId.ToString("D")
                    },
                    deadline: CreateDeadlineUtc(),
                    cancellationToken: cancellationToken);

            return Map(reply, skuId);
        }
        catch (RpcException exception)
            when (exception.StatusCode == StatusCode.NotFound)
        {
            return Missing(skuId);
        }
        catch (RpcException exception)
            when (exception.StatusCode is
                StatusCode.Unavailable or
                StatusCode.DeadlineExceeded)
        {
            throw new CatalogFulfillmentDependencyException(
                "CATALOG_DEPENDENCY_UNAVAILABLE",
                skuId,
                exception);
        }
    }

    public async Task<IReadOnlyList<CatalogFulfillmentSnapshot>>
        GetSkusAsync(
            Guid requestId,
            IReadOnlyCollection<Guid> skuIds,
            CancellationToken cancellationToken)
    {
        if (skuIds.Count is < 1 or > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(skuIds),
                "Batch must contain 1..100 SKU IDs.");
        }

        if (skuIds.Distinct().Count() != skuIds.Count)
        {
            throw new ArgumentException(
                "Duplicate SKU IDs are not allowed.",
                nameof(skuIds));
        }

        var request =
            new BatchGetSkuFulfillmentSnapshotsRequest
            {
                RequestId = requestId.ToString("D")
            };

        request.SkuIds.AddRange(
            skuIds.Select(id => id.ToString("D")));

        try
        {
            BatchGetSkuFulfillmentSnapshotsReply reply =
    await _client.BatchGetSkuFulfillmentSnapshotsAsync(
        request,
        deadline: CreateDeadlineUtc(),
        cancellationToken: cancellationToken);

            Dictionary<Guid, SkuFulfillmentSnapshotReply>
                itemsByRequestedSkuId =
                    reply.Items
                        .Where(item =>
                            Guid.TryParse(
                                item.RequestedSkuId,
                                out _))
                        .ToDictionary(
                            item =>
                                Guid.Parse(item.RequestedSkuId));

            return skuIds
                .Select(skuId =>
                    itemsByRequestedSkuId.TryGetValue(
                        skuId,
                        out var item)
                            ? Map(item, skuId)
                            : Missing(skuId))
                .ToArray();
        }
        catch (RpcException exception)
            when (exception.StatusCode is
                StatusCode.Unavailable or
                StatusCode.DeadlineExceeded)
        {
            throw new CatalogFulfillmentDependencyException(
                "CATALOG_DEPENDENCY_UNAVAILABLE",
                skuIds.First(),
                exception);
        }
    }

    private DateTime CreateDeadlineUtc()
    {
        return _timeProvider
            .GetUtcNow()
            .UtcDateTime
            .AddMilliseconds(
                _options.TimeoutMilliseconds);
    }
    private static CatalogFulfillmentSnapshot Map(
        SkuFulfillmentSnapshotReply reply,
        Guid requestedSkuId)
    {
        return new CatalogFulfillmentSnapshot(
            Found: reply.Found,
            RequestedSkuId: requestedSkuId,
            ProductId: ParseNullableGuid(reply.ProductId),
            SkuId: ParseNullableGuid(reply.SkuId),
            SellerId: ParseNullableGuid(reply.SellerId),
            ProductStatus: EmptyToNull(reply.ProductStatus),
            SkuStatus: EmptyToNull(reply.SkuStatus),
            SalesChannel: EmptyToNull(reply.SalesChannel),
            IsFulfillmentEligible:
                reply.IsFulfillmentEligible,
            CatalogVersion: reply.CatalogVersion,
            UpdatedAtUtc:
                reply.UpdatedAtUtc?.ToDateTime()
                ?? DateTime.UnixEpoch,
            Issues:
                reply.Issues
                    .Select(issue =>
                        new CatalogSnapshotIssue(
                            issue.Code,
                            issue.Message))
                    .ToArray());
    }

    private static CatalogFulfillmentSnapshot Missing(
        Guid requestedSkuId)
    {
        return new CatalogFulfillmentSnapshot(
            Found: false,
            RequestedSkuId: requestedSkuId,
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

    private static Guid? ParseNullableGuid(string value)
    {
        return Guid.TryParse(value, out Guid result)
            ? result
            : null;
    }

    private static string? EmptyToNull(string value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value;
    }
}