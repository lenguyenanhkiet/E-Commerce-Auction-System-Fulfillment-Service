using ECommerceAuction.FulfillmentService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceAuction.FulfillmentService.Domain.Entities
{
    public sealed class InventoryReservation
    {
        private InventoryReservation() { }

        public Guid Id { get; private set; }
        public string ClientId { get; private set; } = string.Empty;
        public ReservationReferenceType ReferenceType { get; private set; } = ReservationReferenceType.CHECKOUT;
        public Guid ReferenceId { get; private set; }
        public Guid? OrderId { get; private set; }
        public Guid? AuctionId { get; private set; }
        public InventoryReservationStatus Status { get; private set; } = InventoryReservationStatus.ACTIVE;
        public DateTime ExpiresAt { get; private set; }
        public int ExtensionCount { get; private set; }
        public string ReserveIdempotencyKey { get; private set; } = string.Empty;
        public string ReservePayloadHash { get; private set; } = string.Empty;
        public string? ReleaseIdempotencyKey { get; private set; }
        public string? ReleasePayloadHash { get; private set; }
        public string? ExtendIdempotencyKey { get; private set; }
        public string? ExtendPayloadHash { get; private set; }
        public string? CommitIdempotencyKey { get; private set; }
        public string? CommitEventId { get; private set; }
        // Phase 1 v1.5: commit source is generic. Normal source is OrderReadyForFulfillment.v1.
        public string? CommitSourceEventType { get; private set; }
        public DateTime? BoundOrderReadyAt { get; private set; }
        public string? CorrelationId { get; private set; }
        public DateTime? LastExtendedAt { get; private set; }
        public DateTime? CommittedAt { get; private set; }
        public DateTime? ReleasedAt { get; private set; }
        public DateTime? ExpiredAt { get; private set; }
        public string? TerminalReasonCode { get; private set; }
        public string? TerminalReason { get; private set; }
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; private set; } = DateTime.UtcNow;
        public byte[] RowVersion { get; private set; } = Array.Empty<byte>();
    }

}
