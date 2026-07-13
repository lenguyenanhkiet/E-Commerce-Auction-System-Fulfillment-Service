using ECommerceAuction.FulfillmentService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceAuction.FulfillmentService.Domain.Entities
{
    public sealed class Shipment
    {
        private Shipment() { }

        public Guid Id { get; private set; }
        public Guid FulfillmentOrderId { get; private set; }
        public Guid OrderId { get; private set; }
        public Guid SellerUserId { get; private set; }
        public Guid WarehouseId { get; private set; }
        public Guid? QuoteId { get; private set; }
        public string CarrierCode { get; private set; } = string.Empty;
        public string ServiceCode { get; private set; } = string.Empty;
        public string? CarrierShipmentId { get; private set; }
        public string? TrackingNumber { get; private set; }
        public ShipmentStatus Status { get; private set; } = ShipmentStatus.CREATED;
        public decimal ShippingFee { get; private set; }
        public string CurrencyCode { get; private set; } = "VND";
        public string ReceiverName { get; private set; } = string.Empty;
        public string ReceiverPhone { get; private set; } = string.Empty;
        public string ShippingAddressJson { get; private set; } = "{}";
        public int PackageCount { get; private set; }
        public decimal? ActualWeightGrams { get; private set; }
        public string? PackageSnapshotJson { get; private set; }
        public string CreateIdempotencyKey { get; private set; } = string.Empty;
        public string CreatePayloadHash { get; private set; } = string.Empty;
        public string? LastCarrierStatus { get; private set; }
        public DateTime? LastCarrierOccurredAt { get; private set; }
        public DateTime? EstimatedDeliveryFrom { get; private set; }
        public DateTime? EstimatedDeliveryTo { get; private set; }
        public CollectionType CollectionType { get; private set; } = CollectionType.NONE;
        public decimal? CodAmount { get; private set; }
        public string? CodCurrencyCode { get; private set; }
        public CodCollectionStatus CodCollectionStatus { get; private set; } = CodCollectionStatus.NOT_REQUIRED;
        public DateTime? CodCollectedAt { get; private set; }
        public DateTime? CodFailedAt { get; private set; }
        public string? CodFailureReason { get; private set; }
        public string? CodProviderReference { get; private set; }
        public DateTime? HandedOffAt { get; private set; }
        public DateTime? DeliveredAt { get; private set; }
        public DateTime? FailedAt { get; private set; }
        public DateTime? ReturnedAt { get; private set; }
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;
        public byte[] RowVersion { get; private set; } = Array.Empty<byte>();
    }

}
