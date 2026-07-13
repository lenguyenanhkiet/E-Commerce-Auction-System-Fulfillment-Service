using ECommerceAuction.FulfillmentService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceAuction.FulfillmentService.Domain.Entities
{
    public sealed class ShippingQuoteGroup
    {
        private ShippingQuoteGroup() { }

        public Guid Id { get; private set; }
        public string ClientId { get; private set; } = string.Empty;
        public Guid QuoteRequestId { get; private set; }
        public Guid CheckoutId { get; private set; }
        public string? RequestedServiceCode { get; private set; }
        public string InputHash { get; private set; } = string.Empty;
        public string DestinationHash { get; private set; } = string.Empty;
        public string DestinationSnapshotJson { get; private set; } = "{}";
        public string ItemsSnapshotJson { get; private set; } = "[]";
        public ShippingQuoteGroupStatus Status { get; private set; } = ShippingQuoteGroupStatus.ACTIVE;
        public DateTime QuotedAt { get; private set; } = DateTime.UtcNow;
        public DateTime ExpiresAt { get; private set; }
        public DateTime? InvalidatedAt { get; private set; }
        public string? InvalidationReason { get; private set; }
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    }

}
