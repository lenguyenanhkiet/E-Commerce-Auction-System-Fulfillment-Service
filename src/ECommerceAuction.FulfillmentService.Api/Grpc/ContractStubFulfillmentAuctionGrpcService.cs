using ECommerceAuction.FulfillmentService.Api.Grpc.AuctionContracts;
using ECommerceAuction.FulfillmentService.Application.Security;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Microsoft.AspNetCore.Authorization;

namespace ECommerceAuction.FulfillmentService.Api.Grpc;

/// <summary>
/// Contract-only Auction gRPC stub của Giai đoạn 1.
///
/// Stub chỉ xác minh contract, auth policy và validation.
/// Nghiệp vụ reservation thật được thực hiện ở giai đoạn tiếp theo.
/// </summary>
public sealed class ContractStubFulfillmentAuctionGrpcService
    : FulfillmentAuctionService.FulfillmentAuctionServiceBase
{
    private const string DefaultWarehouseId =
        "00000000-0000-0000-0000-000000000001";

    [Authorize(Policy = FulfillmentPolicies.AuctionInventoryRead)]
    public override Task<AuctionAvailabilityReply> CheckAuctionAvailability(
        AuctionAvailabilityRequest request,
        ServerCallContext context)
    {
        ArgumentNullException.ThrowIfNull(request);

        RequireValue(request.RequestId, "request_id");
        ValidateInventoryLines(request.Items);

        var reply = new AuctionAvailabilityReply
        {
            RequestId = request.RequestId,
            CheckedAtUtc = Timestamp.FromDateTime(DateTime.UtcNow)
        };

        foreach (AuctionInventoryLine line in request.Items)
        {
            reply.Items.Add(new AuctionAvailabilityLineResult
            {
                RequestLineId = line.RequestLineId,
                RequestedSkuId = line.SkuId,
                SellerId = line.SellerId,
                RequestedQuantity = line.Quantity,
                Available = true,
                AvailableQuantity = Math.Max(line.Quantity, 1),
                WarehouseId = GetWarehouseId(line.PreferredWarehouseId)
            });
        }

        return Task.FromResult(reply);
    }

    [Authorize(Policy = FulfillmentPolicies.AuctionInventoryWrite)]
    public override Task<AuctionReservationReply> CreateAuctionReservation(
        CreateAuctionReservationRequest request,
        ServerCallContext context)
    {
        ArgumentNullException.ThrowIfNull(request);

        RequireIdempotencyKey(request.IdempotencyKey);
        RequireValue(request.AuctionId, "auction_id");
        RequireFutureTimestamp(
            request.ExpiresAtUtc,
            "expires_at_utc");

        ValidateInventoryLines(request.Items);

        var reply = new AuctionReservationReply
        {
            ReservationId = Guid.NewGuid().ToString("D"),
            AuctionId = request.AuctionId,
            Status = "ACTIVE",
            ExpiresAtUtc = request.ExpiresAtUtc
        };

        foreach (AuctionInventoryLine line in request.Items)
        {
            reply.Items.Add(new AuctionReservationItem
            {
                ReservationItemId = Guid.NewGuid().ToString("D"),
                RequestLineId = line.RequestLineId,
                SkuId = line.SkuId,
                SellerId = line.SellerId,
                WarehouseId = GetWarehouseId(
                    line.PreferredWarehouseId),
                Quantity = line.Quantity
            });
        }

        return Task.FromResult(reply);
    }

    [Authorize(Policy = FulfillmentPolicies.AuctionInventoryWrite)]
    public override Task<AuctionReservationOperationReply>
        ReleaseAuctionReservation(
            ReleaseAuctionReservationRequest request,
            ServerCallContext context)
    {
        ArgumentNullException.ThrowIfNull(request);

        RequireIdempotencyKey(request.IdempotencyKey);
        RequireValue(request.ReservationId, "reservation_id");
        RequireValue(request.ReasonCode, "reason_code");

        return ReservationOperation(
            request.ReservationId,
            "RELEASED");
    }

    [Authorize(Policy = FulfillmentPolicies.AuctionInventoryWrite)]
    public override Task<AuctionReservationOperationReply>
        ExtendAuctionReservation(
            ExtendAuctionReservationRequest request,
            ServerCallContext context)
    {
        ArgumentNullException.ThrowIfNull(request);

        RequireIdempotencyKey(request.IdempotencyKey);
        RequireValue(request.ReservationId, "reservation_id");
        RequireValue(request.ReasonCode, "reason_code");

        RequireFutureTimestamp(
            request.NewExpiresAtUtc,
            "new_expires_at_utc");

        return ReservationOperation(
            request.ReservationId,
            "ACTIVE");
    }

    [Authorize(Policy = FulfillmentPolicies.AuctionInventoryRead)]
    public override Task<AuctionReservationReply> GetAuctionReservation(
        GetAuctionReservationRequest request,
        ServerCallContext context)
    {
        ArgumentNullException.ThrowIfNull(request);

        RequireValue(request.ReservationId, "reservation_id");

        return Task.FromResult(new AuctionReservationReply
        {
            ReservationId = request.ReservationId,
            AuctionId =
                "00000000-0000-0000-0000-000000000010",
            Status = "ACTIVE",
            ExpiresAtUtc = Timestamp.FromDateTime(
                DateTime.UtcNow.AddMinutes(30))
        });
    }

    private static Task<AuctionReservationOperationReply>
        ReservationOperation(
            string reservationId,
            string status)
    {
        return Task.FromResult(
            new AuctionReservationOperationReply
            {
                ReservationId = reservationId,
                Status = status,
                OccurredAtUtc = Timestamp.FromDateTime(
                    DateTime.UtcNow)
            });
    }

    private static string GetWarehouseId(
        string preferredWarehouseId)
    {
        return string.IsNullOrWhiteSpace(preferredWarehouseId)
            ? DefaultWarehouseId
            : preferredWarehouseId;
    }

    private static void RequireIdempotencyKey(
        string idempotencyKey)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
        {
            throw new GrpcContractException(
                StatusCode.InvalidArgument,
                FulfillmentGrpcErrorCodes.IdempotencyKeyRequired,
                "idempotency_key is required.");
        }

        if (idempotencyKey.Length > 150)
        {
            throw new GrpcContractException(
                StatusCode.InvalidArgument,
                FulfillmentGrpcErrorCodes.ValidationError,
                "idempotency_key cannot exceed 150 characters.");
        }
    }

    private static void RequireValue(
        string value,
        string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new GrpcContractException(
                StatusCode.InvalidArgument,
                FulfillmentGrpcErrorCodes.ValidationError,
                $"{fieldName} is required.");
        }
    }

    private static void RequireFutureTimestamp(
        Timestamp? value,
        string fieldName)
    {
        if (value is null)
        {
            throw new GrpcContractException(
                StatusCode.InvalidArgument,
                FulfillmentGrpcErrorCodes.ValidationError,
                $"{fieldName} is required.");
        }

        DateTime utcValue;

        try
        {
            utcValue = value.ToDateTime();
        }
        catch (Exception exception)
            when (exception is InvalidOperationException
                or ArgumentException)
        {
            throw new GrpcContractException(
                StatusCode.InvalidArgument,
                FulfillmentGrpcErrorCodes.ValidationError,
                $"{fieldName} is invalid.");
        }

        if (utcValue <= DateTime.UtcNow)
        {
            throw new GrpcContractException(
                StatusCode.InvalidArgument,
                FulfillmentGrpcErrorCodes.ValidationError,
                $"{fieldName} must be in the future.");
        }
    }

    private static void ValidateInventoryLines(
        IEnumerable<AuctionInventoryLine> items)
    {
        AuctionInventoryLine[] lines = items.ToArray();

        if (lines.Length is < 1 or > 100)
        {
            throw new GrpcContractException(
                StatusCode.InvalidArgument,
                FulfillmentGrpcErrorCodes.BatchLimitExceeded,
                "Batch must contain 1..100 items.");
        }

        bool hasInvalidLine = lines.Any(line =>
            string.IsNullOrWhiteSpace(line.RequestLineId) ||
            string.IsNullOrWhiteSpace(line.SkuId) ||
            string.IsNullOrWhiteSpace(line.SellerId) ||
            line.Quantity <= 0);

        if (hasInvalidLine)
        {
            throw new GrpcContractException(
                StatusCode.InvalidArgument,
                FulfillmentGrpcErrorCodes.ValidationError,
                "Each auction inventory line requires " +
                "request_line_id, sku_id, seller_id and " +
                "quantity greater than zero.");
        }

        bool hasDuplicateRequestLineIds = lines
            .GroupBy(
                line => line.RequestLineId,
                StringComparer.OrdinalIgnoreCase)
            .Any(group => group.Count() > 1);

        if (hasDuplicateRequestLineIds)
        {
            throw new GrpcContractException(
                StatusCode.InvalidArgument,
                FulfillmentGrpcErrorCodes.ValidationError,
                "Duplicate request_line_id values are not allowed.");
        }

        bool hasDuplicateSkuCombination = lines
            .GroupBy(
                line =>
                    $"{line.SkuId}|" +
                    $"{line.SellerId}|" +
                    $"{GetWarehouseId(line.PreferredWarehouseId)}",
                StringComparer.OrdinalIgnoreCase)
            .Any(group => group.Count() > 1);

        if (hasDuplicateSkuCombination)
        {
            throw new GrpcContractException(
                StatusCode.InvalidArgument,
                FulfillmentGrpcErrorCodes.BatchDuplicateSkuId,
                "Duplicate sku_id + seller_id + warehouse " +
                "combination is not allowed.");
        }
    }
}