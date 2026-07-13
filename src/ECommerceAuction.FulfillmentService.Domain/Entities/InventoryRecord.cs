using ECommerceAuction.FulfillmentService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceAuction.FulfillmentService.Domain.Entities
{
    public sealed class InventoryRecord
    {
        private InventoryRecord() { }

        public Guid Id { get; private set; }
        public Guid SkuId { get; private set; }
        public Guid SellerUserId { get; private set; }
        public Guid WarehouseId { get; private set; }
        public InventoryStatus Status { get; private set; } = InventoryStatus.ACTIVE;
        public int TotalQuantity { get; private set; }
        public int ReservedQuantity { get; private set; }
        public int UnavailableQuantity { get; private set; }
        public int AvailableQuantity { get; private set; }
        public long? LastCatalogVersion { get; private set; }
        public DateTime? LastCatalogVerifiedAt { get; private set; }
        public string? CatalogIssuesJson { get; private set; }
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;
        public byte[] RowVersion { get; private set; } = Array.Empty<byte>();
    }

}
