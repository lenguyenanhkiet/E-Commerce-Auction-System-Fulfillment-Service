namespace ECommerceAuction.FulfillmentService
    .Application.Abstractions.Messaging;

public enum IdempotencyDecision
{
    FirstExecution = 1,
    Replay = 2,
    Conflict = 3
}

public sealed record OperationIdentity(
    string ClientId,
    string OperationType,
    string IdempotencyKey,
    string PayloadHash)
{
    public static OperationIdentity Create(
        string clientId,
        string operationType,
        string idempotencyKey,
        string payloadHash)
    {
        if (string.IsNullOrWhiteSpace(clientId))
        {
            throw new ArgumentException(
                "clientId is required.",
                nameof(clientId));
        }

        if (string.IsNullOrWhiteSpace(operationType))
        {
            throw new ArgumentException(
                "operationType is required.",
                nameof(operationType));
        }

        if (string.IsNullOrWhiteSpace(idempotencyKey))
        {
            throw new ArgumentException(
                "Idempotency-Key is required.",
                nameof(idempotencyKey));
        }

        if (idempotencyKey.Length > 150)
        {
            throw new ArgumentException(
                "Idempotency-Key cannot exceed 150 characters.",
                nameof(idempotencyKey));
        }

        if (string.IsNullOrWhiteSpace(payloadHash))
        {
            throw new ArgumentException(
                "payloadHash is required.",
                nameof(payloadHash));
        }

        return new OperationIdentity(
            clientId.Trim(),
            operationType.Trim(),
            idempotencyKey.Trim(),
            payloadHash.Trim());
    }

    public string StableKey =>
        $"{ClientId}:{OperationType}:{IdempotencyKey}";
}

public interface IIdempotencyEvaluator
{
    IdempotencyDecision Evaluate(
        OperationIdentity incomingOperation,
        string? storedIdempotencyKey,
        string? storedPayloadHash);
}

public interface ICanonicalPayloadHasher
{
    string Hash<T>(T payload);

    string HashJson(string json);
}