using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ECommerceAuction.FulfillmentService.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialFulfillmentSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "fulfillment");

            migrationBuilder.CreateTable(
                name: "CarrierPerformanceProjections",
                schema: "fulfillment",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    carrier_code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    service_code = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    health_status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    quote_request_count = table.Column<long>(type: "bigint", nullable: false),
                    quote_success_count = table.Column<long>(type: "bigint", nullable: false),
                    shipment_create_count = table.Column<long>(type: "bigint", nullable: false),
                    shipment_create_success_count = table.Column<long>(type: "bigint", nullable: false),
                    delivered_count = table.Column<long>(type: "bigint", nullable: false),
                    failed_count = table.Column<long>(type: "bigint", nullable: false),
                    returned_count = table.Column<long>(type: "bigint", nullable: false),
                    average_quote_response_ms = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    average_create_response_ms = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    average_delivery_hours = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    delivery_success_rate = table.Column<decimal>(type: "decimal(9,6)", precision: 9, scale: 6, nullable: true),
                    last_success_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    last_failure_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    window_started_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    window_ended_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CarrierPerformanceProjections", x => x.id);
                    table.CheckConstraint("CK_CarrierPerformanceProjection_Counters", "[quote_request_count] >= 0 AND [quote_success_count] >= 0 AND [shipment_create_count] >= 0 AND [shipment_create_success_count] >= 0 AND [delivered_count] >= 0 AND [failed_count] >= 0 AND [returned_count] >= 0");
                });

            migrationBuilder.CreateTable(
                name: "InboxMessages",
                schema: "fulfillment",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    message_id = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    event_type = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    event_version = table.Column<int>(type: "int", nullable: false),
                    producer = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    aggregate_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    payload = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    payload_hash = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    correlation_id = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    causation_id = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    retry_count = table.Column<int>(type: "int", nullable: false),
                    next_retry_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    last_error = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    received_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    locked_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    processed_at = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InboxMessages", x => x.id);
                    table.CheckConstraint("CK_InboxMessages_EventVersion", "[event_version] >= 1");
                    table.CheckConstraint("CK_InboxMessages_RetryCount", "[retry_count] >= 0");
                });

            migrationBuilder.CreateTable(
                name: "InventoryReservations",
                schema: "fulfillment",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    client_id = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    reference_type = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    reference_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    order_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    auction_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    expires_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    extension_count = table.Column<int>(type: "int", nullable: false),
                    reserve_idempotency_key = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    reserve_payload_hash = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    release_idempotency_key = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    release_payload_hash = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    extend_idempotency_key = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    extend_payload_hash = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    commit_idempotency_key = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    commit_event_id = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    commit_source_event_type = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    bound_order_ready_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    correlation_id = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    last_extended_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    committed_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    released_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    expired_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    terminal_reason_code = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    terminal_reason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryReservations", x => x.id);
                    table.CheckConstraint("CK_InventoryReservations_ExtensionCount", "[extension_count] >= 0");
                    table.CheckConstraint("CK_InventoryReservations_ReferenceType", "[reference_type] IN ('CHECKOUT','AUCTION')");
                    table.CheckConstraint("CK_InventoryReservations_Status", "[status] IN ('ACTIVE','COMMITTED','RELEASED','EXPIRED')");
                });

            migrationBuilder.CreateTable(
                name: "OutboxMessages",
                schema: "fulfillment",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    event_type = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    event_version = table.Column<int>(type: "int", nullable: false),
                    aggregate_type = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    aggregate_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    payload = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    correlation_id = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    causation_id = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    retry_count = table.Column<int>(type: "int", nullable: false),
                    next_retry_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    last_error = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    occurred_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    locked_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    published_at = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OutboxMessages", x => x.id);
                    table.CheckConstraint("CK_OutboxMessages_EventVersion", "[event_version] >= 1");
                    table.CheckConstraint("CK_OutboxMessages_RetryCount", "[retry_count] >= 0");
                });

            migrationBuilder.CreateTable(
                name: "ShippingQuoteGroups",
                schema: "fulfillment",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    client_id = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    quote_request_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    checkout_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    requested_service_code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    input_hash = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    destination_hash = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    destination_snapshot_json = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    items_snapshot_json = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    quoted_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    expires_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    invalidated_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    invalidation_reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShippingQuoteGroups", x => x.id);
                    table.CheckConstraint("CK_ShippingQuoteGroups_Expiry", "[expires_at] > [quoted_at]");
                    table.CheckConstraint("CK_ShippingQuoteGroups_Status", "[status] IN ('ACTIVE','EXPIRED','INVALIDATED')");
                });

            migrationBuilder.CreateTable(
                name: "SkuLogisticsProfiles",
                schema: "fulfillment",
                columns: table => new
                {
                    sku_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    seller_user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    weight_grams = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: false),
                    length_cm = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    width_cm = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    height_cm = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    package_type = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    is_fragile = table.Column<bool>(type: "bit", nullable: false),
                    requires_special_handling = table.Column<bool>(type: "bit", nullable: false),
                    status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    profile_version = table.Column<long>(type: "bigint", nullable: false),
                    source_type = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    updated_by = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SkuLogisticsProfiles", x => x.sku_id);
                    table.CheckConstraint("CK_SkuLogisticsProfiles_Dimensions", "[weight_grams] > 0 AND [length_cm] > 0 AND [width_cm] > 0 AND [height_cm] > 0");
                    table.CheckConstraint("CK_SkuLogisticsProfiles_Status", "[status] IN ('ACTIVE','INACTIVE')");
                    table.CheckConstraint("CK_SkuLogisticsProfiles_Version", "[profile_version] >= 1");
                });

            migrationBuilder.CreateTable(
                name: "Warehouses",
                schema: "fulfillment",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    warehouse_code = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    address_json = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    timezone_id = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    is_default = table.Column<bool>(type: "bit", nullable: false),
                    status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    status_changed_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    status_changed_by = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    status_change_reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    created_by = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    updated_by = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    deleted_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Warehouses", x => x.id);
                    table.CheckConstraint("CK_Warehouses_Status", "[status] IN ('ACTIVE','INACTIVE','DELETED')");
                });

            migrationBuilder.CreateTable(
                name: "InventoryRecords",
                schema: "fulfillment",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    sku_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    seller_user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    warehouse_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    total_quantity = table.Column<int>(type: "int", nullable: false),
                    reserved_quantity = table.Column<int>(type: "int", nullable: false),
                    unavailable_quantity = table.Column<int>(type: "int", nullable: false),
                    available_quantity = table.Column<int>(type: "int", nullable: false, computedColumnSql: "[total_quantity] - [reserved_quantity] - [unavailable_quantity]", stored: true),
                    last_catalog_version = table.Column<long>(type: "bigint", nullable: true),
                    last_catalog_verified_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    catalog_issues_json = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryRecords", x => x.id);
                    table.CheckConstraint("CK_InventoryRecords_Quantities", "[total_quantity] >= 0 AND [reserved_quantity] >= 0 AND [unavailable_quantity] >= 0 AND [reserved_quantity] + [unavailable_quantity] <= [total_quantity]");
                    table.CheckConstraint("CK_InventoryRecords_Status", "[status] IN ('ACTIVE','INACTIVE','BLOCKED')");
                    table.ForeignKey(
                        name: "FK_InventoryRecords_Warehouses_warehouse_id",
                        column: x => x.warehouse_id,
                        principalSchema: "fulfillment",
                        principalTable: "Warehouses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ShippingQuotes",
                schema: "fulfillment",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    quote_group_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    seller_user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    warehouse_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    carrier_code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    service_code = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    carrier_quote_reference = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    fee = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    currency_code = table.Column<string>(type: "char(3)", nullable: false),
                    estimated_delivery_from = table.Column<DateOnly>(type: "date", nullable: true),
                    estimated_delivery_to = table.Column<DateOnly>(type: "date", nullable: true),
                    status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    selected_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    expires_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    carrier_response_hash = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShippingQuotes", x => x.id);
                    table.CheckConstraint("CK_ShippingQuotes_Eta", "[estimated_delivery_to] IS NULL OR [estimated_delivery_from] IS NULL OR [estimated_delivery_to] >= [estimated_delivery_from]");
                    table.CheckConstraint("CK_ShippingQuotes_Fee", "[fee] >= 0");
                    table.CheckConstraint("CK_ShippingQuotes_Status", "[status] IN ('ACTIVE','SELECTED','EXPIRED','INVALIDATED')");
                    table.ForeignKey(
                        name: "FK_ShippingQuotes_ShippingQuoteGroups_quote_group_id",
                        column: x => x.quote_group_id,
                        principalSchema: "fulfillment",
                        principalTable: "ShippingQuoteGroups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ShippingQuotes_Warehouses_warehouse_id",
                        column: x => x.warehouse_id,
                        principalSchema: "fulfillment",
                        principalTable: "Warehouses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InventoryMovements",
                schema: "fulfillment",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    inventory_record_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    movement_type = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    quantity = table.Column<int>(type: "int", nullable: false),
                    total_before = table.Column<int>(type: "int", nullable: false),
                    total_after = table.Column<int>(type: "int", nullable: false),
                    reserved_before = table.Column<int>(type: "int", nullable: false),
                    reserved_after = table.Column<int>(type: "int", nullable: false),
                    unavailable_before = table.Column<int>(type: "int", nullable: false),
                    unavailable_after = table.Column<int>(type: "int", nullable: false),
                    available_before = table.Column<int>(type: "int", nullable: false),
                    available_after = table.Column<int>(type: "int", nullable: false),
                    reference_type = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    reference_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    operation_key = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    reason_code = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    reason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    actor_type = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    actor_user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    source_service = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    correlation_id = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    causation_id = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryMovements", x => x.id);
                    table.CheckConstraint("CK_InventoryMovements_NonNegativeSnapshots", "[total_before] >= 0 AND [total_after] >= 0 AND [reserved_before] >= 0 AND [reserved_after] >= 0 AND [unavailable_before] >= 0 AND [unavailable_after] >= 0 AND [available_before] >= 0 AND [available_after] >= 0");
                    table.CheckConstraint("CK_InventoryMovements_Quantity", "[quantity] > 0");
                    table.ForeignKey(
                        name: "FK_InventoryMovements_InventoryRecords_inventory_record_id",
                        column: x => x.inventory_record_id,
                        principalSchema: "fulfillment",
                        principalTable: "InventoryRecords",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InventoryReservationItems",
                schema: "fulfillment",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    reservation_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    request_line_id = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    inventory_record_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    sku_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    seller_user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    warehouse_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    quantity = table.Column<int>(type: "int", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryReservationItems", x => x.id);
                    table.CheckConstraint("CK_InventoryReservationItems_Quantity", "[quantity] > 0");
                    table.ForeignKey(
                        name: "FK_InventoryReservationItems_InventoryRecords_inventory_record_id",
                        column: x => x.inventory_record_id,
                        principalSchema: "fulfillment",
                        principalTable: "InventoryRecords",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryReservationItems_InventoryReservations_reservation_id",
                        column: x => x.reservation_id,
                        principalSchema: "fulfillment",
                        principalTable: "InventoryReservations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryReservationItems_Warehouses_warehouse_id",
                        column: x => x.warehouse_id,
                        principalSchema: "fulfillment",
                        principalTable: "Warehouses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FulfillmentOrders",
                schema: "fulfillment",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    order_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    order_group_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    buyer_user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    seller_user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    reservation_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    quote_group_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    selected_quote_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    warehouse_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    source_type = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    source_reference_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    payment_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    status = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    shipping_address_json = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    order_created_event_id = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    order_ready_event_id = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    ready_for_fulfillment_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    order_cancelled_event_id = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    order_paid_event_id = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    payment_method = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    payment_provider = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    is_cod = table.Column<bool>(type: "bit", nullable: false),
                    cod_amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    cod_currency_code = table.Column<string>(type: "char(3)", nullable: true),
                    payment_snapshot_json = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    exception_code = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    exception_reason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    received_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    allocated_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    picked_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    packed_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    handed_off_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    cancelled_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FulfillmentOrders", x => x.id);
                    table.CheckConstraint("CK_FulfillmentOrders_CodSnapshot", "([is_cod] = 0 AND [cod_amount] IS NULL AND [cod_currency_code] IS NULL) OR ([is_cod] = 1 AND [cod_amount] >= 0 AND [cod_currency_code] IS NOT NULL)");
                    table.CheckConstraint("CK_FulfillmentOrders_SourceType", "[source_type] IN ('CHECKOUT','AUCTION')");
                    table.CheckConstraint("CK_FulfillmentOrders_Status", "[status] IN ('RECEIVED','ALLOCATED','READY_TO_PICK','PICKED','PACKED','READY_TO_HANDOFF','HANDED_OFF','DELIVERED','CANCELLED','EXCEPTION')");
                    table.ForeignKey(
                        name: "FK_FulfillmentOrders_InventoryReservations_reservation_id",
                        column: x => x.reservation_id,
                        principalSchema: "fulfillment",
                        principalTable: "InventoryReservations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FulfillmentOrders_ShippingQuoteGroups_quote_group_id",
                        column: x => x.quote_group_id,
                        principalSchema: "fulfillment",
                        principalTable: "ShippingQuoteGroups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FulfillmentOrders_ShippingQuotes_selected_quote_id",
                        column: x => x.selected_quote_id,
                        principalSchema: "fulfillment",
                        principalTable: "ShippingQuotes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FulfillmentOrders_Warehouses_warehouse_id",
                        column: x => x.warehouse_id,
                        principalSchema: "fulfillment",
                        principalTable: "Warehouses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "InventoryLedgerEntries",
                schema: "fulfillment",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    inventory_record_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    movement_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    bucket = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    delta_quantity = table.Column<int>(type: "int", nullable: false),
                    balance_after = table.Column<int>(type: "int", nullable: false),
                    entry_type = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    reference_type = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    reference_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    correction_of_entry_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    reason_code = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    correlation_id = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InventoryLedgerEntries", x => x.id);
                    table.CheckConstraint("CK_InventoryLedgerEntries_Balance", "[balance_after] >= 0");
                    table.CheckConstraint("CK_InventoryLedgerEntries_Delta", "[delta_quantity] <> 0");
                    table.ForeignKey(
                        name: "FK_InventoryLedgerEntries_InventoryLedgerEntries_correction_of_entry_id",
                        column: x => x.correction_of_entry_id,
                        principalSchema: "fulfillment",
                        principalTable: "InventoryLedgerEntries",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryLedgerEntries_InventoryMovements_movement_id",
                        column: x => x.movement_id,
                        principalSchema: "fulfillment",
                        principalTable: "InventoryMovements",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InventoryLedgerEntries_InventoryRecords_inventory_record_id",
                        column: x => x.inventory_record_id,
                        principalSchema: "fulfillment",
                        principalTable: "InventoryRecords",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "FulfillmentOrderItems",
                schema: "fulfillment",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    fulfillment_order_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    order_item_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    reservation_item_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    sku_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    seller_user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    warehouse_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    quantity = table.Column<int>(type: "int", nullable: false),
                    allocated_quantity = table.Column<int>(type: "int", nullable: false),
                    picked_quantity = table.Column<int>(type: "int", nullable: false),
                    packed_quantity = table.Column<int>(type: "int", nullable: false),
                    shipped_quantity = table.Column<int>(type: "int", nullable: false),
                    status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FulfillmentOrderItems", x => x.id);
                    table.CheckConstraint("CK_FulfillmentOrderItems_Progress", "0 <= [shipped_quantity] AND [shipped_quantity] <= [packed_quantity] AND [packed_quantity] <= [picked_quantity] AND [picked_quantity] <= [allocated_quantity] AND [allocated_quantity] <= [quantity]");
                    table.CheckConstraint("CK_FulfillmentOrderItems_Quantity", "[quantity] > 0");
                    table.ForeignKey(
                        name: "FK_FulfillmentOrderItems_FulfillmentOrders_fulfillment_order_id",
                        column: x => x.fulfillment_order_id,
                        principalSchema: "fulfillment",
                        principalTable: "FulfillmentOrders",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FulfillmentOrderItems_InventoryReservationItems_reservation_item_id",
                        column: x => x.reservation_item_id,
                        principalSchema: "fulfillment",
                        principalTable: "InventoryReservationItems",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_FulfillmentOrderItems_Warehouses_warehouse_id",
                        column: x => x.warehouse_id,
                        principalSchema: "fulfillment",
                        principalTable: "Warehouses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Shipments",
                schema: "fulfillment",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    fulfillment_order_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    order_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    seller_user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    warehouse_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    quote_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    carrier_code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    service_code = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    carrier_shipment_id = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    tracking_number = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    status = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    shipping_fee = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    currency_code = table.Column<string>(type: "char(3)", nullable: false),
                    receiver_name = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    receiver_phone = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    shipping_address_json = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    package_count = table.Column<int>(type: "int", nullable: false),
                    actual_weight_grams = table.Column<decimal>(type: "decimal(18,3)", precision: 18, scale: 3, nullable: true),
                    package_snapshot_json = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    create_idempotency_key = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    create_payload_hash = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    last_carrier_status = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    last_carrier_occurred_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    estimated_delivery_from = table.Column<DateTime>(type: "datetime2", nullable: true),
                    estimated_delivery_to = table.Column<DateTime>(type: "datetime2", nullable: true),
                    collection_type = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    cod_amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    cod_currency_code = table.Column<string>(type: "char(3)", nullable: true),
                    cod_collection_status = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    cod_collected_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    cod_failed_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    cod_failure_reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    cod_provider_reference = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    handed_off_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    delivered_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    failed_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    returned_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    row_version = table.Column<byte[]>(type: "rowversion", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Shipments", x => x.id);
                    table.CheckConstraint("CK_Shipments_Amounts", "[shipping_fee] >= 0 AND [package_count] >= 0");
                    table.CheckConstraint("CK_Shipments_CodAmount", "([collection_type] = 'NONE' AND [cod_amount] IS NULL AND [cod_currency_code] IS NULL) OR ([collection_type] = 'COD' AND [cod_amount] >= 0 AND [cod_currency_code] IS NOT NULL)");
                    table.CheckConstraint("CK_Shipments_CodStatus", "[cod_collection_status] IN ('NOT_REQUIRED','PENDING','COLLECTED','FAILED','RECONCILIATION_REQUIRED')");
                    table.CheckConstraint("CK_Shipments_CollectionType", "[collection_type] IN ('NONE','COD')");
                    table.CheckConstraint("CK_Shipments_EstimatedDelivery", "[estimated_delivery_to] IS NULL OR [estimated_delivery_from] IS NULL OR [estimated_delivery_to] >= [estimated_delivery_from]");
                    table.CheckConstraint("CK_Shipments_Status", "[status] IN ('CREATED','CARRIER_PENDING','READY_TO_PICK','PICKED','PACKED','READY_TO_HANDOFF','HANDED_OFF','PICKED_UP','IN_TRANSIT','DELIVERED','FAILED','RETURNING','RETURNED','CANCELLED','EXCEPTION')");
                    table.ForeignKey(
                        name: "FK_Shipments_FulfillmentOrders_fulfillment_order_id",
                        column: x => x.fulfillment_order_id,
                        principalSchema: "fulfillment",
                        principalTable: "FulfillmentOrders",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Shipments_ShippingQuotes_quote_id",
                        column: x => x.quote_id,
                        principalSchema: "fulfillment",
                        principalTable: "ShippingQuotes",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Shipments_Warehouses_warehouse_id",
                        column: x => x.warehouse_id,
                        principalSchema: "fulfillment",
                        principalTable: "Warehouses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CarrierCallbacks",
                schema: "fulfillment",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    carrier_code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    provider_event_id = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    shipment_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    tracking_number = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    event_type = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    carrier_status = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    mapped_status = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    signature_valid = table.Column<bool>(type: "bit", nullable: false),
                    timestamp_valid = table.Column<bool>(type: "bit", nullable: false),
                    replay_detected = table.Column<bool>(type: "bit", nullable: false),
                    payload_sanitized = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    payload_hash = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    processed_status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    failure_reason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    occurred_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    received_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    processed_at = table.Column<DateTime>(type: "datetime2", nullable: true),
                    correlation_id = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CarrierCallbacks", x => x.id);
                    table.ForeignKey(
                        name: "FK_CarrierCallbacks_Shipments_shipment_id",
                        column: x => x.shipment_id,
                        principalSchema: "fulfillment",
                        principalTable: "Shipments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ShipmentItems",
                schema: "fulfillment",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    shipment_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    fulfillment_order_item_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    order_item_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    sku_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    quantity = table.Column<int>(type: "int", nullable: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShipmentItems", x => x.id);
                    table.CheckConstraint("CK_ShipmentItems_Quantity", "[quantity] > 0");
                    table.ForeignKey(
                        name: "FK_ShipmentItems_FulfillmentOrderItems_fulfillment_order_item_id",
                        column: x => x.fulfillment_order_item_id,
                        principalSchema: "fulfillment",
                        principalTable: "FulfillmentOrderItems",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ShipmentItems_Shipments_shipment_id",
                        column: x => x.shipment_id,
                        principalSchema: "fulfillment",
                        principalTable: "Shipments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ShipmentStatusHistory",
                schema: "fulfillment",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    shipment_id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    old_status = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: true),
                    new_status = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    carrier_status = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    raw_status_masked = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    source_type = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    source_event_id = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    provider_event_id = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    is_applied = table.Column<bool>(type: "bit", nullable: false),
                    ignored_reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    reason_code = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    reason = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    actor_user_id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    correlation_id = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    occurred_at = table.Column<DateTime>(type: "datetime2", nullable: false),
                    recorded_at = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ShipmentStatusHistory", x => x.id);
                    table.ForeignKey(
                        name: "FK_ShipmentStatusHistory_Shipments_shipment_id",
                        column: x => x.shipment_id,
                        principalSchema: "fulfillment",
                        principalTable: "Shipments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CarrierCallbacks_carrier_code_provider_event_id",
                schema: "fulfillment",
                table: "CarrierCallbacks",
                columns: new[] { "carrier_code", "provider_event_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CarrierCallbacks_carrier_code_tracking_number",
                schema: "fulfillment",
                table: "CarrierCallbacks",
                columns: new[] { "carrier_code", "tracking_number" });

            migrationBuilder.CreateIndex(
                name: "IX_CarrierCallbacks_processed_status_received_at",
                schema: "fulfillment",
                table: "CarrierCallbacks",
                columns: new[] { "processed_status", "received_at" });

            migrationBuilder.CreateIndex(
                name: "IX_CarrierCallbacks_shipment_id",
                schema: "fulfillment",
                table: "CarrierCallbacks",
                column: "shipment_id");

            migrationBuilder.CreateIndex(
                name: "IX_CarrierPerformanceProjections_carrier_code_service_code",
                schema: "fulfillment",
                table: "CarrierPerformanceProjections",
                columns: new[] { "carrier_code", "service_code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FulfillmentOrderItems_fulfillment_order_id_order_item_id",
                schema: "fulfillment",
                table: "FulfillmentOrderItems",
                columns: new[] { "fulfillment_order_id", "order_item_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FulfillmentOrderItems_fulfillment_order_id_sku_id",
                schema: "fulfillment",
                table: "FulfillmentOrderItems",
                columns: new[] { "fulfillment_order_id", "sku_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FulfillmentOrderItems_reservation_item_id",
                schema: "fulfillment",
                table: "FulfillmentOrderItems",
                column: "reservation_item_id");

            migrationBuilder.CreateIndex(
                name: "IX_FulfillmentOrderItems_warehouse_id",
                schema: "fulfillment",
                table: "FulfillmentOrderItems",
                column: "warehouse_id");

            migrationBuilder.CreateIndex(
                name: "IX_FulfillmentOrders_buyer_user_id_status",
                schema: "fulfillment",
                table: "FulfillmentOrders",
                columns: new[] { "buyer_user_id", "status" });

            migrationBuilder.CreateIndex(
                name: "IX_FulfillmentOrders_is_cod_status",
                schema: "fulfillment",
                table: "FulfillmentOrders",
                columns: new[] { "is_cod", "status" });

            migrationBuilder.CreateIndex(
                name: "IX_FulfillmentOrders_order_cancelled_event_id",
                schema: "fulfillment",
                table: "FulfillmentOrders",
                column: "order_cancelled_event_id",
                unique: true,
                filter: "[order_cancelled_event_id] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_FulfillmentOrders_order_created_event_id",
                schema: "fulfillment",
                table: "FulfillmentOrders",
                column: "order_created_event_id",
                unique: true,
                filter: "[order_created_event_id] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_FulfillmentOrders_order_id",
                schema: "fulfillment",
                table: "FulfillmentOrders",
                column: "order_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_FulfillmentOrders_order_paid_event_id",
                schema: "fulfillment",
                table: "FulfillmentOrders",
                column: "order_paid_event_id",
                unique: true,
                filter: "[order_paid_event_id] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_FulfillmentOrders_order_ready_event_id",
                schema: "fulfillment",
                table: "FulfillmentOrders",
                column: "order_ready_event_id",
                unique: true,
                filter: "[order_ready_event_id] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_FulfillmentOrders_quote_group_id",
                schema: "fulfillment",
                table: "FulfillmentOrders",
                column: "quote_group_id");

            migrationBuilder.CreateIndex(
                name: "IX_FulfillmentOrders_reservation_id",
                schema: "fulfillment",
                table: "FulfillmentOrders",
                column: "reservation_id");

            migrationBuilder.CreateIndex(
                name: "IX_FulfillmentOrders_selected_quote_id",
                schema: "fulfillment",
                table: "FulfillmentOrders",
                column: "selected_quote_id");

            migrationBuilder.CreateIndex(
                name: "IX_FulfillmentOrders_seller_user_id_status",
                schema: "fulfillment",
                table: "FulfillmentOrders",
                columns: new[] { "seller_user_id", "status" });

            migrationBuilder.CreateIndex(
                name: "IX_FulfillmentOrders_warehouse_id_status",
                schema: "fulfillment",
                table: "FulfillmentOrders",
                columns: new[] { "warehouse_id", "status" });

            migrationBuilder.CreateIndex(
                name: "IX_InboxMessages_aggregate_id",
                schema: "fulfillment",
                table: "InboxMessages",
                column: "aggregate_id");

            migrationBuilder.CreateIndex(
                name: "IX_InboxMessages_message_id",
                schema: "fulfillment",
                table: "InboxMessages",
                column: "message_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InboxMessages_producer_event_type_received_at",
                schema: "fulfillment",
                table: "InboxMessages",
                columns: new[] { "producer", "event_type", "received_at" });

            migrationBuilder.CreateIndex(
                name: "IX_InboxMessages_status_next_retry_at_received_at",
                schema: "fulfillment",
                table: "InboxMessages",
                columns: new[] { "status", "next_retry_at", "received_at" });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryLedgerEntries_correction_of_entry_id",
                schema: "fulfillment",
                table: "InventoryLedgerEntries",
                column: "correction_of_entry_id");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryLedgerEntries_inventory_record_id_created_at",
                schema: "fulfillment",
                table: "InventoryLedgerEntries",
                columns: new[] { "inventory_record_id", "created_at" });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryLedgerEntries_movement_id_bucket",
                schema: "fulfillment",
                table: "InventoryLedgerEntries",
                columns: new[] { "movement_id", "bucket" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InventoryLedgerEntries_reference_type_reference_id",
                schema: "fulfillment",
                table: "InventoryLedgerEntries",
                columns: new[] { "reference_type", "reference_id" });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryMovements_inventory_record_id_created_at",
                schema: "fulfillment",
                table: "InventoryMovements",
                columns: new[] { "inventory_record_id", "created_at" });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryMovements_operation_key",
                schema: "fulfillment",
                table: "InventoryMovements",
                column: "operation_key");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryMovements_reference_type_reference_id",
                schema: "fulfillment",
                table: "InventoryMovements",
                columns: new[] { "reference_type", "reference_id" });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryRecords_seller_user_id_status",
                schema: "fulfillment",
                table: "InventoryRecords",
                columns: new[] { "seller_user_id", "status" });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryRecords_sku_id_warehouse_id",
                schema: "fulfillment",
                table: "InventoryRecords",
                columns: new[] { "sku_id", "warehouse_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InventoryRecords_warehouse_id_status",
                schema: "fulfillment",
                table: "InventoryRecords",
                columns: new[] { "warehouse_id", "status" });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryReservationItems_inventory_record_id",
                schema: "fulfillment",
                table: "InventoryReservationItems",
                column: "inventory_record_id");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryReservationItems_reservation_id_inventory_record_id",
                schema: "fulfillment",
                table: "InventoryReservationItems",
                columns: new[] { "reservation_id", "inventory_record_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InventoryReservationItems_reservation_id_request_line_id",
                schema: "fulfillment",
                table: "InventoryReservationItems",
                columns: new[] { "reservation_id", "request_line_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InventoryReservationItems_sku_id_warehouse_id",
                schema: "fulfillment",
                table: "InventoryReservationItems",
                columns: new[] { "sku_id", "warehouse_id" });

            migrationBuilder.CreateIndex(
                name: "IX_InventoryReservationItems_warehouse_id",
                schema: "fulfillment",
                table: "InventoryReservationItems",
                column: "warehouse_id");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryReservations_bound_order_ready_at",
                schema: "fulfillment",
                table: "InventoryReservations",
                column: "bound_order_ready_at",
                filter: "[bound_order_ready_at] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryReservations_client_id_commit_idempotency_key",
                schema: "fulfillment",
                table: "InventoryReservations",
                columns: new[] { "client_id", "commit_idempotency_key" },
                unique: true,
                filter: "[commit_idempotency_key] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryReservations_client_id_extend_idempotency_key",
                schema: "fulfillment",
                table: "InventoryReservations",
                columns: new[] { "client_id", "extend_idempotency_key" },
                unique: true,
                filter: "[extend_idempotency_key] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryReservations_client_id_reference_type_reference_id",
                schema: "fulfillment",
                table: "InventoryReservations",
                columns: new[] { "client_id", "reference_type", "reference_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InventoryReservations_client_id_release_idempotency_key",
                schema: "fulfillment",
                table: "InventoryReservations",
                columns: new[] { "client_id", "release_idempotency_key" },
                unique: true,
                filter: "[release_idempotency_key] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryReservations_client_id_reserve_idempotency_key",
                schema: "fulfillment",
                table: "InventoryReservations",
                columns: new[] { "client_id", "reserve_idempotency_key" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_InventoryReservations_commit_event_id",
                schema: "fulfillment",
                table: "InventoryReservations",
                column: "commit_event_id",
                unique: true,
                filter: "[commit_event_id] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryReservations_commit_source_event_type_commit_event_id",
                schema: "fulfillment",
                table: "InventoryReservations",
                columns: new[] { "commit_source_event_type", "commit_event_id" },
                unique: true,
                filter: "[commit_source_event_type] IS NOT NULL AND [commit_event_id] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_InventoryReservations_status_expires_at",
                schema: "fulfillment",
                table: "InventoryReservations",
                columns: new[] { "status", "expires_at" });

            migrationBuilder.CreateIndex(
                name: "IX_OutboxMessages_aggregate_type_aggregate_id_created_at",
                schema: "fulfillment",
                table: "OutboxMessages",
                columns: new[] { "aggregate_type", "aggregate_id", "created_at" });

            migrationBuilder.CreateIndex(
                name: "IX_OutboxMessages_event_type_occurred_at",
                schema: "fulfillment",
                table: "OutboxMessages",
                columns: new[] { "event_type", "occurred_at" });

            migrationBuilder.CreateIndex(
                name: "IX_OutboxMessages_status_next_retry_at_created_at",
                schema: "fulfillment",
                table: "OutboxMessages",
                columns: new[] { "status", "next_retry_at", "created_at" });

            migrationBuilder.CreateIndex(
                name: "IX_ShipmentItems_fulfillment_order_item_id",
                schema: "fulfillment",
                table: "ShipmentItems",
                column: "fulfillment_order_item_id");

            migrationBuilder.CreateIndex(
                name: "IX_ShipmentItems_shipment_id_fulfillment_order_item_id",
                schema: "fulfillment",
                table: "ShipmentItems",
                columns: new[] { "shipment_id", "fulfillment_order_item_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Shipments_carrier_code_carrier_shipment_id",
                schema: "fulfillment",
                table: "Shipments",
                columns: new[] { "carrier_code", "carrier_shipment_id" },
                unique: true,
                filter: "[carrier_shipment_id] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Shipments_carrier_code_tracking_number",
                schema: "fulfillment",
                table: "Shipments",
                columns: new[] { "carrier_code", "tracking_number" },
                unique: true,
                filter: "[tracking_number] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Shipments_cod_provider_reference",
                schema: "fulfillment",
                table: "Shipments",
                column: "cod_provider_reference",
                filter: "[cod_provider_reference] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Shipments_collection_type_cod_collection_status",
                schema: "fulfillment",
                table: "Shipments",
                columns: new[] { "collection_type", "cod_collection_status" });

            migrationBuilder.CreateIndex(
                name: "IX_Shipments_create_idempotency_key",
                schema: "fulfillment",
                table: "Shipments",
                column: "create_idempotency_key",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Shipments_fulfillment_order_id",
                schema: "fulfillment",
                table: "Shipments",
                column: "fulfillment_order_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Shipments_order_id_status",
                schema: "fulfillment",
                table: "Shipments",
                columns: new[] { "order_id", "status" });

            migrationBuilder.CreateIndex(
                name: "IX_Shipments_quote_id",
                schema: "fulfillment",
                table: "Shipments",
                column: "quote_id");

            migrationBuilder.CreateIndex(
                name: "IX_Shipments_warehouse_id",
                schema: "fulfillment",
                table: "Shipments",
                column: "warehouse_id");

            migrationBuilder.CreateIndex(
                name: "IX_ShipmentStatusHistory_provider_event_id",
                schema: "fulfillment",
                table: "ShipmentStatusHistory",
                column: "provider_event_id",
                unique: true,
                filter: "[provider_event_id] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ShipmentStatusHistory_shipment_id_is_applied_occurred_at",
                schema: "fulfillment",
                table: "ShipmentStatusHistory",
                columns: new[] { "shipment_id", "is_applied", "occurred_at" });

            migrationBuilder.CreateIndex(
                name: "IX_ShipmentStatusHistory_shipment_id_occurred_at",
                schema: "fulfillment",
                table: "ShipmentStatusHistory",
                columns: new[] { "shipment_id", "occurred_at" });

            migrationBuilder.CreateIndex(
                name: "IX_ShipmentStatusHistory_source_event_id",
                schema: "fulfillment",
                table: "ShipmentStatusHistory",
                column: "source_event_id",
                unique: true,
                filter: "[source_event_id] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_ShippingQuoteGroups_checkout_id_status",
                schema: "fulfillment",
                table: "ShippingQuoteGroups",
                columns: new[] { "checkout_id", "status" });

            migrationBuilder.CreateIndex(
                name: "IX_ShippingQuoteGroups_client_id_quote_request_id",
                schema: "fulfillment",
                table: "ShippingQuoteGroups",
                columns: new[] { "client_id", "quote_request_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ShippingQuoteGroups_status_expires_at",
                schema: "fulfillment",
                table: "ShippingQuoteGroups",
                columns: new[] { "status", "expires_at" });

            migrationBuilder.CreateIndex(
                name: "IX_ShippingQuotes_carrier_code_service_code_expires_at",
                schema: "fulfillment",
                table: "ShippingQuotes",
                columns: new[] { "carrier_code", "service_code", "expires_at" });

            migrationBuilder.CreateIndex(
                name: "IX_ShippingQuotes_quote_group_id_seller_user_id_warehouse_id_carrier_code_service_code",
                schema: "fulfillment",
                table: "ShippingQuotes",
                columns: new[] { "quote_group_id", "seller_user_id", "warehouse_id", "carrier_code", "service_code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ShippingQuotes_quote_group_id_status",
                schema: "fulfillment",
                table: "ShippingQuotes",
                columns: new[] { "quote_group_id", "status" });

            migrationBuilder.CreateIndex(
                name: "IX_ShippingQuotes_warehouse_id",
                schema: "fulfillment",
                table: "ShippingQuotes",
                column: "warehouse_id");

            migrationBuilder.CreateIndex(
                name: "IX_SkuLogisticsProfiles_seller_user_id_status",
                schema: "fulfillment",
                table: "SkuLogisticsProfiles",
                columns: new[] { "seller_user_id", "status" });

            migrationBuilder.CreateIndex(
                name: "IX_Warehouses_is_default",
                schema: "fulfillment",
                table: "Warehouses",
                column: "is_default",
                unique: true,
                filter: "[is_default] = 1 AND [deleted_at] IS NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Warehouses_status_warehouse_code",
                schema: "fulfillment",
                table: "Warehouses",
                columns: new[] { "status", "warehouse_code" });

            migrationBuilder.CreateIndex(
                name: "IX_Warehouses_warehouse_code",
                schema: "fulfillment",
                table: "Warehouses",
                column: "warehouse_code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CarrierCallbacks",
                schema: "fulfillment");

            migrationBuilder.DropTable(
                name: "CarrierPerformanceProjections",
                schema: "fulfillment");

            migrationBuilder.DropTable(
                name: "InboxMessages",
                schema: "fulfillment");

            migrationBuilder.DropTable(
                name: "InventoryLedgerEntries",
                schema: "fulfillment");

            migrationBuilder.DropTable(
                name: "OutboxMessages",
                schema: "fulfillment");

            migrationBuilder.DropTable(
                name: "ShipmentItems",
                schema: "fulfillment");

            migrationBuilder.DropTable(
                name: "ShipmentStatusHistory",
                schema: "fulfillment");

            migrationBuilder.DropTable(
                name: "SkuLogisticsProfiles",
                schema: "fulfillment");

            migrationBuilder.DropTable(
                name: "InventoryMovements",
                schema: "fulfillment");

            migrationBuilder.DropTable(
                name: "FulfillmentOrderItems",
                schema: "fulfillment");

            migrationBuilder.DropTable(
                name: "Shipments",
                schema: "fulfillment");

            migrationBuilder.DropTable(
                name: "InventoryReservationItems",
                schema: "fulfillment");

            migrationBuilder.DropTable(
                name: "FulfillmentOrders",
                schema: "fulfillment");

            migrationBuilder.DropTable(
                name: "InventoryRecords",
                schema: "fulfillment");

            migrationBuilder.DropTable(
                name: "InventoryReservations",
                schema: "fulfillment");

            migrationBuilder.DropTable(
                name: "ShippingQuotes",
                schema: "fulfillment");

            migrationBuilder.DropTable(
                name: "ShippingQuoteGroups",
                schema: "fulfillment");

            migrationBuilder.DropTable(
                name: "Warehouses",
                schema: "fulfillment");
        }
    }
}
