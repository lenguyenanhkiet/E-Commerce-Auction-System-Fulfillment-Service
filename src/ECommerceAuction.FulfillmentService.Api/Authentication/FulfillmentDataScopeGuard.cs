using ECommerceAuction.FulfillmentService.Application.Abstractions.Security;
using ECommerceAuction.FulfillmentService.Application.Security;

namespace ECommerceAuction.FulfillmentService.Api.Authentication;

public sealed class FulfillmentDataScopeGuard(ICurrentUserService currentUser) : IDataScopeGuard
{
    public bool CanViewAllSellerData =>
        currentUser.IsInRole(FulfillmentRoles.Admin) ||
        currentUser.IsInRole(FulfillmentRoles.Support);

    public Guid ResolveSellerId()
    {
        if (!currentUser.IsAuthenticated || !currentUser.IsInRole(FulfillmentRoles.Seller))
        {
            throw new UnauthorizedAccessException("A seller user token is required.");
        }

        return currentUser.UserId;
    }

    public void EnsureSellerScope(Guid sellerId)
    {
        if (CanViewAllSellerData)
        {
            return;
        }

        if (!currentUser.IsInRole(FulfillmentRoles.Seller) || currentUser.UserId != sellerId)
        {
            throw new UnauthorizedAccessException("The requested seller data is outside the actor data scope.");
        }
    }
}
