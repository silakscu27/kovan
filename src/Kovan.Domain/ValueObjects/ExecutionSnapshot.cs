using Kovan.Domain.Entities;

namespace Kovan.Domain.ValueObjects;

public sealed record ExecutionSnapshot
{
    public string HandlerKey { get; private set; } = string.Empty;

    public string Payload { get; private set; } = string.Empty;

    public RetryPolicy RetryPolicy { get; private set; } = null!;

    public int TimeoutSeconds { get; private set; }

    private ExecutionSnapshot()
    {
    }

    private ExecutionSnapshot(
        string handlerKey,
        string payload,
        RetryPolicy retryPolicy,
        int timeoutSeconds)
    {
        HandlerKey = handlerKey;
        Payload = payload;
        RetryPolicy = retryPolicy;
        TimeoutSeconds = timeoutSeconds;
    }

    public static ExecutionSnapshot FromDefinition(
        JobDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);

        return new ExecutionSnapshot(
            definition.HandlerKey,
            definition.Payload,
            definition.RetryPolicy,
            definition.TimeoutSeconds);
    }
}