using ECommerceAuction.FulfillmentService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceAuction.FulfillmentService.Domain.Entities
{
    public sealed class Warehouse
    {
        private Warehouse() { }

        public Guid Id { get; private set; }
        public string WarehouseCode { get; private set; } = string.Empty;
        public string Name { get; private set; } = string.Empty;
        public string AddressJson { get; private set; } = "{}";
        public string TimezoneId { get; private set; } = "Asia/Ho_Chi_Minh";
        public bool IsDefault { get; private set; }
        public WarehouseStatus Status { get; private set; } = WarehouseStatus.ACTIVE;
        public DateTime? StatusChangedAt { get; private set; }
        public Guid? StatusChangedBy { get; private set; }
        public string? StatusChangeReason { get; private set; }
        public Guid? CreatedBy { get; private set; }
        public Guid? UpdatedBy { get; private set; }
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;
        public DateTime? DeletedAt { get; private set; }
        public byte[] RowVersion { get; private set; } = Array.Empty<byte>();
    }

}
