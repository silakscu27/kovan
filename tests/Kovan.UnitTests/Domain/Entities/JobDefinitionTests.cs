using Kovan.Domain.Entities;
using Kovan.Domain.Enums;
using Kovan.Domain.ValueObjects;

namespace Kovan.UnitTests.Domain.Entities;

public sealed class JobDefinitionTests
{
    private static readonly DateTimeOffset Now =
        new(2026, 12, 30, 9, 0, 0, TimeSpan.Zero);

    private static JobDefinition CreateJob(
        string payload = "{}",
        int timeoutSeconds = 60,
        JobSchedule? schedule = null,
        DateTimeOffset? nextOccurrenceAtUtc = null)
    {
        return JobDefinition.Create(
            Guid.NewGuid(),
            "Test Job",
            "generate-report",
            payload,
            schedule ?? JobSchedule.Immediate(),
            RetryPolicy.CreateDefault(),
            timeoutSeconds,
            Now,
            nextOccurrenceAtUtc);
    }

    [Fact]
    public void Create_ShouldCreateValidImmediateJob()
    {
        var job = CreateJob();

        Assert.NotEqual(Guid.Empty, job.Id);
        Assert.NotEqual(Guid.Empty, job.ClientApplicationId);
        Assert.Equal("Test Job", job.Name);
        Assert.Equal("generate-report", job.HandlerKey);
        Assert.Equal(ScheduleType.Immediate, job.Schedule.Type);
        Assert.Equal(60, job.TimeoutSeconds);
        Assert.Null(job.NextOccurrenceAtUtc);
    }

    [Theory]
    [InlineData("")]
    [InlineData("invalid json")]
    [InlineData("{")]
    public void Create_WithInvalidPayload_ShouldThrow(string payload)
    {
        Assert.Throws<ArgumentException>(() =>
            CreateJob(payload: payload));
    }

    [Fact]
    public void Create_WithOversizedPayload_ShouldThrow()
    {
        var payload = "\"" + new string('x', 65536) + "\"";

        Assert.Throws<ArgumentException>(() =>
            CreateJob(payload: payload));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(3601)]
    public void Create_WithInvalidTimeout_ShouldThrow(int timeout)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            CreateJob(timeoutSeconds: timeout));
    }

    [Fact]
    public void Create_RecurringJob_ShouldStoreNextOccurrence()
    {
        var schedule = JobSchedule.Recurring("0 2 * * *");
        var nextOccurrence = new DateTimeOffset(
            2026, 12, 31, 2, 0, 0, TimeSpan.Zero);

        var job = CreateJob(
            schedule: schedule,
            nextOccurrenceAtUtc: nextOccurrence);

        Assert.Equal(ScheduleType.Recurring, job.Schedule.Type);
        Assert.Equal(nextOccurrence, job.NextOccurrenceAtUtc);
    }

    [Fact]
    public void Create_RecurringJobWithoutNextOccurrence_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() =>
            CreateJob(
                schedule: JobSchedule.Recurring("0 2 * * *")));
    }

    [Fact]
    public void Create_ImmediateJobWithNextOccurrence_ShouldThrow()
    {
        Assert.Throws<ArgumentException>(() =>
            CreateJob(nextOccurrenceAtUtc: Now.AddDays(1)));
    }

    [Fact]
    public void Create_DelayedJobWithExpiredSchedule_ShouldThrow()
    {
        var schedule = JobSchedule.Delayed(
            Now.AddMinutes(-1),
            Now.AddMinutes(-2));

        Assert.Throws<ArgumentException>(() =>
            CreateJob(schedule: schedule));
    }
}