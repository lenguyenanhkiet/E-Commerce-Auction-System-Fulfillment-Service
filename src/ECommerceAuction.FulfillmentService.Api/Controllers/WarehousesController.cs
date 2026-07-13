using ECommerceAuction.FulfillmentService.Api.Authorization;
using ECommerceAuction.FulfillmentService.Api.Contracts;
using ECommerceAuction.FulfillmentService.Api.Exceptions;
using ECommerceAuction.FulfillmentService.Application.Security;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAuction.FulfillmentService.Api.Controllers;

[ApiController]
[Route("api/v1/warehouses")]
public sealed class WarehousesController : ControllerBase
{
    [HttpGet]
    [RequirePrivilege(FulfillmentPrivileges.SystemConfigView)]
    public IActionResult GetWarehouses()
    {
        throw NotImplementedForPhase2("Warehouse listing");
    }

    [HttpGet("{warehouseId:guid}")]
    [RequirePrivilege(FulfillmentPrivileges.SystemConfigView)]
    public IActionResult GetWarehouse(Guid warehouseId)
    {
        _ = warehouseId;
        throw NotImplementedForPhase2("Warehouse detail query");
    }

    [HttpPost]
    [RequirePrivilege(FulfillmentPrivileges.SystemConfigUpdate)]
    public IActionResult CreateWarehouse()
    {
        throw NotImplementedForPhase2("Warehouse creation");
    }

    [HttpPut("{warehouseId:guid}")]
    [RequirePrivilege(FulfillmentPrivileges.SystemConfigUpdate)]
    public IActionResult UpdateWarehouse(Guid warehouseId)
    {
        _ = warehouseId;
        throw NotImplementedForPhase2("Warehouse update");
    }

    [HttpPatch("{warehouseId:guid}/status")]
    [RequirePrivilege(FulfillmentPrivileges.SystemConfigUpdate)]
    public IActionResult ChangeWarehouseStatus(Guid warehouseId)
    {
        _ = warehouseId;
        throw NotImplementedForPhase2("Warehouse status change");
    }

    private static FulfillmentApiException NotImplementedForPhase2(string feature)
    {
        return new FulfillmentApiException(
            StatusCodes.Status501NotImplemented,
            FulfillmentErrorCodes.NotImplemented,
            $"{feature} is reserved for Fulfillment Phase 2.");
    }
}
