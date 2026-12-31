using System.Text.Json;
using Kovan.Domain.Entities;
using Kovan.Domain.ValueObjects;
using Kovan.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;

namespace Kovan.IntegrationTests.Persistence;

public sealed class JobDefinitionPersistenceTests
{
    [Fact]
    public async Task JobDefinition_ShouldPersistValueObjects()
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
            2026, 12, 31, 2, 0, 0, TimeSpan.Zero);

        var application = ClientApplication.Register(
            "ERP",
            null,
            true,
            true,
            now);

        var schedule = JobSchedule.Recurring("0 2 * * *");

        var retryPolicy = RetryPolicy.CreateDefault(4);

        var job = JobDefinition.Create(
            application.Id,
            "Sales Report",
            "generate-report",
            "{\"year\":2026}",
            schedule,
            retryPolicy,
            60,
            now,
            now.AddDays(1));

        // Act
        dbContext.AddRange(application, job);

        await dbContext.SaveChangesAsync(cancellationToken);

        dbContext.ChangeTracker.Clear();

        var savedJob = await dbContext.JobDefinitions
            .SingleAsync(cancellationToken);

        // Assert
        Assert.Equal(job.Id, savedJob.Id);
        Assert.Equal(application.Id, savedJob.ClientApplicationId);
        Assert.Equal(schedule, savedJob.Schedule);
        Assert.Equal(retryPolicy, savedJob.RetryPolicy);
        Assert.Equal(60, savedJob.TimeoutSeconds);
        Assert.Equal(now.AddDays(1), savedJob.NextOccurrenceAtUtc);

        using var payload = JsonDocument.Parse(savedJob.Payload);

        Assert.Equal(
            2026,
            payload.RootElement.GetProperty("year").GetInt32());
    }
}