namespace Kovan.Domain.ValueObjects;

public sealed record ExecutionClaim(
    Guid ExecutionId,
    int AttemptNumber,
    Guid WorkerId,
    long OwnershipVersion,
    DateTimeOffset ClaimedAtUtc,
    DateTimeOffset LeaseExpiresAtUtc);