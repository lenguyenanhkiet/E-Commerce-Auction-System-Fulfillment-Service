using ECommerceAuction.FulfillmentService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceAuction.FulfillmentService.Domain.Entities
{
    public sealed class FulfillmentOrderItem
    {
        private FulfillmentOrderItem() { }

        public Guid Id { get; private set; }
        public Guid FulfillmentOrderId { get; private set; }
        public Guid OrderItemId { get; private set; }
        public Guid ReservationItemId { get; private set; }
        public Guid SkuId { get; private set; }
        public Guid SellerUserId { get; private set; }
        public Guid WarehouseId { get; private set; }
        public int Quantity { get; private set; }
        public int AllocatedQuantity { get; private set; }
        public int PickedQuantity { get; private set; }
        public int PackedQuantity { get; private set; }
        public int ShippedQuantity { get; private set; }
        public FulfillmentOrderItemStatus Status { get; private set; } = FulfillmentOrderItemStatus.ALLOCATED;
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;
    }

}
