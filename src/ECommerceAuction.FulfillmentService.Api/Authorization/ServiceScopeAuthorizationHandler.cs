using System.Security.Claims;
using ECommerceAuction.FulfillmentService.Application.Security;
using Microsoft.AspNetCore.Authorization;

namespace ECommerceAuction.FulfillmentService.Api.Authorization;

public sealed class ServiceScopeAuthorizationHandler
    : AuthorizationHandler<ServiceScopeRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        ServiceScopeRequirement requirement)
    {
        string? tokenUse = context.User.FindFirstValue(FulfillmentClaimTypes.TokenUse);
        string? clientId = context.User.FindFirstValue(FulfillmentClaimTypes.ClientId);

        if (!string.Equals(tokenUse, "service", StringComparison.Ordinal) ||
            !string.Equals(clientId, requirement.RequiredClientId, StringComparison.Ordinal))
        {
            return Task.CompletedTask;
        }

        bool hasScope = context.User.Claims
            .Where(claim =>
                claim.Type is FulfillmentClaimTypes.Scope or FulfillmentClaimTypes.ScopeAlternative)
            .SelectMany(claim => claim.Value.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            .Contains(requirement.RequiredScope, StringComparer.Ordinal);

        if (hasScope)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
