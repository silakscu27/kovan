using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Kovan.IntegrationTests.Persistence;

public sealed class DatabaseMigrationTests(
    PostgreSqlModelFixture fixture)
    : IClassFixture<PostgreSqlModelFixture>
{
    [Fact]
    public async Task Migrations_ShouldBeAppliedSuccessfully()
    {
        // Arrange
        await using var dbContext = fixture.CreateDbContext();

        var cancellationToken = TestContext.Current.CancellationToken;

        // Act
        var expectedMigrations = dbContext.Database
            .GetMigrations()
            .ToArray();

        var appliedMigrations = (await dbContext.Database
            .GetAppliedMigrationsAsync(cancellationToken))
            .ToArray();

        var pendingMigrations = await dbContext.Database
            .GetPendingMigrationsAsync(cancellationToken);

        // Assert
        Assert.NotEmpty(expectedMigrations);
        Assert.Equal(expectedMigrations, appliedMigrations);
        Assert.Empty(pendingMigrations);
    }
}