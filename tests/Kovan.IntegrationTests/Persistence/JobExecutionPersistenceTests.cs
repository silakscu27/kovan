using System.Text.Json;
using Kovan.Domain.Entities;
using Kovan.Domain.Enums;
using Kovan.Domain.ValueObjects;
using Kovan.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;

namespace Kovan.IntegrationTests.Persistence;

public sealed class JobExecutionPersistenceTests
{
    [Fact]
    public async Task JobExecution_ShouldPersistSnapshot()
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

        var now = DateTimeOffset.UtcNow;

        var application = ClientApplication.Register(
            "ERP", null, true, true, now);

        var definition = JobDefinition.Create(
            application.Id,
            "Sales Report",
            "generate-report",
            "{\"year\":2026}",
            JobSchedule.Immediate(),
            RetryPolicy.CreateDefault(4),
            60,
            now);

        var dispatchId = Guid.NewGuid();

        var execution = JobExecution.CreateImmediate(
            definition,
            dispatchId);

        // Act
        dbContext.AddRange(application, definition, execution);

        await dbContext.SaveChangesAsync(cancellationToken);

        dbContext.ChangeTracker.Clear();

        var savedExecution = await dbContext.JobExecutions
            .SingleAsync(cancellationToken);

        // Assert
        Assert.Equal(execution.Id, savedExecution.Id);
        Assert.Equal(definition.Id, savedExecution.JobDefinitionId);
        Assert.Equal(ExecutionStatus.Queued, savedExecution.Status);
        Assert.Equal(dispatchId, savedExecution.DispatchId);
        Assert.Equal(0, savedExecution.AttemptCount);

        Assert.Equal(
            definition.RetryPolicy,
            savedExecution.Snapshot.RetryPolicy);

        Assert.Equal(
            definition.HandlerKey,
            savedExecution.Snapshot.HandlerKey);

        Assert.Equal(60, savedExecution.Snapshot.TimeoutSeconds);

        using var payload =
            JsonDocument.Parse(savedExecution.Snapshot.Payload);

        Assert.Equal(
            2026,
            payload.RootElement.GetProperty("year").GetInt32());
    }
}