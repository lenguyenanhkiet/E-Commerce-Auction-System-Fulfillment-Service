using ECommerceAuction.FulfillmentService.Api.Contracts;
using ECommerceAuction.FulfillmentService.Api.Exceptions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAuction.FulfillmentService.Api.Controllers;

[ApiController]
[Route("api/v1/carrier-callbacks")]
public sealed class CarrierCallbacksController : ControllerBase
{
    [HttpPost("{carrierCode}")]
    [AllowAnonymous]
    public IActionResult ReceiveCarrierCallback(string carrierCode)
    {
        _ = carrierCode;

        // Carrier callbacks do not use User JWT or AUTH-S2S-01 service JWT.
        // Phase 2 must verify carrier signature, timestamp, replay window and providerEventId dedupe here.
        throw new FulfillmentApiException(
            StatusCodes.Status501NotImplemented,
            FulfillmentErrorCodes.NotImplemented,
            "Carrier callback ingestion is reserved for Fulfillment Phase 2. Phase 1 only exposes the callback contract; Phase 2 must verify carrier signature and dedupe provider events.");
    }
}
