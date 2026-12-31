using Kovan.Domain.Enums;

namespace Kovan.Domain.ValueObjects;

public sealed record JobSchedule
{
    public ScheduleType Type { get; private set; }

    public DateTimeOffset? RunAtUtc { get; private set; }

    public string? CronExpression { get; private set; }

    private JobSchedule()
    {
    }

    private JobSchedule(
        ScheduleType type,
        DateTimeOffset? runAtUtc,
        string? cronExpression)
    {
        Type = type;
        RunAtUtc = runAtUtc;
        CronExpression = cronExpression;
    }

    public static JobSchedule Immediate()
    {
        return new JobSchedule(
            ScheduleType.Immediate,
            null,
            null);
    }

    public static JobSchedule Delayed(
        DateTimeOffset runAtUtc,
        DateTimeOffset nowUtc)
    {
        if (runAtUtc <= nowUtc)
            throw new ArgumentException(
                "Scheduled time must be in the future.",
                nameof(runAtUtc));

        return new JobSchedule(
            ScheduleType.Delayed,
            runAtUtc.ToUniversalTime(),
            null);
    }

    public static JobSchedule Recurring(string cronExpression)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(cronExpression);

        var fields = cronExpression.Split(
            (char[]?)null,
            StringSplitOptions.RemoveEmptyEntries);

        if (fields.Length != 5)
            throw new ArgumentException(
                "Cron expression must contain five fields.",
                nameof(cronExpression));

        if (fields[2] != "*" && fields[4] != "*")
            throw new ArgumentException(
                "Either day-of-month or day-of-week must be a wildcard.",
                nameof(cronExpression));

        return new JobSchedule(
            ScheduleType.Recurring,
            null,
            string.Join(" ", fields));
    }
}