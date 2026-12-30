using Kovan.Domain.Enums;
using Kovan.Domain.ValueObjects;

namespace Kovan.UnitTests.Domain.ValueObjects;

public sealed class JobScheduleTests
{
    [Fact]
    public void Immediate_ShouldNotRequireScheduleDetails()
    {
        // Act
        var schedule = JobSchedule.Immediate();

        // Assert
        Assert.Equal(ScheduleType.Immediate, schedule.Type);
        Assert.Null(schedule.RunAtUtc);
        Assert.Null(schedule.CronExpression);
    }

    [Fact]
    public void Delayed_WithFutureTime_ShouldCreateSchedule()
    {
        // Arrange
        var nowUtc = new DateTimeOffset(
            2026, 12, 30, 9, 0, 0, TimeSpan.Zero);

        var runAtUtc = nowUtc.AddMinutes(30);

        // Act
        var schedule = JobSchedule.Delayed(runAtUtc, nowUtc);

        // Assert
        Assert.Equal(ScheduleType.Delayed, schedule.Type);
        Assert.Equal(runAtUtc, schedule.RunAtUtc);
        Assert.Null(schedule.CronExpression);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public void Delayed_WithNonFutureTime_ShouldThrow(int minutes)
    {
        // Arrange
        var nowUtc = new DateTimeOffset(
            2026, 12, 30, 9, 0, 0, TimeSpan.Zero);

        var runAtUtc = nowUtc.AddMinutes(minutes);

        // Act & Assert
        Assert.Throws<ArgumentException>(() =>
            JobSchedule.Delayed(runAtUtc, nowUtc));
    }

    [Fact]
    public void Recurring_ShouldCreateCronSchedule()
    {
        // Act
        var schedule = JobSchedule.Recurring("0 2 * * *");

        // Assert
        Assert.Equal(ScheduleType.Recurring, schedule.Type);
        Assert.Equal("0 2 * * *", schedule.CronExpression);
        Assert.Null(schedule.RunAtUtc);
    }

    [Theory]
    [InlineData("")]
    [InlineData("* * * *")]
    [InlineData("* * * * * *")]
    [InlineData("0 2 1 * 1")]
    public void Recurring_WithUnsupportedCronStructure_ShouldThrow(
        string cronExpression)
    {
        Assert.Throws<ArgumentException>(() =>
            JobSchedule.Recurring(cronExpression));
    }
}