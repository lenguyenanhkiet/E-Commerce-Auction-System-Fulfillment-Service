using ECommerceAuction.FulfillmentService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceAuction.FulfillmentService.Domain.Entities
{
    public sealed class ShippingQuote
    {
        private ShippingQuote() { }

        public Guid Id { get; private set; }
        public Guid QuoteGroupId { get; private set; }
        public Guid SellerUserId { get; private set; }
        public Guid WarehouseId { get; private set; }
        public string CarrierCode { get; private set; } = string.Empty;
        public string ServiceCode { get; private set; } = string.Empty;
        public string? CarrierQuoteReference { get; private set; }
        public decimal Fee { get; private set; }
        public string CurrencyCode { get; private set; } = "VND";
        public DateOnly? EstimatedDeliveryFrom { get; private set; }
        public DateOnly? EstimatedDeliveryTo { get; private set; }
        public ShippingQuoteStatus Status { get; private set; } = ShippingQuoteStatus.ACTIVE;
        public DateTime? SelectedAt { get; private set; }
        public DateTime ExpiresAt { get; private set; }
        public string? CarrierResponseHash { get; private set; }
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    }

}
