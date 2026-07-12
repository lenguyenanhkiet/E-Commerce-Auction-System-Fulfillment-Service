using System.Security.Claims;
using ECommerceAuction.FulfillmentService.Application.Abstractions.Security;
using ECommerceAuction.FulfillmentService.Application.Security;


namespace ECommerceAuction.FulfillmentService.Api.Authentication
{
    public sealed class CurrentUserService(IHttpContextAccessor httpContextAccessor)
        : ICurrentUserService
    {
        private ClaimsPrincipal Principal => httpContextAccessor.HttpContext?.User
            ?? new ClaimsPrincipal(new ClaimsIdentity());

        public bool IsAuthenticated =>
    Principal.Identity?.IsAuthenticated == true &&
    string.Equals(
        Principal.FindFirstValue(FulfillmentClaimTypes.TokenUse),
        "user",
        StringComparison.Ordinal);

        public Guid UserId
        {
            get
            {
                string? value = Principal.FindFirstValue(ClaimTypes.NameIdentifier)
                    ?? Principal.FindFirstValue("sub");

                if (!Guid.TryParse(value, out Guid userId))
                {
                    throw new UnauthorizedAccessException(
                        "Authenticated user token does not contain a valid NameIdentifier/sub GUID.");
                }

                return userId;
            }
        }

        public IReadOnlySet<string> Roles => ReadRepeatedClaims(FulfillmentClaimTypes.Role);
        public IReadOnlySet<string> Privileges => ReadRepeatedClaims(FulfillmentClaimTypes.Privilege);

        public bool IsInRole(string role) => Roles.Contains(role);
        public bool HasPrivilege(string privilege) => Privileges.Contains(privilege);

        private HashSet<string> ReadRepeatedClaims(string claimType)
        {
            return Principal.Claims
                .Where(claim => string.Equals(claim.Type, claimType, StringComparison.Ordinal))
                .SelectMany(claim => claim.Value.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
        }
    }

}
