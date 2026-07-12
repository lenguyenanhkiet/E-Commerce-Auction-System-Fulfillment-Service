using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceAuction.FulfillmentService.Domain.Entities
{
    public sealed class ShipmentItem
    {
        private ShipmentItem() { }

        public Guid Id { get; private set; }
        public Guid ShipmentId { get; private set; }
        public Guid FulfillmentOrderItemId { get; private set; }
        public Guid OrderItemId { get; private set; }
        public Guid SkuId { get; private set; }
        public int Quantity { get; private set; }
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    }

}
