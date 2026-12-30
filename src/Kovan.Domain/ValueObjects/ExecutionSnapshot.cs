using Kovan.Domain.Entities;

namespace Kovan.Domain.ValueObjects;

public sealed record ExecutionSnapshot
{
    public string HandlerKey { get; }

    public string Payload { get; }

    public RetryPolicy RetryPolicy { get; }

    public int TimeoutSeconds { get; }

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