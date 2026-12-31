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

        // Act
        var expectedMigrations = dbContext.Database
            .GetMigrations()
            .ToArray();

        var appliedMigrations = (await dbContext.Database
            .GetAppliedMigrationsAsync())
            .ToArray();

        var pendingMigrations = await dbContext.Database
            .GetPendingMigrationsAsync();

        // Assert
        Assert.NotEmpty(expectedMigrations);
        Assert.Equal(expectedMigrations, appliedMigrations);
        Assert.Empty(pendingMigrations);
    }
}