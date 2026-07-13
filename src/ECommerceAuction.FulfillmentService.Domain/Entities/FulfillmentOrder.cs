using ECommerceAuction.FulfillmentService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceAuction.FulfillmentService.Domain.Entities
{
    public sealed class FulfillmentOrder
    {
        private FulfillmentOrder() { }

        public Guid Id { get; private set; }
        public Guid OrderId { get; private set; }
        public Guid? OrderGroupId { get; private set; }
        public Guid BuyerUserId { get; private set; }
        public Guid SellerUserId { get; private set; }
        public Guid ReservationId { get; private set; }
        public Guid? QuoteGroupId { get; private set; }
        public Guid? SelectedQuoteId { get; private set; }
        public Guid WarehouseId { get; private set; }
        public ReservationReferenceType SourceType { get; private set; } = ReservationReferenceType.CHECKOUT;
        public Guid? SourceReferenceId { get; private set; }
        public Guid? PaymentId { get; private set; }
        public FulfillmentOrderStatus Status { get; private set; } = FulfillmentOrderStatus.RECEIVED;
        public string ShippingAddressJson { get; private set; } = "{}";
        public string? OrderCreatedEventId { get; private set; }
        public string? OrderReadyEventId { get; private set; }
        public DateTime? ReadyForFulfillmentAt { get; private set; }
        public string? OrderCancelledEventId { get; private set; }
        // Phase 1 v1.5: kept only for audit/backward compatibility. Shipment creation is triggered by OrderReadyForFulfillment.
        public string? OrderPaidEventId { get; private set; }
        public string? PaymentMethod { get; private set; }
        public string? PaymentProvider { get; private set; }
        public bool IsCod { get; private set; }
        public decimal? CodAmount { get; private set; }
        public string? CodCurrencyCode { get; private set; }
        public string? PaymentSnapshotJson { get; private set; }
        public string? ExceptionCode { get; private set; }
        public string? ExceptionReason { get; private set; }
        public DateTime ReceivedAt { get; private set; } = DateTime.UtcNow;
        public DateTime? AllocatedAt { get; private set; }
        public DateTime? PickedAt { get; private set; }
        public DateTime? PackedAt { get; private set; }
        public DateTime? HandedOffAt { get; private set; }
        public DateTime? CancelledAt { get; private set; }
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;
        public byte[] RowVersion { get; private set; } = Array.Empty<byte>();
    }

}
