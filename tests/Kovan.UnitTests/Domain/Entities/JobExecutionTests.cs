using Kovan.Domain.Entities;
using Kovan.Domain.Enums;
using Kovan.Domain.ValueObjects;

namespace Kovan.UnitTests.Domain.Entities;

public sealed class JobExecutionTests
{
    private static readonly DateTimeOffset Now =
        new(2026, 12, 30, 9, 0, 0, TimeSpan.Zero);

    private static JobDefinition CreateDefinition(
        JobSchedule schedule)
    {
        return JobDefinition.Create(
            Guid.NewGuid(),
            "Test Report",
            "generate-report",
            "{\"year\":2026}",
            schedule,
            RetryPolicy.CreateDefault(),
            60,
            Now);
    }

    [Fact]
    public void CreateImmediate_ShouldCreateQueuedExecution()
    {
        // Arrange
        var definition = CreateDefinition(
            JobSchedule.Immediate());

        var dispatchId = Guid.NewGuid();

        // Act
        var execution = JobExecution.CreateImmediate(
            definition,
            dispatchId);

        // Assert
        Assert.Equal(definition.Id, execution.JobDefinitionId);
        Assert.Equal(ExecutionStatus.Queued, execution.Status);
        Assert.Equal(dispatchId, execution.DispatchId);
        Assert.Equal("once", execution.OccurrenceKey);
        Assert.Equal(0, execution.AttemptCount);
        Assert.Equal(Now, execution.QueuedAtUtc);
    }

    [Fact]
    public void CreateDelayed_ShouldCreateScheduledExecution()
    {
        var runAtUtc = Now.AddMinutes(30);

        var definition = CreateDefinition(
            JobSchedule.Delayed(runAtUtc, Now));

        var execution = JobExecution.CreateDelayed(definition);

        Assert.Equal(ExecutionStatus.Scheduled, execution.Status);
        Assert.Equal(runAtUtc, execution.ScheduledAtUtc);
        Assert.Null(execution.DispatchId);
        Assert.Null(execution.QueuedAtUtc);
        Assert.Equal(0, execution.AttemptCount);
    }

    [Fact]
    public void Execution_ShouldPreserveDefinitionSnapshot()
    {
        var definition = CreateDefinition(
            JobSchedule.Immediate());

        var execution = JobExecution.CreateImmediate(
            definition,
            Guid.NewGuid());

        Assert.Equal(
            definition.HandlerKey,
            execution.Snapshot.HandlerKey);

        Assert.Equal(
            definition.Payload,
            execution.Snapshot.Payload);

        Assert.Equal(
            definition.RetryPolicy,
            execution.Snapshot.RetryPolicy);

        Assert.Equal(
            definition.TimeoutSeconds,
            execution.Snapshot.TimeoutSeconds);
    }

    [Fact]
    public void CreateImmediate_WithDelayedDefinition_ShouldThrow()
    {
        var definition = CreateDefinition(
            JobSchedule.Delayed(Now.AddMinutes(30), Now));

        Assert.Throws<InvalidOperationException>(() =>
            JobExecution.CreateImmediate(
                definition,
                Guid.NewGuid()));
    }

    [Fact]
    public void CreateImmediate_WithEmptyDispatchId_ShouldThrow()
    {
        var definition = CreateDefinition(
            JobSchedule.Immediate());

        Assert.Throws<ArgumentException>(() =>
            JobExecution.CreateImmediate(
                definition,
                Guid.Empty));
    }

    [Fact]
    public void CreateDelayed_WithImmediateDefinition_ShouldThrow()
    {
        var definition = CreateDefinition(
            JobSchedule.Immediate());

        Assert.Throws<InvalidOperationException>(() =>
            JobExecution.CreateDelayed(definition));
    }
}