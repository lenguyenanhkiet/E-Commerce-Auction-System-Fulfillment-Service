using ECommerceAuction.FulfillmentService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceAuction.FulfillmentService.Domain.Entities
{
    public sealed class InventoryLedgerEntry
    {
        private InventoryLedgerEntry() { }

        public Guid Id { get; private set; }
        public Guid InventoryRecordId { get; private set; }
        public Guid MovementId { get; private set; }
        public LedgerBucket Bucket { get; private set; } = LedgerBucket.TOTAL;
        public int DeltaQuantity { get; private set; }
        public int BalanceAfter { get; private set; }
        public InventoryMovementType EntryType { get; private set; } = InventoryMovementType.INTAKE;
        public InventoryReferenceType? ReferenceType { get; private set; }
        public Guid? ReferenceId { get; private set; }
        public Guid? CorrectionOfEntryId { get; private set; }
        public string? ReasonCode { get; private set; }
        public string? CorrelationId { get; private set; }
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    }

}
