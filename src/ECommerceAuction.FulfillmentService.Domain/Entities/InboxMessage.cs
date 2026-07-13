using ECommerceAuction.FulfillmentService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceAuction.FulfillmentService.Domain.Entities
{
    public sealed class InboxMessage
    {
        private InboxMessage() { }

        public Guid Id { get; private set; }
        public string MessageId { get; private set; } = string.Empty;
        public string EventType { get; private set; } = string.Empty;
        public int EventVersion { get; private set; } = 1;
        public string Producer { get; private set; } = string.Empty;
        public Guid? AggregateId { get; private set; }
        public string Payload { get; private set; } = string.Empty;
        public string PayloadHash { get; private set; } = string.Empty;
        public string? CorrelationId { get; private set; }
        public string? CausationId { get; private set; }
        public InboxStatus Status { get; private set; } = InboxStatus.RECEIVED;
        public int RetryCount { get; private set; }
        public DateTime? NextRetryAt { get; private set; }
        public string? LastError { get; private set; }
        public DateTime ReceivedAt { get; private set; }
        public DateTime? LockedAt { get; private set; }
        public DateTime? ProcessedAt { get; private set; }

        public static InboxMessage Receive(
            string messageId,
            string eventType,
            int eventVersion,
            string producer,
            Guid? aggregateId,
            string payload,
            string payloadHash,
            string? correlationId,
            string? causationId,
            DateTime receivedAtUtc)
        {
            return new InboxMessage
            {
                Id = Guid.NewGuid(),
                MessageId = messageId,
                EventType = eventType,
                EventVersion = eventVersion,
                Producer = producer,
                AggregateId = aggregateId,
                Payload = payload,
                PayloadHash = payloadHash,
                CorrelationId = correlationId,
                CausationId = causationId,
                Status = InboxStatus.RECEIVED,
                ReceivedAt = receivedAtUtc
            };
        }

        public void MarkProcessing(DateTime lockedAtUtc)
        {
            Status = InboxStatus.PROCESSING;
            LockedAt = lockedAtUtc;
        }

        public void MarkProcessed(DateTime processedAtUtc)
        {
            Status = InboxStatus.PROCESSED;
            ProcessedAt = processedAtUtc;
            LockedAt = null;
            NextRetryAt = null;
            LastError = null;
        }

        public void MarkFailed(string error, DateTime? nextRetryAtUtc, bool deadLetter)
        {
            Status = deadLetter ? InboxStatus.DEAD_LETTER : InboxStatus.FAILED;
            RetryCount++;
            LastError = error;
            NextRetryAt = nextRetryAtUtc;
            LockedAt = null;
        }
    }

}
