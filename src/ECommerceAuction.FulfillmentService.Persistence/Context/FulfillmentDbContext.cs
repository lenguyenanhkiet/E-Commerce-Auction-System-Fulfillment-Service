using ECommerceAuction.FulfillmentService.Application.Abstractions.Persistence;
using ECommerceAuction.FulfillmentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceAuction.FulfillmentService.Persistence.Context
{
    public sealed class FulfillmentDbContext(DbContextOptions<FulfillmentDbContext> options)
        : DbContext(options), IUnitOfWork
    {
        public const string Schema = "fulfillment";

        public DbSet<Warehouse> Warehouses => Set<Warehouse>();
        public DbSet<InventoryRecord> InventoryRecords => Set<InventoryRecord>();
        public DbSet<SkuLogisticsProfile> SkuLogisticsProfiles => Set<SkuLogisticsProfile>();
        public DbSet<InventoryReservation> InventoryReservations => Set<InventoryReservation>();
        public DbSet<InventoryReservationItem> InventoryReservationItems => Set<InventoryReservationItem>();
        public DbSet<InventoryMovement> InventoryMovements => Set<InventoryMovement>();
        public DbSet<InventoryLedgerEntry> InventoryLedgerEntries => Set<InventoryLedgerEntry>();
        public DbSet<FulfillmentOrder> FulfillmentOrders => Set<FulfillmentOrder>();
        public DbSet<FulfillmentOrderItem> FulfillmentOrderItems => Set<FulfillmentOrderItem>();
        public DbSet<ShippingQuoteGroup> ShippingQuoteGroups => Set<ShippingQuoteGroup>();
        public DbSet<ShippingQuote> ShippingQuotes => Set<ShippingQuote>();
        public DbSet<Shipment> Shipments => Set<Shipment>();
        public DbSet<ShipmentItem> ShipmentItems => Set<ShipmentItem>();
        public DbSet<ShipmentStatusHistory> ShipmentStatusHistory => Set<ShipmentStatusHistory>();
        public DbSet<CarrierCallback> CarrierCallbacks => Set<CarrierCallback>();
        public DbSet<CarrierPerformanceProjection> CarrierPerformanceProjections => Set<CarrierPerformanceProjection>();
        public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();
        public DbSet<InboxMessage> InboxMessages => Set<InboxMessage>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema(Schema);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(FulfillmentDbContext).Assembly);
            ApplySnakeCaseColumnNames(modelBuilder);
            base.OnModelCreating(modelBuilder);
        }

        public override int SaveChanges(bool acceptAllChangesOnSuccess)
        {
            EnforceAppendOnlyEntities();
            return base.SaveChanges(acceptAllChangesOnSuccess);
        }

        public override Task<int> SaveChangesAsync(
            bool acceptAllChangesOnSuccess,
            CancellationToken cancellationToken = default)
        {
            EnforceAppendOnlyEntities();
            return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }

        private void EnforceAppendOnlyEntities()
        {
            Type[] appendOnlyTypes =
            [
                typeof(InventoryMovement),
            typeof(InventoryLedgerEntry),
            typeof(ShipmentStatusHistory)
            ];

            foreach (EntityEntry entry in ChangeTracker.Entries())
            {
                if (!appendOnlyTypes.Contains(entry.Entity.GetType()))
                {
                    continue;
                }

                if (entry.State is EntityState.Modified or EntityState.Deleted)
                {
                    throw new InvalidOperationException(
                        $"{entry.Entity.GetType().Name} is append-only and cannot be updated or deleted.");
                }
            }
        }

        private static void ApplySnakeCaseColumnNames(ModelBuilder modelBuilder)
        {
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    property.SetColumnName(ToSnakeCase(property.Name));
                }
            }
        }

        private static string ToSnakeCase(string value)
        {
            var builder = new StringBuilder(value.Length + 8);
            for (int index = 0; index < value.Length; index++)
            {
                char current = value[index];
                if (char.IsUpper(current) && index > 0)
                {
                    builder.Append('_');
                }
                builder.Append(char.ToLowerInvariant(current));
            }
            return builder.ToString();
        }
    }

}
