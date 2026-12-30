namespace Kovan.Domain.ValueObjects;

public sealed record RetryPolicy
{
    public int MaxAttempts { get; }

    public TimeSpan InitialDelay { get; }

    public decimal BackoffMultiplier { get; }

    public TimeSpan MaximumDelay { get; }

    public decimal JitterRatio { get; }

    public RetryPolicy(
        int maxAttempts,
        TimeSpan initialDelay,
        decimal backoffMultiplier,
        TimeSpan maximumDelay,
        decimal jitterRatio)
    {
        if (maxAttempts is < 1 or > 10)
            throw new ArgumentOutOfRangeException(nameof(maxAttempts));

        if (initialDelay <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(initialDelay));

        if (backoffMultiplier < 1)
            throw new ArgumentOutOfRangeException(nameof(backoffMultiplier));

        if (maximumDelay < initialDelay)
            throw new ArgumentOutOfRangeException(nameof(maximumDelay));

        if (jitterRatio is < 0 or > 0.20m)
            throw new ArgumentOutOfRangeException(nameof(jitterRatio));

        MaxAttempts = maxAttempts;
        InitialDelay = initialDelay;
        BackoffMultiplier = backoffMultiplier;
        MaximumDelay = maximumDelay;
        JitterRatio = jitterRatio;
    }

    public static RetryPolicy CreateDefault(int maxAttempts = 3)
    {
        return new RetryPolicy(
            maxAttempts,
            TimeSpan.FromSeconds(5),
            2m,
            TimeSpan.FromSeconds(300),
            0.20m);
    }
}