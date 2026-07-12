using ECommerceAuction.FulfillmentService
    .Application.Abstractions.Messaging;

namespace ECommerceAuction.FulfillmentService.Application.Messaging;

public sealed class IdempotencyEvaluator
    : IIdempotencyEvaluator
{
    public IdempotencyDecision Evaluate(
        OperationIdentity incomingOperation,
        string? storedIdempotencyKey,
        string? storedPayloadHash)
    {
        ArgumentNullException.ThrowIfNull(incomingOperation);

        if (string.IsNullOrWhiteSpace(storedIdempotencyKey))
        {
            return IdempotencyDecision.FirstExecution;
        }

        if (!string.Equals(
                storedIdempotencyKey,
                incomingOperation.IdempotencyKey,
                StringComparison.Ordinal))
        {
            return IdempotencyDecision.FirstExecution;
        }

        if (string.IsNullOrWhiteSpace(storedPayloadHash))
        {
            return IdempotencyDecision.Conflict;
        }

        if (string.Equals(
                storedPayloadHash,
                incomingOperation.PayloadHash,
                StringComparison.Ordinal))
        {
            return IdempotencyDecision.Replay;
        }

        return IdempotencyDecision.Conflict;
    }
}