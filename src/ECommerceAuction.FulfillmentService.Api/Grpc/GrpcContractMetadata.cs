namespace ECommerceAuction.FulfillmentService.Api.Grpc
{
    public static class GrpcContractMetadata
    {
        public const string ErrorCode = "error-code";
        public const string TraceId = "trace-id";
        public const string CorrelationId = "correlation-id";
        public const string IdempotencyKey = "idempotency-key";
    }

    public static class FulfillmentGrpcErrorCodes
    {
        public const string ValidationError = "VALIDATION_ERROR";
        public const string InternalUnauthorized = "INTERNAL_UNAUTHORIZED";
        public const string InternalForbidden = "INTERNAL_FORBIDDEN";
        public const string IdempotencyKeyRequired = "IDEMPOTENCY_KEY_REQUIRED";
        public const string IdempotencyKeyConflict = "IDEMPOTENCY_KEY_CONFLICT";
        public const string BatchLimitExceeded = "BATCH_LIMIT_EXCEEDED";
        public const string BatchDuplicateSkuId = "BATCH_DUPLICATE_SKU_ID";
        public const string InventoryNotAvailable = "INVENTORY_NOT_AVAILABLE";
        public const string ReservationNotFound = "RESERVATION_NOT_FOUND";
        public const string ReservationNotReleasable = "RESERVATION_NOT_RELEASABLE";
        public const string ReservationNotExtendable = "RESERVATION_NOT_EXTENDABLE";
        public const string ReservationNotCommittable = "RESERVATION_NOT_COMMITTABLE";
        public const string ReservationReferenceMismatch = "RESERVATION_REFERENCE_MISMATCH";
        public const string ShippingQuoteNotFound = "SHIPPING_QUOTE_NOT_FOUND";
        public const string ShippingQuoteExpired = "SHIPPING_QUOTE_EXPIRED";
        public const string ShippingQuoteInputChanged = "SHIPPING_QUOTE_INPUT_CHANGED";
        public const string FulfillmentUnavailable = "FULFILLMENT_UNAVAILABLE";
    }

}
