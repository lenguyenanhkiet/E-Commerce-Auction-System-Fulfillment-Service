using System.ComponentModel.DataAnnotations;

namespace ECommerceAuction.FulfillmentService.Infrastructure.Options;

public sealed class InventoryOptions
{
    public const string SectionName = "Fulfillment:Inventory";

    [Range(1, 10_000)]
    public int MaximumReservationQuantityPerLine { get; init; } = 100;

    [Range(1, 100)]
    public int MaximumReservationLines { get; init; } = 100;

    public bool CommitReservationCreatesInventoryOut { get; init; } = true;
}

public sealed class ReservationOptions
{
    public const string SectionName = "Fulfillment:Reservation";

    [Range(1, 1440)]
    public int DefaultExpirationMinutes { get; init; } = 30;

    [Range(1, 100)]
    public int MaximumExtendCount { get; init; } = 3;

    [Range(1, 2880)]
    public int MaximumExpirationMinutes { get; init; } = 240;
}

public sealed class ShippingOptions
{
    public const string SectionName = "Fulfillment:Shipping";

    [Range(1, 100)]
    public int MaximumShipmentItems { get; init; } = 100;

    [Range(1, 1440)]
    public int ShippingQuoteTtlMinutes { get; init; } = 15;

    public string DefaultCurrencyCode { get; init; } = "VND";
}

public sealed class CarrierOptions
{
    public const string SectionName = "Fulfillment:Carriers";

    public bool UseFakeCarrier { get; init; } = true;

    [Range(1, 300)]
    public int CallbackReplayWindowMinutes { get; init; } = 60;
}

public sealed class MessagingOptions
{
    public const string SectionName = "Messaging";

    public bool UseDevelopmentPublisher { get; init; } = true;

    [Range(1, 1000)]
    public int InboxMaximumRetryCount { get; init; } = 10;
}
