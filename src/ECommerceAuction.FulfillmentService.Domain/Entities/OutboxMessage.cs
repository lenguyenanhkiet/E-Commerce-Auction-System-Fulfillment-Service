using ECommerceAuction.FulfillmentService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceAuction.FulfillmentService.Domain.Entities
{
    public sealed class OutboxMessage
    {
        private OutboxMessage() { }

        public Guid Id { get; private set; }
        public string EventType { get; private set; } = string.Empty;
        public int EventVersion { get; private set; } = 1;
        public string AggregateType { get; private set; } = string.Empty;
        public Guid AggregateId { get; private set; }
        public string Payload { get; private set; } = string.Empty;
        public string? CorrelationId { get; private set; }
        public string? CausationId { get; private set; }
        public OutboxStatus Status { get; private set; } = OutboxStatus.PENDING;
        public int RetryCount { get; private set; }
        public DateTime? NextRetryAt { get; private set; }
        public string? LastError { get; private set; }
        public DateTime OccurredAt { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? LockedAt { get; private set; }
        public DateTime? PublishedAt { get; private set; }

        public static OutboxMessage Create(
            Guid id,
            string eventType,
            int eventVersion,
            string aggregateType,
            Guid aggregateId,
            string payload,
            string? correlationId,
            string? causationId,
            DateTime occurredAtUtc)
        {
            return new OutboxMessage
            {
                Id = id,
                EventType = eventType,
                EventVersion = eventVersion,
                AggregateType = aggregateType,
                AggregateId = aggregateId,
                Payload = payload,
                CorrelationId = correlationId,
                CausationId = causationId,
                Status = OutboxStatus.PENDING,
                OccurredAt = occurredAtUtc,
                CreatedAt = DateTime.UtcNow
            };
        }

        public void MarkProcessing(DateTime lockedAtUtc)
        {
            Status = OutboxStatus.PROCESSING;
            LockedAt = lockedAtUtc;
        }

        public void MarkPublished(DateTime publishedAtUtc)
        {
            Status = OutboxStatus.PUBLISHED;
            PublishedAt = publishedAtUtc;
            LockedAt = null;
            NextRetryAt = null;
            LastError = null;
        }

        public void MarkFailed(string error, DateTime nextRetryAtUtc)
        {
            Status = OutboxStatus.FAILED;
            RetryCount++;
            LastError = error;
            NextRetryAt = nextRetryAtUtc;
            LockedAt = null;
        }
    }

}
