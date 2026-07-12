using ECommerceAuction.FulfillmentService.Api.Authorization;
using ECommerceAuction.FulfillmentService.Api.Contracts;
using ECommerceAuction.FulfillmentService.Api.Exceptions;
using ECommerceAuction.FulfillmentService.Application.Security;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAuction.FulfillmentService.Api.Controllers;

[ApiController]
[Route("api/v1/fulfillment-orders")]
public sealed class FulfillmentOrdersController : ControllerBase
{
    [HttpPost("{fulfillmentOrderId:guid}:pick")]
    [RequirePrivilege(FulfillmentPrivileges.ShippingUpdateStatus)]
    public IActionResult PickFulfillmentOrder(Guid fulfillmentOrderId)
    {
        _ = fulfillmentOrderId;

        // Phase 2 implementation note:
        // Pick must verify committed/allocation snapshot and update fulfillment/shipment status only.
        // It must not reduce total/reserved/available quantity again.
        throw new FulfillmentApiException(
            StatusCodes.Status501NotImplemented,
            FulfillmentErrorCodes.NotImplemented,
            "Fulfillment order pick operation is reserved for Fulfillment Phase 2. Pick must not subtract inventory again.");
    }
}

