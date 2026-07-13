using ECommerceAuction.FulfillmentService.Application.Abstractions.Messaging;
using ECommerceAuction.FulfillmentService.Domain.Entities;
using ECommerceAuction.FulfillmentService.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace ECommerceAuction.FulfillmentService.Persistence.Messaging;

public sealed class EfOutboxRepository(
    FulfillmentDbContext dbContext)
    : IOutboxRepository
{
    public async Task<IReadOnlyList<OutboxDispatchMessage>> ClaimBatchAsync(
        int batchSize,
        DateTime utcNow,
        CancellationToken cancellationToken)
    {
        if (batchSize is < 1 or > 500)
        {
            throw new ArgumentOutOfRangeException(nameof(batchSize));
        }

        await using var transaction =
            await dbContext.Database.BeginTransactionAsync(
                cancellationToken);

        IQueryable<OutboxMessage> claimQuery =
            RelationalQueryableExtensions.FromSqlInterpolated(
                dbContext.OutboxMessages,
                $"""
                SELECT TOP ({batchSize}) *
                FROM [fulfillment].[OutboxMessages]
                     WITH (UPDLOCK, READPAST, ROWLOCK)
                WHERE
                    (
                        ([status] = 'PENDING' OR [status] = 'FAILED')
                        AND
                        (
                            [next_retry_at] IS NULL
                            OR [next_retry_at] <= {utcNow}
                        )
                    )
                    OR
                    (
                        [status] = 'PROCESSING'
                        AND [locked_at] <= {utcNow.AddMinutes(-5)}
                    )
                ORDER BY [created_at]
                """);

        List<OutboxMessage> messages =
            await EntityFrameworkQueryableExtensions.ToListAsync(
                claimQuery,
                cancellationToken);

        foreach (OutboxMessage message in messages)
        {
            message.MarkProcessing(utcNow);
        }

        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return messages
            .Select(message => new OutboxDispatchMessage(
                message.Id,
                message.EventType,
                message.EventVersion,
                message.AggregateType,
                message.AggregateId,
                message.Payload,
                message.CorrelationId,
                message.CausationId,
                message.OccurredAt,
                message.RetryCount))
            .ToArray();
    }

    public async Task MarkPublishedAsync(
        Guid eventId,
        DateTime publishedAtUtc,
        CancellationToken cancellationToken)
    {
        OutboxMessage message =
            await FindRequiredAsync(
                eventId,
                cancellationToken);

        message.MarkPublished(publishedAtUtc);

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task MarkFailedAsync(
        Guid eventId,
        string error,
        DateTime nextRetryAtUtc,
        CancellationToken cancellationToken)
    {
        OutboxMessage message =
            await FindRequiredAsync(
                eventId,
                cancellationToken);

        message.MarkFailed(
            error,
            nextRetryAtUtc);

        await dbContext.SaveChangesAsync(cancellationToken);
    }

    private async Task<OutboxMessage> FindRequiredAsync(
        Guid eventId,
        CancellationToken cancellationToken)
    {
        OutboxMessage? message =
            await dbContext.OutboxMessages.FindAsync(
                new object[] { eventId },
                cancellationToken);

        return message
            ?? throw new InvalidOperationException(
                $"Outbox message '{eventId}' was not found.");
    }
}