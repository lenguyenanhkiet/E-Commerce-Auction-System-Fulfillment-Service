namespace ECommerceAuction.FulfillmentService.Api.Authentication
{
    public sealed class UserJwtOptions
    {
        public const string SectionName = "Authentication:UserJwt";
        public string Issuer { get; init; } = "ECommerceAuction.UserService";
        public string Audience { get; init; } = "ECommerceAuctionClient";
        public string? MetadataAddress { get; init; }
        public string? SymmetricSigningKey { get; init; }
        public bool RequireHttpsMetadata { get; init; } = true;
    }

    public sealed class ServiceJwtOptions
    {
        public const string SectionName = "Authentication:ServiceJwt";
        public string Issuer { get; init; } = "ECommerceAuction.UserService";
        public string Audience { get; init; } = "fulfillment-service";
        public string? MetadataAddress { get; init; }
        public string? SymmetricSigningKey { get; init; }
        public bool RequireHttpsMetadata { get; init; } = true;
    }

}
