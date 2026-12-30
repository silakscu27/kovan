using Kovan.Domain.Entities;
using Kovan.Domain.Enums;
using Kovan.Domain.ValueObjects;

namespace Kovan.UnitTests.Domain.Entities;

public sealed class ExecutionAttemptTests
{
    private static readonly DateTimeOffset Now =
        new(2026, 12, 30, 9, 0, 0, TimeSpan.Zero);

    private static ExecutionClaim CreateClaim()
    {
        return new ExecutionClaim(
            Guid.NewGuid(),
            1,
            Guid.NewGuid(),
            1,
            Now,
            Now.AddSeconds(30));
    }

    [Fact]
    public void Create_ShouldPreserveClaimInformation()
    {
        var claim = CreateClaim();

        var attempt = ExecutionAttempt.Create(claim);

        Assert.NotEqual(Guid.Empty, attempt.Id);
        Assert.Equal(claim.ExecutionId, attempt.ExecutionId);
        Assert.Equal(claim.WorkerId, attempt.WorkerId);
        Assert.Equal(claim.OwnershipVersion, attempt.OwnershipVersion);
        Assert.Equal(1, attempt.AttemptNumber);
        Assert.Equal(AttemptStatus.Claimed, attempt.Status);
        Assert.Null(attempt.StartedAtUtc);
    }

    [Fact]
    public void MarkStarted_ShouldRecordStartTime()
    {
        var attempt = ExecutionAttempt.Create(CreateClaim());

        attempt.MarkStarted(Now.AddSeconds(1));

        Assert.Equal(Now.AddSeconds(1), attempt.StartedAtUtc);
        Assert.Equal(AttemptStatus.Claimed, attempt.Status);
    }

    [Fact]
    public void MarkSucceeded_ShouldFinalizeAttempt()
    {
        var attempt = ExecutionAttempt.Create(CreateClaim());

        attempt.MarkStarted(Now);
        attempt.MarkSucceeded(Now.AddSeconds(5));

        Assert.Equal(AttemptStatus.Succeeded, attempt.Status);
        Assert.Equal(Now.AddSeconds(5), attempt.EndedAtUtc);
    }

    [Fact]
    public void MarkFailed_ShouldRecordFailureDetails()
    {
        var attempt = ExecutionAttempt.Create(CreateClaim());

        attempt.MarkStarted(Now);

        attempt.MarkFailed(
            "NETWORK_ERROR",
            "External service could not be reached.",
            Now.AddSeconds(5));

        Assert.Equal(AttemptStatus.Failed, attempt.Status);
        Assert.Equal("NETWORK_ERROR", attempt.ErrorCode);
        Assert.NotNull(attempt.SanitizedError);
    }

    [Fact]
    public void MarkUncertain_ShouldNotInventStartTime()
    {
        var attempt = ExecutionAttempt.Create(CreateClaim());

        attempt.MarkUncertain(
            "WORKER_LOST",
            "Worker ownership expired.",
            Now.AddSeconds(30));

        Assert.Equal(AttemptStatus.Uncertain, attempt.Status);
        Assert.Null(attempt.StartedAtUtc);
        Assert.NotNull(attempt.EndedAtUtc);
    }

    [Fact]
    public void MarkSucceeded_WithoutStartingAttempt_ShouldThrow()
    {
        var attempt = ExecutionAttempt.Create(CreateClaim());

        Assert.Throws<InvalidOperationException>(() =>
            attempt.MarkSucceeded(Now.AddSeconds(5)));
    }

    [Fact]
    public void CompletedAttempt_ShouldNotStartAgain()
    {
        var attempt = ExecutionAttempt.Create(CreateClaim());

        attempt.MarkStarted(Now);
        attempt.MarkSucceeded(Now.AddSeconds(5));

        Assert.Throws<InvalidOperationException>(() =>
            attempt.MarkStarted(Now.AddSeconds(10)));
    }

    [Fact]
    public void MarkStarted_BeforeClaimTime_ShouldThrow()
    {
        var attempt = ExecutionAttempt.Create(CreateClaim());

        Assert.Throws<ArgumentException>(() =>
            attempt.MarkStarted(Now.AddSeconds(-1)));
    }
}