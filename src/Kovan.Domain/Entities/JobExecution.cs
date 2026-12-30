using Kovan.Domain.Enums;
using Kovan.Domain.ValueObjects;

namespace Kovan.Domain.Entities;

public sealed class JobExecution
{
    public Guid Id { get; private set; }

    public Guid JobDefinitionId { get; private set; }

    public string OccurrenceKey { get; private set; } = string.Empty;

    public ExecutionSnapshot Snapshot { get; private set; } = null!;

    public ExecutionStatus Status { get; private set; }

    public DateTimeOffset ScheduledAtUtc { get; private set; }

    public DateTimeOffset? QueuedAtUtc { get; private set; }

    public Guid? DispatchId { get; private set; }

    public int AttemptCount { get; private set; }

    public Guid? OwnerId { get; private set; }

    public long OwnershipVersion { get; private set; }

    public DateTimeOffset? LeaseExpiresAtUtc { get; private set; }

    public DateTimeOffset? StartedAtUtc { get; private set; }

    public DateTimeOffset? CompletedAtUtc { get; private set; }

    public DateTimeOffset? NextRetryAtUtc { get; private set; }

    private JobExecution()
    {
    }

    public static JobExecution CreateImmediate(
        JobDefinition definition,
        Guid dispatchId)
    {
        ArgumentNullException.ThrowIfNull(definition);

        if (definition.Schedule.Type != ScheduleType.Immediate)
            throw new InvalidOperationException(
                "The job definition must be immediate.");

        if (dispatchId == Guid.Empty)
            throw new ArgumentException(
                "Dispatch ID is required.",
                nameof(dispatchId));

        return new JobExecution
        {
            Id = Guid.NewGuid(),
            JobDefinitionId = definition.Id,
            OccurrenceKey = "once",
            Snapshot = ExecutionSnapshot.FromDefinition(definition),
            Status = ExecutionStatus.Queued,
            ScheduledAtUtc = definition.CreatedAtUtc,
            QueuedAtUtc = definition.CreatedAtUtc,
            DispatchId = dispatchId,
            AttemptCount = 0
        };
    }

    public void QueueDue(
    Guid dispatchId,
    DateTimeOffset nowUtc)
    {
        if (Status is not (
            ExecutionStatus.Scheduled or
            ExecutionStatus.RetryScheduled))
        {
            throw new InvalidOperationException(
                "Execution cannot be queued from its current state.");
        }

        var dueAtUtc = Status == ExecutionStatus.Scheduled
            ? ScheduledAtUtc
            : NextRetryAtUtc
                ?? throw new InvalidOperationException(
                    "Retry time is missing.");

        if (nowUtc < dueAtUtc)
            throw new InvalidOperationException(
                "The execution is not due yet.");

        if (dispatchId == Guid.Empty || dispatchId == DispatchId)
            throw new ArgumentException(
                "A new dispatch ID is required.",
                nameof(dispatchId));

        Status = ExecutionStatus.Queued;
        DispatchId = dispatchId;
        QueuedAtUtc = nowUtc.ToUniversalTime();
        NextRetryAtUtc = null;
    }

    public void RecordHandlerStart(
    Guid workerId,
    long ownershipVersion,
    DateTimeOffset nowUtc)
    {
        EnsureCurrentOwnership(
            workerId,
            ownershipVersion,
            nowUtc);

        StartedAtUtc ??= nowUtc.ToUniversalTime();
    }

    public void MarkSucceeded(
    Guid workerId,
    long ownershipVersion,
    DateTimeOffset nowUtc)
    {
        EnsureCurrentOwnership(
            workerId,
            ownershipVersion,
            nowUtc);

        if (StartedAtUtc is null ||
            nowUtc < StartedAtUtc.Value)
        {
            throw new InvalidOperationException(
                "Execution has not started.");
        }

        Status = ExecutionStatus.Succeeded;
        CompletedAtUtc = nowUtc.ToUniversalTime();

        ClearOwnership();
    }

    private void ClearOwnership()
    {
        OwnerId = null;
        LeaseExpiresAtUtc = null;
    }

    public void MarkFailed(
    Guid workerId,
    long ownershipVersion,
    DateTimeOffset nowUtc)
    {
        EnsureCurrentOwnership(
            workerId,
            ownershipVersion,
            nowUtc);

        Status = ExecutionStatus.Failed;
        CompletedAtUtc = nowUtc.ToUniversalTime();

        ClearOwnership();
    }

