using Microsoft.AspNetCore.Authorization;

namespace ECommerceAuction.FulfillmentService.Api.Authorization;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class RequirePrivilegeAttribute : AuthorizeAttribute
{
    public const string PolicyPrefix = "Privilege:";

    public RequirePrivilegeAttribute(string privilege)
    {
        Policy = PolicyPrefix + privilege;
    }
}
