using ECommerceAuction.FulfillmentService.Application.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace ECommerceAuction.FulfillmentService.Api.Authorization;

public sealed class PrivilegePolicyProvider(IOptions<AuthorizationOptions> options)
    : DefaultAuthorizationPolicyProvider(options)
{
    public override Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        if (!policyName.StartsWith(
                RequirePrivilegeAttribute.PolicyPrefix,
                StringComparison.Ordinal))
        {
            return base.GetPolicyAsync(policyName);
        }

        string privilege = policyName[RequirePrivilegeAttribute.PolicyPrefix.Length..];
        var policy = new AuthorizationPolicyBuilder(FulfillmentAuthenticationSchemes.UserJwt)
            .RequireAuthenticatedUser()
            .AddRequirements(new PrivilegeRequirement(privilege))
            .Build();

        return Task.FromResult<AuthorizationPolicy?>(policy);
    }
}
