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