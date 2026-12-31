using Kovan.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Testcontainers.PostgreSql;

namespace Kovan.IntegrationTests.Persistence;

public sealed class PostgreSqlModelFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container =
        new PostgreSqlBuilder("postgres:18.6")
            .WithDatabase("kovan_test")
            .WithUsername("kovan_test")
            .WithPassword(Guid.NewGuid().ToString("N"))
            .Build();

    public async ValueTask InitializeAsync()
    {
        await _container.StartAsync();

        await using var dbContext = CreateDbContext();

        await dbContext.Database.EnsureCreatedAsync();
    }

    public KovanDbContext CreateDbContext()
    {
        var options =
            new DbContextOptionsBuilder<KovanDbContext>()
                .UseNpgsql(_container.GetConnectionString())
                .Options;

        return new KovanDbContext(options);
    }

    public ValueTask DisposeAsync()
    {
        return _container.DisposeAsync();
    }
}