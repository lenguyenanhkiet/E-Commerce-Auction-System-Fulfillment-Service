using ECommerceAuction.FulfillmentService.Application.Abstractions.Security;
using ECommerceAuction.FulfillmentService.Application.Security;

namespace ECommerceAuction.FulfillmentService.Api.Authentication;

public sealed class ActorContextAccessor(
    ICurrentUserService currentUser,
    IServiceCallerContext serviceCaller) : IActorContextAccessor
{
    public ActorContext GetCurrentActor()
    {
        if (serviceCaller.IsServiceToken)
        {
            return new ActorContext(
                "SERVICE",
                null,
                serviceCaller.ClientId);
        }

        if (currentUser.IsAuthenticated)
        {
            string actorType =
                currentUser.IsInRole(FulfillmentRoles.Admin) ||
                currentUser.IsInRole(FulfillmentRoles.Support)
                    ? "ADMIN"
                    : "USER";

            return new ActorContext(
                actorType,
                currentUser.UserId,
                null);
        }

        return new ActorContext(
            "SYSTEM",
            null,
            "fulfillment-service");
    }
}
