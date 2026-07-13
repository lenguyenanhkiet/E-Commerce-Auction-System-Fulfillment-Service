using ECommerceAuction.FulfillmentService.Application.Abstractions.Messaging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceAuction.FulfillmentService.Infrastructure.Messaging
{
    public sealed class OutboxPublisherWorker(
        IServiceScopeFactory scopeFactory,
        IOptions<OutboxPublisherOptions> options,
        ILogger<OutboxPublisherWorker> logger) : BackgroundService
    {
        private readonly OutboxPublisherOptions _options = options.Value;

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(
                TimeSpan.FromMilliseconds(_options.PollIntervalMilliseconds));

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await PublishBatchAsync(stoppingToken);
                }
                catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception exception)
                {
                    logger.LogError(exception, "Outbox publisher iteration failed.");
                }

                if (!await timer.WaitForNextTickAsync(stoppingToken))
                {
                    break;
                }
            }
        }

        private async Task PublishBatchAsync(CancellationToken cancellationToken)
        {
            using IServiceScope scope = scopeFactory.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<IOutboxRepository>();
            var publisher = scope.ServiceProvider.GetRequiredService<IIntegrationEventPublisher>();

            IReadOnlyList<OutboxDispatchMessage> messages = await repository.ClaimBatchAsync(
                _options.BatchSize,
                DateTime.UtcNow,
                cancellationToken);

            foreach (OutboxDispatchMessage message in messages)
            {
                try
                {
                    await publisher.PublishAsync(message, cancellationToken);
                    await repository.MarkPublishedAsync(
                        message.EventId,
                        DateTime.UtcNow,
                        cancellationToken);
                }
                catch (Exception exception)
                {
                    int retryExponent = Math.Min(8, message.RetryCount + 1);
                    int delaySeconds = Math.Min(
                        _options.MaximumRetryDelaySeconds,
                        (int)Math.Pow(2, retryExponent));

                    await repository.MarkFailedAsync(
                        message.EventId,
                        SanitizeError(exception),
                        DateTime.UtcNow.AddSeconds(delaySeconds),
                        cancellationToken);

                    logger.LogWarning(
                        exception,
                        "Publishing outbox event {EventId} ({EventType}) failed.",
                        message.EventId,
                        message.EventType);
                }
            }
        }

        private static string SanitizeError(Exception exception)
        {
            string value = $"{exception.GetType().Name}: {exception.Message}";
            return value.Length <= 2000 ? value : value[..2000];
        }
    }

}
