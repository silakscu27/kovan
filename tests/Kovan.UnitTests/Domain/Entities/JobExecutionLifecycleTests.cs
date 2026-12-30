using Kovan.Domain.Entities;
using Kovan.Domain.Enums;
using Kovan.Domain.ValueObjects;

namespace Kovan.UnitTests.Domain.Entities;

public sealed class JobExecutionLifecycleTests
{
    private static readonly DateTimeOffset Now =
        new(2026, 12, 30, 9, 0, 0, TimeSpan.Zero);

    private static (JobExecution Execution, ExecutionClaim Claim)
        CreateRunningExecution(int maxAttempts = 3)
    {
        var definition = JobDefinition.Create(
            Guid.NewGuid(),
            "Test Job",
            "generate-report",
            "{}",
            JobSchedule.Immediate(),
            RetryPolicy.CreateDefault(maxAttempts),
            60,
            Now);

        var execution = JobExecution.CreateImmediate(
            definition,
            Guid.NewGuid());

        var claim = execution.Claim(
            execution.DispatchId!.Value,
            Guid.NewGuid(),
            Now,
            TimeSpan.FromSeconds(30));

        execution.RecordHandlerStart(
            claim.WorkerId,
            claim.OwnershipVersion,
            Now);

        return (execution, claim);
    }

    [Fact]
    public void MarkSucceeded_ShouldCompleteExecution()
    {
        var (execution, claim) = CreateRunningExecution();

        execution.MarkSucceeded(
            claim.WorkerId,
            claim.OwnershipVersion,
            Now.AddSeconds(5));

        Assert.Equal(ExecutionStatus.Succeeded, execution.Status);
        Assert.Equal(Now.AddSeconds(5), execution.CompletedAtUtc);
        Assert.Null(execution.OwnerId);
        Assert.Null(execution.LeaseExpiresAtUtc);
    }

    [Fact]
    public void MarkFailed_ShouldCompleteExecutionAsFailed()
    {
        var (execution, claim) = CreateRunningExecution();

        execution.MarkFailed(
            claim.WorkerId,
            claim.OwnershipVersion,
            Now.AddSeconds(5));

        Assert.Equal(ExecutionStatus.Failed, execution.Status);
        Assert.NotNull(execution.CompletedAtUtc);
        Assert.Null(execution.OwnerId);
    }

    [Fact]
    public void ScheduleSafeRetry_ShouldPreserveExecutionIdentity()
    {
        var (execution, claim) = CreateRunningExecution();

        var executionId = execution.Id;
        var previousDispatchId = execution.DispatchId!.Value;

        execution.ScheduleSafeRetry(
            claim.WorkerId,
            claim.OwnershipVersion,
            Now.AddSeconds(2),
            Now.AddSeconds(7));

        Assert.Equal(ExecutionStatus.RetryScheduled, execution.Status);
        Assert.Null(execution.CompletedAtUtc);

        Assert.Throws<InvalidOperationException>(() =>
            execution.QueueDue(
                Guid.NewGuid(),
                Now.AddSeconds(6)));

        Assert.Throws<ArgumentException>(() =>
            execution.QueueDue(
                previousDispatchId,
                Now.AddSeconds(7)));

        var newDispatchId = Guid.NewGuid();

        execution.QueueDue(
            newDispatchId,
            Now.AddSeconds(7));

        execution.Claim(
            newDispatchId,
            Guid.NewGuid(),
            Now.AddSeconds(7),
            TimeSpan.FromSeconds(30));

        Assert.Equal(executionId, execution.Id);
        Assert.NotEqual(previousDispatchId, execution.DispatchId);
        Assert.Equal(2, execution.AttemptCount);
        Assert.Equal(2L, execution.OwnershipVersion);
    }

    [Fact]
    public void ScheduleSafeRetry_WithExhaustedBudget_ShouldThrow()
    {
        var (execution, claim) = CreateRunningExecution(1);

        Assert.Throws<InvalidOperationException>(() =>
            execution.ScheduleSafeRetry(
                claim.WorkerId,
                claim.OwnershipVersion,
                Now.AddSeconds(2),
                Now.AddSeconds(7)));
    }

    [Fact]
    public void RecoverExpiredOwnership_ShouldFenceOldWorker()
    {
        var (execution, claim) = CreateRunningExecution();

        execution.RecoverExpiredOwnership(
            Now.AddSeconds(30));

        Assert.Equal(
            ExecutionStatus.RecoveryRequired,
            execution.Status);

        Assert.Equal(2L, execution.OwnershipVersion);
        Assert.Null(execution.OwnerId);

        Assert.Throws<InvalidOperationException>(() =>
            execution.MarkSucceeded(
                claim.WorkerId,
                claim.OwnershipVersion,
                Now.AddSeconds(31)));
    }

    [Fact]
    public void RecoverExpiredOwnership_WithActiveLease_ShouldThrow()
    {
        var (execution, _) = CreateRunningExecution();

        Assert.Throws<InvalidOperationException>(() =>
            execution.RecoverExpiredOwnership(
                Now.AddSeconds(10)));
    }

    [Fact]
    public void RequireRecovery_ShouldContainUncertainExecution()
    {
        var (execution, claim) = CreateRunningExecution();

        execution.RequireRecovery(
            claim.WorkerId,
            claim.OwnershipVersion,
            Now.AddSeconds(5));

        Assert.Equal(
            ExecutionStatus.RecoveryRequired,
            execution.Status);

        Assert.Null(execution.CompletedAtUtc);
        Assert.Null(execution.OwnerId);
    }

    [Fact]
    public void MarkSucceeded_WithOutdatedOwnershipVersion_ShouldThrow()
    {
        var (execution, claim) = CreateRunningExecution();

        Assert.Throws<InvalidOperationException>(() =>
            execution.MarkSucceeded(
                claim.WorkerId,
                0,
                Now.AddSeconds(5)));
    }
}