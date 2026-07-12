using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceAuction.FulfillmentService.Application.Abstractions.Security
{
    public sealed record ActorContext(
        string ActorType,
        Guid? ActorUserId,
        string? SourceService);

    public interface IActorContextAccessor
    {
        ActorContext GetCurrentActor();
    }

}
