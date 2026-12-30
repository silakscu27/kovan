using Kovan.Domain.Enums;
using Kovan.Domain.ValueObjects;

namespace Kovan.Domain.Entities;

public sealed class ExecutionAttempt
{
    public Guid Id { get; private set; }

    public Guid ExecutionId { get; private set; }

    public int AttemptNumber { get; private set; }

    public Guid WorkerId { get; private set; }

    public long OwnershipVersion { get; private set; }

    public DateTimeOffset ClaimedAtUtc { get; private set; }

    public DateTimeOffset? StartedAtUtc { get; private set; }

    public DateTimeOffset? EndedAtUtc { get; private set; }

    public AttemptStatus Status { get; private set; }

    public string? ErrorCode { get; private set; }

    public string? SanitizedError { get; private set; }

    private ExecutionAttempt()
    {
    }

    public static ExecutionAttempt Create(ExecutionClaim claim)
    {
        ArgumentNullException.ThrowIfNull(claim);

        if (claim.ExecutionId == Guid.Empty ||
            claim.WorkerId == Guid.Empty ||
            claim.AttemptNumber < 1 ||
            claim.OwnershipVersion < 1 ||
            claim.LeaseExpiresAtUtc <= claim.ClaimedAtUtc)
        {
            throw new ArgumentException(
                "Invalid execution claim.",
                nameof(claim));
        }

        return new ExecutionAttempt
        {
            Id = Guid.NewGuid(),
            ExecutionId = claim.ExecutionId,
            AttemptNumber = claim.AttemptNumber,
            WorkerId = claim.WorkerId,
            OwnershipVersion = claim.OwnershipVersion,
            ClaimedAtUtc = claim.ClaimedAtUtc.ToUniversalTime(),
            Status = AttemptStatus.Claimed
        };
    }

    public void MarkStarted(DateTimeOffset nowUtc)
    {
        EnsureClaimed();

        if (StartedAtUtc is not null)
            throw new InvalidOperationException(
                "Attempt has already started.");

        if (nowUtc < ClaimedAtUtc)
            throw new ArgumentException(
                "Invalid start time.",
                nameof(nowUtc));

        StartedAtUtc = nowUtc.ToUniversalTime();
    }

    public void MarkSucceeded(DateTimeOffset nowUtc)
    {
        if (StartedAtUtc is null)
            throw new InvalidOperationException(
                "Attempt has not started.");

        Complete(AttemptStatus.Succeeded, nowUtc);
    }

    public void MarkFailed(
        string errorCode,
        string? sanitizedError,
        DateTimeOffset nowUtc)
    {
        Complete(
            AttemptStatus.Failed,
            nowUtc,
            errorCode,
            sanitizedError);
    }

    public void MarkUncertain(
        string errorCode,
        string? sanitizedError,
        DateTimeOffset nowUtc)
    {
        Complete(
            AttemptStatus.Uncertain,
            nowUtc,
            errorCode,
            sanitizedError);
    }

    private void Complete(
        AttemptStatus status,
        DateTimeOffset endedAtUtc,
        string? errorCode = null,
        string? sanitizedError = null)
    {
        EnsureClaimed();

        if (endedAtUtc < ClaimedAtUtc ||
            (StartedAtUtc is not null &&
             endedAtUtc < StartedAtUtc.Value))
        {
            throw new ArgumentException(
                "Invalid completion time.",
                nameof(endedAtUtc));
        }

        if (status != AttemptStatus.Succeeded)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(errorCode);

            if (errorCode.Length > 100)
                throw new ArgumentException(
                    "Error code is too long.",
                    nameof(errorCode));

            if (sanitizedError is not null &&
                sanitizedError.Length > 500)
            {
                throw new ArgumentException(
                    "Error description is too long.",
                    nameof(sanitizedError));
            }
        }

        Status = status;
        EndedAtUtc = endedAtUtc.ToUniversalTime();
        ErrorCode = errorCode;
        SanitizedError = sanitizedError;
    }

    private void EnsureClaimed()
    {
        if (Status != AttemptStatus.Claimed)
            throw new InvalidOperationException(
                "Attempt has already been finalized.");
    }
}