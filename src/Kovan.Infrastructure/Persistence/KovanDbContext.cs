using Kovan.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kovan.Infrastructure.Persistence;

public sealed class KovanDbContext : DbContext
{
    public KovanDbContext(
        DbContextOptions<KovanDbContext> options)
        : base(options)
    {
    }

    public DbSet<ClientApplication> ClientApplications
        => Set<ClientApplication>();

    public DbSet<ApiCredential> ApiCredentials
        => Set<ApiCredential>();

    public DbSet<ApplicationHandler> ApplicationHandlers
        => Set<ApplicationHandler>();

    public DbSet<JobDefinition> JobDefinitions
        => Set<JobDefinition>();

    public DbSet<JobExecution> JobExecutions
        => Set<JobExecution>();

    public DbSet<ExecutionAttempt> ExecutionAttempts
        => Set<ExecutionAttempt>();

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(KovanDbContext).Assembly);
    }
}