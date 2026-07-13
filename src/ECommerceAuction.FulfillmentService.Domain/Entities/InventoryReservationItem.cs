using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceAuction.FulfillmentService.Domain.Entities
{
    public sealed class InventoryReservationItem
    {
        private InventoryReservationItem() { }

        public Guid Id { get; private set; }
        public Guid ReservationId { get; private set; }
        public string RequestLineId { get; private set; } = string.Empty;
        public Guid InventoryRecordId { get; private set; }
        public Guid SkuId { get; private set; }
        public Guid SellerUserId { get; private set; }
        public Guid WarehouseId { get; private set; }
        public int Quantity { get; private set; }
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    }

}
