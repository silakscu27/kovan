using Kovan.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;

namespace Kovan.IntegrationTests.Persistence;

public sealed class PostgreSqlConnectionTests
{
    [Fact]
    public async Task DbContext_ShouldExecuteQuery()
    {
        // Arrange
        var cancellationToken =
            TestContext.Current.CancellationToken;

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

        await using var dbContext = new KovanDbContext(options);

        // Act
        var result = await dbContext.Database
            .SqlQueryRaw<int>("SELECT 1 AS \"Value\"")
            .SingleAsync(cancellationToken);

        // Assert
        Assert.Equal(1, result);
    }
}