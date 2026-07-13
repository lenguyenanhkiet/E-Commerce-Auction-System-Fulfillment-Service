using ECommerceAuction.FulfillmentService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceAuction.FulfillmentService.Domain.Entities
{
    public sealed class CarrierCallback
    {
        private CarrierCallback() { }

        public Guid Id { get; private set; }
        public string CarrierCode { get; private set; } = string.Empty;
        public string ProviderEventId { get; private set; } = string.Empty;
        public Guid? ShipmentId { get; private set; }
        public string? TrackingNumber { get; private set; }
        public string EventType { get; private set; } = string.Empty;
        public string CarrierStatus { get; private set; } = string.Empty;
        public ShipmentStatus? MappedStatus { get; private set; }
        public bool SignatureValid { get; private set; }
        public bool TimestampValid { get; private set; }
        public bool ReplayDetected { get; private set; }
        public string? PayloadSanitized { get; private set; }
        public string PayloadHash { get; private set; } = string.Empty;
        public CarrierCallbackProcessedStatus ProcessedStatus { get; private set; } = CarrierCallbackProcessedStatus.RECEIVED;
        public string? FailureReason { get; private set; }
        public DateTime? OccurredAt { get; private set; }
        public DateTime ReceivedAt { get; private set; } = DateTime.UtcNow;
        public DateTime? ProcessedAt { get; private set; }
        public string? CorrelationId { get; private set; }
    }

}
