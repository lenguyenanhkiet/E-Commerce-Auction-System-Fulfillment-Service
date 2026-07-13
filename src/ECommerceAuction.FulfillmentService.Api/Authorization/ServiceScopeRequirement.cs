using Microsoft.AspNetCore.Authorization;

namespace ECommerceAuction.FulfillmentService.Api.Authorization;

public sealed record ServiceScopeRequirement(
    string RequiredClientId,
    string RequiredScope) : IAuthorizationRequirement;
