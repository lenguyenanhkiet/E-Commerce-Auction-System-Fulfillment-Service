using ECommerceAuction.FulfillmentService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceAuction.FulfillmentService.Domain.Entities
{
    public sealed class InventoryMovement
    {
        private InventoryMovement() { }

        public Guid Id { get; private set; }
        public Guid InventoryRecordId { get; private set; }
        public InventoryMovementType MovementType { get; private set; } = InventoryMovementType.INTAKE;
        public int Quantity { get; private set; }
        public int TotalBefore { get; private set; }
        public int TotalAfter { get; private set; }
        public int ReservedBefore { get; private set; }
        public int ReservedAfter { get; private set; }
        public int UnavailableBefore { get; private set; }
        public int UnavailableAfter { get; private set; }
        public int AvailableBefore { get; private set; }
        public int AvailableAfter { get; private set; }
        public InventoryReferenceType? ReferenceType { get; private set; }
        public Guid? ReferenceId { get; private set; }
        public string? OperationKey { get; private set; }
        public string? ReasonCode { get; private set; }
        public string? Reason { get; private set; }
        public ActorType ActorType { get; private set; } = ActorType.SYSTEM;
        public Guid? ActorUserId { get; private set; }
        public string? SourceService { get; private set; }
        public string? CorrelationId { get; private set; }
        public string? CausationId { get; private set; }
        public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;
    }

}
