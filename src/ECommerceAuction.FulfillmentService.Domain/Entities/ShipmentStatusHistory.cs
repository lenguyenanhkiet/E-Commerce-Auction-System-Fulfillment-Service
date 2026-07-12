using ECommerceAuction.FulfillmentService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceAuction.FulfillmentService.Domain.Entities
{
    public sealed class ShipmentStatusHistory
    {
        private ShipmentStatusHistory() { }

        public Guid Id { get; private set; }
        public Guid ShipmentId { get; private set; }
        public ShipmentStatus? OldStatus { get; private set; }
        public ShipmentStatus NewStatus { get; private set; } = ShipmentStatus.CREATED;
        public string? CarrierStatus { get; private set; }
        public string? RawStatusMasked { get; private set; }
        public ShipmentHistorySourceType SourceType { get; private set; } = ShipmentHistorySourceType.SYSTEM;
        public string? SourceEventId { get; private set; }
        public string? ProviderEventId { get; private set; }
        public bool IsApplied { get; private set; } = true;
        public string? IgnoredReason { get; private set; }
        public string? ReasonCode { get; private set; }
        public string? Reason { get; private set; }
        public Guid? ActorUserId { get; private set; }
        public string? CorrelationId { get; private set; }
        public DateTime OccurredAt { get; private set; } = DateTime.UtcNow;
        public DateTime RecordedAt { get; private set; } = DateTime.UtcNow;
    }

}
