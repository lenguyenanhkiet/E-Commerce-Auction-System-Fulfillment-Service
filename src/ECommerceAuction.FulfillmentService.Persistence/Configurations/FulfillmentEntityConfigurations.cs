using ECommerceAuction.FulfillmentService.Domain.Entities;
using ECommerceAuction.FulfillmentService.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceAuction.FulfillmentService.Persistence.Configurations
{
    internal static class ConfigurationExtensions
    {
        public static PropertyBuilder<string> RequiredCode(
            this PropertyBuilder<string> property,
            int maxLength) => property.IsRequired().HasMaxLength(maxLength);

        public static PropertyBuilder<byte[]> RowVersion(
            this PropertyBuilder<byte[]> property) => property.IsRowVersion().IsConcurrencyToken();
    }

    public sealed class WarehouseConfiguration : IEntityTypeConfiguration<Warehouse>
    {
        public void Configure(EntityTypeBuilder<Warehouse> builder)
        {
            builder.ToTable("Warehouses", FulfillmentDbContext.Schema, table =>
            {
                table.HasCheckConstraint("CK_Warehouses_Status", "[status] IN ('ACTIVE','INACTIVE','DELETED')");
            });
            builder.HasKey(x => x.Id);
            builder.Property(x => x.WarehouseCode).RequiredCode(100);
            builder.Property(x => x.Name).RequiredCode(255);
            builder.Property(x => x.AddressJson).IsRequired();
            builder.Property(x => x.TimezoneId).RequiredCode(100);
            builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
            builder.Property(x => x.StatusChangeReason).HasMaxLength(500);
            builder.Property(x => x.RowVersion).RowVersion();
            builder.HasIndex(x => x.WarehouseCode).IsUnique();
            builder.HasIndex(x => x.IsDefault).IsUnique().HasFilter("[is_default] = 1 AND [deleted_at] IS NULL");
            builder.HasIndex(x => new { x.Status, x.WarehouseCode });
        }
    }

    public sealed class InventoryRecordConfiguration : IEntityTypeConfiguration<InventoryRecord>
    {
        public void Configure(EntityTypeBuilder<InventoryRecord> builder)
        {
            builder.ToTable("InventoryRecords", FulfillmentDbContext.Schema, table =>
            {
                table.HasCheckConstraint("CK_InventoryRecords_Quantities",
                    "[total_quantity] >= 0 AND [reserved_quantity] >= 0 AND [unavailable_quantity] >= 0 " +
                    "AND [reserved_quantity] + [unavailable_quantity] <= [total_quantity]");
                table.HasCheckConstraint("CK_InventoryRecords_Status", "[status] IN ('ACTIVE','INACTIVE','BLOCKED')");
            });
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
            builder.Property(x => x.AvailableQuantity)
                .HasComputedColumnSql("[total_quantity] - [reserved_quantity] - [unavailable_quantity]", stored: true);
            builder.Property(x => x.CatalogIssuesJson);
            builder.Property(x => x.RowVersion).RowVersion();
            builder.HasIndex(x => new { x.SkuId, x.WarehouseId }).IsUnique();
            builder.HasIndex(x => new { x.SellerUserId, x.Status });
            builder.HasIndex(x => new { x.WarehouseId, x.Status });
            builder.HasOne<Warehouse>().WithMany().HasForeignKey(x => x.WarehouseId).OnDelete(DeleteBehavior.Restrict);
        }
    }

    public sealed class SkuLogisticsProfileConfiguration : IEntityTypeConfiguration<SkuLogisticsProfile>
    {
        public void Configure(EntityTypeBuilder<SkuLogisticsProfile> builder)
        {
            builder.ToTable("SkuLogisticsProfiles", FulfillmentDbContext.Schema, table =>
            {
                table.HasCheckConstraint("CK_SkuLogisticsProfiles_Dimensions",
                    "[weight_grams] > 0 AND [length_cm] > 0 AND [width_cm] > 0 AND [height_cm] > 0");
                table.HasCheckConstraint("CK_SkuLogisticsProfiles_Version", "[profile_version] >= 1");
                table.HasCheckConstraint("CK_SkuLogisticsProfiles_Status", "[status] IN ('ACTIVE','INACTIVE')");
            });
            builder.HasKey(x => x.SkuId);
            builder.Property(x => x.WeightGrams).HasPrecision(18, 3);
            builder.Property(x => x.LengthCm).HasPrecision(18, 2);
            builder.Property(x => x.WidthCm).HasPrecision(18, 2);
            builder.Property(x => x.HeightCm).HasPrecision(18, 2);
            builder.Property(x => x.PackageType).HasMaxLength(50);
            builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
            builder.Property(x => x.SourceType).HasConversion<string>().HasMaxLength(30);
            builder.Property(x => x.RowVersion).RowVersion();
            builder.HasIndex(x => new { x.SellerUserId, x.Status });
        }
    }

    public sealed class InventoryReservationConfiguration : IEntityTypeConfiguration<InventoryReservation>
    {
        public void Configure(EntityTypeBuilder<InventoryReservation> builder)
        {
            builder.ToTable("InventoryReservations", FulfillmentDbContext.Schema, table =>
            {
                table.HasCheckConstraint("CK_InventoryReservations_Status",
                    "[status] IN ('ACTIVE','COMMITTED','RELEASED','EXPIRED')");
                table.HasCheckConstraint("CK_InventoryReservations_ReferenceType",
                    "[reference_type] IN ('CHECKOUT','AUCTION')");
                table.HasCheckConstraint("CK_InventoryReservations_ExtensionCount", "[extension_count] >= 0");
            });
            builder.HasKey(x => x.Id);
            builder.Property(x => x.ClientId).RequiredCode(100);
            builder.Property(x => x.ReferenceType).HasConversion<string>().HasMaxLength(30);
            builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
            builder.Property(x => x.ReserveIdempotencyKey).RequiredCode(150);
            builder.Property(x => x.ReservePayloadHash).RequiredCode(128);
            builder.Property(x => x.ReleaseIdempotencyKey).HasMaxLength(150);
            builder.Property(x => x.ReleasePayloadHash).HasMaxLength(128);
            builder.Property(x => x.ExtendIdempotencyKey).HasMaxLength(150);
            builder.Property(x => x.ExtendPayloadHash).HasMaxLength(128);
            builder.Property(x => x.CommitIdempotencyKey).HasMaxLength(150);
            builder.Property(x => x.CommitEventId).HasMaxLength(150);
            builder.Property(x => x.CommitSourceEventType).HasMaxLength(150);
            builder.Property(x => x.CorrelationId).HasMaxLength(100);
            builder.Property(x => x.TerminalReasonCode).HasMaxLength(100);
            builder.Property(x => x.RowVersion).RowVersion();
            builder.HasIndex(x => new { x.ClientId, x.ReferenceType, x.ReferenceId }).IsUnique();
            builder.HasIndex(x => new { x.ClientId, x.ReserveIdempotencyKey }).IsUnique();
            builder.HasIndex(x => new
            {
                x.ClientId,
                x.ReleaseIdempotencyKey
            })
            .IsUnique()
            .HasFilter(
                "[release_idempotency_key] IS NOT NULL");

            builder.HasIndex(x => new
            {
                x.ClientId,
                x.ExtendIdempotencyKey
            })
            .IsUnique()
            .HasFilter(
                "[extend_idempotency_key] IS NOT NULL");

            builder.HasIndex(x => new
            {
                x.ClientId,
                x.CommitIdempotencyKey
            })
            .IsUnique()
            .HasFilter(
                "[commit_idempotency_key] IS NOT NULL");
            builder.HasIndex(x => x.CommitEventId).IsUnique().HasFilter("[commit_event_id] IS NOT NULL");
            builder.HasIndex(x => new
            {
                x.CommitSourceEventType,
                x.CommitEventId
            })
            .IsUnique()
            .HasFilter("[commit_source_event_type] IS NOT NULL AND [commit_event_id] IS NOT NULL");
            builder.HasIndex(x => x.BoundOrderReadyAt).HasFilter("[bound_order_ready_at] IS NOT NULL");
            builder.HasIndex(x => new { x.Status, x.ExpiresAt });
        }
    }

    public sealed class InventoryReservationItemConfiguration : IEntityTypeConfiguration<InventoryReservationItem>
    {
        public void Configure(EntityTypeBuilder<InventoryReservationItem> builder)
        {
            builder.ToTable("InventoryReservationItems", FulfillmentDbContext.Schema, table =>
                table.HasCheckConstraint("CK_InventoryReservationItems_Quantity", "[quantity] > 0"));
            builder.HasKey(x => x.Id);
            builder.Property(x => x.RequestLineId).RequiredCode(100);
            builder.HasIndex(x => new { x.ReservationId, x.RequestLineId }).IsUnique();
            builder.HasIndex(x => new { x.ReservationId, x.InventoryRecordId }).IsUnique();
            builder.HasIndex(x => new { x.SkuId, x.WarehouseId });
            builder.HasOne<InventoryReservation>().WithMany().HasForeignKey(x => x.ReservationId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<InventoryRecord>().WithMany().HasForeignKey(x => x.InventoryRecordId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Warehouse>().WithMany().HasForeignKey(x => x.WarehouseId).OnDelete(DeleteBehavior.Restrict);
        }
    }

    public sealed class InventoryMovementConfiguration : IEntityTypeConfiguration<InventoryMovement>
    {
        public void Configure(EntityTypeBuilder<InventoryMovement> builder)
        {
            builder.ToTable("InventoryMovements", FulfillmentDbContext.Schema, table =>
            {
                table.HasCheckConstraint("CK_InventoryMovements_Quantity", "[quantity] > 0");
                table.HasCheckConstraint("CK_InventoryMovements_NonNegativeSnapshots",
                    "[total_before] >= 0 AND [total_after] >= 0 AND [reserved_before] >= 0 AND [reserved_after] >= 0 " +
                    "AND [unavailable_before] >= 0 AND [unavailable_after] >= 0 AND [available_before] >= 0 AND [available_after] >= 0");
            });
            builder.HasKey(x => x.Id);
            builder.Property(x => x.MovementType).HasConversion<string>().HasMaxLength(40);
            builder.Property(x => x.ReferenceType).HasConversion<string>().HasMaxLength(40);
            builder.Property(x => x.OperationKey).HasMaxLength(150);
            builder.Property(x => x.ReasonCode).HasMaxLength(100);
            builder.Property(x => x.ActorType).HasConversion<string>().HasMaxLength(30);
            builder.Property(x => x.SourceService).HasMaxLength(100);
            builder.Property(x => x.CorrelationId).HasMaxLength(100);
            builder.Property(x => x.CausationId).HasMaxLength(100);
            builder.HasIndex(x => new { x.InventoryRecordId, x.CreatedAt });
            builder.HasIndex(x => new { x.ReferenceType, x.ReferenceId });
            builder.HasIndex(x => x.OperationKey);
            builder.HasOne<InventoryRecord>().WithMany().HasForeignKey(x => x.InventoryRecordId).OnDelete(DeleteBehavior.Restrict);
        }
    }

    public sealed class InventoryLedgerEntryConfiguration : IEntityTypeConfiguration<InventoryLedgerEntry>
    {
        public void Configure(EntityTypeBuilder<InventoryLedgerEntry> builder)
        {
            builder.ToTable("InventoryLedgerEntries", FulfillmentDbContext.Schema, table =>
            {
                table.HasCheckConstraint("CK_InventoryLedgerEntries_Delta", "[delta_quantity] <> 0");
                table.HasCheckConstraint("CK_InventoryLedgerEntries_Balance", "[balance_after] >= 0");
            });
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Bucket).HasConversion<string>().HasMaxLength(30);
            builder.Property(x => x.EntryType).HasConversion<string>().HasMaxLength(40);
            builder.Property(x => x.ReferenceType).HasConversion<string>().HasMaxLength(40);
            builder.Property(x => x.ReasonCode).HasMaxLength(100);
            builder.Property(x => x.CorrelationId).HasMaxLength(100);
            builder.HasIndex(x => new { x.MovementId, x.Bucket }).IsUnique();
            builder.HasIndex(x => new { x.InventoryRecordId, x.CreatedAt });
            builder.HasIndex(x => new { x.ReferenceType, x.ReferenceId });
            builder.HasOne<InventoryRecord>().WithMany().HasForeignKey(x => x.InventoryRecordId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<InventoryMovement>().WithMany().HasForeignKey(x => x.MovementId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<InventoryLedgerEntry>().WithMany().HasForeignKey(x => x.CorrectionOfEntryId).OnDelete(DeleteBehavior.Restrict);
        }
    }

    public sealed class FulfillmentOrderConfiguration : IEntityTypeConfiguration<FulfillmentOrder>
    {
        public void Configure(EntityTypeBuilder<FulfillmentOrder> builder)
        {
            builder.ToTable("FulfillmentOrders", FulfillmentDbContext.Schema, table =>
            {
                table.HasCheckConstraint("CK_FulfillmentOrders_Status",
                    "[status] IN ('RECEIVED','ALLOCATED','READY_TO_PICK','PICKED','PACKED','READY_TO_HANDOFF','HANDED_OFF','DELIVERED','CANCELLED','EXCEPTION')");
                table.HasCheckConstraint("CK_FulfillmentOrders_SourceType", "[source_type] IN ('CHECKOUT','AUCTION')");
                table.HasCheckConstraint("CK_FulfillmentOrders_CodSnapshot",
                    "([is_cod] = 0 AND [cod_amount] IS NULL AND [cod_currency_code] IS NULL) OR ([is_cod] = 1 AND [cod_amount] >= 0 AND [cod_currency_code] IS NOT NULL)");
            });
            builder.HasKey(x => x.Id);
            builder.Property(x => x.SourceType).HasConversion<string>().HasMaxLength(30);
            builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(40);
            builder.Property(x => x.ShippingAddressJson).IsRequired();
            builder.Property(x => x.OrderCreatedEventId).HasMaxLength(150);
            builder.Property(x => x.OrderReadyEventId).HasMaxLength(150);
            builder.Property(x => x.OrderCancelledEventId).HasMaxLength(150);
            builder.Property(x => x.OrderPaidEventId).HasMaxLength(150);
            builder.Property(x => x.PaymentMethod).HasMaxLength(50);
            builder.Property(x => x.PaymentProvider).HasMaxLength(50);
            builder.Property(x => x.CodAmount).HasPrecision(18, 2);
            builder.Property(x => x.CodCurrencyCode).HasColumnType("char(3)");
            builder.Property(x => x.ExceptionCode).HasMaxLength(100);
            builder.Property(x => x.RowVersion).RowVersion();
            builder.HasIndex(x => x.OrderId).IsUnique();
            builder.HasIndex(x => x.OrderCreatedEventId).IsUnique().HasFilter("[order_created_event_id] IS NOT NULL");
            builder.HasIndex(x => x.OrderReadyEventId).IsUnique().HasFilter("[order_ready_event_id] IS NOT NULL");
            builder.HasIndex(x => x.OrderCancelledEventId).IsUnique().HasFilter("[order_cancelled_event_id] IS NOT NULL");
            builder.HasIndex(x => x.OrderPaidEventId).IsUnique().HasFilter("[order_paid_event_id] IS NOT NULL");
            builder.HasIndex(x => new { x.IsCod, x.Status });
            builder.HasIndex(x => new { x.SellerUserId, x.Status });
            builder.HasIndex(x => new { x.BuyerUserId, x.Status });
            builder.HasIndex(x => new { x.WarehouseId, x.Status });
            builder.HasOne<InventoryReservation>().WithMany().HasForeignKey(x => x.ReservationId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<ShippingQuoteGroup>().WithMany().HasForeignKey(x => x.QuoteGroupId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<ShippingQuote>().WithMany().HasForeignKey(x => x.SelectedQuoteId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Warehouse>().WithMany().HasForeignKey(x => x.WarehouseId).OnDelete(DeleteBehavior.Restrict);
        }
    }

    public sealed class FulfillmentOrderItemConfiguration : IEntityTypeConfiguration<FulfillmentOrderItem>
    {
        public void Configure(EntityTypeBuilder<FulfillmentOrderItem> builder)
        {
            builder.ToTable("FulfillmentOrderItems", FulfillmentDbContext.Schema, table =>
            {
                table.HasCheckConstraint("CK_FulfillmentOrderItems_Quantity", "[quantity] > 0");
                table.HasCheckConstraint("CK_FulfillmentOrderItems_Progress",
                    "0 <= [shipped_quantity] AND [shipped_quantity] <= [packed_quantity] " +
                    "AND [packed_quantity] <= [picked_quantity] AND [picked_quantity] <= [allocated_quantity] " +
                    "AND [allocated_quantity] <= [quantity]");
            });
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
            builder.HasIndex(x => new { x.FulfillmentOrderId, x.OrderItemId }).IsUnique();
            builder.HasIndex(x => new { x.FulfillmentOrderId, x.SkuId }).IsUnique();
            builder.HasOne<FulfillmentOrder>().WithMany().HasForeignKey(x => x.FulfillmentOrderId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<InventoryReservationItem>().WithMany().HasForeignKey(x => x.ReservationItemId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Warehouse>().WithMany().HasForeignKey(x => x.WarehouseId).OnDelete(DeleteBehavior.Restrict);
        }
    }

    public sealed class ShippingQuoteGroupConfiguration : IEntityTypeConfiguration<ShippingQuoteGroup>
    {
        public void Configure(EntityTypeBuilder<ShippingQuoteGroup> builder)
        {
            builder.ToTable("ShippingQuoteGroups", FulfillmentDbContext.Schema, table =>
            {
                table.HasCheckConstraint("CK_ShippingQuoteGroups_Status", "[status] IN ('ACTIVE','EXPIRED','INVALIDATED')");
                table.HasCheckConstraint("CK_ShippingQuoteGroups_Expiry", "[expires_at] > [quoted_at]");
            });
            builder.HasKey(x => x.Id);
            builder.Property(x => x.ClientId).RequiredCode(100);
            builder.Property(x => x.RequestedServiceCode).HasMaxLength(50);
            builder.Property(x => x.InputHash).RequiredCode(128);
            builder.Property(x => x.DestinationHash).RequiredCode(128);
            builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
            builder.Property(x => x.InvalidationReason).HasMaxLength(500);
            builder.HasIndex(x => new { x.ClientId, x.QuoteRequestId }).IsUnique();
            builder.HasIndex(x => new { x.CheckoutId, x.Status });
            builder.HasIndex(x => new { x.Status, x.ExpiresAt });
        }
    }

    public sealed class ShippingQuoteConfiguration : IEntityTypeConfiguration<ShippingQuote>
    {
        public void Configure(EntityTypeBuilder<ShippingQuote> builder)
        {
            builder.ToTable("ShippingQuotes", FulfillmentDbContext.Schema, table =>
            {
                table.HasCheckConstraint("CK_ShippingQuotes_Fee", "[fee] >= 0");
                table.HasCheckConstraint("CK_ShippingQuotes_Eta",
                    "[estimated_delivery_to] IS NULL OR [estimated_delivery_from] IS NULL OR [estimated_delivery_to] >= [estimated_delivery_from]");
                table.HasCheckConstraint("CK_ShippingQuotes_Status", "[status] IN ('ACTIVE','SELECTED','EXPIRED','INVALIDATED')");
            });
            builder.HasKey(x => x.Id);
            builder.Property(x => x.CarrierCode).RequiredCode(50);
            builder.Property(x => x.ServiceCode).RequiredCode(100);
            builder.Property(x => x.CarrierQuoteReference).HasMaxLength(255);
            builder.Property(x => x.Fee).HasPrecision(18, 2);
            builder.Property(x => x.CurrencyCode).IsRequired().HasColumnType("char(3)");
            builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
            builder.Property(x => x.CarrierResponseHash).HasMaxLength(128);
            builder.HasIndex(x => new { x.QuoteGroupId, x.SellerUserId, x.WarehouseId, x.CarrierCode, x.ServiceCode }).IsUnique();
            builder.HasIndex(x => new { x.QuoteGroupId, x.Status });
            builder.HasIndex(x => new { x.CarrierCode, x.ServiceCode, x.ExpiresAt });
            builder.HasOne<ShippingQuoteGroup>().WithMany().HasForeignKey(x => x.QuoteGroupId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Warehouse>().WithMany().HasForeignKey(x => x.WarehouseId).OnDelete(DeleteBehavior.Restrict);
        }
    }

    public sealed class ShipmentConfiguration : IEntityTypeConfiguration<Shipment>
    {
        public void Configure(EntityTypeBuilder<Shipment> builder)
        {
            builder.ToTable("Shipments", FulfillmentDbContext.Schema, table =>
            {
                table.HasCheckConstraint("CK_Shipments_Amounts", "[shipping_fee] >= 0 AND [package_count] >= 0");
                table.HasCheckConstraint("CK_Shipments_Status",
                    "[status] IN ('CREATED','CARRIER_PENDING','READY_TO_PICK','PICKED','PACKED','READY_TO_HANDOFF','HANDED_OFF','PICKED_UP','IN_TRANSIT','DELIVERED','FAILED','RETURNING','RETURNED','CANCELLED','EXCEPTION')");
                table.HasCheckConstraint("CK_Shipments_EstimatedDelivery",
                    "[estimated_delivery_to] IS NULL OR [estimated_delivery_from] IS NULL OR [estimated_delivery_to] >= [estimated_delivery_from]");
                table.HasCheckConstraint("CK_Shipments_CollectionType",
                    "[collection_type] IN ('NONE','COD')");
                table.HasCheckConstraint("CK_Shipments_CodStatus",
                    "[cod_collection_status] IN ('NOT_REQUIRED','PENDING','COLLECTED','FAILED','RECONCILIATION_REQUIRED')");
                table.HasCheckConstraint("CK_Shipments_CodAmount",
                    "([collection_type] = 'NONE' AND [cod_amount] IS NULL AND [cod_currency_code] IS NULL) OR ([collection_type] = 'COD' AND [cod_amount] >= 0 AND [cod_currency_code] IS NOT NULL)");
            });
            builder.HasKey(x => x.Id);
            builder.Property(x => x.CarrierCode).RequiredCode(50);
            builder.Property(x => x.ServiceCode).RequiredCode(100);
            builder.Property(x => x.CarrierShipmentId).HasMaxLength(255);
            builder.Property(x => x.TrackingNumber).HasMaxLength(150);
            builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(40);
            builder.Property(x => x.ShippingFee).HasPrecision(18, 2);
            builder.Property(x => x.CurrencyCode).IsRequired().HasColumnType("char(3)");
            builder.Property(x => x.ReceiverName).RequiredCode(255);
            builder.Property(x => x.ReceiverPhone).RequiredCode(30);
            builder.Property(x => x.ActualWeightGrams).HasPrecision(18, 3);
            builder.Property(x => x.CreateIdempotencyKey).RequiredCode(150);
            builder.Property(x => x.CreatePayloadHash).RequiredCode(128);
            builder.Property(x => x.LastCarrierStatus).HasMaxLength(100);
            builder.Property(x => x.CollectionType).HasConversion<string>().HasMaxLength(30);
            builder.Property(x => x.CodAmount).HasPrecision(18, 2);
            builder.Property(x => x.CodCurrencyCode).HasColumnType("char(3)");
            builder.Property(x => x.CodCollectionStatus).HasConversion<string>().HasMaxLength(40);
            builder.Property(x => x.CodFailureReason).HasMaxLength(500);
            builder.Property(x => x.CodProviderReference).HasMaxLength(255);
            builder.Property(x => x.RowVersion).RowVersion();
            builder.HasIndex(x => x.FulfillmentOrderId).IsUnique();
            builder.HasIndex(x => new { x.CarrierCode, x.TrackingNumber }).IsUnique().HasFilter("[tracking_number] IS NOT NULL");
            builder.HasIndex(x => new { x.CarrierCode, x.CarrierShipmentId }).IsUnique().HasFilter("[carrier_shipment_id] IS NOT NULL");
            builder.HasIndex(x => x.CreateIdempotencyKey).IsUnique();
            builder.HasIndex(x => new { x.OrderId, x.Status });
            builder.HasIndex(x => new { x.CollectionType, x.CodCollectionStatus });
            builder.HasIndex(x => x.CodProviderReference).HasFilter("[cod_provider_reference] IS NOT NULL");
            builder.HasOne<FulfillmentOrder>().WithMany().HasForeignKey(x => x.FulfillmentOrderId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<Warehouse>().WithMany().HasForeignKey(x => x.WarehouseId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<ShippingQuote>().WithMany().HasForeignKey(x => x.QuoteId).OnDelete(DeleteBehavior.Restrict);
        }
    }

    public sealed class ShipmentItemConfiguration : IEntityTypeConfiguration<ShipmentItem>
    {
        public void Configure(EntityTypeBuilder<ShipmentItem> builder)
        {
            builder.ToTable("ShipmentItems", FulfillmentDbContext.Schema, table =>
                table.HasCheckConstraint("CK_ShipmentItems_Quantity", "[quantity] > 0"));
            builder.HasKey(x => x.Id);
            builder.HasIndex(x => new { x.ShipmentId, x.FulfillmentOrderItemId }).IsUnique();
            builder.HasOne<Shipment>().WithMany().HasForeignKey(x => x.ShipmentId).OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<FulfillmentOrderItem>().WithMany().HasForeignKey(x => x.FulfillmentOrderItemId).OnDelete(DeleteBehavior.Restrict);
        }
    }

    public sealed class ShipmentStatusHistoryConfiguration : IEntityTypeConfiguration<ShipmentStatusHistory>
    {
        public void Configure(EntityTypeBuilder<ShipmentStatusHistory> builder)
        {
            builder.ToTable("ShipmentStatusHistory", FulfillmentDbContext.Schema);
            builder.HasKey(x => x.Id);
            builder.Property(x => x.OldStatus).HasConversion<string>().HasMaxLength(40);
            builder.Property(x => x.NewStatus).HasConversion<string>().HasMaxLength(40);
            builder.Property(x => x.CarrierStatus).HasMaxLength(100);
            builder.Property(x => x.RawStatusMasked).HasMaxLength(255);
            builder.Property(x => x.SourceType).HasConversion<string>().HasMaxLength(30);
            builder.Property(x => x.SourceEventId).HasMaxLength(255);
            builder.Property(x => x.ProviderEventId).HasMaxLength(255);
            builder.Property(x => x.IgnoredReason).HasMaxLength(500);
            builder.Property(x => x.ReasonCode).HasMaxLength(100);
            builder.Property(x => x.CorrelationId).HasMaxLength(100);
            builder.HasIndex(x => x.SourceEventId).IsUnique().HasFilter("[source_event_id] IS NOT NULL");
            builder.HasIndex(x => x.ProviderEventId).IsUnique().HasFilter("[provider_event_id] IS NOT NULL");
            builder.HasIndex(x => new { x.ShipmentId, x.IsApplied, x.OccurredAt });
            builder.HasIndex(x => new { x.ShipmentId, x.OccurredAt });
            builder.HasOne<Shipment>().WithMany().HasForeignKey(x => x.ShipmentId).OnDelete(DeleteBehavior.Restrict);
        }
    }

    public sealed class CarrierCallbackConfiguration : IEntityTypeConfiguration<CarrierCallback>
    {
        public void Configure(EntityTypeBuilder<CarrierCallback> builder)
        {
            builder.ToTable("CarrierCallbacks", FulfillmentDbContext.Schema);
            builder.HasKey(x => x.Id);
            builder.Property(x => x.CarrierCode).RequiredCode(50);
            builder.Property(x => x.ProviderEventId).RequiredCode(255);
            builder.Property(x => x.TrackingNumber).HasMaxLength(150);
            builder.Property(x => x.EventType).RequiredCode(100);
            builder.Property(x => x.CarrierStatus).RequiredCode(100);
            builder.Property(x => x.MappedStatus).HasConversion<string>().HasMaxLength(40);
            builder.Property(x => x.PayloadHash).RequiredCode(128);
            builder.Property(x => x.ProcessedStatus).HasConversion<string>().HasMaxLength(30);
            builder.Property(x => x.CorrelationId).HasMaxLength(100);
            builder.HasIndex(x => new { x.CarrierCode, x.ProviderEventId }).IsUnique();
            builder.HasIndex(x => new { x.CarrierCode, x.TrackingNumber });
            builder.HasIndex(x => new { x.ProcessedStatus, x.ReceivedAt });
            builder.HasOne<Shipment>().WithMany().HasForeignKey(x => x.ShipmentId).OnDelete(DeleteBehavior.Restrict);
        }
    }

    public sealed class CarrierPerformanceProjectionConfiguration : IEntityTypeConfiguration<CarrierPerformanceProjection>
    {
        public void Configure(EntityTypeBuilder<CarrierPerformanceProjection> builder)
        {
            builder.ToTable("CarrierPerformanceProjections", FulfillmentDbContext.Schema, table =>
            {
                table.HasCheckConstraint("CK_CarrierPerformanceProjection_Counters",
                    "[quote_request_count] >= 0 AND [quote_success_count] >= 0 AND [shipment_create_count] >= 0 " +
                    "AND [shipment_create_success_count] >= 0 AND [delivered_count] >= 0 AND [failed_count] >= 0 AND [returned_count] >= 0");
            });
            builder.HasKey(x => x.Id);
            builder.Property(x => x.CarrierCode).RequiredCode(50);
            builder.Property(x => x.ServiceCode).RequiredCode(100);
            builder.Property(x => x.HealthStatus).HasConversion<string>().HasMaxLength(30);
            builder.Property(x => x.AverageQuoteResponseMs).HasPrecision(18, 2);
            builder.Property(x => x.AverageCreateResponseMs).HasPrecision(18, 2);
            builder.Property(x => x.AverageDeliveryHours).HasPrecision(18, 2);
            builder.Property(x => x.DeliverySuccessRate).HasPrecision(9, 6);
            builder.Property(x => x.RowVersion).RowVersion();
            builder.HasIndex(x => new { x.CarrierCode, x.ServiceCode }).IsUnique();
        }
    }

    public sealed class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessage>
    {
        public void Configure(EntityTypeBuilder<OutboxMessage> builder)
        {
            builder.ToTable("OutboxMessages", FulfillmentDbContext.Schema, table =>
            {
                table.HasCheckConstraint("CK_OutboxMessages_EventVersion", "[event_version] >= 1");
                table.HasCheckConstraint("CK_OutboxMessages_RetryCount", "[retry_count] >= 0");
            });
            builder.HasKey(x => x.Id);
            builder.Property(x => x.EventType).RequiredCode(150);
            builder.Property(x => x.AggregateType).RequiredCode(100);
            builder.Property(x => x.CorrelationId).HasMaxLength(100);
            builder.Property(x => x.CausationId).HasMaxLength(100);
            builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
            builder.HasIndex(x => new { x.Status, x.NextRetryAt, x.CreatedAt });
            builder.HasIndex(x => new { x.AggregateType, x.AggregateId, x.CreatedAt });
            builder.HasIndex(x => new { x.EventType, x.OccurredAt });
        }
    }

    public sealed class InboxMessageConfiguration : IEntityTypeConfiguration<InboxMessage>
    {
        public void Configure(EntityTypeBuilder<InboxMessage> builder)
        {
            builder.ToTable("InboxMessages", FulfillmentDbContext.Schema, table =>
            {
                table.HasCheckConstraint("CK_InboxMessages_EventVersion", "[event_version] >= 1");
                table.HasCheckConstraint("CK_InboxMessages_RetryCount", "[retry_count] >= 0");
            });
            builder.HasKey(x => x.Id);
            builder.Property(x => x.MessageId).RequiredCode(150);
            builder.Property(x => x.EventType).RequiredCode(150);
            builder.Property(x => x.Producer).RequiredCode(100);
            builder.Property(x => x.PayloadHash).RequiredCode(128);
            builder.Property(x => x.CorrelationId).HasMaxLength(100);
            builder.Property(x => x.CausationId).HasMaxLength(100);
            builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(30);
            builder.HasIndex(x => x.MessageId).IsUnique();
            builder.HasIndex(x => new { x.Status, x.NextRetryAt, x.ReceivedAt });
            builder.HasIndex(x => new { x.Producer, x.EventType, x.ReceivedAt });
            builder.HasIndex(x => x.AggregateId);
        }
    }

}
