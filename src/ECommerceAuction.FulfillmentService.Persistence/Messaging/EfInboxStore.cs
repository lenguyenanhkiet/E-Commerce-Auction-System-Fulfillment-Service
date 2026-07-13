using ECommerceAuction.FulfillmentService.Application.Abstractions.Messaging;
using ECommerceAuction.FulfillmentService.Domain.Entities;
using ECommerceAuction.FulfillmentService.Persistence.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace ECommerceAuction.FulfillmentService.Persistence.Messaging
{
    public sealed class EfInboxStore(
        FulfillmentDbContext dbContext,
        ICanonicalPayloadHasher payloadHasher) : IInboxStore
    {
        public async Task<InboxReceiveResult> ReceiveAsync(
            InboxReceiveRequest request,
            CancellationToken cancellationToken)
        {
            if (request.EventVersion < 1)
                throw new ArgumentOutOfRangeException(nameof(request.EventVersion));
            if (string.IsNullOrWhiteSpace(request.MessageId))
                throw new ArgumentException("messageId is required.", nameof(request));

            string payloadHash = payloadHasher.HashJson(request.Payload);
            InboxMessage? existing = await dbContext.InboxMessages
                .AsNoTracking()
                .SingleOrDefaultAsync(x => x.MessageId == request.MessageId, cancellationToken);

            if (existing is not null)
            {
                return new InboxReceiveResult(
                    existing.Id,
                    IsDuplicate: true,
                    PayloadConflict: !string.Equals(existing.PayloadHash, payloadHash, StringComparison.Ordinal),
                    existing.Status.ToString());
            }

            InboxMessage message = InboxMessage.Receive(
                request.MessageId,
                request.EventType,
                request.EventVersion,
                request.Producer,
                request.AggregateId,
                request.Payload,
                payloadHash,
                request.CorrelationId,
                request.CausationId,
                request.ReceivedAtUtc);

            dbContext.InboxMessages.Add(message);

            try
            {
                await dbContext.SaveChangesAsync(cancellationToken);
                return new InboxReceiveResult(message.Id, false, false, message.Status.ToString());
            }
            catch (DbUpdateException exception)
                when (IsUniqueConstraintViolation(exception))
            {
                dbContext.Entry(message).State =
                    EntityState.Detached;

                existing = await dbContext.InboxMessages
                    .AsNoTracking()
                    .SingleAsync(
                        x => x.MessageId == request.MessageId,
                        cancellationToken);

                return new InboxReceiveResult(
                    existing.Id,
                    IsDuplicate: true,
                    PayloadConflict: !string.Equals(
                        existing.PayloadHash,
                        payloadHash,
                        StringComparison.Ordinal),
                    existing.Status.ToString());
            }
        }


        public async Task<IReadOnlyList<InboxDispatchMessage>> ClaimBatchAsync(
            int batchSize,
            DateTime utcNow,
            TimeSpan leaseTimeout,
            CancellationToken cancellationToken)
        {
            if (batchSize is < 1 or > 500)
                throw new ArgumentOutOfRangeException(nameof(batchSize));
            if (leaseTimeout <= TimeSpan.Zero)
                throw new ArgumentOutOfRangeException(nameof(leaseTimeout));

            DateTime staleLockBefore = utcNow.Subtract(leaseTimeout);
            await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

            List<InboxMessage> messages = await dbContext.InboxMessages
                .FromSqlInterpolated($"""
                SELECT TOP ({batchSize}) *
                FROM [fulfillment].[InboxMessages] WITH (UPDLOCK, READPAST, ROWLOCK)
                WHERE (([status] = 'RECEIVED' OR [status] = 'FAILED')
                       AND ([next_retry_at] IS NULL OR [next_retry_at] <= {utcNow}))
                   OR ([status] = 'PROCESSING' AND [locked_at] <= {staleLockBefore})
                ORDER BY [received_at]
                """)
                .ToListAsync(cancellationToken);

            foreach (InboxMessage message in messages)
            {
                message.MarkProcessing(utcNow);
            }

            await dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return messages.Select(message => new InboxDispatchMessage(
                message.Id,
                message.MessageId,
                message.EventType,
                message.EventVersion,
                message.Producer,
                message.AggregateId,
                message.Payload,
                message.CorrelationId,
                message.CausationId,
                message.RetryCount)).ToArray();
        }

        public async Task MarkProcessedAsync(
            Guid inboxId,
            DateTime processedAtUtc,
            CancellationToken cancellationToken)
        {
            InboxMessage message = await dbContext.InboxMessages
                .SingleAsync(x => x.Id == inboxId, cancellationToken);
            message.MarkProcessed(processedAtUtc);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task MarkFailedAsync(
            Guid inboxId,
            string error,
            DateTime? nextRetryAtUtc,
            bool deadLetter,
            CancellationToken cancellationToken)
        {
            InboxMessage message = await dbContext.InboxMessages
                .SingleAsync(x => x.Id == inboxId, cancellationToken);
            message.MarkFailed(error, nextRetryAtUtc, deadLetter);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        private static bool IsUniqueConstraintViolation(
    DbUpdateException exception)
        {
            return exception.InnerException is SqlException sqlException &&
                   sqlException.Number is 2601 or 2627;
        }
    }

    }
