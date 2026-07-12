using Microsoft.AspNetCore.Authorization;

namespace ECommerceAuction.FulfillmentService.Api.Authorization;

public sealed record PrivilegeRequirement(string Privilege) : IAuthorizationRequirement;
