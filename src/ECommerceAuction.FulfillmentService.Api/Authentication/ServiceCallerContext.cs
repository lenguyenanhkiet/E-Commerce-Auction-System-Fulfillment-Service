using System.Security.Claims;
using ECommerceAuction.FulfillmentService.Application.Abstractions.Security;
using ECommerceAuction.FulfillmentService.Application.Security;

namespace ECommerceAuction.FulfillmentService.Api.Authentication;

public sealed class ServiceCallerContext(IHttpContextAccessor httpContextAccessor)
    : IServiceCallerContext
{
    private ClaimsPrincipal Principal => httpContextAccessor.HttpContext?.User
        ?? new ClaimsPrincipal(new ClaimsIdentity());

    public bool IsServiceToken =>
        string.Equals(
            Principal.FindFirstValue(FulfillmentClaimTypes.TokenUse),
            "service",
            StringComparison.Ordinal);

    public string ClientId => Principal.FindFirstValue(FulfillmentClaimTypes.ClientId)
        ?? throw new UnauthorizedAccessException("Service token does not contain client_id.");

    public IReadOnlySet<string> Scopes
    {
        get
        {
            return Principal.Claims
                .Where(claim =>
                    claim.Type is FulfillmentClaimTypes.Scope or FulfillmentClaimTypes.ScopeAlternative)
                .SelectMany(claim => claim.Value.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                .ToHashSet(StringComparer.Ordinal);
        }
    }

    public bool HasScope(string scope) => Scopes.Contains(scope);
}
