using ECommerceAuction.FulfillmentService.Application.Abstractions.Messaging;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceAuction.FulfillmentService.Infrastructure.Messaging
{
    /// <summary>
    /// Development-only publisher used so Checkpoint 1 resolves through DI before the
    /// shared RabbitMQ transport is connected. Replace this registration with the team's
    /// RabbitMQ publisher in integration environments; the Outbox contract does not change.
    /// </summary>
    public sealed class DevelopmentIntegrationEventPublisher(
        ILogger<DevelopmentIntegrationEventPublisher> logger) : IIntegrationEventPublisher
    {
        public Task PublishAsync(
            OutboxDispatchMessage message,
            CancellationToken cancellationToken)
        {
            logger.LogInformation(
                "Development event publish: {EventId} {EventType} v{Version} aggregate={AggregateType}/{AggregateId}",
                message.EventId,
                message.EventType,
                message.EventVersion,
                message.AggregateType,
                message.AggregateId);
            return Task.CompletedTask;
        }
    }

}