    public void ScheduleSafeRetry(
    Guid workerId,
    long ownershipVersion,
    DateTimeOffset nowUtc,
    DateTimeOffset nextRetryAtUtc)
    {
        EnsureCurrentOwnership(
            workerId,
            ownershipVersion,
            nowUtc);

        if (AttemptCount >= Snapshot.RetryPolicy.MaxAttempts)
            throw new InvalidOperationException(
                "Maximum attempts exceeded.");

        if (nextRetryAtUtc <= nowUtc)
            throw new ArgumentException(
                "Retry time must be in the future.",
                nameof(nextRetryAtUtc));

        Status = ExecutionStatus.RetryScheduled;
        NextRetryAtUtc = nextRetryAtUtc.ToUniversalTime();

        ClearOwnership();
    }

    public void RequireRecovery(
    Guid workerId,
    long ownershipVersion,
    DateTimeOffset nowUtc)
    {
        EnsureCurrentOwnership(
            workerId,
            ownershipVersion,
            nowUtc);

        MoveToRecoveryRequired();
    }

    public void RecoverExpiredOwnership(DateTimeOffset nowUtc)
    {
        if (Status != ExecutionStatus.Running ||
            LeaseExpiresAtUtc is null ||
            LeaseExpiresAtUtc.Value > nowUtc)
        {
            throw new InvalidOperationException(
                "Execution ownership has not expired.");
        }

        MoveToRecoveryRequired();
    }

    private void MoveToRecoveryRequired()
    {
        OwnershipVersion = checked(OwnershipVersion + 1);
        Status = ExecutionStatus.RecoveryRequired;

        ClearOwnership();
    }

    public ExecutionClaim Claim(
    Guid dispatchId,
    Guid workerId,
    DateTimeOffset nowUtc,
    TimeSpan leaseDuration)
    {
        if (Status != ExecutionStatus.Queued)
            throw new InvalidOperationException(
                "Only queued executions can be claimed.");

        if (dispatchId == Guid.Empty || DispatchId != dispatchId)
            throw new InvalidOperationException(
                "Invalid or outdated dispatch ID.");

        if (QueuedAtUtc is null || nowUtc < QueuedAtUtc.Value)
            throw new InvalidOperationException(
                "The execution is not eligible yet.");

        if (workerId == Guid.Empty)
            throw new ArgumentException(
                "Worker ID is required.",
                nameof(workerId));

        if (leaseDuration <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(
                nameof(leaseDuration));

        if (AttemptCount >= Snapshot.RetryPolicy.MaxAttempts)
            throw new InvalidOperationException(
                "Maximum attempts exceeded.");

        var claimedAtUtc = nowUtc.ToUniversalTime();
        var leaseExpiresAtUtc = claimedAtUtc.Add(leaseDuration);
        var ownershipVersion = checked(OwnershipVersion + 1);

        OwnerId = workerId;
        OwnershipVersion = ownershipVersion;
        LeaseExpiresAtUtc = leaseExpiresAtUtc;
        AttemptCount++;
        Status = ExecutionStatus.Running;

        return new ExecutionClaim(
            Id,
            AttemptCount,
            workerId,
            ownershipVersion,
            claimedAtUtc,
            leaseExpiresAtUtc);
    }
    public void RenewLease(
    Guid workerId,
    long ownershipVersion,
    DateTimeOffset nowUtc,
    TimeSpan leaseDuration)
    {
        EnsureCurrentOwnership(
            workerId,
            ownershipVersion,
            nowUtc);

        if (leaseDuration <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(
                nameof(leaseDuration));

        LeaseExpiresAtUtc = nowUtc
            .ToUniversalTime()
            .Add(leaseDuration);
    }

    private void EnsureCurrentOwnership(
    Guid workerId,
    long ownershipVersion,
    DateTimeOffset nowUtc)
    {
        if (Status != ExecutionStatus.Running ||
            OwnerId != workerId ||
            OwnershipVersion != ownershipVersion ||
            LeaseExpiresAtUtc is null ||
            LeaseExpiresAtUtc.Value <= nowUtc ||
            QueuedAtUtc is null ||
            nowUtc < QueuedAtUtc.Value ||
            (StartedAtUtc is not null &&
             nowUtc < StartedAtUtc.Value))
        {
            throw new InvalidOperationException(
                "Execution ownership is invalid or expired.");
        }
    }

    public static JobExecution CreateDelayed(
        JobDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);

        if (definition.Schedule.Type != ScheduleType.Delayed)
            throw new InvalidOperationException(
                "The job definition must be delayed.");

        var runAtUtc = definition.Schedule.RunAtUtc
            ?? throw new InvalidOperationException(
                "Delayed job requires a scheduled time.");

        return new JobExecution
        {
            Id = Guid.NewGuid(),
            JobDefinitionId = definition.Id,
            OccurrenceKey = "once",
            Snapshot = ExecutionSnapshot.FromDefinition(definition),
            Status = ExecutionStatus.Scheduled,
            ScheduledAtUtc = runAtUtc,
            QueuedAtUtc = null,
            DispatchId = null,
            AttemptCount = 0
        };
    }
}