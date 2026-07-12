using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerceAuction.FulfillmentService.Application.Security
{
    public static class FulfillmentAuthenticationSchemes
    {
        public const string UserJwt = "UserJwt";
        public const string ServiceJwt = "ServiceJwt";
    }

    public static class FulfillmentClaimTypes
    {
        public const string TokenUse = "token_use";
        public const string ClientId = "client_id";
        public const string Scope = "scope";
        public const string ScopeAlternative = "scp";
        public const string Role = "role";
        public const string Privilege = "privilege";
    }

    public static class FulfillmentRoles
    {
        public const string Admin = "ADMIN";
        public const string Support = "SUPPORT";
        public const string Seller = "SELLER";
        public const string Buyer = "BUYER";
    }

    public static class FulfillmentPrivileges
    {
        public const string SystemConfigView = "SYSTEM.CONFIG.VIEW";
        public const string SystemConfigUpdate = "SYSTEM.CONFIG.UPDATE";
        public const string ProductView = "PRODUCT.VIEW";
        public const string ProductUpdate = "PRODUCT.UPDATE";
        public const string ShippingQuote = "SHIPPING.QUOTE";
        public const string ShippingCreateShipment = "SHIPPING.CREATE_SHIPMENT";
        public const string ShippingViewShipment = "SHIPPING.VIEW_SHIPMENT";
        public const string ShippingUpdateStatus = "SHIPPING.UPDATE_STATUS";
        public const string ShippingManualOverride = "SHIPPING.MANUAL_OVERRIDE";
        public const string SystemHealthView = "SYSTEM.HEALTH.VIEW";
    }

    public static class FulfillmentServiceClients
    {
        public const string Commerce = "commerce-service";
        public const string Auction = "auction-service";
        public const string Fulfillment = "fulfillment-service";
    }

    public static class FulfillmentServiceScopes
    {
        public const string CommerceInventoryRead = "fulfillment.internal.commerce.inventory.read";
        public const string CommerceInventoryWrite = "fulfillment.internal.commerce.inventory.write";
        public const string CommerceShippingRead = "fulfillment.internal.commerce.shipping.read";
        public const string CommerceRecoveryWrite = "fulfillment.internal.commerce.recovery.write";
        public const string AuctionInventoryRead = "fulfillment.internal.auction.inventory.read";
        public const string AuctionInventoryWrite = "fulfillment.internal.auction.inventory.write";
        public const string CatalogFulfillmentRead = "catalog.internal.fulfillment.read";
    }

    public static class FulfillmentPolicies
    {
        public const string UserToken = "Fulfillment.UserToken";
        public const string ServiceToken = "Fulfillment.ServiceToken";
        public const string CommerceInventoryRead = "Fulfillment.Commerce.Inventory.Read";
        public const string CommerceInventoryWrite = "Fulfillment.Commerce.Inventory.Write";
        public const string CommerceShippingRead = "Fulfillment.Commerce.Shipping.Read";
        public const string CommerceRecoveryWrite = "Fulfillment.Commerce.Recovery.Write";
        public const string AuctionInventoryRead = "Fulfillment.Auction.Inventory.Read";
        public const string AuctionInventoryWrite = "Fulfillment.Auction.Inventory.Write";
    }

}
