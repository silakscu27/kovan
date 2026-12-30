using System.Text;
using System.Text.Json;
using Kovan.Domain.Enums;
using Kovan.Domain.ValueObjects;

namespace Kovan.Domain.Entities;

public sealed class JobDefinition
{
    public Guid Id { get; private set; }

    public Guid ClientApplicationId { get; private set; }

    public string Name { get; private set; } = string.Empty;

    public string HandlerKey { get; private set; } = string.Empty;

    public string Payload { get; private set; } = string.Empty;

    public JobSchedule Schedule { get; private set; } = null!;

    public RetryPolicy RetryPolicy { get; private set; } = null!;

    public int TimeoutSeconds { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; private set; }

    public DateTimeOffset? NextOccurrenceAtUtc { get; private set; }

    private JobDefinition()
    {
    }

    public static JobDefinition Create(
        Guid clientApplicationId,
        string name,
        string handlerKey,
        string payload,
        JobSchedule schedule,
        RetryPolicy retryPolicy,
        int timeoutSeconds,
        DateTimeOffset createdAtUtc,
        DateTimeOffset? nextOccurrenceAtUtc = null)
    {
        if (clientApplicationId == Guid.Empty)
            throw new ArgumentException(
                "Client application ID is required.",
                nameof(clientApplicationId));

        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(handlerKey);
        ArgumentNullException.ThrowIfNull(schedule);
        ArgumentNullException.ThrowIfNull(retryPolicy);

        name = name.Trim();

        if (name.Length > 100)
            throw new ArgumentException(
                "Job name cannot exceed 100 characters.",
                nameof(name));

        if (handlerKey.Length > 100 ||
            handlerKey.Any(char.IsWhiteSpace))
            throw new ArgumentException(
                "Invalid handler key.",
                nameof(handlerKey));

        if (timeoutSeconds is < 1 or > 3600)
            throw new ArgumentOutOfRangeException(
                nameof(timeoutSeconds));

        ValidatePayload(payload);

        ValidateSchedule(
            schedule,
            createdAtUtc,
            nextOccurrenceAtUtc);

        return new JobDefinition
        {
            Id = Guid.NewGuid(),
            ClientApplicationId = clientApplicationId,
            Name = name,
            HandlerKey = handlerKey,
            Payload = payload,
            Schedule = schedule,
            RetryPolicy = retryPolicy,
            TimeoutSeconds = timeoutSeconds,
            CreatedAtUtc = createdAtUtc.ToUniversalTime(),
            NextOccurrenceAtUtc =
                nextOccurrenceAtUtc?.ToUniversalTime()
        };
    }

    private static void ValidatePayload(string payload)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(payload);

        if (Encoding.UTF8.GetByteCount(payload) > 64 * 1024)
            throw new ArgumentException(
                "Payload cannot exceed 64 KiB.",
                nameof(payload));

        try
        {
            using var document = JsonDocument.Parse(payload);
        }
        catch (JsonException)
        {
            throw new ArgumentException(
                "Payload must contain valid JSON.",
                nameof(payload));
        }
    }

    private static void ValidateSchedule(
        JobSchedule schedule,
        DateTimeOffset createdAtUtc,
        DateTimeOffset? nextOccurrenceAtUtc)
    {
        if (schedule.Type == ScheduleType.Delayed &&
            (schedule.RunAtUtc is null ||
             schedule.RunAtUtc.Value <= createdAtUtc))
        {
            throw new ArgumentException(
                "Delayed jobs must be scheduled in the future.",
                nameof(schedule));
        }

        if (schedule.Type == ScheduleType.Recurring)
        {
            if (nextOccurrenceAtUtc is null ||
                nextOccurrenceAtUtc.Value <= createdAtUtc)
            {
                throw new ArgumentException(
                    "Recurring jobs require a future occurrence.",
                    nameof(nextOccurrenceAtUtc));
            }
        }
        else if (nextOccurrenceAtUtc is not null)
        {
            throw new ArgumentException(
                "Only recurring jobs can have a next occurrence.",
                nameof(nextOccurrenceAtUtc));
        }
    }
}