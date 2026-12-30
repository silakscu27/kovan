using Kovan.Domain.Entities;
using Kovan.Domain.Enums;
using Kovan.Domain.ValueObjects;

namespace Kovan.UnitTests.Domain.Entities;

public sealed class JobExecutionOwnershipTests
{
    private static readonly DateTimeOffset Now =
        new(2026, 12, 30, 9, 0, 0, TimeSpan.Zero);

    private static readonly TimeSpan LeaseDuration =
        TimeSpan.FromSeconds(30);

    private static JobExecution CreateQueuedExecution()
    {
        var definition = JobDefinition.Create(
            Guid.NewGuid(),
            "Test Job",
            "generate-report",
            "{}",
            JobSchedule.Immediate(),
            RetryPolicy.CreateDefault(),
            60,
            Now);

        return JobExecution.CreateImmediate(
            definition,
            Guid.NewGuid());
    }

    [Fact]
    public void Claim_ShouldAssignOwnership()
    {
        var execution = CreateQueuedExecution();
        var workerId = Guid.NewGuid();

        var claim = execution.Claim(
            execution.DispatchId!.Value,
            workerId,
            Now,
            LeaseDuration);

        Assert.Equal(ExecutionStatus.Running, execution.Status);
        Assert.Equal(workerId, execution.OwnerId);
        Assert.Equal(1L, execution.OwnershipVersion);
        Assert.Equal(1, execution.AttemptCount);
        Assert.Equal(1, claim.AttemptNumber);
        Assert.Equal(Now.AddSeconds(30), execution.LeaseExpiresAtUtc);
    }

    [Fact]
    public void Claim_AlreadyRunningExecution_ShouldThrow()
    {
        var execution = CreateQueuedExecution();
        var dispatchId = execution.DispatchId!.Value;

        execution.Claim(
            dispatchId,
            Guid.NewGuid(),
            Now,
            LeaseDuration);

        Assert.Throws<InvalidOperationException>(() =>
            execution.Claim(
                dispatchId,
                Guid.NewGuid(),
                Now,
                LeaseDuration));
    }

    [Fact]
    public void Claim_WithOutdatedDispatchId_ShouldThrow()
    {
        var execution = CreateQueuedExecution();

        Assert.Throws<InvalidOperationException>(() =>
            execution.Claim(
                Guid.NewGuid(),
                Guid.NewGuid(),
                Now,
                LeaseDuration));
    }

    [Fact]
    public void RenewLease_WithValidOwnership_ShouldExtendLease()
    {
        var execution = CreateQueuedExecution();
        var workerId = Guid.NewGuid();

        var claim = execution.Claim(
            execution.DispatchId!.Value,
            workerId,
            Now,
            LeaseDuration);

        execution.RenewLease(
            workerId,
            claim.OwnershipVersion,
            Now.AddSeconds(10),
            LeaseDuration);

        Assert.Equal(
            Now.AddSeconds(40),
            execution.LeaseExpiresAtUtc);
    }

    [Theory]
    [InlineData(30)]
    [InlineData(31)]
    public void RenewLease_WithExpiredLease_ShouldThrow(
        int elapsedSeconds)
    {
        var execution = CreateQueuedExecution();
        var workerId = Guid.NewGuid();

        var claim = execution.Claim(
            execution.DispatchId!.Value,
            workerId,
            Now,
            LeaseDuration);

        Assert.Throws<InvalidOperationException>(() =>
            execution.RenewLease(
                workerId,
                claim.OwnershipVersion,
                Now.AddSeconds(elapsedSeconds),
                LeaseDuration));
    }

    [Fact]
    public void RenewLease_WithOutdatedOwnershipVersion_ShouldThrow()
    {
        var execution = CreateQueuedExecution();
        var workerId = Guid.NewGuid();

        execution.Claim(
            execution.DispatchId!.Value,
            workerId,
            Now,
            LeaseDuration);

        Assert.Throws<InvalidOperationException>(() =>
            execution.RenewLease(
                workerId,
                0,
                Now.AddSeconds(10),
                LeaseDuration));
    }

    [Fact]
    public void QueueDue_ShouldRejectExecutionBeforeScheduledTime()
    {
        var definition = JobDefinition.Create(
            Guid.NewGuid(),
            "Delayed Job",
            "generate-report",
            "{}",
            JobSchedule.Delayed(Now.AddMinutes(30), Now),
            RetryPolicy.CreateDefault(),
            60,
            Now);

        var execution = JobExecution.CreateDelayed(definition);

        Assert.Throws<InvalidOperationException>(() =>
            execution.QueueDue(
                Guid.NewGuid(),
                Now.AddMinutes(10)));
    }
}