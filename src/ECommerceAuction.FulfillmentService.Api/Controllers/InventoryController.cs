using ECommerceAuction.FulfillmentService.Api.Authorization;
using ECommerceAuction.FulfillmentService.Api.Contracts;
using ECommerceAuction.FulfillmentService.Api.Exceptions;
using ECommerceAuction.FulfillmentService.Application.Security;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceAuction.FulfillmentService.Api.Controllers;

[ApiController]
[Route("api/v1/inventory")]
public sealed class InventoryController : ControllerBase
{
    [HttpGet]
    [RequirePrivilege(FulfillmentPrivileges.ProductView)]
    public IActionResult GetInventories()
    {
        throw NotImplementedForPhase2("Inventory list query");
    }

    [HttpGet("{inventoryId:guid}")]
    [RequirePrivilege(FulfillmentPrivileges.ProductView)]
    public IActionResult GetInventory(Guid inventoryId)
    {
        _ = inventoryId;
        throw NotImplementedForPhase2("Inventory detail query");
    }

    [HttpGet("ledger")]
    [RequirePrivilege(FulfillmentPrivileges.ProductView)]
    public IActionResult GetInventoryLedger()
    {
        throw NotImplementedForPhase2("Inventory ledger query");
    }

    [HttpPost("intakes")]
    [RequirePrivilege(FulfillmentPrivileges.ProductUpdate)]
    public IActionResult CreateInventoryIntake()
    {
        throw NotImplementedForPhase2("Inventory intake");
    }

    [HttpPost("adjustments")]
    [RequirePrivilege(FulfillmentPrivileges.ProductUpdate)]
    public IActionResult CreateInventoryAdjustment()
    {
        throw NotImplementedForPhase2("Inventory adjustment");
    }

    private static FulfillmentApiException NotImplementedForPhase2(string feature)
    {
        return new FulfillmentApiException(
            StatusCodes.Status501NotImplemented,
            FulfillmentErrorCodes.NotImplemented,
            $"{feature} is reserved for Fulfillment Phase 2.");
    }
}
