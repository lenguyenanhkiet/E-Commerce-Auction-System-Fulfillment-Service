using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceAuction.FulfillmentService.Application.Abstractions.Messaging
{
    public interface IOutboxWriter
    {
        void Add<TData>(
            string eventType,
            int eventVersion,
            string aggregateType,
            Guid aggregateId,
            TData data,
            string? correlationId,
            string? causationId,
            DateTime occurredAtUtc);
    }

    public interface IOutboxRepository
    {
        Task<IReadOnlyList<OutboxDispatchMessage>> ClaimBatchAsync(
            int batchSize,
            DateTime utcNow,
            CancellationToken cancellationToken);

        Task MarkPublishedAsync(Guid eventId, DateTime publishedAtUtc, CancellationToken cancellationToken);
        Task MarkFailedAsync(Guid eventId, string error, DateTime nextRetryAtUtc, CancellationToken cancellationToken);
    }

    public interface IIntegrationEventPublisher
    {
        Task PublishAsync(OutboxDispatchMessage message, CancellationToken cancellationToken);
    }

    public sealed record InboxReceiveRequest(
        string MessageId,
        string EventType,
        int EventVersion,
        string Producer,
        Guid? AggregateId,
        string Payload,
        string? CorrelationId,
        string? CausationId,
        DateTime ReceivedAtUtc);

    public sealed record InboxReceiveResult(
        Guid InboxId,
        bool IsDuplicate,
        bool PayloadConflict,
        string Status);

    public sealed record InboxDispatchMessage(
        Guid InboxId,
        string MessageId,
        string EventType,
        int EventVersion,
        string Producer,
        Guid? AggregateId,
        string Payload,
        string? CorrelationId,
        string? CausationId,
        int RetryCount);

    public interface IInboxStore
    {
        Task<InboxReceiveResult> ReceiveAsync(
            InboxReceiveRequest request,
            CancellationToken cancellationToken);

        Task<IReadOnlyList<InboxDispatchMessage>> ClaimBatchAsync(
            int batchSize,
            DateTime utcNow,
            TimeSpan leaseTimeout,
            CancellationToken cancellationToken);

        Task MarkProcessedAsync(Guid inboxId, DateTime processedAtUtc, CancellationToken cancellationToken);

        Task MarkFailedAsync(
            Guid inboxId,
            string error,
            DateTime? nextRetryAtUtc,
            bool deadLetter,
            CancellationToken cancellationToken);
    }

}
