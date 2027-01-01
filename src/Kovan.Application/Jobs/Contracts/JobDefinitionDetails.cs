namespace Kovan.Application.Jobs.Contracts;

public sealed record JobDefinitionDetails(
    Guid Id,
    string Name,
    string HandlerKey,
    string ScheduleType,
    DateTimeOffset? RunAtUtc,
    string? CronExpression,
    DateTimeOffset? NextOccurrenceAtUtc,
    int TimeoutSeconds,
    DateTimeOffset CreatedAtUtc);