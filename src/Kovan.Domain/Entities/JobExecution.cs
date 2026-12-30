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
        if (Status != ExecutionStatus.Scheduled)
            throw new InvalidOperationException(
                "Only scheduled executions can be queued.");

        if (nowUtc < ScheduledAtUtc)
            throw new InvalidOperationException(
                "The execution is not due yet.");

        if (dispatchId == Guid.Empty)
            throw new ArgumentException(
                "Dispatch ID is required.",
                nameof(dispatchId));

        Status = ExecutionStatus.Queued;
        DispatchId = dispatchId;
        QueuedAtUtc = nowUtc.ToUniversalTime();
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
            LeaseExpiresAtUtc.Value <= nowUtc)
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