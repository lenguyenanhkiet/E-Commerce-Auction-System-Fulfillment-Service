using ECommerceAuction.FulfillmentService.Api.Authorization;
using ECommerceAuction.FulfillmentService.Api.Contracts;
using ECommerceAuction.FulfillmentService.Api.Exceptions;
using ECommerceAuction.FulfillmentService.Application.Security;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAuction.FulfillmentService.Api.Controllers;

[ApiController]
[Route("api/v1/shipments")]
public sealed class ShipmentsController : ControllerBase
{
    [HttpGet]
    [RequirePrivilege(FulfillmentPrivileges.ShippingViewShipment)]
    public IActionResult GetShipments()
    {
        throw NotImplementedForPhase2("Shipment list query");
    }

    [HttpGet("{shipmentId:guid}")]
    [RequirePrivilege(FulfillmentPrivileges.ShippingViewShipment)]
    public IActionResult GetShipment(Guid shipmentId)
    {
        _ = shipmentId;
        throw NotImplementedForPhase2("Shipment detail query");
    }

    [HttpPost("{shipmentId:guid}:pack")]
    [RequirePrivilege(FulfillmentPrivileges.ShippingUpdateStatus)]
    public IActionResult PackShipment(Guid shipmentId)
    {
        _ = shipmentId;
        throw NotImplementedForPhase2("Shipment pack operation");
    }

    [HttpPost("{shipmentId:guid}:handoff")]
    [RequirePrivilege(FulfillmentPrivileges.ShippingUpdateStatus)]
    public IActionResult HandoffShipment(Guid shipmentId)
    {
        _ = shipmentId;
        throw NotImplementedForPhase2("Shipment handoff operation");
    }

    [HttpPost("{shipmentId:guid}/manual-override")]
    [RequirePrivilege(FulfillmentPrivileges.ShippingManualOverride)]
    public IActionResult ManualOverrideShipment(Guid shipmentId)
    {
        _ = shipmentId;
        throw NotImplementedForPhase2("Manual shipment override");
    }

    private static FulfillmentApiException NotImplementedForPhase2(string feature)
    {
        return new FulfillmentApiException(
            StatusCodes.Status501NotImplemented,
            FulfillmentErrorCodes.NotImplemented,
            $"{feature} is reserved for Fulfillment Phase 2. Pick/Pack/Handoff must not subtract inventory again; reservation commit is the only inventory OUT step.");
    }
}
