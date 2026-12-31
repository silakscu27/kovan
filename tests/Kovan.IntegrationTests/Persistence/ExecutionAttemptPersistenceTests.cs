using Kovan.Domain.Entities;
using Kovan.Domain.Enums;
using Kovan.Domain.ValueObjects;
using Kovan.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;

namespace Kovan.IntegrationTests.Persistence;

public sealed class ExecutionAttemptPersistenceTests
{
    [Fact]
    public async Task Execution_ShouldPreserveAttemptHistory()
    {
        var cancellationToken =
            TestContext.Current.CancellationToken;

        // Arrange
        await using var container =
            new PostgreSqlBuilder("postgres:18.6")
                .WithDatabase("kovan_test")
                .WithUsername("kovan_test")
                .WithPassword(Guid.NewGuid().ToString("N"))
                .Build();

        await container.StartAsync(cancellationToken);

        var options = new DbContextOptionsBuilder<KovanDbContext>()
            .UseNpgsql(container.GetConnectionString())
            .Options;

        await using var dbContext =
            new KovanDbContext(options);

        await dbContext.Database.EnsureCreatedAsync(
            cancellationToken);

        var now = new DateTimeOffset(
            2026, 12, 31, 9, 0, 0, TimeSpan.Zero);

        var application = ClientApplication.Register(
            "ERP", null, true, true, now);

        var definition = JobDefinition.Create(
            application.Id,
            "Sales Report",
            "generate-report",
            "{}",
            JobSchedule.Immediate(),
            RetryPolicy.CreateDefault(),
            60,
            now);

        var execution = JobExecution.CreateImmediate(
            definition,
            Guid.NewGuid());

        // Attempt 1
        var firstClaim = execution.Claim(
            execution.DispatchId!.Value,
            Guid.NewGuid(),
            now,
            TimeSpan.FromSeconds(30));

        var firstAttempt = ExecutionAttempt.Create(firstClaim);

        firstAttempt.MarkStarted(now);

        execution.RecordHandlerStart(
            firstClaim.WorkerId,
            firstClaim.OwnershipVersion,
            now);

        dbContext.AddRange(
            application,
            definition,
            execution,
            firstAttempt);

        await dbContext.SaveChangesAsync(cancellationToken);

        // First attempt fails
        firstAttempt.MarkFailed(
            "TRANSIENT_TEST_FAILURE",
            "No side effects occurred.",
            now.AddSeconds(2));

        execution.ScheduleSafeRetry(
            firstClaim.WorkerId,
            firstClaim.OwnershipVersion,
            now.AddSeconds(2),
            now.AddSeconds(7));

        await dbContext.SaveChangesAsync(cancellationToken);

        // Attempt 2
        var newDispatchId = Guid.NewGuid();

        execution.QueueDue(
            newDispatchId,
            now.AddSeconds(7));

        var secondClaim = execution.Claim(
            newDispatchId,
            Guid.NewGuid(),
            now.AddSeconds(7),
            TimeSpan.FromSeconds(30));

        var secondAttempt = ExecutionAttempt.Create(secondClaim);

        secondAttempt.MarkStarted(now.AddSeconds(7));

        execution.RecordHandlerStart(
            secondClaim.WorkerId,
            secondClaim.OwnershipVersion,
            now.AddSeconds(7));

        secondAttempt.MarkSucceeded(now.AddSeconds(10));

        execution.MarkSucceeded(
            secondClaim.WorkerId,
            secondClaim.OwnershipVersion,
            now.AddSeconds(10));

        dbContext.ExecutionAttempts.Add(secondAttempt);

        await dbContext.SaveChangesAsync(cancellationToken);

        // Act
        dbContext.ChangeTracker.Clear();

        var savedExecution = await dbContext.JobExecutions
            .SingleAsync(cancellationToken);

        var attempts = await dbContext.ExecutionAttempts
            .OrderBy(x => x.AttemptNumber)
            .ToListAsync(cancellationToken);

        // Assert
        Assert.Equal(
            ExecutionStatus.Succeeded,
            savedExecution.Status);

        Assert.Equal(2, savedExecution.AttemptCount);
        Assert.Equal(2, attempts.Count);

        Assert.Equal(1, attempts[0].AttemptNumber);
        Assert.Equal(AttemptStatus.Failed, attempts[0].Status);

        Assert.Equal(2, attempts[1].AttemptNumber);
        Assert.Equal(AttemptStatus.Succeeded, attempts[1].Status);

        Assert.All(attempts, attempt =>
            Assert.Equal(savedExecution.Id, attempt.ExecutionId));
    }
}