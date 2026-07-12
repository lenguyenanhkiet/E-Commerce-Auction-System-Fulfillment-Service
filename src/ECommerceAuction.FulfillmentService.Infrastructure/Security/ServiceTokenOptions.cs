using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceAuction.FulfillmentService.Infrastructure.Security
{
    public sealed class ServiceTokenOptions
    {
        public const string SectionName = "Authentication:ClientCredentials";
        public string TokenEndpoint { get; init; } = string.Empty;
        public string ClientId { get; init; } = "fulfillment-service";
        public string ClientSecret { get; init; } = string.Empty;
        public int RefreshBeforeExpirySeconds { get; init; } = 60;
    }

}
