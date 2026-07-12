using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceAuction.FulfillmentService.Domain.Enums
{
    public enum WarehouseStatus { ACTIVE, INACTIVE, DELETED }
    public enum InventoryStatus { ACTIVE, INACTIVE, BLOCKED }
    public enum LogisticsProfileStatus { ACTIVE, INACTIVE }
    public enum LogisticsProfileSourceType { SELLER, ADMIN, INTAKE, MIGRATION }
    public enum ReservationReferenceType { CHECKOUT, AUCTION }
    public enum InventoryReservationStatus { ACTIVE, COMMITTED, RELEASED, EXPIRED }
    public enum InventoryMovementType
    {
        INTAKE, RESERVE, RELEASE, COMMIT, ADJUSTMENT_IN, ADJUSTMENT_OUT,
        MARK_UNAVAILABLE, RESTORE_AVAILABLE, RETURN_IN, REVERSAL,

        // Phase 1 v1.5: these are non-quantity operational traces only.
        // Inventory OUT is created by reservation COMMIT, not by Pick/Pack/Handoff.
        PICK, PACK, HANDOFF
    }
    public enum InventoryReferenceType { RESERVATION, ORDER, AUCTION, SHIPMENT, ADJUSTMENT, SYSTEM }
    public enum LedgerBucket { TOTAL, RESERVED, UNAVAILABLE, AVAILABLE }
    public enum ActorType { USER, ADMIN, SYSTEM, SERVICE, WORKER }
    public enum FulfillmentOrderStatus
    {
        RECEIVED, ALLOCATED, READY_TO_PICK, PICKED, PACKED, READY_TO_HANDOFF,
        HANDED_OFF, DELIVERED, CANCELLED, EXCEPTION
    }
    public enum FulfillmentOrderItemStatus { ALLOCATED, PICKED, PACKED, HANDED_OFF, CANCELLED, EXCEPTION }
    public enum ShippingQuoteGroupStatus { ACTIVE, EXPIRED, INVALIDATED }
    public enum ShippingQuoteStatus { ACTIVE, SELECTED, EXPIRED, INVALIDATED }
    public enum ShipmentStatus
    {
        CREATED, CARRIER_PENDING, READY_TO_PICK, PICKED, PACKED, READY_TO_HANDOFF,
        HANDED_OFF, PICKED_UP, IN_TRANSIT, DELIVERED, FAILED, RETURNING,
        RETURNED, CANCELLED, EXCEPTION
    }
    public enum ShipmentHistorySourceType { CARRIER, SYSTEM, WORKER, ADMIN, SERVICE }
    public enum CarrierCallbackProcessedStatus { RECEIVED, PROCESSED, FAILED, IGNORED, MANUAL_REVIEW }
    public enum CarrierHealthStatus { UNKNOWN, UP, DEGRADED, DOWN }
    public enum CollectionType { NONE, COD }
    public enum CodCollectionStatus { NOT_REQUIRED, PENDING, COLLECTED, FAILED, RECONCILIATION_REQUIRED }
    public enum OutboxStatus { PENDING, PROCESSING, PUBLISHED, FAILED }
    public enum InboxStatus { RECEIVED, PROCESSING, PROCESSED, FAILED, DEAD_LETTER }

}
