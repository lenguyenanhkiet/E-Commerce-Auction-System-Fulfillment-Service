using ECommerceAuction.FulfillmentService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceAuction.FulfillmentService.Domain.Entities
{
    public sealed class CarrierPerformanceProjection
    {
        private CarrierPerformanceProjection() { }

        public Guid Id { get; private set; }
        public string CarrierCode { get; private set; } = string.Empty;
        public string ServiceCode { get; private set; } = string.Empty;
        public CarrierHealthStatus HealthStatus { get; private set; } = CarrierHealthStatus.UNKNOWN;
        public long QuoteRequestCount { get; private set; }
        public long QuoteSuccessCount { get; private set; }
        public long ShipmentCreateCount { get; private set; }
        public long ShipmentCreateSuccessCount { get; private set; }
        public long DeliveredCount { get; private set; }
        public long FailedCount { get; private set; }
        public long ReturnedCount { get; private set; }
        public decimal? AverageQuoteResponseMs { get; private set; }
        public decimal? AverageCreateResponseMs { get; private set; }
        public decimal? AverageDeliveryHours { get; private set; }
        public decimal? DeliverySuccessRate { get; private set; }
        public DateTime? LastSuccessAt { get; private set; }
        public DateTime? LastFailureAt { get; private set; }
        public DateTime WindowStartedAt { get; private set; }
        public DateTime WindowEndedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;
        public byte[] RowVersion { get; private set; } = Array.Empty<byte>();
    }

}
