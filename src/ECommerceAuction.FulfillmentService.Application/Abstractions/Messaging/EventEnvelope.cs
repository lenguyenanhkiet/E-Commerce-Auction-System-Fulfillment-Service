using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceAuction.FulfillmentService.Application.Abstractions.Messaging
{
    public sealed record EventEnvelope<TData>(
        Guid EventId,
        string EventType,
        int EventVersion,
        string Producer,
        string AggregateType,
        Guid AggregateId,
        DateTime OccurredAtUtc,
        string? CorrelationId,
        string? CausationId,
        TData Data);

    public sealed record OutboxDispatchMessage(
        Guid EventId,
        string EventType,
        int EventVersion,
        string AggregateType,
        Guid AggregateId,
        string Payload,
        string? CorrelationId,
        string? CausationId,
        DateTime OccurredAtUtc,
        int RetryCount);

}
