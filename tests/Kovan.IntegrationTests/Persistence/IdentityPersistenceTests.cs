using Kovan.Domain.Entities;
using Kovan.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;

namespace Kovan.IntegrationTests.Persistence;

public sealed class IdentityPersistenceTests
{
    [Fact]
    public async Task IdentityEntities_ShouldBePersisted()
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

        var application = ClientApplication.Register(
            "CRM",
            null,
            true,
            true,
            DateTimeOffset.UtcNow);

        var hash = new byte[32];
        hash[0] = 42;

        var credential = ApiCredential.Register(
            application.Id,
            "test_key",
            hash,
            DateTimeOffset.UtcNow);

        var permission = ApplicationHandler.Allow(
            application.Id,
            "send-email");

        // Act
        dbContext.AddRange(
            application,
            credential,
            permission);

        await dbContext.SaveChangesAsync(cancellationToken);

        dbContext.ChangeTracker.Clear();

        var savedApplication =
            await dbContext.ClientApplications
                .SingleAsync(cancellationToken);

        var savedCredential =
            await dbContext.ApiCredentials
                .SingleAsync(cancellationToken);

        var savedPermission =
            await dbContext.ApplicationHandlers
                .SingleAsync(cancellationToken);

        // Assert
        Assert.Equal(application.Id, savedApplication.Id);
        Assert.Equal("CRM", savedApplication.Name);
        Assert.Equal(application.Id, savedCredential.ClientApplicationId);
        Assert.Equal(hash, savedCredential.KeyHash);
        Assert.Equal(application.Id, savedPermission.ClientApplicationId);
        Assert.Equal("send-email", savedPermission.HandlerKey);
    }
}