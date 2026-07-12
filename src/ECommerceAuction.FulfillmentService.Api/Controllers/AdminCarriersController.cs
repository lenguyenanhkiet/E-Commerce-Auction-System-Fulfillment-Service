using ECommerceAuction.FulfillmentService.Api.Authorization;
using ECommerceAuction.FulfillmentService.Api.Contracts;
using ECommerceAuction.FulfillmentService.Api.Exceptions;
using ECommerceAuction.FulfillmentService.Application.Security;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAuction.FulfillmentService.Api.Controllers;

[ApiController]
[Route("api/v1/admin/carriers")]
public sealed class AdminCarriersController : ControllerBase
{
    [HttpGet]
    [RequirePrivilege(FulfillmentPrivileges.SystemConfigView)]
    public IActionResult GetCarriers()
    {
        throw NotImplementedForNextPhase(
            "Carrier configuration query");
    }

    [HttpPatch("{carrierCode}")]
    [RequirePrivilege(FulfillmentPrivileges.SystemConfigUpdate)]
    public IActionResult UpdateCarrier(string carrierCode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(carrierCode);

        throw NotImplementedForNextPhase(
            "Carrier configuration update");
    }

    [HttpGet("performance")]
    [RequirePrivilege(FulfillmentPrivileges.SystemHealthView)]
    public IActionResult GetCarrierPerformance(
        [FromQuery] string? carrier,
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate)
    {
        _ = carrier;
        _ = fromDate;
        _ = toDate;

        throw NotImplementedForNextPhase(
            "Carrier performance query");
    }

    private static FulfillmentApiException
        NotImplementedForNextPhase(string feature)
    {
        return new FulfillmentApiException(
            StatusCodes.Status501NotImplemented,
            FulfillmentErrorCodes.NotImplemented,
            $"{feature} is reserved for a later " +
            "Fulfillment implementation phase.");
    }
}