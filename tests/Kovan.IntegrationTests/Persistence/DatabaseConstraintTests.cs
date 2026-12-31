using Kovan.Domain.Entities;
using Kovan.Domain.ValueObjects;
using Kovan.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Kovan.IntegrationTests.Persistence;

public sealed class DatabaseConstraintTests
    : IClassFixture<PostgreSqlModelFixture>
{
    private readonly PostgreSqlModelFixture _fixture;

    private static readonly DateTimeOffset Now =
        new(2026, 12, 31, 9, 0, 0, TimeSpan.Zero);

    public DatabaseConstraintTests(
        PostgreSqlModelFixture fixture)
    {
        _fixture = fixture;
    }

    private static CancellationToken CancellationToken =>
        TestContext.Current.CancellationToken;

    private static (ClientApplication Application,
        JobDefinition Definition) CreateDefinition(
            JobSchedule? schedule = null)
    {
        var application = ClientApplication.Register(
            "Test Application",
            null,
            true,
            true,
            Now);

        var definition = JobDefinition.Create(
            application.Id,
            "Test Job",
            "generate-report",
            "{}",
            schedule ?? JobSchedule.Immediate(),
            RetryPolicy.CreateDefault(),
            60,
            Now);

        return (application, definition);
    }

    private static async Task<PostgresException>
        ExpectSaveFailureAsync(
            KovanDbContext dbContext,
            string expectedSqlState)
    {
        var exception =
            await Assert.ThrowsAsync<DbUpdateException>(() =>
                dbContext.SaveChangesAsync(CancellationToken));

        var postgresException =
            Assert.IsType<PostgresException>(
                exception.InnerException);

        Assert.Equal(
            expectedSqlState,
            postgresException.SqlState);

        return postgresException;
    }

    [Fact]
    public async Task DuplicateKeyIdentifier_ShouldBeRejected()
    {
        await using var dbContext =
            _fixture.CreateDbContext();

        var application = ClientApplication.Register(
            "CRM", null, true, true, Now);

        var identifier = $"test_{Guid.NewGuid():N}";

        var firstCredential = ApiCredential.Register(
            application.Id,
            identifier,
            new byte[32],
            Now);

        dbContext.AddRange(application, firstCredential);

        await dbContext.SaveChangesAsync(CancellationToken);

        var duplicateCredential = ApiCredential.Register(
            application.Id,
            identifier,
            new byte[32],
            Now);

        dbContext.ApiCredentials.Add(duplicateCredential);

        await ExpectSaveFailureAsync(
            dbContext,
            PostgresErrorCodes.UniqueViolation);
    }

    [Fact]
    public async Task HandlerWithoutApplication_ShouldBeRejected()
    {
        await using var dbContext =
            _fixture.CreateDbContext();

        var permission = ApplicationHandler.Allow(
            Guid.NewGuid(),
            "send-email");

        dbContext.ApplicationHandlers.Add(permission);

        await ExpectSaveFailureAsync(
            dbContext,
            PostgresErrorCodes.ForeignKeyViolation);
    }

    [Fact]
    public async Task InvalidTimeout_ShouldBeRejectedByDatabase()
    {
        await using var dbContext =
            _fixture.CreateDbContext();

        var (application, definition) = CreateDefinition();

        dbContext.AddRange(application, definition);

        await dbContext.SaveChangesAsync(CancellationToken);

        var exception =
            await Assert.ThrowsAsync<PostgresException>(() =>
                dbContext.Database.ExecuteSqlInterpolatedAsync(
                    $"""
                    UPDATE job_definitions
                    SET timeout_seconds = {0}
                    WHERE id = {definition.Id}
                    """,
                    CancellationToken));

        Assert.Equal(
            PostgresErrorCodes.CheckViolation,
            exception.SqlState);

        Assert.Equal(
            "ck_job_definitions_timeout",
            exception.ConstraintName);
    }

    [Fact]
    public async Task DuplicateOccurrence_ShouldBeRejected()
    {
        await using var dbContext =
            _fixture.CreateDbContext();

        var (application, definition) = CreateDefinition(
            JobSchedule.Delayed(Now.AddMinutes(30), Now));

        var firstExecution =
            JobExecution.CreateDelayed(definition);

        dbContext.AddRange(
            application,
            definition,
            firstExecution);

        await dbContext.SaveChangesAsync(CancellationToken);

        var duplicateExecution =
            JobExecution.CreateDelayed(definition);

        dbContext.JobExecutions.Add(duplicateExecution);

        await ExpectSaveFailureAsync(
            dbContext,
            PostgresErrorCodes.UniqueViolation);
    }

    [Fact]
    public async Task DuplicateAttemptNumber_ShouldBeRejected()
    {
        await using var dbContext =
            _fixture.CreateDbContext();

        var (application, definition) = CreateDefinition();

        var execution = JobExecution.CreateImmediate(
            definition,
            Guid.NewGuid());

        var claim = execution.Claim(
            execution.DispatchId!.Value,
            Guid.NewGuid(),
            Now,
            TimeSpan.FromSeconds(30));

        var firstAttempt = ExecutionAttempt.Create(claim);

        dbContext.AddRange(
            application,
            definition,
            execution,
            firstAttempt);

        await dbContext.SaveChangesAsync(CancellationToken);

        var duplicateAttempt = ExecutionAttempt.Create(claim);

        dbContext.ExecutionAttempts.Add(duplicateAttempt);

        await ExpectSaveFailureAsync(
            dbContext,
            PostgresErrorCodes.UniqueViolation);
    }

    [Fact]
    public async Task MultipleActiveExecutions_ShouldBeRejected()
    {
        await using var dbContext =
            _fixture.CreateDbContext();

        var (application, definition) = CreateDefinition();

        var firstExecution = JobExecution.CreateImmediate(
            definition,
            Guid.NewGuid());

        dbContext.AddRange(
            application,
            definition,
            firstExecution);

        await dbContext.SaveChangesAsync(CancellationToken);

        var secondExecution = JobExecution.CreateImmediate(
            definition,
            Guid.NewGuid());

        dbContext.JobExecutions.Add(secondExecution);

        // Test-only: bypass occurrence uniqueness to
        // isolate the active execution index.
        dbContext.Entry(secondExecution)
            .Property(x => x.OccurrenceKey)
            .CurrentValue = "verification:second";

        var exception = await ExpectSaveFailureAsync(
            dbContext,
            PostgresErrorCodes.UniqueViolation);

        Assert.Equal(
            "ux_job_executions_active_definition",
            exception.ConstraintName);
    }
}