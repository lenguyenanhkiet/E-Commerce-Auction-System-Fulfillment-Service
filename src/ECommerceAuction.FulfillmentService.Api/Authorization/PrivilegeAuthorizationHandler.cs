using ECommerceAuction.FulfillmentService.Application.Security;
using Microsoft.AspNetCore.Authorization;

namespace ECommerceAuction.FulfillmentService.Api.Authorization;

public sealed class PrivilegeAuthorizationHandler
    : AuthorizationHandler<PrivilegeRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PrivilegeRequirement requirement)
    {
        bool hasPrivilege = context.User.Claims
            .Where(claim => string.Equals(
                claim.Type,
                FulfillmentClaimTypes.Privilege,
                StringComparison.Ordinal))
            .SelectMany(claim => claim.Value.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            .Contains(requirement.Privilege, StringComparer.OrdinalIgnoreCase);

        if (hasPrivilege)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}
