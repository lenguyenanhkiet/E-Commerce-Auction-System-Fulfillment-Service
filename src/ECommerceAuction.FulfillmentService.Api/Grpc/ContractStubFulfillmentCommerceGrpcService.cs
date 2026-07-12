using ECommerceAuction.FulfillmentService.Api.Grpc.Contracts;
using ECommerceAuction.FulfillmentService.Application.Security;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Microsoft.AspNetCore.Authorization;

namespace ECommerceAuction.FulfillmentService.Api.Grpc;

/// <summary>
/// Contract-only development stub. Enable only with Contracts:EnableGrpcStub=true.
/// Replace each method with real MediatR/application implementations in later phases.
/// Phase 1 purpose: validate gRPC contract shape, metadata, auth policy and stable error behavior.
/// </summary>
public sealed class ContractStubFulfillmentCommerceGrpcService
    : FulfillmentCommerceService.FulfillmentCommerceServiceBase
{
    private const string DefaultWarehouseId = "00000000-0000-0000-0000-000000000001";

    [Authorize(Policy = FulfillmentPolicies.CommerceInventoryRead)]
    public override Task<CheckAvailabilityReply> CheckAvailability(
        CheckAvailabilityRequest request,
        ServerCallContext context)
    {
        RequireValue(request.RequestId, "request_id");
        ValidateInventoryLines(request.Items);

        var reply = new CheckAvailabilityReply
        {
            RequestId = request.RequestId,
            CheckedAtUtc = Timestamp.FromDateTime(DateTime.UtcNow)
        };

        foreach (InventoryLine line in request.Items)
        {
            reply.Items.Add(new AvailabilityLineResult
            {
                RequestLineId = line.RequestLineId,
                RequestedSkuId = line.SkuId,
                SellerId = line.SellerId,
                RequestedQuantity = line.Quantity,
                Available = true,
                AvailableQuantity = 100,
                WarehouseId = GetWarehouseId(line.PreferredWarehouseId)
            });
        }

        return Task.FromResult(reply);
    }

    [Authorize(Policy = FulfillmentPolicies.CommerceInventoryWrite)]
    public override Task<ReservationReply> CreateReservation(
        CreateReservationRequest request,
        ServerCallContext context)
    {
        RequireIdempotencyKey(request.IdempotencyKey);
        RequireValue(request.ReferenceType, "reference_type");
        if (!string.Equals(
        request.ReferenceType,
        "CHECKOUT",
        StringComparison.Ordinal))
        {
            throw new GrpcContractException(
                StatusCode.InvalidArgument,
                FulfillmentGrpcErrorCodes.ValidationError,
                "Commerce reservation reference_type must be CHECKOUT.");
        }
        RequireValue(request.ReferenceId, "reference_id");
        RequireFutureTimestamp(
    request.ExpiresAtUtc,
    "expires_at_utc");
        ValidateInventoryLines(request.Items);

        var reply = new ReservationReply
        {
            ReservationId = Guid.NewGuid().ToString("D"),
            ReferenceType = request.ReferenceType,
            ReferenceId = request.ReferenceId,
            Status = "ACTIVE",
            ExpiresAtUtc = request.ExpiresAtUtc
        };

        foreach (InventoryLine line in request.Items)
        {
            reply.Items.Add(new ReservationItem
            {
                ReservationItemId = Guid.NewGuid().ToString("D"),
                RequestLineId = line.RequestLineId,
                SkuId = line.SkuId,
                SellerId = line.SellerId,
                WarehouseId = GetWarehouseId(line.PreferredWarehouseId),
                Quantity = line.Quantity
            });
        }

        return Task.FromResult(reply);
    }

    [Authorize(Policy = FulfillmentPolicies.CommerceInventoryWrite)]
    public override Task<ReservationOperationReply> ReleaseReservation(
        ReleaseReservationRequest request,
        ServerCallContext context)
    {
        RequireIdempotencyKey(request.IdempotencyKey);
        RequireValue(request.ReservationId, "reservation_id");
        RequireValue(request.ReasonCode, "reason_code");

        return ReservationOperation(request.ReservationId, "RELEASED");
    }

    [Authorize(Policy = FulfillmentPolicies.CommerceInventoryWrite)]
    public override Task<ReservationOperationReply> ExtendReservation(
        ExtendReservationRequest request,
        ServerCallContext context)
    {
        RequireIdempotencyKey(request.IdempotencyKey);
        RequireValue(request.ReservationId, "reservation_id");
        RequireFutureTimestamp(
    request.NewExpiresAtUtc,
    "new_expires_at_utc");
        RequireValue(request.ReasonCode, "reason_code");

        return ReservationOperation(request.ReservationId, "ACTIVE");
    }

    [Authorize(Policy = FulfillmentPolicies.CommerceInventoryRead)]
    public override Task<ReservationReply> GetReservation(
        GetReservationRequest request,
        ServerCallContext context)
    {
        RequireValue(request.ReservationId, "reservation_id");

        return Task.FromResult(new ReservationReply
        {
            ReservationId = request.ReservationId,
            ReferenceType = "CHECKOUT",
            ReferenceId = "00000000-0000-0000-0000-000000000010",
            Status = "ACTIVE",
            ExpiresAtUtc = Timestamp.FromDateTime(DateTime.UtcNow.AddMinutes(30))
        });
    }

    [Authorize(Policy = FulfillmentPolicies.CommerceRecoveryWrite)]
    public override Task<ReservationOperationReply> CommitReservationRecovery(
        CommitReservationRecoveryRequest request,
        ServerCallContext context)
    {
        ArgumentNullException.ThrowIfNull(request);

        RequireIdempotencyKey(request.IdempotencyKey);
        RequireValue(request.ReservationId, "reservation_id");
        RequireValue(request.OrderId, "order_id");
        RequireValue(request.TriggerEventId, "trigger_event_id");
        RequireValue(request.TriggerEventType, "trigger_event_type");
        RequireTimestamp(request.ReadyAtUtc, "ready_at_utc");
        RequireValue(request.ReasonCode, "reason_code");

        if (!string.Equals(
                request.TriggerEventType,
                "OrderReadyForFulfillment.v1",
                StringComparison.Ordinal))
        {
            throw new GrpcContractException(
                StatusCode.InvalidArgument,
                FulfillmentGrpcErrorCodes.ValidationError,
                "trigger_event_type must be " +
                "OrderReadyForFulfillment.v1.");
        }

        // payment_id và paid_at_utc chỉ bắt buộc với prepaid.
        // COD chưa thanh toán trước khi shipment được tạo.
        if (!string.IsNullOrWhiteSpace(request.PaymentId) &&
            request.PaidAtUtc is null)
        {
            throw new GrpcContractException(
                StatusCode.InvalidArgument,
                FulfillmentGrpcErrorCodes.ValidationError,
                "paid_at_utc is required when payment_id is provided.");
        }

        return ReservationOperation(
            request.ReservationId,
            "COMMITTED");
    }

    [Authorize(Policy = FulfillmentPolicies.CommerceShippingRead)]
    public override Task<CreateShippingQuoteReply> CreateShippingQuote(
        CreateShippingQuoteRequest request,
        ServerCallContext context)
    {
        RequireValue(request.QuoteRequestId, "quote_request_id");
        RequireValue(request.CheckoutId, "checkout_id");
        ValidateAddress(request.Destination, "destination");
        ValidateShippingQuoteItems(request.Items);

        DateTime now = DateTime.UtcNow;
        var reply = new CreateShippingQuoteReply
        {
            QuoteGroupId = Guid.NewGuid().ToString("D"),
            CheckoutId = request.CheckoutId,
            InputHash = "contract-stub-input-hash",
            QuotedAtUtc = Timestamp.FromDateTime(now),
            ExpiresAtUtc = Timestamp.FromDateTime(
                now.AddMinutes(15))
        };

        foreach (IGrouping<string, ShippingQuoteItem> sellerGroup
                 in request.Items.GroupBy(
                     item => item.SellerId,
                     StringComparer.OrdinalIgnoreCase))
        {
            var group = new ShippingQuoteGroup
            {
                SellerId = sellerGroup.Key,
                WarehouseId = DefaultWarehouseId
            };

            group.Options.Add(new ShippingQuoteOption
            {
                QuoteId = Guid.NewGuid().ToString("D"),
                CarrierCode = "GHN",
                ServiceCode = string.IsNullOrWhiteSpace(
                    request.RequestedServiceCode)
                        ? "STANDARD"
                        : request.RequestedServiceCode,
                FeeMinorUnits = 30000,
                CurrencyCode = "VND",
                EstimatedDeliveryFrom =
                    now.AddDays(2).ToString("yyyy-MM-dd"),
                EstimatedDeliveryTo =
                    now.AddDays(4).ToString("yyyy-MM-dd"),
                ExpiresAtUtc = Timestamp.FromDateTime(
                    now.AddMinutes(15))
            });

            reply.Groups.Add(group);
        }

        return Task.FromResult(reply);
    }

    [Authorize(Policy = FulfillmentPolicies.CommerceShippingRead)]
    public override Task<ValidateShippingQuoteReply> ValidateShippingQuote(
        ValidateShippingQuoteRequest request,
        ServerCallContext context)
    {
        RequireValue(request.QuoteId, "quote_id");
        RequireValue(request.QuoteGroupId, "quote_group_id");
        RequireValue(request.CheckoutId, "checkout_id");
        RequireValue(request.InputHash, "input_hash");
        ValidateAddress(request.Destination, "destination");
        ValidateShippingQuoteItems(request.Items);

        DateTime now = DateTime.UtcNow;

        return Task.FromResult(new ValidateShippingQuoteReply
        {
            Valid = true,
            ValidatedAtUtc = Timestamp.FromDateTime(now),
            ExpiresAtUtc = Timestamp.FromDateTime(now.AddMinutes(10)),
            CurrentOption = new ShippingQuoteOption
            {
                QuoteId = request.QuoteId,
                CarrierCode = "GHN",
                ServiceCode = "STANDARD",
                FeeMinorUnits = 30000,
                CurrencyCode = "VND",
                EstimatedDeliveryFrom = now.AddDays(2).ToString("yyyy-MM-dd"),
                EstimatedDeliveryTo = now.AddDays(4).ToString("yyyy-MM-dd"),
                ExpiresAtUtc = Timestamp.FromDateTime(now.AddMinutes(10))
            }
        });
    }

    [Authorize(Policy = FulfillmentPolicies.CommerceRecoveryWrite)]
    public override Task<CreateShipmentRecoveryReply> CreateShipmentRecovery(
        CreateShipmentRecoveryRequest request,
        ServerCallContext context)
    {
        RequireIdempotencyKey(request.IdempotencyKey);
        RequireValue(request.OrderId, "order_id");
        RequireValue(request.ReservationId, "reservation_id");
        RequireValue(request.ShippingQuoteId, "shipping_quote_id");
        RequireValue(request.ReasonCode, "reason_code");
        ValidateAddress(request.ShippingAddress, "shipping_address");
        ValidateShipmentRecoveryItems(request.Items);

        return Task.FromResult(new CreateShipmentRecoveryReply
        {
            ShipmentId = Guid.NewGuid().ToString("D"),
            FulfillmentOrderId = Guid.NewGuid().ToString("D"),
            Status = "CREATED"
        });
    }

    private static Task<ReservationOperationReply> ReservationOperation(
        string reservationId,
        string status) => Task.FromResult(new ReservationOperationReply
        {
            ReservationId = reservationId,
            Status = status,
            OccurredAtUtc = Timestamp.FromDateTime(DateTime.UtcNow)
        });

    private static string GetWarehouseId(string preferredWarehouseId) =>
        string.IsNullOrWhiteSpace(preferredWarehouseId)
            ? DefaultWarehouseId
            : preferredWarehouseId;

    private static void RequireIdempotencyKey(string idempotencyKey)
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

    private static void RequireValue(string value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new GrpcContractException(
                StatusCode.InvalidArgument,
                FulfillmentGrpcErrorCodes.ValidationError,
                $"{fieldName} is required.");
        }
    }

    private static void RequireTimestamp(Timestamp? value, string fieldName)
    {
        if (value is null)
        {
            throw new GrpcContractException(
                StatusCode.InvalidArgument,
                FulfillmentGrpcErrorCodes.ValidationError,
                $"{fieldName} is required.");
        }
    }

    private static void ValidateBatchCount(int count)
    {
        if (count is < 1 or > 100)
        {
            throw new GrpcContractException(
                StatusCode.InvalidArgument,
                FulfillmentGrpcErrorCodes.BatchLimitExceeded,
                "Batch must contain 1..100 items.");
        }
    }

    private static void ValidateInventoryLines(IEnumerable<InventoryLine> items)
    {
        InventoryLine[] lines = items.ToArray();
        ValidateBatchCount(lines.Length);

        if (lines.Any(line =>
                string.IsNullOrWhiteSpace(line.RequestLineId) ||
                string.IsNullOrWhiteSpace(line.SkuId) ||
                string.IsNullOrWhiteSpace(line.SellerId) ||
                line.Quantity <= 0))
        {
            throw new GrpcContractException(
                StatusCode.InvalidArgument,
                FulfillmentGrpcErrorCodes.ValidationError,
                "Each inventory line requires request_line_id, sku_id, seller_id and quantity greater than zero.");
        }

        ThrowIfDuplicateRequestLineIds(lines.Select(line => line.RequestLineId));

        bool hasDuplicateSkuCombination = lines
            .GroupBy(
                line => $"{line.SkuId}|{line.SellerId}|{GetWarehouseId(line.PreferredWarehouseId)}",
                StringComparer.OrdinalIgnoreCase)
            .Any(group => group.Count() > 1);

        if (hasDuplicateSkuCombination)
        {
            throw new GrpcContractException(
                StatusCode.InvalidArgument,
                FulfillmentGrpcErrorCodes.BatchDuplicateSkuId,
                "Duplicate sku_id + seller_id + warehouse combination is not allowed.");
        }
    }

    private static void ValidateShippingQuoteItems(IEnumerable<ShippingQuoteItem> items)
    {
        ShippingQuoteItem[] lines = items.ToArray();
        ValidateBatchCount(lines.Length);

        if (lines.Any(line =>
                string.IsNullOrWhiteSpace(line.RequestLineId) ||
                string.IsNullOrWhiteSpace(line.SkuId) ||
                string.IsNullOrWhiteSpace(line.SellerId) ||
                line.Quantity <= 0))
        {
            throw new GrpcContractException(
                StatusCode.InvalidArgument,
                FulfillmentGrpcErrorCodes.ValidationError,
                "Each shipping quote item requires request_line_id, sku_id, seller_id and quantity greater than zero.");
        }

        ThrowIfDuplicateRequestLineIds(lines.Select(line => line.RequestLineId));
    }

    private static void ValidateShipmentRecoveryItems(IEnumerable<ShipmentRecoveryItem> items)
    {
        ShipmentRecoveryItem[] lines = items.ToArray();
        ValidateBatchCount(lines.Length);

        if (lines.Any(line =>
                string.IsNullOrWhiteSpace(line.OrderItemId) ||
                string.IsNullOrWhiteSpace(line.SkuId) ||
                string.IsNullOrWhiteSpace(line.SellerId) ||
                line.Quantity <= 0))
        {
            throw new GrpcContractException(
                StatusCode.InvalidArgument,
                FulfillmentGrpcErrorCodes.ValidationError,
                "Each shipment item requires order_item_id, sku_id, seller_id and quantity greater than zero.");
        }
    }

    private static void ValidateAddress(Address? address, string fieldName)
    {
        if (address is null ||
            string.IsNullOrWhiteSpace(address.ReceiverName) ||
            string.IsNullOrWhiteSpace(address.ReceiverPhone) ||
            string.IsNullOrWhiteSpace(address.Line1) ||
            string.IsNullOrWhiteSpace(address.City) ||
            string.IsNullOrWhiteSpace(address.CountryCode))
        {
            throw new GrpcContractException(
                StatusCode.InvalidArgument,
                FulfillmentGrpcErrorCodes.ValidationError,
                $"{fieldName} requires receiver_name, receiver_phone, line1, city and country_code.");
        }
    }

    private static void ThrowIfDuplicateRequestLineIds(IEnumerable<string> requestLineIds)
    {
        bool hasDuplicateLineIds = requestLineIds
            .GroupBy(id => id, StringComparer.OrdinalIgnoreCase)
            .Any(group => group.Count() > 1);

        if (hasDuplicateLineIds)
        {
            throw new GrpcContractException(
                StatusCode.InvalidArgument,
                FulfillmentGrpcErrorCodes.ValidationError,
                "Duplicate request_line_id values are not allowed.");
        }
    }
    private static void RequireFutureTimestamp(
    Timestamp? value,
    string fieldName)
    {
        RequireTimestamp(value, fieldName);

        DateTime utcValue;

        try
        {
            utcValue = value!.ToDateTime();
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
}

