using ECommerceAuction.FulfillmentService.Application.Abstractions.Messaging;
using ECommerceAuction.FulfillmentService.Domain.Entities;
using ECommerceAuction.FulfillmentService.Persistence.Context;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace ECommerceAuction.FulfillmentService.Persistence.Messaging
{
    public sealed class EfOutboxWriter(FulfillmentDbContext dbContext) : IOutboxWriter
    {
        private static readonly JsonSerializerOptions SerializerOptions = new(JsonSerializerDefaults.Web);

        public void Add<TData>(
            string eventType,
            int eventVersion,
            string aggregateType,
            Guid aggregateId,
            TData data,
            string? correlationId,
            string? causationId,
            DateTime occurredAtUtc)
        {
            if (eventVersion < 1)
                throw new ArgumentOutOfRangeException(nameof(eventVersion));

            Guid eventId = Guid.NewGuid();
            var envelope = new EventEnvelope<TData>(
                eventId,
                eventType,
                eventVersion,
                "fulfillment-service",
                aggregateType,
                aggregateId,
                occurredAtUtc,
                correlationId,
                causationId,
                data);

            dbContext.OutboxMessages.Add(OutboxMessage.Create(
                eventId,
                eventType,
                eventVersion,
                aggregateType,
                aggregateId,
                JsonSerializer.Serialize(envelope, SerializerOptions),
                correlationId,
                causationId,
                occurredAtUtc));
        }
    }

}
