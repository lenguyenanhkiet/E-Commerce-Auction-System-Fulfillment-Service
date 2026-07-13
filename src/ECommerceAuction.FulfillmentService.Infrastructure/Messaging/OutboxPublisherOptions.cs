using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceAuction.FulfillmentService.Infrastructure.Messaging
{
    public sealed class OutboxPublisherOptions
    {
        public const string SectionName = "Messaging:OutboxPublisher";
        public int BatchSize { get; init; } = 50;
        public int PollIntervalMilliseconds { get; init; } = 1000;
        public int MaximumRetryDelaySeconds { get; init; } = 300;
    }

}
